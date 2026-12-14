using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Displays the aiming reticle while the player is aiming.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerAimReticle : MonoBehaviour
    {
        [SerializeField]
        private GameObject aimReticle;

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
        /// Synchronizes this component with the new aiming state.
        /// </summary>
        /// <param name="isAiming">New aiming state.</param>
        private void HandleAimingChanged(bool isAiming)
        {
            if (aimReticle != null)
            {
                aimReticle.SetActive(isAiming);
            }
        }
    }
}