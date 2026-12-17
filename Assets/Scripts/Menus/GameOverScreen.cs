using UnityEngine;
using Omission.Player;
using UnityEngine.SceneManagement;
public class GameOverScreen : MonoBehaviour
{
    [SerializeField]
    private GameObject gameOverMenu;
    [SerializeField]
    private Behaviour[] disabledGameplayInputs;
    private PlayerHealth playerHealth;
    private PauseScreen pauseScreen;
    private bool isLoading = false;


    private void Start()
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            DisplayGameOver();
        }
    }

    private void OnEnable()
    {
        if(gameOverMenu == null)
        {
            Debug.LogWarning($"{name}: Failed to find Game Over Menu object.");
            return;
        }
        gameOverMenu.SetActive(false);

        pauseScreen = FindAnyObjectByType<PauseScreen>();
        if(pauseScreen == null)
        {
            Debug.LogWarning($"{name}: Failed to find PauseScreen. Pause screen will not close on death.");
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning($"{name}: Failed to find Player object.");
            return;
        }

        playerHealth = player.GetComponent<PlayerHealth>();
        if(playerHealth == null)
        {
            Debug.LogWarning($"{name}: Failed to find PlayerHealth component.");
            return;
        }

        playerHealth.Died += DisplayGameOver;
    }


    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= DisplayGameOver;
            playerHealth = null;
        }
        if (pauseScreen != null)
        {
            pauseScreen = null;
        }
    }

    //Displays the game over screen
    private void DisplayGameOver()
    {
        if (VictoryScreen.IsShown == true)
        {
            return;
        }

        if (pauseScreen != null && PauseScreen.GameIsPaused)
        {
            pauseScreen.Resume();
        }

        if (disabledGameplayInputs != null)
        {
            foreach (Behaviour component in disabledGameplayInputs)
            {
                if (component != null)
                {
                    component.enabled = false;
                }
            }
        }

        gameOverMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    //Restart the current scene
    public void Restart()
    {
        //Ensure the player cannot make multiple requests by rapidly clicking the button
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //Send player back to the main menu
    public void ReturnToMainMenu()
    {
        if (isLoading)
        {
            return;
        }

        isLoading = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
