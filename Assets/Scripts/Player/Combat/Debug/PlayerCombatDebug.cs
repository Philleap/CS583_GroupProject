using UnityEngine;
using UnityEngine.InputSystem;

namespace Omission.Player
{
    /// <summary>
    /// Editor-only utility for testing combat integration APIs.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerCombatDebug : MonoBehaviour
    {
#if UNITY_EDITOR
        [SerializeField]
        private Firearm testWeaponPrefab;

        [SerializeField, Min(1)]
        private int testAmmoAmount = 8;

        private PlayerCombat _combat;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
        }

        /// <summary>
        /// Handles editor shortcuts for equipping, removing and replenishing weapons.
        /// </summary>
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
            {
                return;
            }

            if (keyboard.uKey.wasPressedThisFrame)
            {
                Firearm previousWeapon =
                    _combat.UnequipWeapon();

                if (previousWeapon != null)
                {
                    Destroy(previousWeapon.gameObject);
                }
            }

            if (keyboard.iKey.wasPressedThisFrame)
            {
                bool equipped =
                    _combat.TryEquipWeaponPrefab(
                        testWeaponPrefab
                    );

                Debug.Log($"Equip result: {equipped}");
            }

            if (keyboard.oKey.wasPressedThisFrame &&
                _combat.HasWeapon)
            {
                _combat.EquippedFirearm.AddReserveAmmo(
                    testAmmoAmount
                );
            }
        }
#endif
    }
}