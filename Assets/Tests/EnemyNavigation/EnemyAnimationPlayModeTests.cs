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
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
#endif

// Regression tests for the P.Host enemy model and its Animator, run in the real FirstChapter scene with the real Enemy.
// Movement must come only from the NavMeshAgent: the tests check every frame that the animation follows the agent's
// actual velocity, never moves the body on its own, and that combat states transition and hold the agent in place.
public class EnemyAnimationPlayModeTests
{
    private const string scenePath = "Assets/Scenes/FirstChapter.unity";
    private const string prefabPath = "Assets/Prefabs/Enemy/Enemy.prefab";
    private const float playerWalkSpeed = 2f;
    private static readonly Vector3 parkedPlayerPosition = new Vector3(0f, -500f, 0f);
    private static readonly string[] actionStates = { "ChargeWindup", "ChargeExecution", "ChargeRecovery", "ClawSlash", "Hit", "Stagger", "Death" };

    private readonly EnemyTestTiming timing = new EnemyTestTiming();
    private MonoBehaviour enemyAI;
    private Component pathfinding;
    private Component perception;
    private Component attack;
    private MonoBehaviour enemyAnimation;
    private NavMeshAgent enemyAgent;
    private Animator enemyAnimator;
    private Transform playerTransform;
    private Transform hips;
    private Transform head;
    private Vector3 modelLocalPosition;
    private Quaternion modelLocalRotation;
    private readonly List<string> loggedErrors = new List<string>();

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

        MonoBehaviour[] behaviours = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude);
        enemyAI = behaviours.FirstOrDefault(b => b != null && b.GetType().Name == "Enemy_AI");
        Assert.IsNotNull(enemyAI, "Enemy_AI not found");
        pathfinding = enemyAI.GetComponent("Enemy_Pathfinding");
        perception = enemyAI.GetComponent("Enemy_Perception");
        attack = enemyAI.GetComponent("Enemy_Attack");
        Assert.IsNotNull(pathfinding);
        Assert.IsNotNull(perception);
        Assert.IsNotNull(attack);
        enemyAnimation = enemyAI.GetComponent("Enemy_Animation") as MonoBehaviour;
        Assert.IsNotNull(enemyAnimation, "Enemy_Animation not found on the enemy");
        enemyAgent = enemyAI.GetComponent<NavMeshAgent>();
        enemyAnimator = enemyAI.GetComponentInChildren<Animator>();
        Assert.IsNotNull(enemyAnimator, "Enemy has no Animator");
        Assert.IsTrue(enemyAgent.isOnNavMesh, "Enemy did not spawn on the NavMesh");

        // Batch mode renders nothing, so CullUpdateTransforms would skip bone updates; the tests measure bones.
        enemyAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        hips = enemyAnimator.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Hips");
        head = enemyAnimator.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Head");
        Assert.IsNotNull(hips, "Hips bone not found");
        Assert.IsNotNull(head, "Head bone not found");
        modelLocalPosition = enemyAnimator.transform.localPosition;
        modelLocalRotation = enemyAnimator.transform.localRotation;

        playerTransform = field<Transform>(perception, "playerTransform");
        Assert.IsNotNull(playerTransform, "Enemy_Perception.playerTransform is not assigned in the scene");
        foreach (Behaviour behaviour in playerTransform.GetComponents<Behaviour>())
        {
            string typeName = behaviour.GetType().Name;
            if (typeName == "ThirdPersonController" || typeName == "PlayerInput" || typeName == "StarterAssetsInputs" || typeName == "BasicRigidBodyPush")
                behaviour.enabled = false;
        }
        CharacterController controller = playerTransform.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        playerTransform.position = parkedPlayerPosition;
    }

    [UnityTearDown]
    public IEnumerator tearDown()
    {
        Application.logMessageReceived -= onLogMessage;
        timing.Restore();
        yield return null;
    }

    private void onLogMessage(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            loggedErrors.Add(type + ": " + condition);
    }

    // ---------------------------------------------------------------- Prefab / asset configuration

    [UnityTest]
    public IEnumerator enemyPrefab_usesPHostModel_withSingleNavigationRig_andNoMissingReferences()
    {
        yield return null;
#if UNITY_EDITOR
        var failures = new List<string>();
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        Assert.IsNotNull(prefab, prefabPath + " not found");

        void expectCount<T>(int expected) where T : Component
        {
            int count = prefab.GetComponentsInChildren<T>(true).Length;
            if (count != expected) failures.Add(typeof(T).Name + " count " + count + " (expected " + expected + ")");
        }
        expectCount<NavMeshAgent>(1);
        expectCount<Animator>(1);
        expectCount<SkinnedMeshRenderer>(1);
        expectCount<Rigidbody>(0);
        expectCount<CharacterController>(0);
        expectCount<NavMeshObstacle>(0);
        expectCount<MeshRenderer>(0);   // the placeholder capsule is gone
        if (prefab.GetComponentsInChildren<MonoBehaviour>(true).Count(b => b != null && b.GetType().Name == "Enemy_Pathfinding") != 1)
            failures.Add("expected exactly one Enemy_Pathfinding");
        foreach (string type in new[] { "Enemy_AI", "Enemy_Attack", "Enemy_Perception" })
            if (prefab.GetComponentsInChildren<MonoBehaviour>(true).Count(b => b != null && b.GetType().Name == type) != 1)
                failures.Add("expected exactly one " + type);
        if (prefab.GetComponentsInChildren<MonoBehaviour>(true).Count(b => b != null && b.GetType().Name == "Enemy_Animation") != 1)
            failures.Add("expected exactly one Enemy_Animation");

        foreach (Transform t in prefab.GetComponentsInChildren<Transform>(true))
        {
            int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            if (missing > 0) failures.Add(t.name + " has " + missing + " missing script(s)");
            foreach (Component component in t.GetComponents<Component>().Where(c => c != null))
            {
                var serialized = new SerializedObject(component);
                SerializedProperty property = serialized.GetIterator();
                while (property.NextVisible(true))
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null && !property.objectReferenceEntityIdValue.Equals(default(EntityId)))
                        failures.Add("missing reference " + t.name + "/" + component.GetType().Name + "." + property.propertyPath);
            }
        }

        NavMeshAgent agent = prefab.GetComponent<NavMeshAgent>();
        if (agent.obstacleAvoidanceType != ObstacleAvoidanceType.HighQualityObstacleAvoidance) failures.Add("avoidance " + agent.obstacleAvoidanceType);
        if (!Mathf.Approximately(agent.radius, 0.5f) || !Mathf.Approximately(agent.height, 2f)) failures.Add("agent size changed: r=" + agent.radius + " h=" + agent.height);

        Animator animator = prefab.GetComponentInChildren<Animator>(true);
        if (animator.applyRootMotion) failures.Add("root motion is enabled");
        if (animator.avatar == null || !animator.avatar.isValid) failures.Add("animator avatar missing/invalid");
        var controller = animator.runtimeAnimatorController as AnimatorController;
        if (controller == null) failures.Add("no AnimatorController assigned");
        else
        {
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            var states = machine.states.ToDictionary(s => s.state.name, s => s.state);
            if (!states.TryGetValue("Locomotion", out AnimatorState locomotion) || !(locomotion.motion is BlendTree tree))
                failures.Add("no Locomotion blend tree");
            else
            {
                string[] children = tree.children.Select(c => c.motion != null ? c.motion.name : "null").ToArray();
                if (!children.SequenceEqual(new[] { "Idle", "Walk", "Pursuit" })) failures.Add("Locomotion children: " + string.Join(",", children));
                if (tree.blendParameter != "Speed") failures.Add("Locomotion blends on " + tree.blendParameter);
                if (machine.defaultState != locomotion) failures.Add("default state is not Locomotion");
            }
            foreach (string name in actionStates)
                if (!states.TryGetValue(name, out AnimatorState state) || state.motion == null || state.motion.name != name)
                    failures.Add("state " + name + " missing or has the wrong clip");
        }

        SkinnedMeshRenderer skin = prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        Material material = skin.sharedMaterial;
        if (material == null || material.shader == null || material.shader.name != "Universal Render Pipeline/Lit")
            failures.Add("model material is not URP Lit: " + (material == null ? "none" : material.shader.name));
        else
            foreach (string texture in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap" })
                if (material.GetTexture(texture) == null) failures.Add("material " + texture + " not assigned");

        Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
        if (colliders.Length != 1 || !(colliders[0] is CapsuleCollider capsule)) failures.Add(colliders.Length + " colliders (expected one CapsuleCollider)");
        else
        {
            float bottom = capsule.center.y - capsule.height * 0.5f;
            if (Mathf.Abs(bottom + agent.baseOffset) > 0.02f) failures.Add("collider bottom " + bottom + " is not at the feet (" + -agent.baseOffset + ")");
            if (capsule.height < 1.76f || capsule.radius > agent.radius) failures.Add("collider does not fit the model: h=" + capsule.height + " r=" + capsule.radius);
        }

        Debug.Log("[AnimTest] Prefab: " + (failures.Count == 0 ? "OK" : string.Join("; ", failures)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
#endif
    }

    // ---------------------------------------------------------------- Model placement

    [UnityTest]
    public IEnumerator enemy_modelStandsOnFloor_facesAgentForward()
    {
        enemyAI.enabled = false;   // standing still at spawn, no patrol
        enemyAgent.ResetPath();
        for (int i = 0; i < 30; i++) yield return null;
        var failures = new List<string>();

        Vector3 feet = feetPosition();
        Bounds bounds = bakedBounds();
        if (Mathf.Abs(bounds.min.y - feet.y) > 0.05f) failures.Add(string.Format("soles at {0:F3}, agent feet at {1:F3}", bounds.min.y, feet.y));
        if (bounds.size.y < 1.6f || bounds.size.y > 2.0f) failures.Add("model height " + bounds.size.y.ToString("F2") + " m (expected ~1.76)");

        Vector3 lean = head.position - hips.position; lean.y = 0f;
        if (Vector3.Dot(lean, enemyAI.transform.forward) <= 0.05f) failures.Add("model does not face the agent's forward (head offset " + lean.ToString("F2") + ")");
        Vector3 offset = hips.position - enemyAI.transform.position; offset.y = 0f;
        if (offset.magnitude > 0.1f) failures.Add("hips are " + offset.magnitude.ToString("F2") + " m off the agent centre");

        Debug.Log(string.Format("[AnimTest] Placement: soles {0:F3} feet {1:F3} height {2:F2} headForward {3:F2}", bounds.min.y, feet.y, bounds.size.y, Vector3.Dot(lean, enemyAI.transform.forward)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    // ---------------------------------------------------------------- Detection, pursuit and locomotion sync

    [UnityTest]
    public IEnumerator enemy_patrolsPursuesSearches_locomotionFollowsAgentVelocity()
    {
        var failures = new List<string>();
        var sync = new SpeedSync();
        float patrolSpeed = field<float>(pathfinding, "patrolSpeed");
        float attackRange = field<float>(attack, "attackRange");
        float searchWaitTime = field<float>(enemyAI, "searchWaitTime");

        // 1. Patrol with no player around: walking pace, Walk animation.
        float patrolMax = 0f;
        for (int i = 0; i < 240; i++)
        {
            yield return null;
            checkModelAttached(failures);
            sync.sample(this);
            patrolMax = Mathf.Max(patrolMax, planarSpeed());
            if (aiState() != "Patrol") { failures.Add("left Patrol with no player around (" + aiState() + ")"); break; }
        }
        if (patrolMax < patrolSpeed * 0.9f || patrolMax > patrolSpeed + 0.05f)
            failures.Add(string.Format("patrol speed {0:F2} m/s (expected {1:F2})", patrolMax, patrolSpeed));

        // 2. Player appears where the enemy can see it; it must detect it and chase along a cornered route.
        Vector3 enemyFeet = feetPosition();
        var path = new NavMeshPath();
        Vector3[] route = null;
        float along = 0f;
        for (int angle = 0; angle < 360 && route == null; angle += 45)
        {
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            for (float distance = 30f; distance >= 12f && route == null; distance -= 3f)
            {
                if (!NavMesh.SamplePosition(enemyFeet + direction * distance, out NavMeshHit hit, 3f, NavMesh.AllAreas) ||
                    !NavMesh.CalculatePath(enemyFeet, hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete || path.corners.Length < 3)
                    continue;
                for (float d = 6f; d >= 3f; d -= 0.5f)
                {
                    Vector3 candidate = pointAlong(path.corners, d);
                    Vector3 look = candidate - enemyFeet; look.y = 0f;
                    enemyAI.transform.rotation = Quaternion.LookRotation(look.normalized);
                    if (canEnemySee(candidate)) { route = path.corners.ToArray(); along = d; break; }
                }
            }
        }
        Assert.IsNotNull(route, "No visible start point for the player near the enemy");
        playerTransform.position = pointAlong(route, along);

        float time = 0f, detectedAt = -1f, caughtAt = -1f, maxSpeed = 0f;
        int movingFrames = 0, alignedFrames = 0;
        float routeLength = polylineLength(route);
        while (time < 25f)
        {
            along = Mathf.Min(routeLength, along + playerWalkSpeed * Time.deltaTime);
            playerTransform.position = pointAlong(route, along);
            yield return null;
            time += Time.deltaTime;
            checkModelAttached(failures);
            sync.sample(this);

            float v = planarSpeed();
            maxSpeed = Mathf.Max(maxSpeed, v);
            if (detectedAt < 0f && (aiState() == "Pursuit" || aiState() == "Attack")) detectedAt = time;
            if (v > 1.5f)
            {
                movingFrames++;
                Vector3 velocity = enemyAgent.velocity; velocity.y = 0f;
                if (Vector3.Angle(enemyAI.transform.forward, velocity) < 50f) alignedFrames++;
            }
            if (flatDistance(feetPosition(), playerTransform.position) <= attackRange) { caughtAt = time; break; }
        }

        if (detectedAt < 0f || detectedAt > 0.25f) failures.Add("visible player was not detected within 0.25 s (detectedAt " + detectedAt.ToString("F2") + ")");
        if (caughtAt < 0f) failures.Add("did not reach attack range of the player within 25 s");
        if (maxSpeed < pursuitAnimationSpeed()) failures.Add("never reached pursuit speed (max " + maxSpeed.ToString("F2") + ")");
        if (movingFrames == 0 || alignedFrames < movingFrames * 0.85f) failures.Add(string.Format("enemy faced its travel direction in only {0}/{1} moving frames", alignedFrames, movingFrames));

        // 3. Player gone: last known position, idle while waiting there, then walk back to the patrol route.
        playerTransform.position = parkedPlayerPosition;
        float waited = 0f, longestIdle = 0f, returnWalk = 0f;
        for (float t = 0f; t < searchWaitTime + 20f && returnWalk < 1f; t += Time.deltaTime)
        {
            yield return null;
            checkModelAttached(failures);
            sync.sample(this);

            bool idle = planarSpeed() < 0.05f && speedParameter() < 0.05f;
            waited = aiState() == "LastKnownPosition" && idle ? waited + Time.deltaTime : 0f;
            longestIdle = Mathf.Max(longestIdle, waited);
            if (aiState() == "ReturnToPatrol" && planarSpeed() > patrolSpeed * 0.9f) returnWalk += Time.deltaTime;
            if (planarSpeed() > patrolSpeed + 0.05f && (aiState() == "ReturnToPatrol" || aiState() == "Patrol"))
                failures.Add("faster than patrol speed while returning to patrol");
        }
        if (longestIdle < searchWaitTime * 0.8f) failures.Add(string.Format("idle at the last known position for only {0:F2}s (wait {1:F2}s)", longestIdle, searchWaitTime));
        if (returnWalk < 1f) failures.Add("did not walk back to the patrol route (state " + aiState() + ")");

        failures.AddRange(sync.failures(pursuitAnimationSpeed()));
        Debug.Log(string.Format("[AnimTest] Patrol/pursuit/search: patrolSpeed {0:F2} detected {1:F2}s caught {2:F2}s maxSpeed {3:F2} facing {4}/{5} idleAtLastKnown {6:F2}s {7}",
            patrolMax, detectedAt, caughtAt, maxSpeed, alignedFrames, movingFrames, longestIdle, sync.summary()));
        Assert.IsEmpty(failures, string.Join("\n", failures.Distinct()));
    }

    // Animator Speed must follow the agent's actual planar velocity; the playback multiplier must match above Pursuit speed.
    private class SpeedSync
    {
        private float previousSpeed, steadyTime, worstSteadyError, worstMultiplierError;
        private int steadyFrames;

        public void sample(EnemyAnimationPlayModeTests test)
        {
            float v = test.planarSpeed();
            steadyTime = Mathf.Abs(v - previousSpeed) < 0.02f ? steadyTime + Time.deltaTime : 0f;
            previousSpeed = v;
            if (steadyTime >= 0.25f)
            {
                steadyFrames++;
                worstSteadyError = Mathf.Max(worstSteadyError, Mathf.Abs(test.speedParameter() - v));
            }
            float expected = v > test.pursuitAnimationSpeed() ? v / test.pursuitAnimationSpeed() : 1f;
            worstMultiplierError = Mathf.Max(worstMultiplierError, Mathf.Abs(test.enemyAnimator.GetFloat("LocomotionSpeedMultiplier") - expected));
        }

        public IEnumerable<string> failures(float pursuitSpeed)
        {
            if (steadyFrames < 60) yield return "too few steady-speed frames to compare (" + steadyFrames + ")";
            if (worstSteadyError > 0.1f) yield return "Speed parameter differs from agent velocity by " + worstSteadyError.ToString("F2") + " m/s at steady speed";
            if (worstMultiplierError > 0.05f) yield return "locomotion playback multiplier off by " + worstMultiplierError.ToString("F2");
        }

        public string summary() => string.Format("steadyFrames {0} steadySpeedError {1:F3} multiplierError {2:F3}", steadyFrames, worstSteadyError, worstMultiplierError);
    }

    // ---------------------------------------------------------------- Combat states

    [UnityTest]
    public IEnumerator enemy_combatAnimationStates_transitionAndHoldPosition()
    {
        // Exercises the Enemy_Animation API directly, so the AI (patrol/attacks) is off.
        enemyAI.enabled = false;
        var failures = new List<string>();
        yield return startMoving();

        yield return expectAction(failures, "PlayClawSlash", "ClawSlash", 3f);
        yield return startMoving();
        yield return expectAction(failures, "PlayHit", "Hit", 3f);
        yield return startMoving();
        yield return expectAction(failures, "PlayStagger", "Stagger", 3f);
        yield return startMoving();

        // Charge: wind-up (held in place) -> execution loops while charging -> recovery (held) -> locomotion
        invoke("BeginCharge");
        yield return waitForState(failures, "ChargeWindup", 0.5f);
        yield return holdCheck(failures, "ChargeWindup", 0.6f);
        yield return waitForState(failures, "ChargeExecution", 1.5f);
        for (int i = 0; i < 60; i++)
        {
            yield return null;
            if (!inState("ChargeExecution")) { failures.Add("left ChargeExecution while still charging"); break; }
        }
        invoke("EndCharge");
        yield return waitForState(failures, "ChargeRecovery", 0.5f);
        yield return holdCheck(failures, "ChargeRecovery", 0.5f);
        yield return waitForState(failures, "Locomotion", 2f);
        yield return expectResumes(failures, "ChargeRecovery");

        // Death: terminal; the agent stays stopped and later hits are ignored.
        invoke("PlayDeath");
        yield return waitForState(failures, "Death", 0.5f);
        Vector3 deathPosition = feetPosition();
        for (int i = 0; i < 180; i++)
        {
            if (i == 60) invoke("PlayHit");
            yield return null;
            if (!inState("Death")) { failures.Add("left the Death state"); break; }
        }
        if (flatDistance(deathPosition, feetPosition()) > 0.02f) failures.Add("dead enemy moved " + flatDistance(deathPosition, feetPosition()).ToString("F2") + " m");
        if (!enemyAgent.isStopped) failures.Add("agent not stopped after death");

        Debug.Log("[AnimTest] Combat states: " + (failures.Count == 0 ? "OK" : string.Join("; ", failures)));
        Assert.IsEmpty(failures, string.Join("\n", failures));
    }

    // ---------------------------------------------------------------- Helpers

    private IEnumerator startMoving()
    {
        playerTransform.position = parkedPlayerPosition;
        Vector3 feet = feetPosition();
        Vector3 goal = feet;
        float best = 0f;
        var path = new NavMeshPath();
        for (int angle = 0; angle < 360; angle += 30)
        {
            Vector3 candidate = feet + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 25f;
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 4f, NavMesh.AllAreas) &&
                NavMesh.CalculatePath(feet, hit.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete)
            {
                float length = polylineLength(path.corners);
                if (length > best) { best = length; goal = hit.position; }
            }
        }
        enemyAgent.SetDestination(goal);
        for (int i = 0; i < 60; i++)
        {
            yield return null;
            if (!enemyAgent.pathPending && planarSpeed() >= 0.5f && inState("Locomotion") && !enemyAnimator.IsInTransition(0))
                yield break;
        }
        Assert.Fail("Enemy never reached moving locomotion. " + timing.Elapsed);
    }

    private IEnumerator expectAction(List<string> failures, string method, string state, float timeout)
    {
        if (planarSpeed() < 0.5f) failures.Add(state + ": enemy was not moving before the action (test setup)");
        invoke(method);
        yield return waitForState(failures, state, 0.5f);
        yield return holdCheck(failures, state, 0.4f);
        yield return waitForState(failures, "Locomotion", timeout);
        yield return expectResumes(failures, state);
    }

    // While an in-place action plays the enemy must not slide: no agent velocity and no displacement.
    private IEnumerator holdCheck(List<string> failures, string state, float seconds)
    {
        yield return null;
        Vector3 start = feetPosition();
        for (float t = 0f; t < seconds && inState(state); t += Time.deltaTime)
        {
            yield return null;
            checkModelAttached(failures);
            if (planarSpeed() > 0.05f) { failures.Add(state + ": agent still moving at " + planarSpeed().ToString("F2") + " m/s"); break; }
        }
        if (flatDistance(start, feetPosition()) > 0.02f) failures.Add(state + ": enemy slid " + flatDistance(start, feetPosition()).ToString("F2") + " m during the action");
    }

    private IEnumerator expectResumes(List<string> failures, string after)
    {
        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            yield return null;
            if (!enemyAgent.isStopped && planarSpeed() > 0.5f) yield break;
        }
        failures.Add("navigation did not resume after " + after + " (isStopped=" + enemyAgent.isStopped + ", v=" + planarSpeed().ToString("F2") + ")");
    }

    private IEnumerator waitForState(List<string> failures, string state, float timeout)
    {
        for (float t = 0f; t < timeout; t += Time.deltaTime)
        {
            if (inState(state) && !enemyAnimator.IsInTransition(0)) yield break;
            yield return null;
        }
        failures.Add("did not reach state " + state + " within " + timeout + " s (current " + currentStateName() + ")");
    }

    private void checkModelAttached(List<string> failures)
    {
        Transform model = enemyAnimator.transform;
        if ((model.localPosition - modelLocalPosition).sqrMagnitude > 1e-6f || Quaternion.Angle(model.localRotation, modelLocalRotation) > 0.01f)
            failures.Add("model transform drifted from the agent (root motion?)");
        Vector3 offset = hips.position - enemyAI.transform.position; offset.y = 0f;
        if (offset.magnitude > 0.35f && !inState("Death"))
            failures.Add("hips moved " + offset.magnitude.ToString("F2") + " m away from the agent in " + currentStateName());
    }

    private void invoke(string method)
    {
        MethodInfo info = enemyAnimation.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public);
        Assert.IsNotNull(info, "Enemy_Animation." + method + " not found");
        info.Invoke(enemyAnimation, null);
    }

    private T field<T>(Component component, string name)
    {
        FieldInfo field = component.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.IsNotNull(field, component.GetType().Name + "." + name + " not found");
        return (T)field.GetValue(component);
    }

    private string aiState() => field<object>(enemyAI, "currentState").ToString();

    private bool canEnemySee(Vector3 playerFeet)
    {
        Vector3 from = field<Transform>(perception, "eyePoint").position;
        Vector3 to = playerFeet + Vector3.up * field<float>(perception, "playerTargetHeight");
        foreach (RaycastHit hit in Physics.RaycastAll(from, (to - from).normalized, Vector3.Distance(from, to), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            if (!hit.transform.IsChildOf(playerTransform) && !hit.transform.IsChildOf(enemyAI.transform))
                return false;
        return true;
    }

    private bool inState(string name) => enemyAnimator.GetCurrentAnimatorStateInfo(0).IsName(name);

    private string currentStateName()
    {
        AnimatorStateInfo info = enemyAnimator.GetCurrentAnimatorStateInfo(0);
        return new[] { "Locomotion" }.Concat(actionStates).FirstOrDefault(info.IsName) ?? info.shortNameHash.ToString();
    }

    private float pursuitAnimationSpeed()
    {
        FieldInfo field = enemyAnimation.GetType().GetField("pursuitAnimationSpeed", BindingFlags.Instance | BindingFlags.NonPublic);
        return (float)field.GetValue(enemyAnimation);
    }

    private float speedParameter() => enemyAnimator.GetFloat("Speed");

    private float planarSpeed()
    {
        Vector3 velocity = enemyAgent.velocity;
        velocity.y = 0f;
        return velocity.magnitude;
    }

    private Vector3 feetPosition() => enemyAI.transform.position - Vector3.up * enemyAgent.baseOffset;

    private Bounds bakedBounds()
    {
        SkinnedMeshRenderer skin = enemyAnimator.GetComponentInChildren<SkinnedMeshRenderer>();
        var mesh = new Mesh();
        skin.BakeMesh(mesh, true);
        Vector3[] vertices = mesh.vertices;
        var bounds = new Bounds(skin.transform.TransformPoint(vertices[0]), Vector3.zero);
        foreach (Vector3 v in vertices) bounds.Encapsulate(skin.transform.TransformPoint(v));
        Object.Destroy(mesh);
        return bounds;
    }

    private static float flatDistance(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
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
}
