# Weapon prefabs

Handgun.prefab is the equipped weapon asset, not a world pickup. Its root contains Firearm and FirearmAudio; descendants contain the model, muzzle, WeaponAudio and ReloadAudio. All references should remain internal to the weapon prefab.

To create a compatible firearm, configure its model and grip offsets beneath the root, assign the muzzle, set damage/range/layers/ammunition/timing, and assign firing, reload and dry-fire clips. The root is attached to WeaponSocket at local position zero and identity rotation; preserve intended grip offsets in descendants. Muzzle +Z points out of the barrel, +Y up and +X right. Use separate audio sources for reload and firing/dry fire, with Play On Awake and Loop disabled.

The existing player animation set is handgun-specific. Additional weapons may require their own animation support; a compatible prefab alone does not guarantee correct grip or pose.

For pickup integration, pass the Firearm component of the prefab asset to PlayerCombat.TryEquipWeaponPrefab. Remove the world pickup only on success. Existing active instances can be attached using EquipWeapon, provided the caller has removed or disabled world-only physics and interaction behavior. UnequipWeapon returns a deactivated detached instance; retain it if ammunition must be preserved. Current debug unequip destroys it.

See [combat API and defaults](../../Scripts/Player/Combat/README.md).
