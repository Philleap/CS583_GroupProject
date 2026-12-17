# Player system Editor tools

`PlayerSystemTools.cs` is Editor-only. The current setup targets the project player prefabs and Cinemachine 3.x.

| Menu under Omission > Player | Purpose |
| --- | --- |
| Setup Player System | Create missing player, camera rig and temporary UI; bind references |
| Setup Player System (Without UI) | Set up player and camera rig without creating temporary UI |
| Validate Player System | Check existing configuration without changing scene references |

Run in a normal active loaded scene, outside Play Mode and Prefab Mode. Resolve unrelated camera infrastructure before setup. Existing valid bindings are preserved; conflicting bindings are reported rather than silently overwritten. Setup supports Undo and rolls back its changes on failure. Running setup again should reuse existing objects. Without UI does not remove an existing UI.

Validation checks player components, camera tag and brain, camera and listener counts, internal target and socket, aim bone, cross-prefab bindings, optional prefab reticle, Animator layers/parameters/clips and handgun configuration. It reports the first failure; fix it and rerun. It is not a complete runtime or gameplay validator.

The setup tool also ensures PlayerInteractor is present on the player root, binds it to the rendering camera, and registers it in PlayerHealth's disableOnDeath array. Validation checks these requirements without modifying the scene. Existing valid configurations are preserved.

After setup, position the player, review Inspector overrides, save the scene and smoke-test movement, camera, equipment and combat. The production prefab starts unarmed. Debug controls can be enabled explicitly for development.

If Unity reports stale GameObjectInspector or TransformInspector references on entering Play Mode, restart the Editor; this resolved the observed incident. The exact cause was not established.

See [player prefab guide](../Prefabs/Player/README.md).
