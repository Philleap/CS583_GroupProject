using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Allows the player to acquire and equip a firearm
    /// through the interaction system.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeaponPickup : MonoBehaviour, Interactable
    {
        [Tooltip("Firearm prefab equipped when this pickup is collected.")]
        [SerializeField]
        private Firearm weaponPrefab;

        [Tooltip("Weapon name displayed in the interaction prompt.")]
        [SerializeField]
        private string displayName = "Handgun";

        private bool _collected;

        /// <summary>
        /// Returns the interaction prompt for this weapon.
        /// </summary>
        public string GetPrompt(string keyName)
        {
            return $"Press {keyName} to pick up {displayName}";
        }

        /// <summary>
        /// Equips the weapon and removes the pickup on success.
        /// </summary>
        public void Interact(GameObject interactor)
        {
            if (_collected ||
                interactor == null ||
                weaponPrefab == null ||
                Time.timeScale <= 0f)
            {
                return;
            }

            PlayerCombat combat =
                interactor.GetComponentInParent<PlayerCombat>();

            if (combat == null ||
                !combat.TryEquipWeaponPrefab(weaponPrefab))
            {
                return;
            }

            _collected = true;
            Destroy(gameObject);
        }
    }
}