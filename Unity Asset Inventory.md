# Unity asset and prefab inventory

This inventory follows saved references from each scene through project assets, including nested prefabs, materials, textures, models, animations, scripts, and importer settings. Project settings and Resources are listed separately. Imported demo scenes are included for reference when checking their own assets.

Unity built-in assets, embedded scene objects, scene edits that have yet to be saved, and historical or dynamically constructed references are outside this file-based scan. Package references are reported at the project boundary.

- `Assets/Scenes/FirstChapter.unity`
- `Assets/Scenes/MainMenu.unity`
- `Assets/Scenes/Playground.unity`
- `Assets/Scenes/Test-Level.unity`
- `Assets/Scenes/Testing/SampleScene.unity`
- `Assets/Scenes/Testing/SurvivalTest.unity`
- `Assets/Asset/SciFiLike Asset/TestDemoScene.unity`
- `Assets/Starter Assets/Sample/FirstPersonController/Playground.unity`

## Saved scene prefab instances

Counts come from serialized prefab instance records in each scene. Prefabs reached through another prefab or through an asset field also appear in the dependency inventory.

### FirstChapter (Assets/Scenes/FirstChapter.unity)

- 1 × `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_CardSlider.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_Keypad.prefab`
- 123 × `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Thin.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Weird.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Wide.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Barrel_static.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_1.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Chair.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Cross.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Elec.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Exit.prefab`
- 124 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1.prefab`
- 13 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_1.prefab`
- 55 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_2.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_2.prefab`
- 12 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window.prefab`
- 4 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window_A.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_A_F.prefab`
- 1 × `Assets/Prefabs/PlayerArmature.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab`

### MainMenu (Assets/Scenes/MainMenu.unity)

No saved prefab instances.

### Playground (Assets/Scenes/Playground.unity)

- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_LightStrip.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1_LowCeiling.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_1.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_1.prefab`
- 1 × `Assets/Prefabs/PlayerArmature.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab`
- 1 × `Assets/Starter Assets/Sample/Environment/Prefabs/Environment_Prefab.prefab`

### Test-Level (Assets/Scenes/Test-Level.unity)

- 3 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_LightStrip.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1_LowCeiling.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_1.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_1.prefab`
- 1 × `Assets/Prefabs/PlayerArmature.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab`
- 1 × `Assets/Starter Assets/Sample/Environment/Prefabs/Environment_Prefab.prefab`

### SampleScene (Assets/Scenes/Testing/SampleScene.unity)

No saved prefab instances.

### SurvivalTest (Assets/Scenes/Testing/SurvivalTest.unity)

- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_LightStrip.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1_LowCeiling.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_1.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_1.prefab`
- 1 × `Assets/Prefabs/PlayerArmature.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab`
- 1 × `Assets/Starter Assets/Sample/Environment/Prefabs/Environment_Prefab.prefab`

### TestDemoScene (Assets/Asset/SciFiLike Asset/TestDemoScene.unity)

- 1 × `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_Fram.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_Hallway.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_MTN_Frame.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_Keypad.prefab`
- 17 × `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_Light.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Wide.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Barrel.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Barrel_static.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Box_Static.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Chest.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Chest_Static.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_1.prefab`
- 7 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_2.prefab`
- 6 × `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_LockerGroup_Static.prefab`
- 7 × `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Chair.prefab`
- 4 × `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Couch.prefab`
- 5 × `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Table_1.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Table_2.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_CrowBar.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_Spanner.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_ToolBox.prefab`
- 4 × `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_Tray.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_0.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_3.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_A.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_B.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Caution.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Cross.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Exit.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Gears.prefab`
- 17 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1_LowCeiling.prefab`
- 24 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_2_LowCeiling.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_3.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_3_LowCeiling.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_4_T.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_4_T_LowCeiling.prefab`
- 6 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_5_Cross_LowCeiling.prefab`
- 4 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room__5_Cross.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_5.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_B_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_B_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_End.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_Stairs.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_Stairs_LowCeiling.prefab`
- 16 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_1.prefab`
- 20 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_2.prefab`
- 2 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_A_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_B_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_C_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_A_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_B_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_C_1.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_C.prefab`
- 3 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_2.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_A_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_A_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_B_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_B_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_C_1.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_C_1_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window_A.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window_B.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_A.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_A_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_B.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_B_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_A.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_A_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_B.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_B_F.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_A.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_AF.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_B.prefab`
- 1 × `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_B_F.prefab`

### Playground (Assets/Starter Assets/Sample/FirstPersonController/Playground.unity)

- 1 × `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/MainCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/PlayerCapsule.prefab`
- 1 × `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/PlayerFollowCamera.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab`
- 1 × `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab`
- 1 × `Assets/Starter Assets/Sample/Environment/Prefabs/Environment_Prefab.prefab`

## Project prefab files

| Asset path | Referenced from |
| --- | --- |
| `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_Fram.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_Hallway.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Doors/Door_MTN_Frame.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_CardSlider.prefab` | FirstChapter (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_Keypad.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Panels/Panel_Light.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Thin.prefab` | FirstChapter (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Weird.prefab` | FirstChapter (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Posts/Post_Wide.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Barrel.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Barrel_static.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Box_Static.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Chest.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_Chest_Static.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_1.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_DisplayCase_2.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Cont_LockerGroup_Static.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Chair.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Couch.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Table_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Furn_Table_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_CrowBar.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_Spanner.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_ToolBox.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Props/Tool_Tray.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_0.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_3.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_A.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_B.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Caution.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Cross.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Elec.prefab` | FirstChapter (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Exit.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_Gears.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Sticker/Stickers_LightStrip.prefab` | Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_1_LowCeiling.prefab` | Imported demo TestDemoScene (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_2_LowCeiling.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_3.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_3_LowCeiling.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_4_T.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_4_T_LowCeiling.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_5_Cross_LowCeiling.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room__5_Cross.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Corner_5.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_A_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_B_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_Corner_B_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_Door_End_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_MTN_End.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_Stairs.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/Rooms/Room_Stairs_LowCeiling.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_1.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Corner_2.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_A_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_B_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_CornerDoor_C_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_A_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_B_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorCorner_C_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_A_2.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_B_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_DoorEntrance_End_C.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_1.prefab` | Imported demo TestDemoScene (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_1.prefab` | Imported demo TestDemoScene (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Hallway_End_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoor_End_2.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_A_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_A_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_B_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_B_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_C_1.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_MTNDoorCorner_C_1_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window_A.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_Window_B.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_A.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_A_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_B.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_1_B_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_A.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_A_F.prefab` | FirstChapter (direct), Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_B.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_2_B_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_A.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_AF.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_B.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/prefab/Tiles/walls/Wall_WindowCorner_3_B_F.prefab` | Imported demo TestDemoScene (direct) |
| `Assets/Prefabs/PlayerArmature.prefab` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/MainCamera.prefab` | Imported demo Playground (direct) |
| `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/PlayerCapsule.prefab` | Imported demo Playground (direct) |
| `Assets/Starter Assets/Runtime/FirstPersonController/Prefabs/PlayerFollowCamera.prefab` | Imported demo Playground (direct) |
| `Assets/Starter Assets/Runtime/Mobile/Prefabs/EventSystem/UI_EventSystem.prefab` | FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Runtime/Mobile/Prefabs/UI_TouchScreenInput.prefab` | FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/MainCamera.prefab` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Prefabs/PlayerFollowCamera.prefab` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Box_100x100x100_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Box_350x250x200_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Box_350x250x300_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Environment_Prefab.prefab` | Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Ramp_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Stairs_200x100x200_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Stairs_650_400_300_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Structure_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Tunnel_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Prefabs/Wall_Prefab.prefab` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |

## Other project assets

| Asset path | Referenced from |
| --- | --- |
| `Assets/Asset/Light/Flashlight/circle_rings_b.png` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/fbx/Generic_Props.fbx` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/fbx/SciFiLikeTiles.fbx` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Barrel_mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Box_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Chair_mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Chest_mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Couch_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Crowbar_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/DIsplayCase_1_Glass.mat` | FirstChapter, Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/material/PropMats/DIsplayCase_1_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/DisplayCase_2_Glass.mat` | FirstChapter, Imported demo TestDemoScene (direct) |
| `Assets/Asset/SciFiLike Asset/material/PropMats/DisplayCase_2_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Locker_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Spanner_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Table_1_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Table_2_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/ToolBox_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/PropMats/Tray_Mat.mat` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/material/TileMats/DoorEmission.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/DoubleDoor_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/Glass.mat` | FirstChapter, Imported demo TestDemoScene (direct), Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/Lights_Emission.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/MT_Door_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/MT_Floor_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelCeiling_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelEmission.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelFloor_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelStickers_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelTrim_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/PanelWall_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/material/TileMats/SingleDoor_Mat.mat` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Barrel/Base Color_Barrel.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Barrel/MRAO_Barrel.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Barrel/NORMAL_Barrel.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Box/Base Color_Box.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Box/MRAO_Box.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Box/NORMAL_Box.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chair/Base Color_Chair.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chair/MRAO_Chair.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chair/NORMAL_Chair.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chest/Base Color_Chest.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chest/MRAO_Chest.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Chest/NORMAL_Chest.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Couch/Base Color_Couch.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Couch/MRAO_Couch.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Couch/NORMAL_Couch.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Crowbar/Base Color_Crowbar.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Crowbar/MRAO_Crowbar.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Crowbar/NORMAL_Crowbar.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DIsplayCase_1/Base Color_DIsplayCase_1.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DIsplayCase_1/MRAO_DIsplayCase_1.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DIsplayCase_1/NORMAL_DIsplayCase_1.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DisplayCase_2/Base Color_DisplayCase_2.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DisplayCase_2/MRAO_DisplayCase_2.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/DisplayCase_2/NORMAL_DisplayCase_2.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Locker/Base Color_Locker.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Locker/MRAO_Locker.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Locker/NORMAL_Locker.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Spanner/Base Color_Spanner.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Spanner/MRAO_Spanner.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Spanner/NORMAL_Spanner.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_1/Base Color_Table_1.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_1/MRAO_Table_1.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_1/NORMAL_Table_1.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_2/Base Color_Table_2.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_2/MRAO_Table_2.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Table_2/NORMAL_Table_2.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/ToolBox/Base Color_ToolBox.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/ToolBox/MRAO_ToolBox.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/ToolBox/NORMAL_ToolBox.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Tray/Base Color_Tray.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Tray/MRAO_Tray.exr` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/PropTextures/Tray/NORMAL_Tray.png` | FirstChapter, Imported demo TestDemoScene |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/DoubleDoor/BASE COLOR_DoubleDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/DoubleDoor/MRAo_DoubleDoor.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/DoubleDoor/NORMAL_DoubleDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/Glass/BASE COLOR_Glass.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/Glass/ROUGHNESS_Glass.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MT_Floor/BASE COLOR_MT_Floor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MT_Floor/MRAo_MT_Floor.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MT_Floor/NORMAL_MT_Floor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MTDoor/BASE COLOR_MTDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MTDoor/MRAo_MTDoor.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/MTDoor/NORMAL_MTDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelCeiling/BASE COLOR_PanelCeiling.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelCeiling/MRAo_PanelCeiling.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelCeiling/NORMAL_PanelCeiling.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelFloor/BASE COLOR_PanelFloor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelFloor/MRAo_PanelFloor.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelFloor/NORMAL_PanelFloor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelStickers/PanelSitcker_albedoAlpha.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelStickers/PanelSitcker_Emit.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelStickers/PanelSitcker_normal.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelTrim/BASE COLOR_PanelTrim.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelTrim/MRAo_PanelTrim.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelTrim/NORMAL_PanelTrim.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelWall/BASE COLOR_PanelWall.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelWall/MRAo_PanelWall.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelWall/NORMAL_PanelWall.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/PanelWall/RGBMask_PanelWall.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/SingleDoor/BASE COLOR_SingleDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/SingleDoor/MRAo_SingleDoor.exr` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/SciFiLike Asset/textures/TileTextures/SingleDoor/NORMAL_SingleDoor.png` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Asset/Shaders/LitShader_MRAOv1.shadergraph` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/InputSystem_Actions.inputactions` | Project settings (direct) |
| `Assets/MenuUIAssets/crimes SDF.asset` | MainMenu (direct), Project settings |
| `Assets/MenuUIAssets/Omission_Background.png` | MainMenu (direct), Project settings |
| `Assets/Scenes/FirstChapter/Blue clearance.mat` | FirstChapter (direct) |
| `Assets/Scenes/FirstChapter/Green clearance.mat` | FirstChapter (direct) |
| `Assets/Scenes/FirstChapter/Red clearance.mat` | FirstChapter (direct) |
| `Assets/Scenes/MainMenu.unity` | Project settings (direct) |
| `Assets/Scenes/Playground/LightingData.asset` | Playground (direct), SurvivalTest (direct) |
| `Assets/Scenes/PlaygroundSettings.lighting` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Scenes/Test-Level.unity` | Project settings (direct) |
| `Assets/Scenes/Test-Level/LightingData.asset` | Project settings, Test-Level (direct) |
| `Assets/Scenes/Testing/SampleScene.unity` | Project settings (direct) |
| `Assets/Scripts/Lights/EnvironmentLight/LightFlicker.cs` | FirstChapter (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Scripts/Lights/EnvironmentLight/TriggeredLight.cs` | FirstChapter (direct) |
| `Assets/Scripts/Lights/EnvironmentLight/TriggeredLightGroup.cs` | FirstChapter (direct) |
| `Assets/Scripts/Lights/PlayerLight/PlayerSpotlight.cs` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Scripts/MainMenu.cs` | MainMenu (direct), Project settings |
| `Assets/Scripts/PauseScreen.cs` | Project settings, Test-Level (direct) |
| `Assets/Scripts/Player/Health/PlayerHealth.cs` | FirstChapter (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Scripts/Player/Health/PlayerHealthDebug.cs` | SurvivalTest (direct) |
| `Assets/Scripts/Player/Stamina/PlayerStamina.cs` | FirstChapter (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Scripts/Player/Stamina/PlayerStaminaDebug.cs` | SurvivalTest (direct) |
| `Assets/Settings/DefaultVolumeProfile.asset` | Project settings |
| `Assets/Settings/Mobile_Renderer.asset` | Project settings |
| `Assets/Settings/Mobile_RPAsset.asset` | Project settings (direct) |
| `Assets/Settings/PC_Renderer.asset` | Project settings |
| `Assets/Settings/PC_RPAsset.asset` | Project settings (direct) |
| `Assets/Settings/SampleSceneProfile.asset` | Project settings, SampleScene (direct) |
| `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset` | Project settings (direct) |
| `Assets/Starter Assets/Runtime/Common/BasicRigidBodyPush.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/FirstPersonController/Scripts/FirstPersonController.cs` | Imported demo Playground |
| `Assets/Starter Assets/Runtime/InputSystem/StarterAssets.inputactions` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/InputSystem/StarterAssetsInputs.cs` | FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Runtime/Mobile/Scripts/TouchscreenInput.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/Mobile/Scripts/Utilities/MobileDisableAutoSwitchControls.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/Mobile/Scripts/VirtualInput.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/Mobile/UI/TouchScreenInputDefaultStyle.tss` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/Mobile/UI/TouchScreenInputPanelSetting.asset` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/Mobile/UI/TouchScreenInputUI.uxml` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Jump--InAir.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Jump--Jump.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Locomotion--Run_N.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Locomotion--Run_N_Land.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Locomotion--Walk_N.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Locomotion--Walk_N_Land.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/Stand--Idle.anim.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Animations/StarterAssetsThirdPerson.controller` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Materials/M_Armature_Arms.mat` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Materials/M_Armature_Body.mat` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Materials/M_Armature_Legs.mat` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Models/Armature.fbx` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_01.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_02.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_03.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_04.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_05.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_06.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_07.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_08.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_09.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Footstep_10.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Sfx/Player_Land.wav` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Arms_AlbedoTransparency.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Arms_MetallicSmoothness.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Arms_Normal.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Body_AlbedoTransparency.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Body_MetallicSmoothness.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Body_Normal.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Legs_AlbedoTransparency.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Legs_MetallicSmoothness.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Character/Textures/Armature_Legs_Normal.tif` | FirstChapter, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Runtime/ThirdPersonController/Scripts/ThirdPersonController.cs` | FirstChapter, Playground, Project settings, SurvivalTest (direct), Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/Blue_Mat.mat` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/Built-in_RP/BuiltInTriplanar_01_Mat.mat` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/GreyBlue_Mat.mat` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/GridBlue_01_Mat.mat` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/GridOrange_01_Mat.mat` | Imported demo Playground, Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Sample/Environment/Art/Materials/GridWhite_01_Mat.mat` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Box_350x250x200_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Box_350x250x300_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Ground_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Ramp_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Stairs_200x100x200_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Stairs_650_400_300_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Structure_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Tunnel_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Models/Wall_Mesh.fbx` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Skybox/SkyboxLiteWarm.mat` | FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Assets/Starter Assets/Sample/Environment/Art/Textures/Grid_01_BaseMap.png` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Textures/Grid_01_Emissive.png` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Textures/Grid_01_Normal.png` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Art/Textures/Grid_02_BaseMap.png` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/Environment/Shaders/Built-in_RP/Triplanar.shader` | Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Assets/Starter Assets/Sample/FirstPersonController/Playground/LightingData.asset` | Imported demo Playground (direct) |
| `Assets/Starter Assets/Sample/FirstPersonController/PlaygroundSettings.lighting` | Imported demo Playground (direct) |
| `Assets/TextMesh Pro/Fonts/LiberationSans.ttf` | Project settings, Resources (direct), Test-Level |
| `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat` | Resources (direct) |
| `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset` | Project settings, Resources (direct), Test-Level |
| `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat` | Resources (direct) |
| `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` | Project settings, Resources (direct), Test-Level (direct) |
| `Assets/TextMesh Pro/Resources/LineBreaking Following Characters.txt` | Resources (direct) |
| `Assets/TextMesh Pro/Resources/LineBreaking Leading Characters.txt` | Resources (direct) |
| `Assets/TextMesh Pro/Resources/Style Sheets/Default Style Sheet.asset` | Resources (direct) |
| `Assets/TextMesh Pro/Resources/TMP Settings.asset` | Resources (direct) |
| `Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile.shader` | Project settings, Resources (direct), Test-Level |
| `Assets/TextMesh Pro/Shaders/TMP_SDF.shader` | MainMenu, Project settings |

## Package assets referenced by project files

| Asset path | Referenced from |
| --- | --- |
| `Packages/com.unity.ai.inference/Editor/Visualizer/App UI Settings.asset` | Project settings (direct) |
| `Packages/com.unity.cinemachine/Presets/Noise/Handheld_normal_mild.asset` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.cinemachine/Runtime/Behaviours/CinemachineBrain.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.cinemachine/Runtime/Behaviours/CinemachineCamera.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.cinemachine/Runtime/Components/CinemachineBasicMultiChannelPerlin.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.cinemachine/Runtime/Components/CinemachineThirdPersonFollow.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.inputsystem/InputSystem/Editor/AssetImporter/InputActionImporter.cs` | FirstChapter, Imported demo Playground, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions` | FirstChapter, Imported demo Playground, MainMenu (direct), Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/PlayerInput.cs` | FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct) |
| `Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/UI/InputSystemUIInputModule.cs` | FirstChapter, Imported demo Playground, MainMenu (direct), Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/DynamicGI/DynamicGISkyOcclusion.urtshader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/ProbeVolumeCellDilation.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/ProbeVolumeSubdivide.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VirtualOffset/TraceVirtualOffset.urtshader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/VoxelizeScene.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeSamplingDebugMesh.fbx` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeDebug.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeFragmentationDebug.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeNumbersDisplayTex.png` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeOffsetDebug.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debug/ProbeVolumeSamplingDebug.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debugging/Runtime UI Resources/DebugWindowCommon.uss` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debugging/Runtime UI Resources/RuntimeDebugWindow.uss` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debugging/Runtime UI Resources/RuntimeDebugWindow.uxml` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Debugging/Runtime UI Resources/RuntimeDebugWindow_PanelSettings.asset` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeBlendStates.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumesOptions.cs` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeUploadData.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Lighting/ProbeVolume/ProbeVolumeUploadDataL2.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Environment/EnvironmentImportanceSamplingBuild.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Meshes/6FaceSkyboxMesh.mesh` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Meshes/SkyboxMesh.mesh` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Shaders/BlitCookie.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Shaders/BlitCubemap.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Shaders/BuildLightGrid.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/PathTracing/Shaders/SetAlphaChannel.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/DebugOccluder.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/DebugOcclusionTest.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferCopyKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceDataBufferUploadKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceOcclusionCullingKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceTransformUpdateKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/InstanceWindDataUpdateKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OccluderDepthPyramidKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/OcclusionCullingDebug.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/STP/StpPreTaa.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/STP/StpSetup.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/STP/StpTaa.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Common/GeometryPool/GeometryPoolKernels.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Common/Utilities/CopyBuffer.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/bit_histogram.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/block_reduce_part.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/block_scan.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/build_hlbvh.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/CopyPositions.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/restructure_bvh.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/UnifiedRayTracing/Compute/RadeonRays/kernels/scatter.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Volume/Volume.cs` | Project settings, SampleScene (direct) |
| `Packages/com.unity.render-pipelines.core/Runtime/Volume/VolumeProfile.cs` | Project settings, SampleScene |
| `Packages/com.unity.render-pipelines.core/Runtime/Vrs/Shaders/VrsTexture.compute` | Project settings |
| `Packages/com.unity.render-pipelines.core/Runtime/Vrs/Shaders/VrsVisualization.shader` | Project settings |
| `Packages/com.unity.render-pipelines.core/Shaders/CoreCopy.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Editor/AssetVersion.cs` | FirstChapter, Imported demo Playground, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.render-pipelines.universal/Editor/DefaultScene/UniversalProjectSettings.cs` | Project settings (direct) |
| `Packages/com.unity.render-pipelines.universal/Editor/Volume/DefaultVolumeProfile.asset` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Data/UniversalRenderPipelineAsset.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Decal/DBuffer/DBufferClear.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Decal.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Lit.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Mesh2D-Lit-Default.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/SimpleLit.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/SpriteMask-Default.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Materials/TerrainLit.mat` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Bloom.cs` | Project settings, SampleScene |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ChannelMixer.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ChromaticAberration.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorAdjustments.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorCurves.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ColorLookup.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/DepthOfField.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/FilmGrain.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/LensDistortion.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/LiftGammaGain.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/MotionBlur.cs` | Project settings, SampleScene |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/PaniniProjection.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ScreenSpaceLensFlare.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/ShadowsMidtonesHighlights.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/SplitToning.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Tonemapping.cs` | Project settings, SampleScene |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/Vignette.cs` | Project settings, SampleScene |
| `Packages/com.unity.render-pipelines.universal/Runtime/Overrides/WhiteBalance.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/OnTileUberPost.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/RendererFeatures/ScreenSpaceAmbientOcclusion.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalCameraData.cs` | FirstChapter, Imported demo Playground, MainMenu (direct), Playground, Project settings, SampleScene (direct), SurvivalTest, Test-Level |
| `Packages/com.unity.render-pipelines.universal/Runtime/UniversalAdditionalLightData.cs` | FirstChapter (direct), Imported demo Playground (direct), Imported demo TestDemoScene, MainMenu (direct), Playground (direct), Project settings, SampleScene (direct), SurvivalTest (direct), Test-Level (direct) |
| `Packages/com.unity.render-pipelines.universal/Runtime/UniversalRendererData.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Runtime/UniversalRenderPipelineGlobalSettings.cs` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Light2D.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Projected.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Geometry.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Shadow-Sprite.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Geometry.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/2D/Shadow2D-Unshadow-Sprite.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveMasked.shadergraph` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/CameraMotionVectors.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Debug/DebugReplacement.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Debug/HDRDebugView.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Debug/ProbeVolumeSamplingDebugPositionNormal.compute` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader` | FirstChapter, Imported demo Playground, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree7.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree8_PBRLit.shadergraph` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Nature/SpeedTree9_URP.shadergraph` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/Bloom.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/BokehDepthOfField.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/CameraMotionBlur.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/EdgeAdaptiveSpatialUpsampling.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/FinalPost.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/GaussianDepthOfField.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LensFlareDataDriven.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LensFlareScreenSpace.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LutBuilderHdr.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/LutBuilderLdr.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/PaniniProjection.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/ScalingSetup.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/StopNaN.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/TemporalAA.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/PostProcessing/UberPost.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Terrain/TerrainDetailLit.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Terrain/WavingGrass.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Terrain/WavingGrassBillboard.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/BlitHDROverlay.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/ClusterDeferred.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/CopyDepth.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlit.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/CoreBlitColorAndDepth.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/FallbackError.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/Sampling.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/ScreenSpaceAmbientOcclusion.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/StencilDeferred.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/Utils/StencilDitherMaskSeed.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/XR/XRMirrorView.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/XR/XRMotionVector.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Shaders/XR/XROcclusionMesh.shader` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BayerMatrix.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_0.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_1.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_10.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_11.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_12.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_13.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_14.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_15.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_16.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_17.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_18.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_19.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_2.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_20.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_21.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_22.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_23.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_24.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_25.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_26.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_27.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_28.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_29.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_3.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_30.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_31.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_4.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_5.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_6.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_7.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_8.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise16/L/LDR_LLL1_9.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_0.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_1.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_2.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_3.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_4.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_5.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise256/LDR_LLL1_6.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/BlueNoise64/L/LDR_LLL1_0.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/DebugFont.tga` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Large01.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Large02.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium01.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium02.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium03.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium04.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium05.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Medium06.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Thin01.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/FilmGrain/Thin02.png` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/SMAA/AreaTex.tga` | Project settings |
| `Packages/com.unity.render-pipelines.universal/Textures/SMAA/SearchTex.tga` | Project settings |
| `Packages/com.unity.shadergraph/Editor/Importers/ShaderGraphImporter.cs` | FirstChapter, Imported demo TestDemoScene, Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.shadergraph/Editor/ShaderGraphProjectSettings.cs` | Project settings (direct) |
| `Packages/com.unity.ugui/Runtime/TMP/TextMeshProUGUI.cs` | MainMenu (direct), Project settings, Test-Level (direct) |
| `Packages/com.unity.ugui/Runtime/TMP/TMP_FontAsset.cs` | MainMenu, Project settings, Resources (direct), Test-Level |
| `Packages/com.unity.ugui/Runtime/TMP/TMP_Settings.cs` | Resources (direct) |
| `Packages/com.unity.ugui/Runtime/TMP/TMP_StyleSheet.cs` | Resources (direct) |
| `Packages/com.unity.ugui/Runtime/UGUI/EventSystem/EventSystem.cs` | FirstChapter, Imported demo Playground, MainMenu (direct), Playground, Project settings, SurvivalTest, Test-Level |
| `Packages/com.unity.ugui/Runtime/UGUI/UI/Core/Button.cs` | MainMenu (direct), Project settings, Test-Level (direct) |
| `Packages/com.unity.ugui/Runtime/UGUI/UI/Core/GraphicRaycaster.cs` | MainMenu (direct), Project settings, Test-Level (direct) |
| `Packages/com.unity.ugui/Runtime/UGUI/UI/Core/Image.cs` | MainMenu (direct), Project settings, Test-Level (direct) |
| `Packages/com.unity.ugui/Runtime/UGUI/UI/Core/Layout/CanvasScaler.cs` | MainMenu (direct), Project settings, Test-Level (direct) |

## GUIDs without a matching file

These entries can include Unity built-ins and package references whose files were unavailable to the scan.

- `0000000000000000e000000000000000` (FirstChapter (direct), Imported demo Playground (direct), Imported demo TestDemoScene (direct), MainMenu (direct), Playground (direct), Project settings (direct), SampleScene (direct), SurvivalTest (direct), Test-Level (direct))
- `0000000000000000f000000000000000` (FirstChapter (direct), Imported demo Playground (direct), Imported demo TestDemoScene (direct), MainMenu (direct), Playground (direct), Project settings (direct), SampleScene (direct), SurvivalTest (direct), Test-Level (direct))
- `03cfc4915c15d504a9ed85ecc404e607` (Project settings)
- `0fd9ee276a1023e439cf7a9c393195fa` (Project settings)
- `24ec0e140fb444a44ab96ee80844e18e` (Project settings)
- `53a11f4ebaebf4049b3638ef78dc9664` (Project settings)
- `57d7c4c16e2765b47a4d2069b311bffe` (Project settings)
- `5a00a63fdd6bd2a45ab1f2d869305ffd` (Project settings)
- `60f3b30c03e6ba64d9a27dc9dba8f28d` (Project settings)
- `619e305f5165a9946b7f72464e44ca4a` (FirstChapter (direct), Imported demo Playground (direct), Playground (direct), Project settings, SurvivalTest (direct), Test-Level (direct))
- `74955a4b0b4243bc87231e8b59ed9140` (Project settings)
- `8f96cd657dc40064aa21efcc7e50a2e7` (Project settings)
- `b9a23f869c4fd45f19c5ada54dd82176` (Project settings)
- `c41005c129ba4d66911b75229fd70b45` (Resources (direct))
- `d3b2083e086810047ab04d540db8afbc` (FirstChapter, Playground, Project settings, SurvivalTest, Test-Level)
- `e5c6678ed2aaa91408dd3df699057aae` (Project settings)
