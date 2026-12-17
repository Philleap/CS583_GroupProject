using System;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Omission.Player;
using Object = UnityEngine.Object;

namespace Omission.EditorTools
{
    public static class PlayerSystemTools
    {
        private const string Folder = "Assets/Prefabs/Player/";
        private const string Menu = "Omission/Player/";

        [MenuItem(Menu + "Setup Player System")]
        private static void Setup() => Run(true, true);

        [MenuItem(Menu + "Setup Player System (Without UI)")]
        private static void SetupWithoutUI() => Run(true, false);

        [MenuItem(Menu + "Validate Player System")]
        private static void Validate() => Run(false, false);

        private static T[] Find<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<T>(true)).ToArray();

        private static T One<T>(T[] items, string label) where T : Object
        {
            if (items.Length != 1)
                throw new InvalidOperationException($"Expected one {label}, found {items.Length}.");
            return items[0];
        }

        private static GameObject Asset(string name)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + name + ".prefab");
            if (!asset) throw new InvalidOperationException("Missing prefab: " + name);
            return asset;
        }

        private static GameObject Spawn(GameObject asset, Scene scene)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
            Undo.RegisterCreatedObjectUndo(instance, "Create " + asset.name);
            return instance;
        }

        private static GameObject[] Instances(Scene scene, GameObject asset) =>
            scene.GetRootGameObjects().Where(x => PrefabUtility.GetCorrespondingObjectFromSource(x) == asset).ToArray();

        private static T Required<T>(GameObject root) where T : Component
        {
            var component = root.GetComponent<T>();
            if (!component) throw new InvalidOperationException("Missing " + typeof(T).Name + " on " + root.name);
            return component;
        }

        private static SerializedProperty Property(Object obj, string path)
        {
            var p = new SerializedObject(obj).FindProperty(path);
            if (p == null) throw new InvalidOperationException($"Missing serialized field {obj.name}.{path}");
            return p;
        }

        private static void Reference(Object obj, string path, Object expected, bool setup)
        {
            var so = new SerializedObject(obj);
            var p = so.FindProperty(path);
            if (p == null) throw new InvalidOperationException("Missing field: " + path);
            if (p.objectReferenceValue == expected) return;
            if (!setup || p.objectReferenceValue != null)
                throw new InvalidOperationException($"Missing or conflicting reference: {obj.name}.{path}");
            Undo.RecordObject(obj, "Bind player reference");
            p.objectReferenceValue = expected;
            so.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }
        
        /// <summary>
        /// Ensures the specified gameplay component is disabled on player death.
        /// Setup adds missing entries; validation reports them.
        /// </summary>
        private static void EnsureDisabledOnDeath(
            PlayerHealth health,
            Behaviour component,
            bool setup)
        {
            var so = new SerializedObject(health);
            var entries = so.FindProperty("disableOnDeath");

            if (entries == null || !entries.isArray)
                throw new InvalidOperationException("Missing disableOnDeath array.");

            for (int i = 0; i < entries.arraySize; i++)
            {
                if (entries.GetArrayElementAtIndex(i).objectReferenceValue == component)
                    return;
            }

            if (!setup)
            {
                throw new InvalidOperationException(
                    component.GetType().Name + " is missing from disableOnDeath."
                );
            }

            Undo.RecordObject(health, "Configure death handling");

            int index = entries.arraySize;
            entries.arraySize++;
            entries.GetArrayElementAtIndex(index).objectReferenceValue = component;

            so.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(health);
        }

        private static void Run(bool setup, bool includeUI)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
            { Debug.LogError("Run in a normal scene outside Play Mode."); return; }
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Setup Omission player");
            try
            {
                var playerAsset = Asset("Player");
                var rigAsset = Asset("PlayerCameraRig");
                var uiAsset = Asset("PlayerCombatUI");
                var players = Find<PlayerCombat>(scene);
                if (players.Length == 0 && setup)
                    players = Spawn(playerAsset, scene).GetComponentsInChildren<PlayerCombat>(true);
                var combat = One(players, "player combat component");
                var player = combat.gameObject;
                var rigs = Instances(scene, rigAsset);
                if (rigs.Length == 0 && setup)
                {
                    if (Find<Camera>(scene).Length != 0 || Find<CinemachineCamera>(scene).Length != 0 || Find<AudioListener>(scene).Length != 0)
                        throw new InvalidOperationException("Existing camera infrastructure found. Resolve it manually before setup.");
                    rigs = new[] { Spawn(rigAsset, scene) };
                }
                var rig = One(rigs, "camera rig prefab instance");
                var camera = One(rig.GetComponentsInChildren<Camera>(true), "rendering camera in rig");
                if (!camera.CompareTag("MainCamera") || !camera.GetComponent<CinemachineBrain>())
                    throw new InvalidOperationException("MainCamera tag or CinemachineBrain missing.");
                One(Find<Camera>(scene).Where(c => c.CompareTag("MainCamera")).ToArray(), "MainCamera");
                One(Find<AudioListener>(scene), "AudioListener");
                var virtualCameras = rig.GetComponentsInChildren<CinemachineCamera>(true);
                var follow = One(virtualCameras.Where(c => c.name == "PlayerFollowCamera").ToArray(), "follow camera");
                var aim = One(virtualCameras.Where(c => c.name == "PlayerAimCamera").ToArray(), "aim camera");
                var movement = Required<PlayerMovementController>(player);
                var health = Required<PlayerHealth>(player);
                Required<PlayerStamina>(player);

                var interactor = player.GetComponent<PlayerInteractor>();

                if (!interactor && setup)
                    interactor = Undo.AddComponent<PlayerInteractor>(player);

                if (!interactor)
                    throw new InvalidOperationException("Missing PlayerInteractor on " + player.name);

                EnsureDisabledOnDeath(health, interactor, setup);
                
                Required<CharacterController>(player);
                Required<UnityEngine.InputSystem.PlayerInput>(player);
                Required<PlayerAimMovement>(player);
                var target = movement.CinemachineCameraTarget;
                if (!target || !target.transform.IsChildOf(player.transform))
                    throw new InvalidOperationException("Missing internal camera target.");
                var socket = Property(combat, "weaponSocket").objectReferenceValue as Transform;
                if (!socket || !socket.IsChildOf(player.transform))
                    throw new InvalidOperationException("Missing internal weapon socket.");
                var alignment = Required<PlayerAimAlignment>(player);
                if (!Property(alignment, "aimBone").objectReferenceValue)
                    throw new InvalidOperationException("Missing aim bone.");
                var switcher = Required<PlayerAimCameraController>(player);
                Reference(combat, "aimCamera", camera, setup);
                Reference(alignment, "aimCamera", camera, setup);
                Reference(interactor, "playerCamera", camera, setup);
                Reference(switcher, "followCamera", follow, setup);
                Reference(switcher, "aimCamera", aim, setup);
                Reference(follow, "Target.TrackingTarget", target.transform, setup);
                Reference(aim, "Target.TrackingTarget", target.transform, setup);
                var ui = Instances(scene, uiAsset);
                if (ui.Length == 0 && setup && includeUI)
                {
                    if (Property(Required<PlayerAimReticle>(player), "aimReticle").objectReferenceValue)
                        throw new InvalidOperationException("Existing reticle binding found; use setup without UI.");
                    ui = new[] { Spawn(uiAsset, scene) };
                }
                if (ui.Length > 0)
                {
                    var image = One(One(ui, "combat UI").GetComponentsInChildren<Image>(true), "reticle image");
                    Reference(Required<PlayerAimReticle>(player), "aimReticle", image.gameObject, setup);
                }
                var animator = Required<Animator>(player);
                var controller = animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
                if (!controller) throw new InvalidOperationException("Expected project Animator Controller.");
                var animation = Required<PlayerCombatAnimation>(player);
                foreach (var field in new[] { "combatLayerName", "recoilLayerName" })
                    if (!controller.layers.Any(l => l.name == Property(animation, field).stringValue))
                        throw new InvalidOperationException("Missing animator layer: " + field);
                foreach (var parameter in new[] { "IsAiming", "AimPitch", "Fire", "FireAnimationSpeed", "IsReloading", "ReloadAnimationSpeed" })
                    if (!controller.parameters.Any(p => p.name == parameter))
                        throw new InvalidOperationException("Missing animator parameter: " + parameter);
                foreach (var field in new[] { "firingClip", "reloadClip" })
                    if (!Property(animation, field).objectReferenceValue) throw new InvalidOperationException("Missing animation: " + field);
                // Load the prefab root explicitly: component assets are not always returned by LoadAssetAtPath.
                var weaponRoot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Weapons/Handgun.prefab");
                if (!weaponRoot) throw new InvalidOperationException("Missing handgun prefab.");
                CheckWeapon(Required<Firearm>(weaponRoot));
                var starting = Property(combat, "startingWeaponPrefab").objectReferenceValue as Firearm;
                if (starting) CheckWeapon(starting);
                if (setup) Undo.CollapseUndoOperations(group);
                Debug.Log("Player system " + (setup ? "setup" : "validation") + " passed. Save the scene after reviewing it.", player);
            }
            catch (Exception e)
            {
                if (setup) Undo.RevertAllDownToGroup(group);
                Debug.LogError("Player system: " + e.Message);
            }
        }

        private static void CheckWeapon(Firearm weapon)
        {
            if (!weapon.Muzzle || !weapon.Muzzle.IsChildOf(weapon.transform))
                throw new InvalidOperationException("Missing internal weapon muzzle.");
            var audio = Required<FirearmAudio>(weapon.gameObject);
            foreach (var field in new[] { "weaponAudioSource", "reloadAudioSource", "firingClip", "reloadClip", "dryFireClip" })
                if (!Property(audio, field).objectReferenceValue)
                    throw new InvalidOperationException("Missing weapon audio: " + field);
        }
    }
}
