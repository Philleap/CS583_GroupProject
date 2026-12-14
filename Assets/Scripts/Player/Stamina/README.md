# Player Stamina

The player stamina system manages sprinting, stamina consumption, regeneration, and exhaustion. It works with the existing third-person controller without requiring changes to Unity Starter Assets.

## Setup

Add `PlayerStamina` to the player GameObject in the scene. The player must also have `PlayerMovementController` and `StarterAssetsInputs`. The component automatically retrieves these references.

In the Inspector, configure **Max Stamina** (100 by default), **Sprint Drain Rate** (20), **Regeneration Rate** (15), **Regeneration Delay** (1.5 seconds), and **Recovery Threshold** (0.25, or 25% of maximum stamina).

Stamina starts at the configured maximum whenever the scene starts. The current value is visible in the Inspector during Play Mode.

If `PlayerHealth` is attached to the same GameObject, stamina consumption and regeneration stop when the player dies.

## Behavior

Stamina decreases while the player holds sprint and provides movement input. Holding sprint while standing still does not consume stamina. Consumption is frame-rate independent and stops when stamina reaches zero.

When stamina is depleted, the player becomes exhausted and sprinting is restricted to normal walking speed. Other movement controls, including jumping and camera movement, remain available.

Stamina regenerates after the configured delay when the player is no longer actively sprinting. Regeneration stops at the configured maximum.

After exhaustion, sprinting remains unavailable until stamina reaches the recovery threshold. With the default settings, the player can sprint again after regenerating 25 stamina. This prevents rapid switching between sprinting and walking when stamina is nearly empty.

Other scripts can read `CurrentStamina`, `MaxStamina`, and `IsExhausted` to determine the player's state.

Stamina changes and exhaustion can be observed through three C# events:

| Event | Purpose |
| --- | --- |
| `StaminaChanged` | Current stamina changed through consumption or regeneration. |
| `Exhausted` | Stamina reached zero and sprinting became unavailable. |
| `Recovered` | Stamina reached the recovery threshold and sprinting became available again. |

`StaminaChanged` provides the resulting current and maximum stamina values. On exhaustion, `StaminaChanged` fires before `Exhausted`. On recovery, `StaminaChanged` fires before `Recovered`.

Initial stamina is available through the properties rather than an event fired during `Awake()`.

These properties and events can be used by the HUD without modifying the stamina system.

## Testing

The system was tested in `SurvivalTest.unity`. Add `PlayerStaminaDebug` to the same player GameObject to enable Editor-only event logging.

The Console displays stamina changes, exhaustion notifications, and recovery notifications. Testing covers normal sprinting, stationary sprint input, stamina limits, regeneration delays, exhaustion, recovery thresholds, component disabling and re-enabling, player death, and scene restarts.

The existing `PlayerHealthDebug` component can be used to simulate damage and death during integration testing.

Keep the stamina debug component disabled in production prefabs and enable it only for testing.

## Current limitations

Stamina consumption is based on sprint and movement input rather than actual character velocity. As a result, attempting to sprint against an obstacle can still consume stamina.

Sprint restrictions are implemented by temporarily setting `PlayerMovementController.SprintSpeed` to the walking speed. This assumes no other gameplay system modifies sprint speed at runtime.

The stamina HUD and visual exhaustion effects are not implemented as part of this feature. They can use the existing stamina properties and events when those systems are added.

## Integration

Use the configured [player prefab](../../../Prefabs/Player/README.md) and initialize HUD values from the public properties after Awake. Subscribe and unsubscribe to events with the consumer lifecycle.
