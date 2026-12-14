# Player prefabs

| Asset | Purpose |
| --- | --- |
| Player.prefab | Character, health, stamina, movement, combat, empty weapon socket |
| PlayerCameraRig.prefab | MainCamera, PlayerFollowCamera and PlayerAimCamera |
| PlayerCombatUI.prefab | Temporary aim-only reticle |

Use Omission > Player > Setup Player System in the active gameplay scene outside Play Mode. Remove or resolve existing camera infrastructure first; the tool will not silently replace it. Use the Without UI option for a teammate-owned HUD. Position the player at the intended spawn, configure ground layers and save the scene. Validate before playing.

## Manual bindings

| Component | Reference |
| --- | --- |
| PlayerMovementController | Internal PlayerCameraRoot |
| PlayerCombat | MainCamera and internal WeaponSocket |
| PlayerAimAlignment | MainCamera and configured upper-body bone |
| PlayerAimCameraController | PlayerFollowCamera and PlayerAimCamera |
| Both Cinemachine cameras | PlayerCameraRoot tracking target |
| PlayerAimReticle | Reticle image GameObject, optional |

MainCamera is the rendering Camera with CinemachineBrain and AudioListener. The other two cameras are Cinemachine cameras. External references are scene overrides, not prefab asset references. Avoid Apply All Overrides: production must start unarmed and debug components should be disabled. SurvivalTest may override Starting Weapon Prefab with Handgun and enable debug components.

Do not delete and replace an existing player unnecessarily; this can break scene references. Keep one player, one rendering MainCamera and one AudioListener for the current setup. See [Editor tools](../../Editor/README.md) and [combat](../../Scripts/Player/Combat/README.md).
