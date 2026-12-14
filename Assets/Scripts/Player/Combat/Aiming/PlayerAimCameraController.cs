using Unity.Cinemachine;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Switches between normal and aiming camera perspectives
    /// in response to the player's combat state.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerAimCameraController : MonoBehaviour
    {
        [Header("Camera References")]

        [SerializeField]
        private CinemachineCamera followCamera;

        [SerializeField]
        private CinemachineCamera aimCamera;

        [Header("Camera Priorities")]

        [SerializeField]
        private int followPriority = 10;

        [SerializeField]
        private int inactiveAimPriority = 5;

        [SerializeField]
        private int activeAimPriority = 20;

        private PlayerCombat _combat;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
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
        /// Changes camera priorities to select the appropriate
        /// perspective. Cinemachine handles the transition.
        /// </summary>
        /// <param name="isAiming">New aiming state.</param>
        private void HandleAimingChanged(bool isAiming)
        {
            if (followCamera == null || aimCamera == null)
            {
                return;
            }

            followCamera.Priority = followPriority;

            aimCamera.Priority = isAiming
                ? activeAimPriority
                : inactiveAimPriority;
        }
    }
}