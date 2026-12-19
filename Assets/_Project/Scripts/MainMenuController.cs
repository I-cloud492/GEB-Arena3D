using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] private Camera titleCamera;
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private ThirdPersonCamera thirdPersonCamera;

    [Header("Player References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerCombat playerCombat;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private PlayerAnimationController playerAnimationController;
    [SerializeField] private Animator playerAnimator;

    [Header("UI References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject playerHUD;
    [SerializeField] private Canvas bossHUDCanvas;

    [Header("Enemy References")]
    [SerializeField] private GameObject enemiesRoot;

    //Camera transition settings.
    [Header("Camera Transition")]
    [SerializeField] private float transitionDuration = 1.8f;
    [SerializeField] private float transitionPivotHeight = 1.6f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool gameStarted;

    // Prevent repeated quit requests.
    private bool isQuitting;

    // Wait for the UI button sound before quitting.
    [SerializeField] private float buttonActionDelay = 0.2f;

    // Skip the title on restart.
    private static bool skipTitleOnNextLoad = false;

    // Reset the static flag when entering Play Mode.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRestartState()
    {
        skipTitleOnNextLoad = false;
    }

    private void Awake()
    {
        // Restore normal game time.
        Time.timeScale = 1f;

        // Skip the title when restarting.
        if (skipTitleOnNextLoad)
        {
            skipTitleOnNextLoad = false;
            gameStarted = true;

            mainMenuPanel.SetActive(false);

            EnterGameplayState();

            return;
        }

        // Disable gameplay before the first frame.
        EnterTitleState();
    }

    private void Start()
    {
        // Ensure the title cursor remains visible
        // after other components are initialized.
        if (!gameStarted)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Play title screen BGM.
            AudioManager.Instance?.PlayTitleBGM();
        }
        else
        {
            // Play field BGM when restarting.
            AudioManager.Instance?.PlayFieldBGM();
        }
    }


    private void EnterTitleState()
    {
        gameStarted = false;

        // Disable player controls.
        playerMovement.enabled = false;
        playerCombat.enabled = false;
        playerWeapon.enabled = false;
        playerAnimationController.enabled = false;

        // Keep the Animator active for the idle animation.
        playerAnimator.enabled = true;
        playerAnimator.SetBool("IsMoving", false);
        playerAnimator.SetBool("IsRunning", false);

        // Disable gameplay camera controls.
        thirdPersonCamera.enabled = false;
        gameplayCamera.enabled = false;

        // Enable the title camera.
        titleCamera.gameObject.SetActive(true);
        titleCamera.enabled = true;

        // Disable enemies during the title screen.
        enemiesRoot.SetActive(false);

        // Hide gameplay HUD.
        playerHUD.SetActive(false);
        bossHUDCanvas.enabled = false;

        // Show the main menu.
        mainMenuPanel.SetActive(true);

        // Enable the mouse cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (showDebugLogs)
        {
            Debug.Log("MAIN MENU - Title state");
        }
    }


    public void StartGame()
    {
        // Prevent repeated activation.
        if (gameStarted || isQuitting)
            return;

        gameStarted = true;

        // Play the UI button sound.
        AudioManager.Instance?.PlayButtonClick();

        // Hide the main menu.
        mainMenuPanel.SetActive(false);

        // Hide the cursor during transition.
        Cursor.visible = false;

        // Start the camera transition.
        StartCoroutine(CameraTransition());
    }


    // Smooth camera transition.
    private IEnumerator CameraTransition()
    {
        // Prepare the actual gameplay camera position.
        thirdPersonCamera.PrepareCameraPosition();

        Vector3 startPosition =
            titleCamera.transform.position;

        Quaternion startRotation =
            titleCamera.transform.rotation;

        Vector3 endPosition =
            gameplayCamera.transform.position;

        Quaternion endRotation =
            gameplayCamera.transform.rotation;

        float startFOV = titleCamera.fieldOfView;
        float endFOV = gameplayCamera.fieldOfView;

        // Use the player as the transition pivot.
        Vector3 pivot =
            playerMovement.transform.position +
            Vector3.up * transitionPivotHeight;

        Vector3 startOffset =
            startPosition - pivot;

        Vector3 endOffset =
            endPosition - pivot;

        float elapsedTime = 0f;

        float duration =
            Mathf.Max(0.01f, transitionDuration);

        if (showDebugLogs)
        {
            Debug.Log("CAMERA TRANSITION - Started");
        }

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsedTime / duration
            );

            // Smooth acceleration and deceleration.
            float smoothT = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            // Orbit around the player instead of
            // moving directly through the character.
            Vector3 currentOffset = Vector3.Slerp(
                startOffset,
                endOffset,
                smoothT
            );

            titleCamera.transform.position =
                pivot + currentOffset;

            // Keep the camera focused toward the player
            // while preserving the start and end rotations.
            Quaternion startLook =
                Quaternion.LookRotation(-startOffset);

            Quaternion endLook =
                Quaternion.LookRotation(-endOffset);

            Quaternion currentLook =
                Quaternion.LookRotation(-currentOffset);

            Quaternion startCorrection =
                Quaternion.Inverse(startLook) *
                startRotation;

            Quaternion endCorrection =
                Quaternion.Inverse(endLook) *
                endRotation;

            Quaternion currentCorrection =
                Quaternion.Slerp(
                    startCorrection,
                    endCorrection,
                    smoothT
                );

            titleCamera.transform.rotation =
                currentLook * currentCorrection;

            // Smoothly match the gameplay camera FOV.
            titleCamera.fieldOfView = Mathf.Lerp(
                startFOV,
                endFOV,
                smoothT
            );

            yield return null;
        }

        // Match the final gameplay camera transform.
        titleCamera.transform.position = endPosition;
        titleCamera.transform.rotation = endRotation;
        titleCamera.fieldOfView = endFOV;

        if (showDebugLogs)
        {
            Debug.Log("CAMERA TRANSITION - Completed");
        }

        // Enable gameplay after the transition.
        EnterGameplayState();

        // Play field BGM after the camera transition.
        AudioManager.Instance?.PlayFieldBGM();

    }

    //Activate gameplay after transition.
    private void EnterGameplayState()
    {
        // Switch to the gameplay camera.
        titleCamera.gameObject.SetActive(false);
        gameplayCamera.enabled = true;
        thirdPersonCamera.enabled = true;

        // Enable player controls.
        playerMovement.enabled = true;
        playerCombat.enabled = true;
        playerWeapon.enabled = true;
        playerAnimationController.enabled = true;

        // Enable enemies.
        enemiesRoot.SetActive(true);

        // Restore gameplay HUD.
        playerHUD.SetActive(true);
        bossHUDCanvas.enabled = true;

        // Lock the mouse cursor.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (showDebugLogs)
        {
            Debug.Log("GAME STARTED - Gameplay state");
        }
    }

    // Restart without the title screen.
    public static void RestartGameplay()
    {
        skipTitleOnNextLoad = true;

        Time.timeScale = 1f;

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }

    // Reload the scene and show the title.
    public static void ReturnToMainMenu()
    {
        skipTitleOnNextLoad = false;

        Time.timeScale = 1f;

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }


    public void QuitGame()
    {
        // Prevent repeated activation.
        if (isQuitting || gameStarted)
            return;

        isQuitting = true;

        // Play the UI button sound.
        AudioManager.Instance?.PlayButtonClick();

        StartCoroutine(QuitAfterButtonSound());
    }

    // Wait for the button sound before quitting.
    private IEnumerator QuitAfterButtonSound()
    {
        yield return new WaitForSecondsRealtime(
            buttonActionDelay
        );

        if (showDebugLogs)
        {
            Debug.Log("QUIT GAME");
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

}
