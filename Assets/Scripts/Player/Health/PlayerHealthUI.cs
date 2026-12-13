using Omission.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Omission.UI
{
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField]
        private Slider healthBarSlider;
        private PlayerHealth health;
        private GameObject player;

        //Initialize slider with initial health values
        void Start()
        {
            healthBarSlider.minValue = 0;
            healthBarSlider.maxValue = health.MaxHealth;
            healthBarSlider.value = health.CurrentHealth;
        }

        private void OnEnable()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Error: Failed to find Player GameObject.");
                return;
            }

            health = player.GetComponent<PlayerHealth>();
            if(health == null)
            {
                Debug.LogWarning("Error: Failed to obtain PlayerHealth Component.");
                return;
            }

            health.HealthChanged += ChangeHealthBar;
        }

        private void OnDisable()
        {
            if (health == null)
            {
                return;
            }

            health.HealthChanged -= ChangeHealthBar;
        }

        //Updates health bar to display current player health
        private void ChangeHealthBar(float healthCurrent, float healthMax)
        {
            healthBarSlider.maxValue = healthMax;
            healthBarSlider.value = healthCurrent;
        }
    }
}
