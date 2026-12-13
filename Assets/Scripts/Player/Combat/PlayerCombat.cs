using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Omission.Player
{
    /// <summary>
    /// Manages the player's equipped firearm and combat input.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerCombat : MonoBehaviour
    {
        /// <summary>
        /// Raised whenever the equipped firearm changes.
        /// A null argument indicates that the player is unarmed.
        /// </summary>
        public event Action<Firearm> WeaponChanged;

        /// <summary>
        /// Raised whenever the player's aiming state changes.
        /// </summary>
        public event Action<bool> AimingChanged;
        
        [Header("Combat")]

        [Tooltip("Camera used to determine the aiming direction.")]
        [SerializeField]
        private Camera aimCamera;

        [Header("Equipment")]

        [Tooltip("Attachment point for equipped weapons.")]
        [SerializeField]
        private Transform weaponSocket;

        [Tooltip("Optional weapon prefab instantiated at startup.")]
        [SerializeField]
        private Firearm startingWeaponPrefab;

        private PlayerHealth _health;
        private Firearm _equippedFirearm;
        private bool _isAiming;

        public Firearm EquippedFirearm => _equippedFirearm;

        public bool HasWeapon => _equippedFirearm != null;

        public bool IsAiming => _isAiming;

        private void Awake()
        {
            _health = GetComponent<PlayerHealth>();

            if (aimCamera == null)
            {
                aimCamera = Camera.main;
            }
        }
        
        private void OnEnable()
        {
            if (_health != null)
            {
                _health.Died += HandlePlayerDeath;
            }
        }
        
        private void Start()
        {
            if (startingWeaponPrefab != null &&
                !TryEquipWeaponPrefab(startingWeaponPrefab))
            {
                Debug.LogWarning(
                    "Failed to equip starting weapon.",
                    this
                );
            }
        }

        private void Update()
        {
            if (_health is not null && _health.IsDead)
            {
                SetAiming(false);

                if (HasWeapon)
                {
                    _equippedFirearm.CancelReload();
                }

                return;
            }

            if (!CanUseCombat())
            {
                SetAiming(false);
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            // Reloading does not require the player to aim.
            if (keyboard != null &&
                keyboard.rKey.wasPressedThisFrame)
            {
                _equippedFirearm.Reload();
            }

            if (mouse == null)
            {
                SetAiming(false);
                return;
            }

            SetAiming(mouse.rightButton.isPressed);

            if (_isAiming &&
                mouse.leftButton.wasPressedThisFrame)
            {
                Fire();
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.Died -= HandlePlayerDeath;
            }
            
            SetAiming(false);

            if (HasWeapon)
            {
                _equippedFirearm.CancelReload();
            }
        }
        
        private bool CanEquipWeapon()
        {
            return isActiveAndEnabled &&
                   weaponSocket != null &&
                   !HasWeapon &&
                   (_health == null || !_health.IsDead);
        }
        
        /// <summary>
        /// Attaches an existing firearm instance to the player.
        /// The caller is responsible for preparing the instance
        /// for equipped use.
        /// </summary>
        public bool EquipWeapon(Firearm firearm)
        {
            if (!CanEquipWeapon() ||
                firearm == null ||
                !firearm.gameObject.scene.IsValid() ||
                !firearm.isActiveAndEnabled)
            {
                return false;
            }

            firearm.transform.SetParent(weaponSocket, false);
            firearm.transform.localPosition = Vector3.zero;
            firearm.transform.localRotation = Quaternion.identity;

            _equippedFirearm = firearm;

            SetAiming(false);

            WeaponChanged?.Invoke(_equippedFirearm);

            Debug.Log($"Equipped weapon: {firearm.name}");

            return true;
        }
        
        /// <summary>
        /// Instantiates and equips a weapon prefab.
        /// Returns false if the player cannot equip a weapon.
        /// </summary>
        public bool TryEquipWeaponPrefab(Firearm weaponPrefab)
        {
            if (!CanEquipWeapon() ||
                weaponPrefab == null ||
                weaponPrefab.gameObject.scene.IsValid())
            {
                return false;
            }

            Firearm instance = Instantiate(
                weaponPrefab,
                weaponSocket,
                false
            );

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;

            if (!EquipWeapon(instance))
            {
                Destroy(instance.gameObject);
                return false;
            }

            return true;
        }
        
        /// <summary>
        /// Unequips and deactivates the current firearm.
        /// The caller receives the instance and is responsible
        /// for storing, destroying, or reactivating it.
        /// </summary>
        public Firearm UnequipWeapon()
        {
            if (!HasWeapon)
            {
                return null;
            }

            Firearm previousFirearm = _equippedFirearm;

            previousFirearm.CancelReload();

            _equippedFirearm = null;

            SetAiming(false);

            WeaponChanged?.Invoke(null);

            previousFirearm.gameObject.SetActive(false);
            previousFirearm.transform.SetParent(null, true);

            Debug.Log("Weapon unequipped.");

            return previousFirearm;
        }

        /// <summary>
        /// Determines whether combat input is currently allowed.
        /// </summary>
        private bool CanUseCombat()
        {
            return HasWeapon &&
                   _equippedFirearm.isActiveAndEnabled &&
                   aimCamera is not null &&
                   (_health is null || !_health.IsDead) &&
                   Time.timeScale > 0f &&
                   Cursor.lockState == CursorLockMode.Locked;
        }

        /// <summary>
        /// Fires the equipped weapon toward the center
        /// of the gameplay camera.
        /// </summary>
        private void Fire()
        {
            Ray ray = aimCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            _equippedFirearm.Fire(ray, transform);
        }
        
        private void HandlePlayerDeath()
        {
            SetAiming(false);

            if (HasWeapon)
            {
                _equippedFirearm.CancelReload();
            }
        }
        
        private void SetAiming(bool isAiming)
        {
            if (_isAiming == isAiming)
            {
                return;
            }

            _isAiming = isAiming;

            AimingChanged?.Invoke(_isAiming);
        }
    }
}