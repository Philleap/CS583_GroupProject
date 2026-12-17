using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Adds reserve ammunition to the player's equipped firearm
    /// through the interaction system.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AmmoPickup : MonoBehaviour, Interactable
    {
        [Tooltip("Number of reserve rounds granted by this pickup.")]
        [SerializeField, Min(1)]
        private int ammoAmount = 8;

        private bool _collected;

        /// <summary>
        /// Returns the interaction prompt for this ammunition.
        /// </summary>
        public string GetPrompt(string keyName)
        {
            return $"Press {keyName} to pick up ammo (+{ammoAmount})";
        }

        /// <summary>
        /// Grants reserve ammunition and removes the pickup on success.
        /// </summary>
        public void Interact(GameObject interactor)
        {
            if (_collected ||
                interactor == null ||
                Time.timeScale <= 0f)
            {
                return;
            }

            PlayerHealth health =
                interactor.GetComponentInParent<PlayerHealth>();

            if (health != null && health.IsDead)
            {
                return;
            }

            PlayerCombat combat =
                interactor.GetComponentInParent<PlayerCombat>();

            if (combat == null || !combat.HasWeapon)
            {
                return;
            }

            if (!combat.EquippedFirearm.AddReserveAmmo(ammoAmount))
            {
                return;
            }

            _collected = true;
            Destroy(gameObject);
        }
    }
}