using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

// Regression tests for Enemy_AI's behaviour in the real FirstChapter scene:
// patrol -> pursuit -> attack -> last known position -> return to patrol, line-of-sight detection and wall-blocked attacks.
public class EnemyBehaviourPlayModeTests
{
    private const string scenePath = "Assets/Scenes/FirstChapter.unity";
    private const float frameStep = 1f / 60f;
    private static readonly Vector3 parkedPlayerPosition = new Vector3(0f, -500f, 0f);

    private readonly EnemyTestTiming timing = new EnemyTestTiming();
    private MonoBehaviour enemyAI;
    private Component pathfinding;
    private Component perception;
    private Component attack;
    private NavMeshAgent enemyAgent;
    private Transform playerTransform;
    private Component playerHealth;
    private Transform eye;
    private Transform[] patrolPoints;
    private List<Vector3> floorPoints;
    private Vector3 playerSpawn;

    [UnitySetUp]
    public IEnumerator setUp()
    {
        timing.Begin();
#if UNITY_EDITOR
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
        yield return SceneManager.LoadSceneAsync("FirstChapter");
#endif
        for (int i = 0; i < 5; i++)
            yield return null;

        enemyAI = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude).FirstOrDefault(b => b != null && b.GetType().Name == "Enemy_AI");
        Assert.IsNotNull(enemyAI, "Enemy_AI not found");
        pathfinding = enemyAI.GetComponent("Enemy_Pathfinding");
        perception = enemyAI.GetComponent("Enemy_Perception");
        attack = enemyAI.GetComponent("Enemy_Attack");
        Assert.IsNotNull(pathfinding);
        Assert.IsNotNull(perception);
        Assert.IsNotNull(attack);
        enemyAgent = enemyAI.GetComponent<NavMeshAgent>();
        Assert.IsTrue(enemyAgent.isOnNavMesh, "Enemy did not spawn on the NavMesh");

        eye = field<Transform>(perception, "eyePoint");
        Assert.IsNotNull(eye, "Enemy_Perception.eyePoint is not assigned");
        patrolPoints = field<Transform[]>(pathfinding, "patrolPoints");
        Assert.IsTrue(patrolPoints != null && patrolPoints.Length >= 2 && patrolPoints.All(p => p != null), "FirstChapter needs at least 2 patrol points on the enemy");

        playerTransform = field<Transform>(perception, "playerTransform");
        Assert.IsNotNull(playerTransform, "Enemy_Perception.playerTransform is not assigned");
        playerHealth = field<Component>(perception, "playerHealth") ?? playerTransform.GetComponentsInParent<Component>().FirstOrDefault(c => c != null && c.GetType().Name == "PlayerHealth");
        Assert.IsNotNull(playerHealth, "PlayerHealth not found for the enemy's player");

        foreach (Behaviour behaviour in playerTransform.GetComponents<Behaviour>())
        {
            string typeName = behaviour.GetType().Name;
            if (typeName == "ThirdPersonController" || typeName == "PlayerInput" || typeName == "StarterAssetsInputs" || typeName == "BasicRigidBodyPush")
                behaviour.enabled = false;
        }
        CharacterController controller = playerTransform.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        playerSpawn = playerTransform.position;
        playerTransform.position = parkedPlayerPosition;

        floorPoints = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)
            .Where(r => r.name == "Room_1" || r.name.StartsWith("Room_1 ("))
            .Select(r => new Vector3(r.bounds.center.x, r.bounds.min.y, r.bounds.center.z))
            .OrderBy(p => p.x).ThenBy(p => p.z).ToList();
    }

    [UnityTearDown]
    public IEnumerator tearDown()
    {
        timing.Restore();
        yield return null;
    }

    [UnityTest]
    public IEnumerator movement_acceptsDestinationAndStopsWithoutAI()
    {
        enemyAI.enabled = false;
        enemyAgent.ResetPath();
        Vector3 start = feet();
        Vector3 goal = patrolPoints.First(p => flatDistance(p.position, start) > 1f).position;
        pathfinding.GetType().GetMethod("MoveTo").Invoke(pathfinding, new object[] { goal });
        Assert.IsFalse((bool)pathfinding.GetType().GetMethod("HasArrived").Invoke(pathfinding, null));

        for (int i = 0; i < 120 && flatDistance(start, feet()) < 0.1f; i++)
            yield return null;

        Assert.GreaterOrEqual(flatDistance(start, feet()), 0.1f);
        pathfinding.GetType().GetMethod("Stop").Invoke(pathfinding, null);
        Assert.IsFalse(enemyAgent.hasPath);
        Assert.IsFalse(enemyAgent.pathPending);
    }

    [UnityTest]
    public IEnumerator perception_reportsVisibilityWithoutChangingPathOrState()
    {
        enemyAI.enabled = false;
        enemyAgent.ResetPath();
        Vector3? target = findVisiblePoint(feet(), 2f, 6f);
        Assert.IsTrue(target.HasValue);
        playerTransform.position = target.Value;
        face(target.Value);
        string before = state();
        MethodInfo visible = perception.GetType().GetMethod("PlayerInView");
        Assert.IsTrue((bool)visible.Invoke(perception, null));
        enemyAI.transform.Rotate(0f, 180f, 0f);
        Assert.IsFalse((bool)visible.Invoke(perception, null));
        Assert.AreEqual(before, state());
        Assert.IsFalse(enemyAgent.hasPath);
        Assert.IsFalse(enemyAgent.pathPending);
        yield return null;
    }

    [UnityTest]
    public IEnumerator claw_waitsForHitTime_damagesOnce_andRespectsCooldown()
    {
        enemyAI.enabled = false;
        Vector3? target = findVisiblePoint(feet(), 1f, field<float>(attack, "attackRange") - 0.2f);
        Assert.IsTrue(target.HasValue);
        place(feet(), target.Value);
        playerTransform.position = target.Value;
        float health = currentHealth();
        float delay = field<float>(attack, "clawHitDelay");
        float duration = field<float>(attack, "clawDuration");
        float damage = field<float>(attack, "clawDamage");
        MethodInfo begin = attack.GetType().GetMethod("TryStartAttack");
        MethodInfo tick = attack.GetType().GetMethod("UpdateAttack");
        PropertyInfo active = attack.GetType().GetProperty("IsAttacking");
        Assert.IsTrue((bool)begin.Invoke(attack, null));
        Assert.IsFalse((bool)begin.Invoke(attack, null));

        float elapsed = 0f;
        while (elapsed < duration + frameStep)
        {
            yield return null;
            elapsed += Time.deltaTime;
            tick.Invoke(attack, null);
            Assert.AreEqual(elapsed < delay ? health : health - damage, currentHealth(), 0.001f);
        }

        Assert.IsFalse((bool)active.GetValue(attack));
        Assert.IsFalse((bool)begin.Invoke(attack, null), "Claw restarted during cooldown");
        yield return wait(field<float>(attack, "clawCooldown") + frameStep, parked: false);
        Assert.IsTrue((bool)begin.Invoke(attack, null), "Claw unavailable after cooldown");
    }

    // ---------------------------------------------------------------- Patrol

    [UnityTest]
    public IEnumerator enemy_followsPatrolRoute_waitsAtEachPoint_andLoops()
    {
        timing.BeginTraversal();
        var failures = new List<string>();
        float patrolSpeed = field<float>(pathfinding, "patrolSpeed");
        float waitTime = field<float>(pathfinding, "patrolWaitTime");
        var visits = new List<int>();
        var waits = new List<float>();
        float still = 0f, fastest = 0f;
        int stoppedAt = -1;

        for (float t = 0f; t < 240f && visits.Count <= patrolPoints.Length; t += Time.deltaTime)
        {
            yield return null;
            timing.CheckProgress("patrol visits", visits.Count);
            if (state() != "Patrol") { failures.Add("left Patrol with no player around: " + state()); break; }

            float v = planarSpeed();
            fastest = Mathf.Max(fastest, v);
            int near = nearestPatrolPoint(feet(), enemyAgent.stoppingDistance + 0.4f);
            if (v < 0.05f && near >= 0)
            {
                if (still == 0f) stoppedAt = near;
                still += Time.deltaTime;
            }
            else
            {
                if (still >= waitTime * 0.5f) { visits.Add(stoppedAt); waits.Add(still); }
                still = 0f;
            }
        }

        if (visits.Count <= patrolPoints.Length)
            failures.Add($"Patrol incomplete at {feet()}, remaining={enemyAgent.remainingDistance:F2}, {timing.Elapsed}");

        string order = string.Join(" -> ", visits.Select(i => (i + 1).ToString()));
        int[] expected = Enumerable.Range(0, patrolPoints.Length + 1).Select(i => i % patrolPoints.Length).ToArray();
        if (!visits.Take(expected.Length).SequenceEqual(expected))
            failures.Add("visited patrol points " + order + " (expected " + string.Join(" -> ", expected.Select(i => (i + 1).ToString())) + ")");
        if (waits.Any(w => w < waitTime * 0.95f || w > waitTime + 0.5f))
            failures.Add("waits at patrol points " + string.Join(", ", waits.Select(w => w.ToString("F2"))) + "s (expected " + waitTime + "s)");
        if (fastest > patrolSpeed + 0.05f || fastest < patrolSpeed * 0.9f)
            failures.Add("patrol speed " + fastest.ToString("F2") + " m/s (expected " + patrolSpeed + ")");

        Debug.Log("[BehaviourTest] Patrol: order " + order + ", waits " + string.Join(", ", waits.Select(w => w.ToString("F2"))) + ", speed " + fastest.ToString("F2"));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_cannotSeePlayerAtSpawn_fromSpawnOrPatrolRoute()
    {
        timing.BeginTraversal();
        var failures = new List<string>();
        float sightRange = field<float>(perception, "sightRange");
        Vector3 playerChest = chestAt(playerSpawn);

        // Every half metre of the walk from the enemy's spawn around the whole patrol loop, facing any direction.
        var stops = new List<Vector3> { feet() };
        stops.AddRange(patrolPoints.Select(p => p.position));
        stops.Add(patrolPoints[0].position);
        var path = new NavMeshPath();
        int samples = 0;
        for (int leg = 1; leg < stops.Count; leg++)
        {
            Assert.IsTrue(NavMesh.CalculatePath(stops[leg - 1], stops[leg], NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete, "Patrol leg " + leg + " has no path");
            float length = polylineLength(path.corners);
            for (float d = 0f; d <= length; d += 0.5f)
            {
                Vector3 position = pointAlongPath(path.corners, d);
                for (int look = 0; look < 360; look += 45)
                {
                    samples++;
                    Vector3 eyePosition = position + Vector3.up * enemyAgent.baseOffset + Quaternion.Euler(0f, look, 0f) * eye.localPosition;
                    if (Vector3.Distance(eyePosition, playerChest) <= sightRange && clearRay(eyePosition, playerChest))
                    {
                        failures.Add("player spawn " + playerSpawn.ToString("F1") + " is visible from " + position.ToString("F1"));
                        break;
                    }
                }
            }
        }

        // And in play: the player stands at spawn while the enemy walks one full patrol loop.
        playerTransform.position = playerSpawn;
        int lastIndex = field<int>(pathfinding, "currentPatrolIndex"), advances = 0;
        for (float t = 0f; t < 240f && advances <= patrolPoints.Length; t += Time.deltaTime)
        {
            yield return null;
            timing.CheckProgress("patrol advances", advances);
            if (state() != "Patrol") { failures.Add("noticed the player at spawn (state " + state() + ") at " + feet().ToString("F1")); break; }
            if (field<int>(pathfinding, "currentPatrolIndex") != lastIndex) { lastIndex = field<int>(pathfinding, "currentPatrolIndex"); advances++; }
        }
        if (advances <= patrolPoints.Length) failures.Add("patrol loop not completed (" + advances + " advances), " + timing.Elapsed);

        Debug.Log("[BehaviourTest] Player spawn hidden: " + samples + " eye samples along the patrol loop, " + advances + " patrol advances in play" + (failures.Count == 0 ? "" : ": " + string.Join("; ", failures.Distinct().Take(5))));
        Assert.IsEmpty(failures.Distinct(), string.Join("\n", failures.Distinct().Take(10)));
    }

    // ---------------------------------------------------------------- Detection

    [UnityTest]
    public IEnumerator enemy_detectsVisiblePlayer()
    {
        Vector3 start = feet();
        Vector3? visible = findVisiblePoint(start, 5f, 10f);
        Assert.IsTrue(visible.HasValue, "No visible point found near the enemy");
        place(start, visible.Value);
        playerTransform.position = visible.Value;

        float detectedAt = -1f;
        for (float t = 0f; t < 0.5f && detectedAt < 0f; t += Time.deltaTime)
        {
            yield return null;
            if (state() == "Pursuit" || state() == "Attack") detectedAt = t;
        }

        Debug.Log("[BehaviourTest] Detection of a visible player after " + detectedAt.ToString("F2") + "s");
        Assert.GreaterOrEqual(detectedAt, 0f, "Visible player in range and in view was not detected (state " + state() + ")");
        Assert.LessOrEqual(flatDistance(field<Vector3>(enemyAI, "lastKnownPosition"), visible.Value), 0.05f, "Last known position was not the player's position");
    }

    [UnityTest]
    public IEnumerator enemy_ignoresPlayerBehindWall()
    {
        Assert.IsTrue(findAcrossWall(3f, 8f, out Vector3 enemyFeet, out Vector3 hidden, out string wall), "No enemy/player positions on opposite sides of a wall found");
        place(enemyFeet, hidden);
        enemyAgent.isStopped = true; // stay put so only the sight test is exercised
        playerTransform.position = hidden;
        yield return null;
        Assert.IsTrue(inRangeAndView(hidden), "Test setup: hidden player must be within sight range and field of view");
        Assert.IsFalse(canSee(hidden), "Test setup: the wall must block the line of sight");

        var failures = new List<string>();
        for (int i = 0; i < 120; i++)
        {
            yield return null;
            if (state() != "Patrol") { failures.Add("detected a player behind " + wall + " (state " + state() + ")"); break; }
        }

        // Control: the same player on the enemy's side of the wall is seen at once.
        Vector3? visible = findVisiblePoint(enemyFeet, 3f, 8f);
        Assert.IsTrue(visible.HasValue, "No visible control point");
        face(visible.Value);
        playerTransform.position = visible.Value;
        bool detected = false;
        for (int i = 0; i < 15 && !detected; i++) { yield return null; detected = state() == "Pursuit" || state() == "Attack"; }
        if (!detected) failures.Add("control: a visible player at the same spot was not detected");

        Debug.Log("[BehaviourTest] Behind wall (" + wall + "): " + (failures.Count == 0 ? "ignored; control detected" : string.Join("; ", failures)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_ignoresPlayerOutsideFieldOfView()
    {
        float fieldOfView = field<float>(perception, "fieldOfView");
        Vector3 start = feet();
        var failures = new List<string>();

        foreach (float offAxis in new[] { 180f, fieldOfView / 2f + 20f, -(fieldOfView / 2f + 20f) })
        {
            // Player in range with a clear line of sight, the enemy turned 'offAxis' degrees away from it.
            bool tested = false;
            foreach (Vector3 point in visiblePoints(start, 4f, 9f))
            {
                place(start, point);
                enemyAI.transform.rotation = Quaternion.LookRotation(Quaternion.Euler(0f, offAxis, 0f) * flatDirection(start, point));
                enemyAgent.isStopped = true;
                playerTransform.position = point;
                if (!canSee(point) || inRangeAndView(point)) { playerTransform.position = parkedPlayerPosition; continue; }

                tested = true;
                for (int i = 0; i < 60; i++)
                {
                    yield return null;
                    if (state() != "Patrol") { failures.Add("detected a player " + offAxis + " degrees off its forward"); break; }
                }
                playerTransform.position = parkedPlayerPosition;
                yield return null;
                break;
            }
            if (!tested) failures.Add("test setup: no clear point to test " + offAxis + " degrees off the enemy's forward");
        }

        // Control: turned towards the player it is detected.
        Vector3? front = findVisiblePoint(start, 4f, 9f);
        Assert.IsTrue(front.HasValue, "No visible control point");
        place(start, front.Value);
        playerTransform.position = front.Value;
        bool detected = false;
        for (int i = 0; i < 15 && !detected; i++) { yield return null; detected = state() == "Pursuit" || state() == "Attack"; }
        if (!detected) failures.Add("control: player straight ahead was not detected");

        Debug.Log("[BehaviourTest] Field of view: " + (failures.Count == 0 ? "ignored outside, detected ahead" : string.Join("; ", failures)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    // ---------------------------------------------------------------- Losing sight

    [UnityTest]
    public IEnumerator enemy_pursuesLastKnownPosition_afterLosingSight()
    {
        Assert.IsTrue(findAcrossWall(3f, 9f, out Vector3 enemyFeet, out Vector3 hidden, out string wall), "No positions across a wall found");
        Vector3? seen = findSeenThenHidden(enemyFeet, hidden);
        Assert.IsTrue(seen.HasValue, "No visible point from which the hidden spot is also hidden");

        place(enemyFeet, seen.Value);
        field(attack, "chargeMaxRange", 0f);  // walk to the player rather than charging, so the chase can be followed
        playerTransform.position = seen.Value;
        for (int i = 0; i < 20 && state() != "Pursuit"; i++) yield return null;
        Assert.AreEqual("Pursuit", state(), "Enemy did not start pursuing the visible player");

        // The player slips behind the wall; the enemy must head for where it last saw the player, not where it is now.
        playerTransform.position = hidden;
        var failures = new List<string>();
        float searched = 0f;
        bool reached = false;
        for (float t = 0f; t < 15f && state() != "ReturnToPatrol"; t += Time.deltaTime)
        {
            yield return null;
            if (canSee(hidden) && inRangeAndView(hidden)) { failures.Add("test setup: the hidden spot became visible"); break; }
            if (state() == "Pursuit" || state() == "Attack") { failures.Add("kept pursuing a player it cannot see"); break; }
            if (flatDistance(enemyAgent.destination, hidden) < 1f) { failures.Add("headed for the player's actual position behind " + wall); break; }
            if (flatDistance(field<Vector3>(enemyAI, "lastKnownPosition"), seen.Value) > 0.05f) { failures.Add("last known position changed while the player was hidden"); break; }
            if (state() == "LastKnownPosition" && flatDistance(enemyAgent.destination, seen.Value) > 0.6f)
                failures.Add("destination " + enemyAgent.destination.ToString("F2") + " is not the last known position " + seen.Value.ToString("F2"));
            if (flatDistance(feet(), seen.Value) <= enemyAgent.stoppingDistance + 0.3f) reached = true;
            if (reached && planarSpeed() < 0.05f) searched += Time.deltaTime;
        }

        float searchWaitTime = field<float>(enemyAI, "searchWaitTime");
        if (!reached) failures.Add("did not reach the last known position");
        if (searched < searchWaitTime * 0.95f) failures.Add("waited " + searched.ToString("F2") + "s at the last known position (expected " + searchWaitTime + "s)");
        if (state() != "ReturnToPatrol") failures.Add("did not go back towards the patrol route (state " + state() + ")");

        Debug.Log(string.Format("[BehaviourTest] Last known position: wall {0}, reached {1}, waited {2:F2}s, then {3}", wall, reached, searched, state()));
        Assert.IsEmpty(failures.Distinct(), string.Join("\n", failures.Distinct()));
    }

    [UnityTest]
    public IEnumerator enemy_returnsToPatrolRoute_afterSearch()
    {
        Vector3 start = feet();
        Vector3? seen = findVisiblePoint(start, 9f, 12f);
        Assert.IsTrue(seen.HasValue, "No visible point found");
        place(start, seen.Value);
        playerTransform.position = seen.Value;
        for (int i = 0; i < 10 && state() != "Pursuit"; i++) yield return null;
        Assert.AreEqual("Pursuit", state(), "Player never detected before search. " + timing.Elapsed);
        playerTransform.position = parkedPlayerPosition;  // gone

        var failures = new List<string>();
        var states = new List<string>();
        float patrolSpeed = field<float>(pathfinding, "patrolSpeed");
        int targetIndex = -1;
        float t = 0f;
        for (; t < 60f; t += Time.deltaTime)
        {
            yield return null;
            bool justSwitched = states.Count == 0 || states.Last() != state();
            if (justSwitched) states.Add(state());
            if (state() == "ReturnToPatrol" && !justSwitched)   // the new destination is set on the first ReturnToPatrol frame
            {
                targetIndex = field<int>(pathfinding, "currentPatrolIndex");
                if (flatDistance(enemyAgent.destination, patrolPoints[targetIndex].position) > 0.6f) failures.Add("returning somewhere other than patrol point " + (targetIndex + 1));
                if (planarSpeed() > patrolSpeed + 0.05f) failures.Add("returned faster than patrol speed");
            }
            if (state() == "Patrol" && states.Contains("ReturnToPatrol") && field<int>(pathfinding, "currentPatrolIndex") != targetIndex) break; // moved on along the route
        }

        string flow = string.Join(" -> ", states);
        if (!flow.Contains("LastKnownPosition -> ReturnToPatrol -> Patrol")) failures.Add("state flow " + flow);
        if (t >= 60f) failures.Add("did not resume the patrol route within 60 s (flow " + flow + ")");

        Debug.Log("[BehaviourTest] Return to patrol: " + flow + " after " + t.ToString("F1") + "s");
        Assert.IsEmpty(failures.Distinct(), string.Join("\n", failures.Distinct()));
    }

    // ---------------------------------------------------------------- Attacks

    [UnityTest]
    public IEnumerator walls_preventAttackDamage()
    {
        float attackRange = field<float>(attack, "attackRange");
        float clawDamage = field<float>(attack, "clawDamage");
        var failures = new List<string>();

        Assert.IsTrue(findAcrossWall(0.9f, attackRange - 0.1f, out Vector3 enemyFeet, out Vector3 hidden, out string wall), "No positions within attack range across a wall");
        Vector3? beside = findVisiblePoint(enemyFeet, 1.0f, attackRange - 0.3f);
        Assert.IsTrue(beside.HasValue, "No visible point within attack range on the enemy's side of " + wall);

        // 1. Control: a visible player in range is clawed.
        float health = currentHealth();
        place(enemyFeet, beside.Value);
        playerTransform.position = beside.Value;
        bool attacked = false;
        for (int i = 0; i < 90; i++) { yield return null; attacked |= state() == "Attack"; }
        if (!attacked) failures.Add("control: did not attack a visible player in range");
        if (!Mathf.Approximately(health - currentHealth(), clawDamage)) failures.Add("control: claw dealt " + (health - currentHealth()) + " damage (expected " + clawDamage + ")");

        // 2. Player in range but behind the wall: no attack, no damage.
        yield return wait(field<float>(attack, "clawCooldown") + 0.5f, parked: true);
        health = currentHealth();
        place(enemyFeet, hidden);
        playerTransform.position = hidden;
        for (int i = 0; i < 180; i++)
        {
            yield return null;
            if (state() == "Attack") { failures.Add("attacked through " + wall); break; }
        }
        if (currentHealth() < health) failures.Add("player behind " + wall + " took " + (health - currentHealth()) + " damage");

        // 3. Claw started on a visible player who then steps behind the wall before the hit: no damage.
        yield return wait(field<float>(attack, "clawCooldown") + 0.5f, parked: true);
        health = currentHealth();
        place(enemyFeet, beside.Value);
        playerTransform.position = beside.Value;
        for (int i = 0; i < 30 && state() != "Attack"; i++) yield return null;
        if (state() != "Attack") failures.Add("did not start the claw on the visible player");
        playerTransform.position = hidden;
        for (int i = 0; i < 90; i++)
        {
            yield return null;
            // By the hit moment the enemy has turned to the player, so only the wall can stop the damage.
            if (i == Mathf.CeilToInt(field<float>(attack, "clawHitDelay") / frameStep) && Vector3.Angle(enemyAI.transform.forward, flatDirection(feet(), hidden)) > 60f)
                failures.Add("test setup: enemy not facing the player at the hit moment");
        }
        if (currentHealth() < health) failures.Add("claw hit a player who moved behind " + wall);

        Debug.Log("[BehaviourTest] Wall-blocked attacks (" + wall + "): " + (failures.Count == 0 ? "OK" : string.Join("; ", failures)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    [UnityTest]
    public IEnumerator enemy_chargeAttack_staysOnNavMesh_andIsNotOverriddenByPursuit()
    {
        float chargeMin = field<float>(attack, "chargeMinRange"), chargeMax = field<float>(attack, "chargeMaxRange");
        float chargeDamage = field<float>(attack, "chargeDamage");
        Assert.IsTrue(findChargeLane(chargeMin + 0.5f, chargeMax - 1f, out Vector3 enemyFeet, out Vector3 target), "No straight, visible charge lane found");

        var failures = new List<string>();
        float health = currentHealth();
        place(enemyFeet, target);
        playerTransform.position = target;

        Vector3? chargeDestination = null;
        bool executed = false, movedPlayer = false;
        float fastest = 0f;
        for (float t = 0f; t < 6f; t += Time.deltaTime)
        {
            yield return null;
            fastest = Mathf.Max(fastest, planarSpeed());
            bool charging = state() == "Attack" && field<bool>(attack, "isChargeAttack") && field<bool>(attack, "chargeStarted") && !field<bool>(attack, "chargeFinished");
            if (charging)
            {
                executed = true;
                if (!chargeDestination.HasValue) chargeDestination = enemyAgent.destination;
                else if (flatDistance(enemyAgent.destination, chargeDestination.Value) > 0.05f) failures.Add("charge destination was overridden during the charge");
                if (!movedPlayer)
                {
                    // Pursuit would follow the player; the charge must keep its line.
                    playerTransform.position = target + flatDirection(enemyFeet, target) * 0.8f;
                    movedPlayer = true;
                }
            }
            if (state() == "Attack")
            {
                if (!NavMesh.SamplePosition(feet(), out NavMeshHit hit, 0.15f, NavMesh.AllAreas)) failures.Add("left the NavMesh at " + feet().ToString("F2"));
                foreach (Collider c in Physics.OverlapCapsule(feet() + Vector3.up * 0.6f, feet() + Vector3.up * 1.65f, 0.3f, ~0, QueryTriggerInteraction.Ignore))
                    if (!c.transform.IsChildOf(enemyAI.transform) && !c.transform.IsChildOf(playerTransform) && c.attachedRigidbody == null)
                        failures.Add("charged into " + c.name);
            }
            if (executed && state() != "Attack") break;
        }

        if (!executed) failures.Add("no charge was executed (state " + state() + ")");
        if (fastest < field<float>(attack, "chargeSpeed") * 0.8f) failures.Add("charge reached only " + fastest.ToString("F2") + " m/s");
        if (!Mathf.Approximately(health - currentHealth(), chargeDamage)) failures.Add("charge dealt " + (health - currentHealth()) + " damage (expected " + chargeDamage + " once)");

        Debug.Log(string.Format("[BehaviourTest] Charge: executed {0}, top speed {1:F2}, damage {2}", executed, fastest, health - currentHealth()));
        Assert.IsEmpty(failures.Distinct(), string.Join("\n", failures.Distinct()));
    }

    // ---------------------------------------------------------------- Helpers

    private IEnumerator wait(float seconds, bool parked)
    {
        if (parked) playerTransform.position = parkedPlayerPosition;
        for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
    }

    private void place(Vector3 enemyFeet, Vector3 lookAt)
    {
        enemyAgent.Warp(enemyFeet);
        enemyAgent.ResetPath();
        enemyAgent.isStopped = false;
        face(lookAt);
    }

    private void face(Vector3 point) => enemyAI.transform.rotation = Quaternion.LookRotation(flatDirection(feet(), point));

    private bool canSee(Vector3 playerFeet) => clearRay(eye.position, playerFeet + Vector3.up * field<float>(perception, "playerTargetHeight"));

    private bool clearRay(Vector3 from, Vector3 to)
    {
        foreach (RaycastHit hit in Physics.RaycastAll(from, (to - from).normalized, Vector3.Distance(from, to), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (!hit.transform.IsChildOf(playerTransform) && !hit.transform.IsChildOf(enemyAI.transform))
                return false;
        return true;
    }

    private bool inRangeAndView(Vector3 playerFeet)
    {
        Vector3 toPlayer = playerFeet + Vector3.up * field<float>(perception, "playerTargetHeight") - eye.position;
        return toPlayer.magnitude <= field<float>(perception, "sightRange") && Vector3.Angle(enemyAI.transform.forward, toPlayer) <= field<float>(perception, "fieldOfView") / 2f;
    }

    // Eye position the enemy would have standing at 'feet' facing 'towards'.
    private Vector3 eyeAt(Vector3 enemyFeet, Vector3 towards)
    {
        Quaternion rotation = Quaternion.LookRotation(flatDirection(enemyFeet, towards));
        return enemyFeet + Vector3.up * enemyAgent.baseOffset + rotation * eye.localPosition;
    }

    private Vector3 chestAt(Vector3 playerFeet) => playerFeet + Vector3.up * field<float>(perception, "playerTargetHeight");

    // NavMesh points min..max away in any direction that the enemy, turned towards them, can see.
    private IEnumerable<Vector3> visiblePoints(Vector3 from, float min, float max)
    {
        for (int a = 0; a < 360; a += 15)
        {
            Vector3 direction = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            for (float d = max; d >= min; d -= 0.25f)
            {
                if (!NavMesh.SamplePosition(from + direction * d, out NavMeshHit hit, 0.2f, NavMesh.AllAreas)) continue;
                float distance = flatDistance(from, hit.position);
                if (distance >= min && distance <= max && clearRay(eyeAt(from, hit.position), chestAt(hit.position)))
                {
                    yield return hit.position;
                    break;
                }
            }
        }
    }

    private Vector3? findVisiblePoint(Vector3 from, float min, float max)
    {
        foreach (Vector3 point in visiblePoints(from, min, max)) return point;
        return null;
    }

    // Enemy and player positions on opposite sides of a solid wall, min..max apart, the player only reachable the long way round.
    private bool findAcrossWall(float min, float max, out Vector3 enemyFeet, out Vector3 playerFeet, out string wall)
    {
        var path = new NavMeshPath();
        foreach (Vector3 tile in floorPoints)
        {
            for (float ox = -1.5f; ox <= 1.51f; ox += 0.3f)
            {
                for (float oz = -1.5f; oz <= 1.51f; oz += 0.3f)
                {
                    if (!NavMesh.SamplePosition(tile + new Vector3(ox, 0f, oz), out NavMeshHit a, 0.2f, NavMesh.AllAreas)) continue;
                    for (int angle = 0; angle < 360; angle += 90)
                    {
                        Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                        for (float d = min; d <= max; d += 0.1f)
                        {
                            // The player is not limited to the NavMesh: any clear floor spot where its capsule fits.
                            Vector3? standing = playerStandingSpot(a.position + direction * d);
                            if (!standing.HasValue) continue;
                            Vector3 bPosition = standing.Value;
                            float distance = flatDistance(a.position, bPosition);
                            if (distance < min || distance > max) continue;
                            if (!NavMesh.Raycast(a.position, bPosition, out NavMeshHit _, NavMesh.AllAreas)) continue; // something solid in between

                            Vector3 from = eyeAt(a.position, bPosition), to = chestAt(bPosition);
                            if (!Physics.Raycast(from, (to - from).normalized, out RaycastHit hit, Vector3.Distance(from, to), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                            string wallName = solidWallName(hit.collider);
                            if (wallName == null) continue;
                            if (!blockedEverywhere(a.position, bPosition)) continue;
                            if (NavMesh.SamplePosition(bPosition, out NavMeshHit onMesh, 0.3f, NavMesh.AllAreas) &&
                                NavMesh.CalculatePath(a.position, onMesh.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete && polylineLength(path.corners) < distance + 3f) continue;

                            enemyFeet = a.position; playerFeet = bPosition; wall = wallName;
                            return true;
                        }
                    }
                }
            }
        }
        enemyFeet = playerFeet = Vector3.zero; wall = null;
        return false;
    }

    // Floor point below 'position' where the player's capsule (radius 0.28, height 1.8) stands free of walls and props.
    private Vector3? playerStandingSpot(Vector3 position)
    {
        if (!Physics.Raycast(position + Vector3.up * 1.0f, Vector3.down, out RaycastHit floor, 1.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return null;
        if (floor.point.y > position.y + 0.2f || floor.point.y < position.y - 0.2f) return null;
        foreach (Collider c in Physics.OverlapCapsule(floor.point + Vector3.up * 0.33f, floor.point + Vector3.up * 1.52f, 0.28f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (!c.transform.IsChildOf(playerTransform) && !c.transform.IsChildOf(enemyAI.transform)) return null;
        return floor.point;
    }

    // Name of the wall a collider belongs to (it or a parent is named Wall*), or null for windows, props and moving objects.
    private static string solidWallName(Collider collider)
    {
        if (collider.attachedRigidbody != null) return null;
        for (Transform t = collider.transform; t != null; t = t.parent)
        {
            if (t.name.Contains("Window")) return null;
            if (t.name.StartsWith("Wall")) return t.name;
        }
        return null;
    }

    // The wall must hide the player from every height and side offset the enemy's eye/claw could use.
    private bool blockedEverywhere(Vector3 enemyFeet, Vector3 playerFeet)
    {
        Vector3 side = Vector3.Cross(Vector3.up, flatDirection(enemyFeet, playerFeet));
        foreach (float s in new[] { -0.3f, 0f, 0.3f })
            foreach (float h in new[] { 0.5f, 1.2f, 1.6f })
                if (clearRay(enemyFeet + side * s + Vector3.up * h, playerFeet + side * s + Vector3.up * h)) return false;
        return clearRay(eyeAt(enemyFeet, playerFeet), chestAt(playerFeet)) == false;
    }

    // A point the enemy can see from its spot, from which (and from the way there) the hidden spot stays hidden.
    private Vector3? findSeenThenHidden(Vector3 enemyFeet, Vector3 hidden)
    {
        for (int a = 0; a < 360; a += 15)
        {
            Vector3 direction = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            for (float d = 6f; d >= 3f; d -= 0.5f)
            {
                if (!NavMesh.SamplePosition(enemyFeet + direction * d, out NavMeshHit hit, 0.2f, NavMesh.AllAreas)) continue;
                if (!clearRay(eyeAt(enemyFeet, hit.position), chestAt(hit.position))) continue;
                bool staysHidden = true;
                for (float f = 0f; f <= 1.01f && staysHidden; f += 0.1f)
                {
                    Vector3 p = Vector3.Lerp(enemyFeet, hit.position, f);
                    for (int look = 0; look < 360 && staysHidden; look += 30)
                        staysHidden = !clearRay(p + Vector3.up * enemyAgent.baseOffset + Quaternion.Euler(0f, look, 0f) * eye.localPosition, chestAt(hidden));
                }
                if (staysHidden) return hit.position;
            }
        }
        return null;
    }

    // A straight stretch of NavMesh with a clear view, long enough for a charge.
    private bool findChargeLane(float min, float max, out Vector3 enemyFeet, out Vector3 target)
    {
        foreach (Vector3 tile in floorPoints)
        {
            if (!NavMesh.SamplePosition(tile, out NavMeshHit a, 0.3f, NavMesh.AllAreas)) continue;
            for (int angle = 0; angle < 360; angle += 90)
            {
                Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                if (!NavMesh.SamplePosition(a.position + direction * max, out NavMeshHit b, 0.2f, NavMesh.AllAreas)) continue;
                Vector3 overshoot = b.position + direction * 2f;
                if (NavMesh.Raycast(a.position, overshoot, out NavMeshHit edge, NavMesh.AllAreas) && flatDistance(a.position, edge.position) < max + 1f) continue;
                if (flatDistance(a.position, b.position) < min || !clearRay(eyeAt(a.position, b.position), chestAt(b.position))) continue;
                enemyFeet = a.position; target = b.position;
                return true;
            }
        }
        enemyFeet = target = Vector3.zero;
        return false;
    }

    private int nearestPatrolPoint(Vector3 position, float within)
    {
        for (int i = 0; i < patrolPoints.Length; i++)
            if (flatDistance(position, patrolPoints[i].position) <= within) return i;
        return -1;
    }

    private float currentHealth() => (float)playerHealth.GetType().GetProperty("CurrentHealth").GetValue(playerHealth);

    private string state() => field<object>(enemyAI, "currentState").ToString();

    private T field<T>(Component component, string name)
    {
        FieldInfo info = component.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(info, component.GetType().Name + "." + name + " not found");
        return (T)info.GetValue(component);
    }

    private void field(Component component, string name, object value) =>
        component.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(component, value);

    private float planarSpeed()
    {
        Vector3 v = enemyAgent.velocity;
        v.y = 0f;
        return v.magnitude;
    }

    private Vector3 feet() => enemyAI.transform.position - Vector3.up * enemyAgent.baseOffset;

    private static Vector3 flatDirection(Vector3 from, Vector3 to)
    {
        Vector3 d = to - from;
        d.y = 0f;
        return d.sqrMagnitude > 1e-6f ? d.normalized : Vector3.forward;
    }

    private static float flatDistance(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private static Vector3 pointAlongPath(Vector3[] points, float distance)
    {
        for (int i = 1; i < points.Length; i++)
        {
            float segment = Vector3.Distance(points[i - 1], points[i]);
            if (distance <= segment) return Vector3.Lerp(points[i - 1], points[i], segment > 0f ? distance / segment : 0f);
            distance -= segment;
        }
        return points[points.Length - 1];
    }

    private static float polylineLength(Vector3[] points)
    {
        float length = 0f;
        for (int i = 1; i < points.Length; i++) length += Vector3.Distance(points[i - 1], points[i]);
        return length;
    }
}
