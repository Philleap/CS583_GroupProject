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

        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
        }

        private void OnEnable()
        {
            _combat.AimingChanged += HandleAimingChanged;

            HandleAimingChanged(_combat.IsAiming);
        }

        private void OnDisable()
        {
            _combat.AimingChanged -= HandleAimingChanged;

            HandleAimingChanged(false);
        }

        /// <summary>
        /// Changes camera priorities to select the appropriate
        /// perspective. Cinemachine handles the transition.
        /// </summary>
        private void HandleAimingChanged(bool isAiming)
        {
            if (followCamera is null || aimCamera is null)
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