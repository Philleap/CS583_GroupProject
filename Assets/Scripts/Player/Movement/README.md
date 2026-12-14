# Player movement

`PlayerMovementController` is a project-owned adaptation of the Starter Assets third-person controller. The original package remains unchanged. It handles camera target rotation, walking, sprinting, jumping, gravity, grounding and locomotion animation.

## Setup

Use the player prefab. Required dependencies include CharacterController, StarterAssetsInputs, PlayerInput when the Input System is enabled, the MainCamera and CinemachineCameraTarget. The target is normally PlayerCameraRoot. Startup validation logs an error and disables movement if required references are missing. The Animator is optional in the controller itself but required for the configured player system.

Configure movement speeds, rotation smoothing, gravity, jump height, grounding radius/offset, ground layers and camera pitch clamps in the Inspector. The test configuration uses walk 1.8, sprint 3.5, gravity -15, jump height 1.2 and pitch clamps -30 to 70; script defaults can differ from prefab overrides.

Normal movement turns the character toward movement direction. While `IsAiming` is true, yaw follows the camera and movement becomes camera-relative strafing. `CameraPitch` exposes the target pitch plus camera angle override. PlayerAimMovement synchronizes aiming from PlayerCombat; stamina temporarily changes SprintSpeed during exhaustion.

Footstep and landing animation callbacks play configured clips at the character controller center. Missing clips are guarded. Landing audio remains a known unresolved issue; the defensive checks are not a fix for that defect.

## Testing

Check walking, sprinting, jumping, grounding, camera rotation, aiming strafes, exhaustion and death. Do not modify the original Starter Assets controller or replace the existing scene player merely to change movement settings.
