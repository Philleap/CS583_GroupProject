# Player systems

The project-owned player uses Unity Starter Assets input and humanoid locomotion assets, with a separate `PlayerMovementController`. Player scripts share namespace `Omission.Player`; folder organization does not change their namespaces.

| System | Responsibility |
| --- | --- |
| [Health](Health/README.md) | Damage, healing and death |
| [Stamina](Stamina/README.md) | Sprint consumption, regeneration and exhaustion |
| [Movement](Movement/README.md) | Character movement, gravity and camera target rotation |
| [Combat](Combat/README.md) | Equipment, firing, aiming, animation and audio |

Use the [player prefabs](../../Prefabs/Player/README.md) and [Editor setup tool](../../Editor/README.md) rather than recreating components manually. The production player starts unarmed. Debug components are intended to be disabled by default and enabled only for testing.

Health and stamina expose properties and events for HUD consumers. Combat publishes equipment and aiming changes; the equipped firearm publishes ammunition and reload events. Initialize HUD values from properties after initialization, subscribe to changes, and unsubscribe when disabled. Rebind firearm subscriptions whenever equipment changes.

Interaction, HUD, enemy AI and visual effects are separate team responsibilities. Do not add a competing interaction system. The current test scene is `Assets/Scenes/Testing/SurvivalTest.unity`.

## Deferred work

Production keybind changes, retained weapon ownership when holstered, contextual reticle visibility, pause integration and centralized logging are planned, not current features. Landing audio is a known unresolved cosmetic defect.
