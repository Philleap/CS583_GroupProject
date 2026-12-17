using Omission.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseScreen: MonoBehaviour
{
    public static bool GameIsPaused = false;
    [SerializeField]
    private GameObject pauseMenuUI;
    [SerializeField]
    private Key pauseKey = Key.Escape;
    private PlayerMovementController movementController;
    private PlayerInput playerInputs;
    private PlayerHealth playerHealth;
    [SerializeField]
    private Behaviour[] gameplayInputs;
    private bool[] gameplayInputsEnabled;
    private bool referencesReady = false;


    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Failed to find player object.");
            return;
        }
        movementController = player.GetComponent<PlayerMovementController>();
        playerInputs = player.GetComponent<PlayerInput>();
        playerHealth = player.GetComponent<PlayerHealth>();

        //Ensure all required components exist and have been assigned
        if (movementController == null)
        {
            Debug.LogWarning("Failed to assign PlayerMovementController component.");
            return;
        }
        if (playerInputs == null)
        {
            Debug.LogWarning("Failed to assign PlayerInput component.");
            return;
        }
        if (playerHealth == null)
        {
            Debug.LogWarning("Failed to assign PlayerHealth component.");
            return;
        }
        if (pauseMenuUI == null)
        {
            Debug.LogWarning("Pause menu UI not assigned; cannot find reference.");
            return;
        }


        if (gameplayInputs != null)
        {
            gameplayInputsEnabled = new bool[gameplayInputs.Length];
        }

        referencesReady = true;
    }

    
    private void Update()
    {
        if (pauseKey != Key.None && Keyboard.current != null && Keyboard.current[pauseKey].wasPressedThisFrame)
        {
            if (GameIsPaused == false)
            {
                Pause();
            }
            else
            {
                Resume();
            }
        }
    }

    //Disable player interactions, freeze time in game, and unlock cursor
    public void Pause()
    {
        if (GameIsPaused == true)
        {
            return;
        }
        if(referencesReady == false)
        {
            Debug.LogWarning("One or more references are currently missing; failed to pause game.");
            return;
        }
        if (playerHealth.IsDead == true || VictoryScreen.IsShown == true)
        {
            return;
        }

        movementController.LockCameraPosition = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pauseMenuUI.SetActive(true);
        playerInputs.DeactivateInput();

        //Prevent any inputs directly read from keyboard and mouse
        if (gameplayInputs != null)
        {
            for(int i = 0; i < gameplayInputs.Length; i++)
            {
                if (gameplayInputs[i] != null)
                {
                    gameplayInputsEnabled[i] = gameplayInputs[i].enabled;
                    gameplayInputs[i].enabled = false;
                }
            }
        }

        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    //Enable player interactions, unfreeze time in game, and lock cursor
    public void Resume()
    {
        if (referencesReady == false)
        {
            Debug.LogWarning("One or more references currently missing; failed to resume game.");
            return;
        }
        if (GameIsPaused == false)
        {
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
        GameIsPaused = false;

        if (playerHealth.IsDead)
        {
            Debug.Log("Player is dead; controls will remain locked.");
            return;
        }

        movementController.LockCameraPosition = false;
        playerInputs.ActivateInput();

        
        if(gameplayInputs != null)
        {
            for (int i = 0; i < gameplayInputs.Length; i++)
            {
                if (gameplayInputs[i] != null)
                {
                    gameplayInputs[i].enabled = gameplayInputsEnabled[i];
                }
            }
        }
    }

   //Returns to main menu scene
    public void QuitLevel()
    {
        if(GameIsPaused == true)
        {
            GameIsPaused = false;
            Time.timeScale = 1f;
        }
        SceneManager.LoadSceneAsync("MainMenu");
    }

    //When PauseScreen is destroyed, resume normal state
    private void OnDestroy()
    {
        GameIsPaused = false;
        Time.timeScale = 1f;
    }
}
