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

        private void HandleAimingChanged(bool isAiming)
        {
            if (aimReticle != null)
            {
                aimReticle.SetActive(isAiming);
            }
        }
    }
}