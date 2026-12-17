# Interaction and level progression

## Controls

| Action | Default binding |
| --- | --- |
| Interact / Pick up / Drop | F |
| Throw carried object | None |
| Toggle flashlight | T |
| Pause / Resume | Escape |

Interaction and throw bindings are configurable through PlayerInteractor.
The flashlight binding is configurable through PlayerSpotlight.
The pause binding is configurable through PauseScreen.

## Key pickups

Attach KeyPickup to a world object with a non-trigger collider.

- Key ID: Unique identifier used by matching locks.
- Display Name: Name shown in the interaction prompt.

Key IDs are case-sensitive. Invalid or already-owned keys are not collected.

## Locked doors

Configure the Door component's Door Lock fields:

- Is Locked: Whether the door initially requires unlocking.
- Required Key ID: Matching key pickup identifier.
- Consume Key: Whether the key is removed upon unlocking.

Doors remain unlocked after successful unlocking.

Existing doors must have their lock settings reviewed because the
previous isLocked field has been replaced by the KeyLock configuration.

Leave Consume Key disabled when multiple doors require the same key.

## Level completion

Attach LevelCompletion to the final objective and ensure the object
has a non-trigger collider.

- Victory Screen: Assign the scene's VictoryScreen controller.
- Required Key ID: Optional key required to complete the objective.
- Objective Name: Text displayed in the interaction prompt.

Successful interaction invokes VictoryScreen.ShowVictory().

Place the objective so that the intended level progression cannot
be bypassed.

## Flashlight

Attach PlayerSpotlight to the player root and assign the flashlight
Light component.

The default mount offset is (0, 1.5, 0.35).
The flashlight starts disabled and is toggled with T by default.

Flashlight input is blocked while paused, dead, or after victory.

## Production scene configuration

Run Omission > Player > Setup Player System to configure player
references, then run Validate Player System.

Verify that all required keys are accessible, locked doors can be
unlocked, and the final objective can be reached through normal gameplay.