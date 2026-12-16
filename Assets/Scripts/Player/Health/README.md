# Player Health

The player health system handles taking damage, healing, and dying. It is separate from the movement controller so it can be used with the existing player setup without changing Unity Starter Assets.

## Setup

Add `PlayerHealth` to the player GameObject in the scene. In the Inspector, set **Max Health** (100 by default), assign the character's **Animator**, and add `PlayerMovementController` and `StarterAssetsInputs` to **Disable On Death**. Leave the Animator enabled so the character can return to idle when health reaches zero.

Health starts at the configured maximum whenever the scene starts. The current value is visible in the Inspector during Play Mode.

## Behavior

Damage reduces health to a minimum of zero, and healing restores it up to the configured maximum. Both methods ignore zero, negative, and non-finite amounts. Once the player dies, further damage and healing are ignored until the scene restarts.

Other scripts can call `TakeDamage(amount)` or `Heal(amount)` on a `PlayerHealth` reference. The component also exposes `CurrentHealth`, `MaxHealth`, and `IsDead` for reading the player's state.

Health changes and death can be observed through four C# events:

| Event | Purpose |
| --- | --- |
| `Damaged` | A valid damage request was applied. |
| `Healed` | A valid healing request was applied. |
| `HealthChanged` | Current or maximum health information changed after damage or healing. |
| `Died` | Health reached zero. Fires once per life. |

`Damaged` and `Healed` report the **requested amount**, which may be greater than the health actually lost or restored. `HealthChanged` provides the resulting current and maximum health values. On lethal damage, events fire in this order: `Damaged`, `HealthChanged`, then `Died`. Initial health is available through the properties rather than an event fired during `Awake()`.

## Testing

The system was tested in `SurvivalTest.unity`. Add `PlayerHealthDebug` to the same player GameObject to enable the Editor-only controls:

- **H:** Take the configured damage amount (25 by default).
- **J:** Heal by the configured amount (25 by default).

The Console displays the health updates and event notifications. Testing covers normal damage and healing, health limits, lethal damage, ignored actions after death, and scene restarts. Keep the debug component disabled in production prefabs and enable it only for testing.

## Current limitations

Death stops the player controller and resets the movement animation, but a player who dies in midair remains suspended because gravity is also handled by the disabled controller. This is deferred for now.

Death animations, respawning, and the health HUD are not implemented as part of this feature. They can use the existing health methods and events when those systems are added.


## Integration

Use the configured [player prefab](../../../Prefabs/Player/README.md) and initialize HUD values from the public properties after Awake. Subscribe and unsubscribe to events with the consumer lifecycle.
