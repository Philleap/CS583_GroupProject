# Player prefabs

| Asset | Purpose |
| --- | --- |
| Player.prefab | Character, health, stamina, movement, combat, interaction, empty weapon socket |
| PlayerCameraRig.prefab | MainCamera, PlayerFollowCamera and PlayerAimCamera |
| PlayerCombatUI.prefab | Aim-only combat reticle |

Use Omission > Player > Setup Player System in the active gameplay scene outside Play Mode. Remove or resolve existing camera infrastructure first; the tool will not silently replace it. Use the Without UI option when configuring a separate combat reticle. Position the player at the intended spawn, configure ground layers and save the scene. Validate before playing.

## Manual bindings

| Component | Reference |
| --- | --- |
| PlayerMovementController | Internal PlayerCameraRoot |
| PlayerCombat | MainCamera and internal WeaponSocket |
| PlayerAimAlignment | MainCamera and configured upper-body bone |
| PlayerAimCameraController | PlayerFollowCamera and PlayerAimCamera |
| Both Cinemachine cameras | PlayerCameraRoot tracking target |
| PlayerAimReticle | Reticle image GameObject, optional |
| PlayerInteractor | MainCamera |

MainCamera is the rendering Camera with CinemachineBrain and AudioListener. The other two cameras are Cinemachine cameras. External references are scene overrides, not prefab asset references.

Avoid Apply All Overrides: production must start unarmed and debug components should be disabled. SurvivalTest may override Starting Weapon Prefab with Handgun and enable debug components.

## Interaction

PlayerInteractor provides world interaction through the shared Interactable interface, including doors, carryable objects, weapon pickups and ammunition pickups.

Its camera reference is assigned during scene setup or resolved through Camera.main at runtime. The default interaction key is F.

PlayerInteractor is registered in PlayerHealth's disableOnDeath array to prevent interactions after death. Disabling the component also releases any held carryable object.

The setup tool ensures PlayerInteractor is present, binds its camera reference and registers it for death handling. Validation checks these requirements without modifying the scene.

## Weapon acquisition

The production player starts unarmed. Weapons are acquired through interactable weapon pickups, which instantiate and equip the configured firearm prefab using PlayerCombat.

Ammunition pickups add reserve ammunition to the currently equipped firearm. Pickups are removed only after successful collection.

Use HandgunPickup.prefab and AmmoPickup.prefab for world placement. Handgun.prefab is the equipped weapon asset and should not be placed directly in the level as a pickup.

## Scene configuration

Do not delete and replace an existing player unnecessarily; this can break scene references. Keep one player, one rendering MainCamera and one AudioListener for the current setup.

After configuring the player, verify movement, camera controls, interactions, weapon acquisition, combat and death handling.

See [Editor tools](../../Editor/README.md), [combat](../../Scripts/Player/Combat/README.md) and [weapon prefabs](../Weapons/README.md).