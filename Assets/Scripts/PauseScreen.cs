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
