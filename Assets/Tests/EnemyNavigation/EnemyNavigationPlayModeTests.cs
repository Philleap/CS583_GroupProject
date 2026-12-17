using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

// Regression Play Mode tests for the enemy hallway-stall / wall-penetration fix.
// Runs the real FirstChapter scene with the real Enemy (Enemy_AI + Enemy_Pathfinding + NavMeshAgent) and checks actual
// movement and collision every frame: stalls, wall/prop penetration, tunnelling between frames, leaving the
// NavMesh, climbing onto furniture, and the avoidance mode.
public class EnemyNavigationPlayModeTests
{
    private const string scenePath = "Assets/Scenes/FirstChapter.unity";
    private const float stallSpeed = 0.2f;            // m/s
    private const float stallSeconds = 0.5f;          // slow for this long with path remaining = stall
    private const float bodyProbeRadius = 0.3f;       // agent radius is 0.5 and the NavMesh keeps it >= 0.5 from walls
    private const float probeBottom = 0.3f;           // just above the 0.25 m step height
    private const float probeTop = 1.95f;             // enemy capsule is 2.0 tall; doorway lintels are ~2.05
    private const float climbTolerance = 0.3f;        // feet higher than this above the floor = standing on a prop
    private const float catchDistance = 1.5f;
    private const float playerWalkSpeed = 2f;         // StarterAssets walk speed
    private static readonly Vector3 parkedPlayerPosition = new Vector3(0f, -500f, 0f); // out of sight range

    private static readonly string[] obstacleTestPrefixes =
        { "Wall_Window", "Furn_Chair", "Furn_Couch", "Furn_Table_1", "Furn_Table_2", "Cont_DisplayCase_2", "Cont_Locker", "Cont_Barrel_static", "Post_Wide", "Post_Thin" };

    private readonly EnemyTestTiming timing = new EnemyTestTiming();
    private MonoBehaviour enemyAI;
    private Component pathfinding;
    private Component perception;
    private Component attack;
    private NavMeshAgent enemyAgent;
    private Transform playerTransform;
    private HashSet<Collider> ignoredColliders;
    private Vector3 enemySpawnPosition;
    private Quaternion enemySpawnRotation;
    private float floorHeight;
    private float tileSize;
    private Dictionary<Vector2Int, Vector3> floorTiles;
    private readonly List<string> loggedErrors = new List<string>();
    private Transform enemyEye;
    private float attackRange;
    private float playerTargetHeight;

    private class RunResult
    {
        public string label;
        public bool arrived;
        public float time;
        public float distance;
        public int frames;
        public float lowSpeedTimer;
        public float longestLowSpeed;
        public bool stallReported;
        public Vector3 previousFeet;
        public readonly List<Vector3> trail = new List<Vector3>();
        public readonly List<string> issues = new List<string>();
        public readonly HashSet<string> reportedKeys = new HashSet<string>();

        public void addIssue(string key, string message)
        {
            if (reportedKeys.Add(key)) issues.Add(message);
        }

        public string summary()
        {
            return string.Format("[NavTest] {0} | arrived={1} t={2:F1}s dist={3:F1}m avgSpeed={4:F2} longestSlow={5:F2}s issues={6}{7}",
                label, arrived, time, distance, time > 0 ? distance / time : 0f, longestLowSpeed, issues.Count,
                issues.Count > 0 ? "\n    " + string.Join("\n    ", issues) : "");
        }
    }

    // ---------------------------------------------------------------- Set up / tear down

    [UnitySetUp]
    public IEnumerator setUp()
    {
        timing.Begin();
        loggedErrors.Clear();
        Application.logMessageReceived += onLogMessage;

#if UNITY_EDITOR
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
        yield return SceneManager.LoadSceneAsync("FirstChapter");
#endif
        for (int i = 0; i < 5; i++)
            yield return null;

        enemyAI = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude)
            .FirstOrDefault(behaviour => behaviour != null && behaviour.GetType().Name == "Enemy_AI");
        Assert.IsNotNull(enemyAI, "Enemy_AI not found in " + scenePath);
        pathfinding = enemyAI.GetComponent("Enemy_Pathfinding");
        perception = enemyAI.GetComponent("Enemy_Perception");
        attack = enemyAI.GetComponent("Enemy_Attack");
        Assert.IsNotNull(pathfinding);
        Assert.IsNotNull(perception);
        Assert.IsNotNull(attack);

        enemyAgent = enemyAI.GetComponent<NavMeshAgent>();
        Assert.IsNotNull(enemyAgent, "Enemy has no NavMeshAgent");
        Assert.IsTrue(enemyAgent.isOnNavMesh, "Enemy did not spawn on the NavMesh");

        playerTransform = field<Transform>(perception, "playerTransform");
        Assert.IsNotNull(playerTransform, "Enemy_Perception.playerTransform is not assigned in the scene");

        enemyEye = field<Transform>(perception, "eyePoint") ?? enemyAI.transform;
        attackRange = field<float>(attack, "attackRange");
        playerTargetHeight = field<float>(perception, "playerTargetHeight");

        ignoredColliders = new HashSet<Collider>(enemyAI.GetComponentsInChildren<Collider>(true)
            .Concat(playerTransform.GetComponentsInChildren<Collider>(true)));

        enemySpawnPosition = enemyAI.transform.position;
        enemySpawnRotation = enemyAI.transform.rotation;
        floorHeight = enemySpawnPosition.y - enemyAgent.baseOffset;
        buildFloorTiles();
        takeManualControlOfPlayer();
    }

    [UnityTearDown]
    public IEnumerator tearDown()
    {
        Application.logMessageReceived -= onLogMessage;
        timing.Restore();
        if (loggedErrors.Count > 0)
            Debug.Log("[NavTest] Errors logged by the game during this test (" + loggedErrors.Count + "):\n  " + string.Join("\n  ", loggedErrors.Distinct().Take(15)));
        yield return null;
    }

    private void onLogMessage(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            loggedErrors.Add(type + ": " + condition + (string.IsNullOrEmpty(stackTrace) ? "" : " @ " + stackTrace.Split('\n')[0]));
    }

    // ---------------------------------------------------------------- Tests

    [UnityTest]
    public IEnumerator configuration_singleBakedSurface_highQualityAvoidance_noStaticObstacles()
    {
        yield return null;
        var failures = new List<string>();

        NavMeshSurface[] bakedSurfaces = UnityEngine.Object.FindObjectsByType<NavMeshSurface>(FindObjectsInactive.Exclude)
            .Where(surface => surface.isActiveAndEnabled && surface.navMeshData != null).ToArray();
        if (bakedSurfaces.Length != 1)
            failures.Add("Expected exactly 1 baked NavMeshSurface, found " + bakedSurfaces.Length + " (overlapping NavMeshes)");

        if (enemyAgent.obstacleAvoidanceType != ObstacleAvoidanceType.HighQualityObstacleAvoidance)
            failures.Add("Enemy avoidance is " + enemyAgent.obstacleAvoidanceType + ", expected HighQualityObstacleAvoidance");

        NavMeshObstacle[] staticObstacles = UnityEngine.Object.FindObjectsByType<NavMeshObstacle>(FindObjectsInactive.Exclude)
            .Where(obstacle => obstacle.enabled && !isDynamicObject(obstacle.transform)).ToArray();
        if (staticObstacles.Length > 0)
            failures.Add(staticObstacles.Length + " enabled NavMeshObstacle(s) on static environment (avoidance-only walls), e.g. " +
                         string.Join(", ", staticObstacles.Take(5).Select(o => o.name)));

        Debug.Log("[NavTest] Configuration: bakedSurfaces=" + bakedSurfaces.Length + " avoidance=" + enemyAgent.obstacleAvoidanceType +
                  " staticObstacles=" + staticObstacles.Length + " radius=" + enemyAgent.radius + " tiles=" + floorTiles.Count + " tileSize=" + tileSize.ToString("F2"));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_navigatesHallwayCornersAndIntersections()
    {
        timing.BeginTraversal();
        List<(string label, Vector3 start, Vector3 goal, Vector3 via)> routes = buildIntersectionRoutes();
        Debug.Log("[NavTest] Intersection routes: " + routes.Count);
        Assert.GreaterOrEqual(routes.Count, 10, "Too few intersection routes found to be conclusive");

        var failures = new List<string>();
        foreach (var route in routes)
        {
            var result = new RunResult { label = route.label };
            yield return driveAgentTo(result, route.start, route.goal);

            float closestToVia = result.trail.Count > 0 ? result.trail.Min(point => flatDistance(point, route.via)) : float.MaxValue;
            if (result.arrived && closestToVia > tileSize * 0.75f)
                result.addIssue("via", string.Format("did not pass through the intersection tile (closest {0:F2}m)", closestToVia));

            Debug.Log(result.summary());
            collectFailures(result, failures);
        }

        Assert.IsEmpty(failures, failures.Count + " intersection route(s) failed:\n" + string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_doesNotStallOnOriginalStallCorners()
    {
        // The 14 Wall_Corner_1 tiles are where the 6.5 x 6.5 avoidance-only obstacle boxes used to stop the enemy.
        List<(string label, Vector3 start, Vector3 goal, Vector3 via)> routes = buildIntersectionRoutes()
            .Where(route => route.label.StartsWith("corner")).ToList();
        Assert.GreaterOrEqual(routes.Count, 8, "Too few Wall_Corner_1 routes found");

        var failures = new List<string>();
        float worstSlow = 0f;
        foreach (var route in routes)
        {
            var result = new RunResult { label = "stall-check " + route.label };
            yield return driveAgentTo(result, route.start, route.goal);
            worstSlow = Mathf.Max(worstSlow, result.longestLowSpeed);

            float averageSpeed = result.time > 0 ? result.distance / result.time : 0f;
            if (result.arrived && averageSpeed < enemyAgent.speed * 0.4f)
                result.addIssue("slow", string.Format("average speed {0:F2} m/s is under 40% of agent speed {1:F2}", averageSpeed, enemyAgent.speed));

            Debug.Log(result.summary());
            collectFailures(result, failures);
        }

        Debug.Log("[NavTest] Longest low-speed streak across stall corners: " + worstSlow.ToString("F2") + "s");
        Assert.IsEmpty(failures, failures.Count + " stall-corner route(s) failed:\n" + string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_doesNotPenetrateGeometry_onLevelTour()
    {
        timing.BeginTraversal();
        var random = new System.Random(583);
        // A seed alone cannot fix scene object enumeration order across machines.
        List<Vector3> tilePoints = floorTiles.Values.OrderBy(p => p.x).ThenBy(p => p.z)
            .Select(sampleNavMesh).Where(p => p.HasValue).Select(p => p.Value).ToList();
        Assert.GreaterOrEqual(tilePoints.Count, 20, "Too few floor tiles on the NavMesh");

        var failures = new List<string>();
        var path = new NavMeshPath();
        int legs = 0, attempts = 0;
        Vector3 current = tilePoints[random.Next(tilePoints.Count)];

        while (legs < 20 && attempts < 400)
        {
            attempts++;
            Vector3 goal = tilePoints[random.Next(tilePoints.Count)];
            if (!NavMesh.CalculatePath(current, goal, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete || pathLength(path) < 12f)
                continue;

            legs++;
            var result = new RunResult { label = "tour leg " + legs + " " + current.ToString("F1") + " -> " + goal.ToString("F1") };
            yield return driveAgentTo(result, current, goal);
            Debug.Log(result.summary());
            collectFailures(result, failures);
            current = enemyAgent.transform.position - Vector3.up * enemyAgent.baseOffset;
        }

        Assert.GreaterOrEqual(legs, 10, "Could not build enough tour legs");
        Assert.IsEmpty(failures, failures.Count + " tour leg(s) failed:\n" + string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_navigatesAroundFurnitureAndWindowWalls()
    {
        timing.BeginTraversal();
        var failures = new List<string>();
        var path = new NavMeshPath();
        int routes = 0, skipped = 0;
        var perPrefix = new Dictionary<string, int>();

        foreach (Collider target in findObstacleTestTargets())
        {
            string prefix = obstacleTestPrefixes.First(p => target.name == p || target.name.StartsWith(p + " ("));
            perPrefix.TryGetValue(prefix, out int done);
            if (done >= 5) continue;

            Bounds bounds = target.bounds;
            Vector3 thinAxis = bounds.size.x <= bounds.size.z ? Vector3.right : Vector3.forward;
            float halfThickness = Vector3.Scale(bounds.extents, thinAxis).magnitude;
            Vector3 center = new Vector3(bounds.center.x, floorHeight, bounds.center.z);

            Vector3? sideA = sampleNavMesh(center + thinAxis * (halfThickness + 1.2f));
            Vector3? sideB = sampleNavMesh(center - thinAxis * (halfThickness + 1.2f));
            if (!sideA.HasValue || !sideB.HasValue ||
                !NavMesh.CalculatePath(sideA.Value, sideB.Value, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete || pathLength(path) > 45f)
            {
                skipped++;
                continue;
            }

            perPrefix[prefix] = done + 1;
            routes++;
            var result = new RunResult { label = "around " + getHierarchyPath(target.transform) + string.Format(" (straight {0:F1}m, path {1:F1}m)", flatDistance(sideA.Value, sideB.Value), pathLength(path)) };
            yield return driveAgentTo(result, sideA.Value, sideB.Value);
            Debug.Log(result.summary());
            collectFailures(result, failures);
        }

        Debug.Log("[NavTest] Obstacle routes: " + routes + " run, " + skipped + " skipped (no NavMesh on one side or no complete path). Per type: " +
                  string.Join(", ", perPrefix.Select(pair => pair.Key + "=" + pair.Value)));
        Assert.GreaterOrEqual(routes, 10, "Too few furniture/window routes were testable");
        Assert.IsTrue(perPrefix.ContainsKey("Wall_Window"), "No window wall route was testable");
        Assert.IsEmpty(failures, failures.Count + " furniture/window route(s) failed:\n" + string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_pursuesMovingPlayer()
    {
        Vector3 spawnFeet = enemySpawnPosition - Vector3.up * enemyAgent.baseOffset;
        var path = new NavMeshPath();

        // Player escape routes: complete paths from the enemy's spawn that turn several corners.
        List<Vector3[]> escapeRoutes = floorTiles.Values.Select(sampleNavMesh).Where(p => p.HasValue)
            .Select(goal => NavMesh.CalculatePath(spawnFeet, goal.Value, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete
                ? path.corners.ToArray() : null)
            .Where(corners => corners != null && polylineLength(corners) >= 20f && polylineLength(corners) <= 45f && corners.Length >= 4)
            .OrderByDescending(corners => corners.Length).ThenBy(corners => polylineLength(corners))
            .Take(3).ToList();
        Assert.IsNotEmpty(escapeRoutes, "No escape route with corners found from the enemy spawn");

        var failures = new List<string>();
        int index = 0;
        foreach (Vector3[] route in escapeRoutes)
        {
            index++;
            var result = new RunResult { label = "pursuit " + index + " (" + route.Length + " corners, " + polylineLength(route).ToString("F1") + "m)" };

            // Enemy back at spawn, facing the player, with no destination: only Enemy_AI can make it move.
            // The enemy needs line of sight now, so the player starts at the farthest point (up to 7 m along the route)
            // that the enemy can actually see.
            // Each route starts fresh: no attack left over from the previous one, and no charges (the charge attack has
            // its own test in EnemyBehaviourPlayModeTests); this test follows the chase itself.
            enemyAI.enabled = true;
            for (int wait = 0; wait < 300 && field<object>(enemyAI, "currentState").ToString() == "Attack"; wait++)
                yield return null;
            Assert.AreNotEqual("Attack", field<object>(enemyAI, "currentState").ToString(), "Previous attack never finished. " + timing.Elapsed);
            FieldInfo stateField = enemyAI.GetType().GetField("currentState", BindingFlags.Instance | BindingFlags.NonPublic);
            stateField.SetValue(enemyAI, Enum.Parse(stateField.FieldType, "Patrol"));
            attack.GetType().GetField("chargeMaxRange", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(attack, 0f);
            enemyAgent.Warp(spawnFeet);
            enemyAgent.ResetPath();
            float playerDistanceAlong = 7f;
            for (; playerDistanceAlong > 2f; playerDistanceAlong -= 0.5f)
            {
                Vector3 candidate = pointAlong(route, playerDistanceAlong);
                Vector3 toCandidate = candidate - spawnFeet; toCandidate.y = 0f;
                enemyAI.transform.rotation = Quaternion.LookRotation(toCandidate.normalized);
                if (canEnemySee(candidate)) break;
            }
            Vector3 playerStart = pointAlong(route, playerDistanceAlong);
            playerTransform.position = playerStart;
            yield return null;

            result.previousFeet = feetPosition();
            float routeLength = polylineLength(route);
            float timeout = (routeLength - playerDistanceAlong) / playerWalkSpeed + 10f;
            float closest = float.MaxValue, caughtAt = -1f;

            while (result.time < timeout)
            {
                playerDistanceAlong = Mathf.Min(routeLength, playerDistanceAlong + playerWalkSpeed * Time.deltaTime);
                playerTransform.position = pointAlong(route, playerDistanceAlong);
                yield return null;
                result.time += Time.deltaTime;
                checkFrame(result);

                // Caught = close enough for the enemy to attack (it stops at attack range to claw).
                float gap = flatDistance(feetPosition(), playerTransform.position);
                closest = Mathf.Min(closest, gap);
                if (gap <= Mathf.Max(catchDistance, attackRange)) { caughtAt = result.time; break; }
            }

            result.arrived = caughtAt >= 0f;
            if (!result.arrived)
                result.addIssue("catch", string.Format("did not reach the player within {0:F0}s (closest {1:F2}m, enemy hasPath={2})", timeout, closest, enemyAgent.hasPath));
            else
                Debug.Log(string.Format("[NavTest] pursuit {0}: caught player after {1:F1}s", index, caughtAt));

            Debug.Log(result.summary());
            collectFailures(result, failures);
            parkPlayer();
        }

        Assert.IsEmpty(failures, failures.Count + " pursuit(s) failed:\n" + string.Join("\n", failures));
    }

    // ---------------------------------------------------------------- Agent driving and per-frame checks

    private IEnumerator driveAgentTo(RunResult result, Vector3 start, Vector3 goal)
    {
        // Navigation-only route: turn the AI off so patrol/pursuit cannot redirect the agent, and use its pursuit settings.
        enemyAI.enabled = false;
        enemyAgent.speed = field<float>(pathfinding, "movementSpeed");
        enemyAgent.angularSpeed = field<float>(pathfinding, "turnSpeed");
        enemyAgent.acceleration = field<float>(pathfinding, "acceleration");
        enemyAgent.stoppingDistance = field<float>(pathfinding, "stoppingDistance");
        enemyAgent.isStopped = false;
        parkPlayer();
        enemyAgent.ResetPath();
        Assert.IsTrue(enemyAgent.Warp(start), "Warp failed for " + result.label);

        Vector3 heading = goal - start; heading.y = 0f;
        if (heading.sqrMagnitude > 0.01f)
            enemyAI.transform.rotation = Quaternion.LookRotation(heading.normalized);

        Assert.IsTrue(enemyAgent.SetDestination(goal), "Destination rejected for " + result.label);
        yield return null;
        result.previousFeet = feetPosition();

        var path = new NavMeshPath();
        float expectedLength = NavMesh.CalculatePath(start, goal, NavMesh.AllAreas, path) ? pathLength(path) : flatDistance(start, goal);
        float timeout = expectedLength / Mathf.Max(0.5f, enemyAgent.speed) * 2.5f + 4f;

        while (result.time < timeout)
        {
            yield return null;
            result.time += Time.deltaTime;
            timing.CheckProgress(result.label, result.frames);
            checkFrame(result);

            if (!enemyAgent.pathPending && enemyAgent.remainingDistance <= enemyAgent.stoppingDistance + 0.15f &&
                flatDistance(feetPosition(), goal) <= enemyAgent.stoppingDistance + 0.5f)
            {
                result.arrived = true;
                break;
            }
        }

        if (!result.arrived)
            result.addIssue("arrive", string.Format("did not arrive within {0:F1}s (remaining {1:F2}m, status {2}, at {3})",
                timeout, enemyAgent.remainingDistance, enemyAgent.pathStatus, feetPosition().ToString("F2")) + ", " + timing.Elapsed);
    }

    private void checkFrame(RunResult result)
    {
        result.frames++;
        Vector3 feet = feetPosition();
        float speed = enemyAgent.velocity.magnitude;
        result.distance += flatDistance(feet, result.previousFeet);
        result.trail.Add(feet);

        if (enemyAgent.obstacleAvoidanceType != ObstacleAvoidanceType.HighQualityObstacleAvoidance)
            result.addIssue("avoidance", "avoidance is " + enemyAgent.obstacleAvoidanceType + " (expected HighQualityObstacleAvoidance)");

        // Stall: has a valid path with distance left but is not moving.
        bool shouldBeMoving = enemyAgent.hasPath && !enemyAgent.pathPending &&
                              enemyAgent.remainingDistance > enemyAgent.stoppingDistance + 0.5f;
        if (shouldBeMoving && speed < stallSpeed)
        {
            result.lowSpeedTimer += Time.deltaTime;
            result.longestLowSpeed = Mathf.Max(result.longestLowSpeed, result.lowSpeedTimer);
            if (result.lowSpeedTimer >= stallSeconds && !result.stallReported)
            {
                result.stallReported = true;
                result.issues.Add(string.Format("STALL at {0}: |v|={1:F2} |desired|={2:F2} remaining={3:F2} status={4} nearby={5}",
                    feet.ToString("F2"), speed, enemyAgent.desiredVelocity.magnitude, enemyAgent.remainingDistance, enemyAgent.pathStatus, describeNearby(feet)));
            }
        }
        else
        {
            result.lowSpeedTimer = 0f;
            result.stallReported = false;
        }

        // Body inside static geometry.
        // OverlapCapsule takes the end-sphere centres, so inset them by the radius to cover exactly probeBottom..probeTop.
        foreach (Collider hit in Physics.OverlapCapsule(feet + Vector3.up * (probeBottom + bodyProbeRadius), feet + Vector3.up * (probeTop - bodyProbeRadius),
                     bodyProbeRadius, ~0, QueryTriggerInteraction.Ignore))
        {
            if (!isStaticEnvironment(hit)) continue;
            result.addIssue("inside:" + getHierarchyPath(hit.transform), "PENETRATION: body inside " + getHierarchyPath(hit.transform) + " at " + feet.ToString("F2"));
        }

        // Crossed through geometry between two frames (checked low and at chest height, e.g. below/through a window).
        Vector3 step = feet - result.previousFeet; step.y = 0f;
        float stepLength = step.magnitude;
        if (stepLength > 0.0001f)
        {
            foreach (float height in new[] { 0.5f, 1.2f })
            {
                foreach (RaycastHit hit in Physics.RaycastAll(result.previousFeet + Vector3.up * height, step / stepLength, stepLength, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (!isStaticEnvironment(hit.collider)) continue;
                    result.addIssue("cross:" + getHierarchyPath(hit.collider.transform), "CROSSED THROUGH " + getHierarchyPath(hit.collider.transform) + " near " + hit.point.ToString("F2"));
                }
            }
        }

        // Left the NavMesh, or climbed onto furniture.
        if (!NavMesh.SamplePosition(feet, out NavMeshHit navHit, 0.35f, NavMesh.AllAreas))
            result.addIssue("offmesh", "OFF NAVMESH at " + feet.ToString("F2"));
        if (feet.y - floorHeight > climbTolerance)
            result.addIssue("climb", string.Format("CLIMBED {0:F2}m above the floor at {1} onto {2}", feet.y - floorHeight, feet.ToString("F2"), describeBelow(feet)));

        result.previousFeet = feet;
    }

    private static void collectFailures(RunResult result, List<string> failures)
    {
        if (result.issues.Count > 0)
            failures.Add(result.label + ": " + string.Join(" | ", result.issues));
    }

    // ---------------------------------------------------------------- Route building

    private List<(string label, Vector3 start, Vector3 goal, Vector3 via)> buildIntersectionRoutes()
    {
        var routes = new List<(string, Vector3, Vector3, Vector3)>();
        var plannedPath = new NavMeshPath();
        Vector2Int[] orthogonal = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
        Vector2Int[] diagonal = { new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1) };

        var cornerTiles = new HashSet<Vector2Int>();
        foreach (Renderer corner in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)
                     .Where(r => r.name == "Wall_Corner_1" || r.name.StartsWith("Wall_Corner_1 (")))
        {
            // The nearest tile (within one tile size); when several tiles are equally near, all of them.
            // Picking just one of the tied tiles depended on object enumeration order and changed between scene loads.
            float nearest = floorTiles.Values.Min(center => flatDistance(center, corner.bounds.center));
            if (nearest < tileSize)
                foreach (var tile in floorTiles)
                    if (flatDistance(tile.Value, corner.bounds.center) <= nearest + 0.01f)
                        cornerTiles.Add(tile.Key);
        }

        foreach (var pair in floorTiles)
        {
            Vector3? center = sampleNavMesh(pair.Value);
            if (!center.HasValue) continue;

            List<Vector2Int> exits = orthogonal.Where(d => isClearlyConnected(center.Value, pair.Key + d)).ToList();
            int openDiagonals = diagonal.Count(d => isClearlyConnected(center.Value, pair.Key + d));
            bool isCorner = cornerTiles.Contains(pair.Key);
            bool isJunction = exits.Count >= 3 && openDiagonals <= 1;
            if (!isCorner && !isJunction) continue;

            for (int a = 0; a < exits.Count; a++)
            {
                for (int b = a + 1; b < exits.Count; b++)
                {
                    Vector3 start = extendAlong(pair.Key, exits[a]);
                    Vector3 goal = extendAlong(pair.Key, exits[b]);

                    // Precondition: the planned shortest path must pass through this tile, otherwise the pair of
                    // exits is connected some other way (e.g. a room edge) and the route is not an intersection crossing.
                    if (!NavMesh.CalculatePath(start, goal, NavMesh.AllAreas, plannedPath) || plannedPath.status != NavMeshPathStatus.PathComplete ||
                        distanceToPolyline(plannedPath.corners, center.Value) > tileSize * 0.75f) // same bound as the trail check below
                        continue;
                    string kind = isCorner ? "corner" : "junction";
                    routes.Add((string.Format("{0} {1} {2}->{3}", kind, pair.Value.ToString("F1"), exits[a], exits[b]), start, goal, center.Value));
                }
            }
        }
        return routes;
    }

    private bool isClearlyConnected(Vector3 fromNavPoint, Vector2Int tile)
    {
        if (!floorTiles.TryGetValue(tile, out Vector3 tileCenter)) return false;
        Vector3? target = sampleNavMesh(tileCenter);
        return target.HasValue && !NavMesh.Raycast(fromNavPoint, target.Value, out _, NavMesh.AllAreas);
    }

    // Two tiles out along an exit when that stays in a straight clear line, otherwise one tile out.
    private Vector3 extendAlong(Vector2Int tile, Vector2Int direction)
    {
        Vector3 near = sampleNavMesh(floorTiles[tile + direction]).Value;
        if (isClearlyConnected(near, tile + direction * 2) && floorTiles.TryGetValue(tile + direction * 2, out Vector3 farTile))
            return sampleNavMesh(farTile).Value;
        return near;
    }

    private IEnumerable<Collider> findObstacleTestTargets()
    {
        return UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude)
            .Where(c => !c.isTrigger && isStaticEnvironment(c))
            .Where(c => obstacleTestPrefixes.Any(p => c.name == p || c.name.StartsWith(p + " (")))
            .Where(c => c.bounds.min.y < floorHeight + 0.5f && c.bounds.size.y > 0.3f) // stands on the floor (skips overhead pipes)
            .OrderBy(c => c.name, StringComparer.Ordinal);
    }

    // ---------------------------------------------------------------- Scene helpers

    private void buildFloorTiles()
    {
        List<Vector3> centers = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)
            .Where(r => r.name == "Room_1" || r.name.StartsWith("Room_1 ("))   // tile mesh = floor + ceiling
            .Select(r => r.bounds.center).ToList();
        Assert.GreaterOrEqual(centers.Count, 20, "Floor tiles (Room_1) not found");

        tileSize = float.MaxValue;
        for (int i = 0; i < Mathf.Min(centers.Count, 40); i++)
            foreach (Vector3 other in centers)
            {
                float distance = flatDistance(centers[i], other);
                if (distance > 0.5f) tileSize = Mathf.Min(tileSize, distance);
            }

        floorTiles = new Dictionary<Vector2Int, Vector3>();
        foreach (Vector3 center in centers)
            floorTiles[toTileKey(center)] = new Vector3(center.x, floorHeight, center.z);
    }

    private Vector2Int toTileKey(Vector3 position)
    {
        return new Vector2Int(Mathf.RoundToInt(position.x / tileSize), Mathf.RoundToInt(position.z / tileSize));
    }

    private Vector3? sampleNavMesh(Vector3 position)
    {
        return NavMesh.SamplePosition(position, out NavMeshHit hit, tileSize * 0.45f, NavMesh.AllAreas) ? hit.position : (Vector3?)null;
    }

    private void takeManualControlOfPlayer()
    {
        // The tests move the player's transform directly; disable the input-driven controller so it does not fight back.
        foreach (Behaviour behaviour in playerTransform.GetComponents<Behaviour>())
        {
            string typeName = behaviour.GetType().Name;
            if (typeName == "ThirdPersonController" || typeName == "PlayerInput" || typeName == "StarterAssetsInputs" || typeName == "BasicRigidBodyPush")
                behaviour.enabled = false;
        }
        CharacterController controller = playerTransform.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        parkPlayer();
    }

    private T field<T>(Component component, string name)
    {
        FieldInfo field = component.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, component.GetType().Name + "." + name + " not found");
        return (T)field.GetValue(component);
    }

    // Same test the enemy uses: an unobstructed ray from its eye to the player's chest (player colliders do not block).
    private bool canEnemySee(Vector3 playerFeet)
    {
        Vector3 from = enemyEye.position;
        Vector3 to = playerFeet + Vector3.up * playerTargetHeight;
        foreach (RaycastHit hit in Physics.RaycastAll(from, (to - from).normalized, Vector3.Distance(from, to), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (!hit.transform.IsChildOf(playerTransform) && !hit.transform.IsChildOf(enemyAI.transform))
                return false;
        return true;
    }

    private void parkPlayer()
    {
        playerTransform.position = parkedPlayerPosition;
    }

    private Vector3 feetPosition()
    {
        return enemyAI.transform.position - Vector3.up * enemyAgent.baseOffset;
    }

    private bool isStaticEnvironment(Collider collider)
    {
        if (collider == null || collider.isTrigger || ignoredColliders.Contains(collider)) return false;
        return !isDynamicObject(collider.transform);
    }

    private static bool isDynamicObject(Transform target)
    {
        for (Transform current = target; current != null; current = current.parent)
        {
            Rigidbody body = current.GetComponent<Rigidbody>();
            if (body != null && !body.isKinematic) return true;
            if (current.GetComponent<NavMeshAgent>() != null || current.GetComponent<CharacterController>() != null) return true;
        }
        return false;
    }

    private string describeNearby(Vector3 feet)
    {
        var names = Physics.OverlapSphere(feet + Vector3.up, 1.2f, ~0, QueryTriggerInteraction.Ignore)
            .Where(isStaticEnvironment).Select(c => c.name).Distinct().Take(4);
        var obstacles = UnityEngine.Object.FindObjectsByType<NavMeshObstacle>(FindObjectsInactive.Exclude)
            .Where(o => o.enabled && flatDistance(o.transform.position, feet) < 4f).Select(o => "obstacle:" + o.name).Take(3);
        return "[" + string.Join(", ", names.Concat(obstacles)) + "]";
    }

    private string describeBelow(Vector3 feet)
    {
        return Physics.Raycast(feet + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 2f, ~0, QueryTriggerInteraction.Ignore)
            ? getHierarchyPath(hit.collider.transform) : "nothing";
    }

    private static float flatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private static float pathLength(NavMeshPath path) => polylineLength(path.corners);

    private static float distanceToPolyline(Vector3[] points, Vector3 target)
    {
        float best = float.MaxValue;
        for (int i = 1; i < points.Length; i++)
        {
            Vector3 a = points[i - 1], b = points[i]; a.y = b.y = target.y = 0f;
            Vector3 ab = b - a;
            float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector3.Dot(target - a, ab) / ab.sqrMagnitude) : 0f;
            best = Mathf.Min(best, Vector3.Distance(a + ab * t, target));
        }
        return points.Length == 1 ? flatDistance(points[0], target) : best;
    }

    private static float polylineLength(Vector3[] points)
    {
        float length = 0f;
        for (int i = 1; i < points.Length; i++) length += Vector3.Distance(points[i - 1], points[i]);
        return length;
    }

    private static Vector3 pointAlong(Vector3[] points, float distance)
    {
        for (int i = 1; i < points.Length; i++)
        {
            float segment = Vector3.Distance(points[i - 1], points[i]);
            if (distance <= segment) return Vector3.Lerp(points[i - 1], points[i], segment > 0f ? distance / segment : 0f);
            distance -= segment;
        }
        return points[points.Length - 1];
    }

    private static string getHierarchyPath(Transform target)
    {
        var builder = new StringBuilder(target.name);
        for (Transform parent = target.parent; parent != null; parent = parent.parent)
            builder.Insert(0, parent.name + "/");
        return builder.ToString();
    }
}
