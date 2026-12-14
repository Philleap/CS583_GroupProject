using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseScreen: MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject pauseMenuUI;
    private ThirdPersonController thirdPersonCamera;
    private PlayerInput playerInputs;
    private GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        thirdPersonCamera = player.GetComponent<ThirdPersonController>();
        playerInputs = player.GetComponent<PlayerInput>();
    }

    
    private void Update()
    {
        if (Keyboard.current?.capsLockKey.wasPressedThisFrame == true)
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
    void Pause()
    {
        Time.timeScale = 0f;
        thirdPersonCamera.LockCameraPosition = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pauseMenuUI.SetActive(true);
        playerInputs.DeactivateInput();
        GameIsPaused = true;
    }

    //Enable player interactions, unfreeze time in game, and lock cursor
    public void Resume()
    {
        thirdPersonCamera.LockCameraPosition = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
        playerInputs.ActivateInput();
        GameIsPaused = false;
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
}
