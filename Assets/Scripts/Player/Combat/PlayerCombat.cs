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

        private void Update()
        {
            if (!CanUseCombat())
            {
                _isAiming = false;
                return;
            }

            Mouse mouse = Mouse.current;

            if (mouse == null)
            {
                _isAiming = false;
                return;
            }

            _isAiming = mouse.rightButton.isPressed;

            if (_isAiming &&
                mouse.leftButton.wasPressedThisFrame)
            {
                Fire();
            }
        }

        private void OnDisable()
        {
            _isAiming = false;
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
    }
}