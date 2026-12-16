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
        private bool hasStarted = false;

        //Initialize slider with initial health values
        private void Start()
        {
            hasStarted = true;

            if (healthBarSlider == null)
            {
                Debug.LogWarning("Slider not assigned.");
                return;
            }
            if (health == null)
            {
                Debug.LogWarning("Failed to obtain PlayerHealth component.");
                return;
            }

            SyncHealthBar();
        }

        private void OnEnable()
        {
            if (healthBarSlider == null)
            {
                Debug.LogWarning("Slider not assigned");
                return;
            }

            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("Failed to find Player GameObject.");
                return;
            }

            health = player.GetComponent<PlayerHealth>();
            if(health == null)
            {
                Debug.LogWarning("Failed to obtain PlayerHealth component.");
                return;
            }
            
            health.HealthChanged += ChangeHealthBar;
            if (hasStarted == true)
            {
                SyncHealthBar();
            }
            
        }

        private void OnDisable()
        {
            if (health == null)
            {
                return;
            }

            health.HealthChanged -= ChangeHealthBar;
        }

        //Initialize slider with values from PlayerHealth
        private void SyncHealthBar()
        {
            healthBarSlider.minValue = 0;
            healthBarSlider.maxValue = health.MaxHealth;
            healthBarSlider.value = health.CurrentHealth;
        }

        //Updates health bar to display current player health
        private void ChangeHealthBar(float healthCurrent, float healthMax)
        {
            if (healthBarSlider == null)
            {
                return;
            }
            healthBarSlider.maxValue = healthMax;
            healthBarSlider.value = healthCurrent;
        }
    }
}
