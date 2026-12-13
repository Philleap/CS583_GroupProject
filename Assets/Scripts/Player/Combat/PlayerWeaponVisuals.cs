using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Synchronizes the visible weapon model with the player's
    /// equipped firearm.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerWeaponVisuals : MonoBehaviour
    {
        [Header("Weapon References")]

        [Tooltip("Firearm associated with this weapon model.")]
        [SerializeField]
        private Firearm firearm;

        [Tooltip("Visual representation of the firearm.")]
        [SerializeField]
        private GameObject weaponModel;

        private PlayerCombat _combat;

        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
        }

        private void OnEnable()
        {
            _combat.WeaponChanged += HandleWeaponChanged;

            HandleWeaponChanged(_combat.EquippedFirearm);
        }

        private void Start()
        {
            // Synchronize again after all components have initialized.
            HandleWeaponChanged(_combat.EquippedFirearm);
        }

        private void OnDisable()
        {
            _combat.WeaponChanged -= HandleWeaponChanged;

            HandleWeaponChanged(null);
        }

        /// <summary>
        /// Shows the model only when its associated firearm
        /// is equipped by the player.
        /// </summary>
        private void HandleWeaponChanged(Firearm equippedFirearm)
        {
            if (weaponModel is null)
            {
                return;
            }

            bool shouldShow =
                firearm is not null &&
                equippedFirearm == firearm;

            weaponModel.SetActive(shouldShow);
        }
    }
}