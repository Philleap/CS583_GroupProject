using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseScreen: MonoBehaviour
{
    public static bool GameIsPaused = false;
    private ThirdPersonController thirdPersonCamera;
    private GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        thirdPersonCamera = player.GetComponent<ThirdPersonController>();
    }

    private void Update()
    {
        if (Keyboard.current?.capsLockKey.wasPressedThisFrame == true && GameIsPaused == false)
        {
            Time.timeScale = 0f;
            thirdPersonCamera.LockCameraPosition = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GameIsPaused = true;
        }
        else if (Keyboard.current?.capsLockKey.wasPressedThisFrame == true && GameIsPaused == true)
        {
            thirdPersonCamera.LockCameraPosition = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
            GameIsPaused = false;
        }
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
