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

        [Tooltip("Optional firearm equipped when the scene starts.")]
        [SerializeField]
        private Firearm startingFirearm;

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

            _equippedFirearm = startingFirearm;
        }
        
        private void OnEnable()
        {
            if (_health != null)
            {
                _health.Died += HandlePlayerDeath;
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
        
        /// <summary>
        /// Equips a firearm when the player is currently unarmed.
        /// Returns whether the firearm was successfully equipped.
        /// </summary>
        public bool EquipWeapon(Firearm firearm)
        {
            if (!isActiveAndEnabled ||
                firearm == null ||
                !firearm.isActiveAndEnabled ||
                HasWeapon ||
                (_health != null && _health.IsDead))
            {
                return false;
            }

            _equippedFirearm = firearm;

            SetAiming(false);

            WeaponChanged?.Invoke(_equippedFirearm);

            Debug.Log($"Equipped weapon: {firearm.name}");

            return true;
        }
        
        /// <summary>
        /// Clears the equipped firearm and cancels any active reload.
        /// Returns the previously equipped firearm.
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