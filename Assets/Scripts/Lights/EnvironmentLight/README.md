# Triggered lighting

[TriggeredLight](TriggeredLight.cs) switches on one light when the player enters a trigger. [TriggeredLightGroup](TriggeredLightGroup.cs) switches on a list of lights in sequence. Both turn their assigned Light components off at scene startup and run once on the player's first entry.

## Setup

1. Place an empty GameObject across the doorway or area the player will enter. Add **Triggered Light** or **Triggered Light Group**. Adding either script in the Inspector configures a trigger Box Collider and a kinematic Rigidbody with gravity off.
2. Resize the Box Collider to cover the passage. The player's **CharacterController** GameObject must have the **Player** tag.
3. For one fixture, drag its Light component into **Target Light**. For a group, add each Light to **Lights** and drag the entries into the desired order. The top entry starts first. Empty slots are skipped, and a repeated light uses its first position.
4. Keep the fixtures and their parent GameObjects active. The trigger controls each Light's **Enabled** state and uses its configured brightness.

## Timing

| Inspector field | Script default | Effect |
| --- | --- | --- |
| Startup Flashes | 2 | Number of on/off flashes before each light settles on. Set to 0 for an immediate switch-on. |
| Flash Seconds | 0.12 | Time the light stays on during each flash. |
| Dark Seconds | 0.30 | Time the light stays off after each flash, including the last one. |
| Seconds Between Lights | 0.25 | Group only. Delay after one light settles on and before the next starts. |

In FirstChapter, select **ObservationRoomLightTrigger** to see a configured group. Its list starts at the red doorway and lights the room outward. Reorder the trigger's **Lights** list to change the sequence.

## Play Mode check

Enter the trigger, then step out while the sequence is running. Each light should finish flashing and stay on. Re-entering the area should leave the lights on. Disabling the trigger component mid-sequence also settles all assigned lights on. If a fixture keeps flickering afterward, check whether it also has the independent `LightFlicker` component enabled.
