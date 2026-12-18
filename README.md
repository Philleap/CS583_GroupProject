# Omission

*Developed as a group project for CS 583 – 3D Game Programming
at San Diego State University.*

**Genre:** Third-Person Survival Horror  
**Engine:** Unity 6000.5.9f1

## Overview

Omission is a third-person survival horror game set in a laboratory
facility experiencing an alien outbreak. The player must explore the
facility, manage limited resources, fight or evade hostile creatures,
and unlock restricted areas.

The player's objective is to shut down the laboratory portal responsible
for the alien outbreak.

## Team

| Member | Responsibilities |
| --- | --- |
| Lip Nguyen | Level design, mapping, audio and environmental lighting |
| Keith Macario | Enemy AI, navigation, enemy animations and automated testing |
| Austin Friesen | Menus, HUD, UI/UX and scene transitions |
| Tanuj Thummala | Project lead, player systems, combat, gameplay programming and integration |
| Tri Pham | QA, interaction systems and gameplay programming |

## Gameplay Features

### Player Systems

- Third-person movement and camera controls.
- Player health, stamina and sprinting.
- Handgun combat, aiming and reloading.
- Weapon and ammunition pickups.
- Combat animations and audio feedback.
- Player flashlight.

### Enemy Systems

- NavMesh-based navigation and patrol routes.
- Player detection and line-of-sight checks.
- Pursuit, last-known-position tracking and search behavior.
- Claw and charge attacks.
- Enemy health, damage, hit reactions and death animations.

### Interaction and Level Progression

- Interactable doors and carryable objects.
- Key and keycard collection.
- Key-based door unlocking.
- Configurable key consumption.
- Interactable level completion objective.

### Environment and UI

- Laboratory environment with environmental lighting.
- Trigger-based lighting behavior.
- Health, stamina and ammunition HUD.
- Aiming reticle.
- Main menu, pause menu, game-over screen and victory screen.
- Level restart and main menu transitions.

## Controls

| Action | Default Binding |
| --- | --- |
| Move | WASD |
| Look | Mouse |
| Jump | Space |
| Sprint | Left Shift |
| Aim | Right Mouse Button |
| Fire | Left Mouse Button |
| Reload | R |
| Interact / Pick up / Drop | F |
| Toggle flashlight | T |
| Pause / Resume | Escape |

Interaction, flashlight and pause bindings are configurable through
their respective Unity Inspector components.

## Getting Started

### Prerequisites

- Unity Hub
- Unity Editor 6000.5.9f1
- Git
- Git LFS

The required Unity Editor version is also recorded in
[ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).

### Clone the Repository

Initialize Git LFS before cloning the repository to ensure that large
models, textures and other tracked assets are downloaded correctly.

```bash
git lfs install

git clone https://github.com/Philleap/CS583_GroupProject.git

cd CS583_GroupProject

git lfs pull
```

### Open the Project

1. Open Unity Hub.
2. Select Add project from disk.
3. Select the cloned CS583_GroupProject directory.
4. Open the project using Unity 6000.5.9f1.
5. Allow Unity to import the required assets and packages.

### Play the Game

1. Open `Assets/Scenes/MainMenu.unity`.
2. Enter Play Mode.
3. Select Play from the main menu.

The main gameplay scene is located at:

```text
Assets/Scenes/FirstChapter.unity
```

## Development

The `main` branch contains the stable project version.
The `development` branch is used for feature integration.

### Synchronize the Development Branch

```bash
git fetch --prune origin

git switch development

git pull --ff-only origin development

git lfs pull
```

### Create a Feature Branch

Create new branches from the latest development branch.

```bash
git switch development

git pull --ff-only origin development

git switch -c feature/feature-name
```

### Commit and Publish Changes

```bash
git status

git add <modified-files>

git commit -m "feat: describe the implemented feature"

git push -u origin feature/feature-name
```

Open a pull request targeting `development` after implementation
and testing.

Coordinate modifications to shared Unity scenes and prefabs to
minimize serialized asset merge conflicts.

## Player Setup Tools

The project includes Editor tools for configuring and validating
the player system in gameplay scenes.

Available through the Unity Editor menu:

```text
Omission > Player > Setup Player System

Omission > Player > Setup Player System (Without UI)

Omission > Player > Validate Player System
```

These tools configure the player, camera rig, combat reticle,
interaction references and required gameplay components.

See the [Editor tool documentation](Assets/Editor/README.md)
for configuration details.

## Development Documentation

| Documentation | Location |
| --- | --- |
| Player systems | [README](Assets/Scripts/Player/README.md) |
| Player movement | [README](Assets/Scripts/Player/Movement/README.md) |
| Player health | [README](Assets/Scripts/Player/Health/README.md) |
| Player stamina | [README](Assets/Scripts/Player/Stamina/README.md) |
| Combat system | [README](Assets/Scripts/Player/Combat/README.md) |
| Player prefabs | [README](Assets/Prefabs/Player/README.md) |
| Weapon prefabs | [README](Assets/Prefabs/Weapons/README.md) |
| Interaction and level progression | [README](Assets/Scripts/Interaction/README.md) |
| Player setup and validation tools | [README](Assets/Editor/README.md) |

## Testing

The project includes dedicated gameplay test scenes and automated
Play Mode tests covering enemy navigation, behavior and animation.

### Manual Integration Testing

The EnemyCombatTest scene provides an integration environment
for testing player and enemy combat, item acquisition, interaction,
key-based progression and victory screen activation.

```text
Assets/Scenes/Testing/EnemyCombatTest.unity
```

### Automated Testing

Automated enemy tests are located under:

```text
Assets/Tests/EnemyNavigation/
```

To run the tests:

1. Open Unity.
2. Navigate to Window > General > Test Runner.
3. Select PlayMode.
4. Run the desired enemy test suites.

The automated tests cover enemy navigation, perception, patrol
behavior, combat and animation transitions.

## Third-Party Assets and Attribution

Omission incorporates third-party assets alongside gameplay systems,
level configurations and integration work developed by the team.

All third-party assets remain subject to their respective licenses.

### Models and Animations

| Asset | Creator | License |
| --- | --- | --- |
| Universal Animation Library assets | [Quaternius](https://quaternius.com/) | CC0 1.0 |
| Handgun model | [Quaternius](https://quaternius.com/) | CC0 1.0 |
| Starter Assets character and controller assets | Unity Technologies | Applicable Unity asset license |

Quaternius license files:

- [Animation assets license](Assets/Asset/Quaternius/Animations/License.txt)
- [Weapon assets license](Assets/Asset/Quaternius/Weapons/License.txt)

### Combat Audio

| Asset | Creator | Source | License |
| --- | --- | --- | --- |
| Handgun firing sound | db465 | [Freesound](https://freesound.org/people/db465/sounds/865987/) | CC0 1.0 |
| Alternative handgun firing sound | unfa | [Freesound](https://freesound.org/people/unfa/sounds/565130/) | CC0 1.0 |
| Handgun reload sound | SpringySpringo | [OpenGameArt](https://opengameart.org/content/gun-reload-sounds) | CC0 1.0 |
| Empty handgun sound | pauliuw | [OpenGameArt](https://opengameart.org/content/gun-reload-lock-or-click-sound) | CC0 1.0 |

See [Combat Audio Attribution](Assets/Audio/Combat/LICENSES.md)
for original asset names and additional licensing information.

### Technologies

- Unity Engine
- Universal Render Pipeline
- Unity Input System
- Cinemachine
- Unity AI Navigation
- Unity Test Framework
- TextMesh Pro
- Git and Git LFS

### Licensing

Assets identified as CC0 are provided under the
[Creative Commons CC0 1.0 Universal Public Domain Dedication](https://creativecommons.org/publicdomain/zero/1.0/).

Third-party assets are not relicensed by their inclusion in this
project.

## Project License

Copyright © 2026 Omission Development Team. All rights reserved.

Omission is distributed under the
[Omission Academic Use License (OAUL) v1.0](LICENSE),
a proprietary, source-available license permitting limited
personal and academic evaluation.

Commercial use, modification, redistribution, and incorporation
into other projects are prohibited except where expressly authorized
or permitted by applicable law.

Third-party assets and dependencies remain governed by their
respective licenses.