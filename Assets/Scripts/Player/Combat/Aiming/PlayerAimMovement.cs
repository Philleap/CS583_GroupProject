using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Connects the player's combat aiming state to
    /// the movement controller.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    [RequireComponent(typeof(PlayerMovementController))]
    public sealed class PlayerAimMovement : MonoBehaviour
    {
        private PlayerCombat _combat;

        private PlayerMovementController _controller;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
            _controller = GetComponent<PlayerMovementController>();
        }

        /// <summary>
        /// Restores active event subscriptions and component state.
        /// </summary>
        private void OnEnable()
        {
            _combat.AimingChanged += HandleAimingChanged;

            HandleAimingChanged(_combat.IsAiming);
        }

        /// <summary>
        /// Releases active subscriptions or resets component state.
        /// </summary>
        private void OnDisable()
        {
            _combat.AimingChanged -= HandleAimingChanged;

            HandleAimingChanged(false);
        }

        /// <summary>
        /// Synchronizes movement behavior with combat aiming state.
        /// </summary>
        /// <param name="isAiming">New aiming state.</param>
        private void HandleAimingChanged(bool isAiming)
        {
            _controller.IsAiming = isAiming;
        }
    }
}