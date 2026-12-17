using Omission.Player;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class VictoryScreen : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryMenu;

    [SerializeField]
    private Behaviour[] disabledGameplayInputs;

    private PlayerInput playerInput;

    private PlayerHealth playerHealth;

    private PlayerInteractor playerInteractor;

    private PlayerMovementController playerMovementController;

    private PauseScreen pauseScreen;

    private bool isLoading = false;

    public static bool IsShown { get; private set; }

    private void Awake()
    {
        IsShown = false;
        Time.timeScale = 1f;

        if (victoryMenu == null)
        {
            Debug.LogWarning($"{name}: Failed to find victory menu screen.");
            return;
        }
        victoryMenu.SetActive(false);

        pauseScreen = FindAnyObjectByType<PauseScreen>();
        if (pauseScreen == null)
        {
            Debug.LogWarning($"{name}: Failed to find pause screen object. Pause menu will not be closed on victory.");
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning($"{name}: Failed to find Player object.");
            return;
        }

        playerInput = player.GetComponent<PlayerInput>();
        playerHealth = player.GetComponent<PlayerHealth>();
        playerMovementController = player.GetComponent<PlayerMovementController>();
        playerInteractor = player.GetComponentInChildren<PlayerInteractor>();
        if (playerInput == null || playerHealth == null || playerMovementController == null || playerInteractor == null)
        {
            Debug.LogWarning($"{name}: One or more player components missing. Victory Screen may not behave as intended.");
        }
    }

    //For testing purposes; uncomment and press the left Ctrl key to activate the victory screen manually.
    //private void Update()
    //{
    //    if (Keyboard.current?.leftCtrlKey.wasPressedThisFrame == true)
    //    {
    //        ShowVictory();
    //    }
    //}

    //Show victory screen while freezing game and halting player inputs
    public void ShowVictory()
    {
        if(IsShown == true || isLoading == true)
        {
            return;
        }

        if (playerHealth != null && playerHealth.IsDead)
        {
            return;
        }

        if(victoryMenu == null)
        {
            Debug.LogWarning($"{name}: Victory menu screen missing.");
            return;
        }

        IsShown = true;

        if (pauseScreen != null && PauseScreen.GameIsPaused)
        {
            pauseScreen.Resume();
        }

        if (playerMovementController != null)
        {
            playerMovementController.LockCameraPosition = true;
        }

        if (playerInput != null)
        {
            playerInput.DeactivateInput();
        }

        if(disabledGameplayInputs != null)
        {
            foreach (Behaviour component in disabledGameplayInputs)
            {
                if (component != null)
                {
                    component.enabled = false;
                }
            }
        }

        if (playerInteractor != null)
        {
            playerInteractor.enabled = false;
        }

        victoryMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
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

    private void OnDestroy()
    {
        IsShown = false;
        Time.timeScale = 1f;
    }
}
