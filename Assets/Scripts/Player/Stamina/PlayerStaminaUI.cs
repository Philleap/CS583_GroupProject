using Omission.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Omission.UI
{
    public class PlayerStaminaUI : MonoBehaviour
    {
        [SerializeField]
        private Slider staminaBarSlider;
        private PlayerStamina stamina;
        private GameObject player;
        private bool hasStarted = false;

        //Initialize slider with initial stamina values
        private void Start()
        {
            hasStarted = true;

            if (staminaBarSlider == null)
            {
                Debug.LogWarning("Slider not assigned.");
                return;
            }
            if (stamina == null)
            {
                Debug.LogWarning("Failed to obtain PlayerStamina component.");
                return;
            }

            SyncStaminaBar();
        }

        

        private void OnEnable()
        {
            if (staminaBarSlider == null)
            {
                Debug.LogWarning("Slider not assigned.");
                return;
            }

            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Failed to find Player GameObject.");
                return;
            }

            stamina = player.GetComponent<PlayerStamina>();
            if (stamina == null)
            {
                Debug.LogWarning("Failed to obtain PlayerStamina component.");
                return;
            }

            stamina.StaminaChanged += ChangeStaminaBar;
            if (hasStarted == true)
            {
                SyncStaminaBar();
            }
            
        }

        private void OnDisable()
        {
            if (stamina == null)
            {
                return;
            }

            stamina.StaminaChanged -= ChangeStaminaBar;
        }

        //Initialize slider with values from PlayerStamina
        private void SyncStaminaBar()
        {
            staminaBarSlider.minValue = 0;
            staminaBarSlider.maxValue = stamina.MaxStamina;
            staminaBarSlider.value = stamina.CurrentStamina;
        }

        //Updates stamina bar to display current player stamina
        private void ChangeStaminaBar(float staminaCurrent, float staminaMax)
        {
            if (staminaBarSlider == null)
            {
                return;
            }
            staminaBarSlider.maxValue = staminaMax;
            staminaBarSlider.value = staminaCurrent;
        }
    }
}
