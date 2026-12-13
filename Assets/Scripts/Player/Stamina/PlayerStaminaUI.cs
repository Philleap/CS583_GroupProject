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

        //Initialize slider with initial stamina values
        void Start()
        {
            staminaBarSlider.minValue = 0;
            staminaBarSlider.maxValue = stamina.MaxStamina;
            staminaBarSlider.value = stamina.CurrentStamina;
        }

        private void OnEnable()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Error: Failed to find Player GameObject.");
                return;
            }

            stamina = player.GetComponent<PlayerStamina>();
            if (stamina == null)
            {
                Debug.LogWarning("Error: Failed to obtain PlayerStamina Component.");
                return;
            }

            stamina.StaminaChanged += ChangeStaminaBar;
        }

        private void OnDisable()
        {
            if (stamina == null)
            {
                return;
            }

            stamina.StaminaChanged -= ChangeStaminaBar;
        }

        //Updates stamina bar to display current player stamina
        private void ChangeStaminaBar(float staminaCurrent, float staminaMax)
        {
            staminaBarSlider.maxValue = staminaMax;
            staminaBarSlider.value = staminaCurrent;
        }
    }
}
