# Player combat

## Architecture

`PlayerCombat` owns equipment and input. `Weapons/Firearm` owns ammunition, cooldown, reload timing and hitscan damage. `Weapons/FirearmAudio` listens to its own firearm events. `Aiming/` contains camera switching, movement synchronization, reticle display and procedural alignment. `Animation/PlayerCombatAnimation` manages upper-body aiming, additive recoil and reload animation. `Debug/` contains Editor testing controls and a damageable test target.

## Controls and equipment

Hold RMB to aim, press LMB to fire once, and press R to reload (aiming is not required for reload). Combat input requires an equipped active firearm, a rendering camera, a locked cursor, positive time scale and a living player when health is present.

| PlayerCombat API | Contract |
| --- | --- |
| `EquippedFirearm`, `HasWeapon`, `IsAiming` | Read current equipment and aim state |
| `TryEquipWeaponPrefab(Firearm weaponPrefab)` | Instantiate a prefab asset at the socket; return success |
| `EquipWeapon(Firearm firearm)` | Attach an active, prepared scene instance; return success |
| `UnequipWeapon()` | Cancel reload, clear aiming, notify listeners, deactivate and detach the instance; return it or null |
| `WeaponChanged(Firearm)` | New equipped firearm, or null when unarmed |
| `AimingChanged(bool)` | Raised when aiming changes |

Only one weapon can be equipped. The optional starting prefab is instantiated in Start. Production leaves it empty. Unequipping does not itself destroy the instance; callers own its subsequent lifetime. There is no retained ownership or inventory implementation yet.

A pickup can call `TryEquipWeaponPrefab` and remove its world pickup only on success. Keep pickup colliders and prompts separate from the equipped prefab. For ammunition, call `EquippedFirearm.AddReserveAmmo(amount)` only when a firearm is present; consume the pickup only if the method succeeds.

## Firearm configuration

| Parameter | Default |
| --- | ---: |
| Damage | 25 |
| Range | 50 |
| Magazine capacity / starting magazine | 8 / 8 |
| Starting reserve | 16 |
| Fire cooldown | 0.35 s |
| Dry-fire cooldown | 0.25 s |
| Reload duration | 3 s |

Values are Inspector configurable. Read `Damage`, `Range`, `Muzzle`, `MagazineCapacity`, `CurrentMagazineAmmo`, `ReserveAmmo`, `FireCooldown`, `IsMagazineEmpty`, `ReloadDuration`, `IsReloading`, `CanReload` and `CanFire` for current state. `Fire(Ray, Transform)` accepts a camera ray and owner; `Reload()` and `CancelReload()` control timed reloads; `AddReserveAmmo(int)` returns success. Reload transfers available reserve ammunition on completion, not on start.

| Firearm event | Meaning |
| --- | --- |
| `AmmoChanged(int, int)` | Magazine and reserve values |
| `Fired` | Accepted shot, not necessarily a hit |
| `DryFired` | Accepted empty-magazine attempt |
| `ReloadStarted` | Reload accepted |
| `ReloadCompleted` | Reload finished |
| `ReloadCancelled` | Active reload cancelled |

HUD listeners should read initial values and rebind on WeaponChanged. Visual effects can subscribe to Fired and use Muzzle; do not infer a successful shot from mouse input. Fired occurs before hit processing and is not a hit-confirmation event.

## Targeting and presentation

The rendering camera supplies a center-viewport ray. `GetAimPoint(Ray, Transform, out bool, out RaycastHit)` resolves the intended point. A second ray from the muzzle checks the actual path, so nearby geometry can block a shot even when the reticle is on a distant target. Queries ignore triggers and owner hierarchy hits, use a reusable buffer and fall back to a complete query when saturated. Damage uses `Omission.Common.IDamageable`.

The Cinemachine follow and aim cameras control framing; both combat and alignment reference the actual MainCamera. Aim movement follows camera yaw. Procedural alignment corrects an upper-body bone after animation evaluation, with weight 0.9, maximum correction 45 degrees and muzzle local +Z forward. Debug rays are optional. Alignment is approximate, especially at close range, and is suspended during reload.

The project Animator uses Combat (override) and Recoil (additive) layers. The aiming blend tree uses AimPitch; recoil preserves the directional pose. Required parameters include IsAiming, AimPitch, Fire, FireAnimationSpeed, IsReloading and ReloadAnimationSpeed. Recoil and reload timing are driven by firearm configuration. Keep the project-owned additive recoil clip and do not modify original third-party animation assets.

Weapon audio uses separate firing/dry-fire and reload sources. Default volumes are 0.8, 0.5 and 0.5 respectively. Reload audio stops on completion or cancellation; longer reloads can outlast the clip. Muzzle flash and final HUD styling are teammate responsibilities.

## Testing and limitations

In SurvivalTest, enable PlayerCombatDebug explicitly: I instantiates a test weapon, U unequips and destroys it, O adds reserve ammunition (8 by default). These are Editor-only controls. FirearmTestTarget implements IDamageable for damage testing.

Verify armed/unarmed startup, duplicate equip rejection, damage, obstruction, reload cancellation, dry fire, recoil, death and repeated equipment cycles. Reticle is currently aim-only. Planned production controls T (flashlight), F (interaction), 1 (equip owned weapon), 2 (holster) are not implemented here. See [weapon prefab setup](../../../Prefabs/Weapons/README.md).
