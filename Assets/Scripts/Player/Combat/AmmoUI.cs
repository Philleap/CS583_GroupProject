using Omission.Player;
using UnityEngine;
using TMPro;


namespace Omission.UI
{
    public class AmmoUI : MonoBehaviour
    {
        [Tooltip("Text field which will contain the ammunition currently in the magazine of the current weapon.")]
        [SerializeField]
        private TMP_Text currentAmmoText;

        [Tooltip("Text field which will contain the reserve ammunition of the current weapon.")]
        [SerializeField]
        private TMP_Text reserveAmmoText;

        [Tooltip("CanvasGroup to make the ammo UI appear and disappear when a weapon is equipped/unequipped.")]
        [SerializeField]
        private CanvasGroup canvasGroup;

        private Firearm currentWeapon;

        private PlayerCombat playerCombat;



        private void OnEnable()
        {
            if (canvasGroup == null)
            {
                Debug.LogWarning("Reference to CanvasGroup not set.");
                return;
            }
            SetUIVisibility(false);

            if (currentAmmoText == null || reserveAmmoText == null)
            {
                Debug.LogWarning("References to text are not set.");
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Cannot find Player object, failed to assign ammo UI.");
                return;
            }

            playerCombat = player.GetComponent<PlayerCombat>();
            if (playerCombat == null)
            {
                //Checks to see if PlayerCombat exists within the children of the Player if not on the Player directly
                playerCombat = player.GetComponentInChildren<PlayerCombat>();
                if (playerCombat == null)
                {
                    Debug.LogWarning("Cannot find PlayerCombat component.");
                    return;
                }
            }

            playerCombat.WeaponChanged += BindFirearm;
            BindFirearm(playerCombat.EquippedFirearm);
        }

        private void OnDisable()
        {
            if (currentWeapon != null)
            {
                currentWeapon.AmmoChanged -= OnAmmoChanged;
                currentWeapon = null;
            }

            if (playerCombat != null)
            {
                playerCombat.WeaponChanged -= BindFirearm;
                playerCombat = null;
            }

            if (canvasGroup != null)
            {
                SetUIVisibility(false);
            }
        }

        //Assigns the currently equipped weapon and updates the HUD, or unassigns an unequipped weapon
        private void BindFirearm(Firearm newWeapon)
        {
            if (currentWeapon != null)
            {
                currentWeapon.AmmoChanged -= OnAmmoChanged;
            }

            currentWeapon = newWeapon;
            if (currentWeapon != null)
            {
                currentWeapon.AmmoChanged += OnAmmoChanged;
                OnAmmoChanged(currentWeapon.CurrentMagazineAmmo, currentWeapon.ReserveAmmo);
            }

            SetUIVisibility(currentWeapon != null);
        }

        //Set the ammo UI to be visible or invisible; True = visible, false = invisible. HUD does not take clicks, so disables Raycasts and Interactibility
        private void SetUIVisibility(bool visibility)
        {
            if (visibility == true)
            {
                canvasGroup.alpha = 1f;
            }
            if (visibility == false)
            {
                canvasGroup.alpha = 0f;
            }
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        //Updates ammo UI to display current magazine and reserve bullets
        private void OnAmmoChanged(int newCurrentAmmo, int newReserveAmmo)
        {
            currentAmmoText.SetText("{0}", newCurrentAmmo);
            reserveAmmoText.SetText("{0}", newReserveAmmo);
        }
    }
}
