using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Settings")]
    [SerializeField] private float showDelay = 1.5f;

    // UI button sound delay.
    [SerializeField] private float buttonActionDelay = 0.2f;

    private bool isGameOver;

    // Prevent repeated scene transitions.
    private bool isTransitioning;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDied += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HandlePlayerDeath;
    }

    private void Update()
    {
        if (!isGameOver)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartScene();
        }
    }

    private void HandlePlayerDeath()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        StartCoroutine(ShowGameOverAfterDelay());
    }

    private IEnumerator ShowGameOverAfterDelay()
    {
        yield return new WaitForSeconds(showDelay);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Play game over BGM.
        AudioManager.Instance?.PlayGameOverBGM();

        //Pause the game.
        Time.timeScale = 0f;

        //Enable the mouse cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Allow UI Button access.
    public void RestartScene()
    {
        // Prevent repeated scene transitions.
        if (isTransitioning)
            return;

        isTransitioning = true;

        // Play the UI button sound.
        AudioManager.Instance?.PlayButtonClick();

        StartCoroutine(RestartAfterButtonSound());
    }

    // Return to the title screen.
    public void LoadMainMenu()
    {
        // Prevent repeated scene transitions.
        if (isTransitioning)
            return;

        isTransitioning = true;

        // Play the UI button sound.
        AudioManager.Instance?.PlayButtonClick();

        StartCoroutine(MainMenuAfterButtonSound());
    }

    // Wait for the button sound before restarting.
    private IEnumerator RestartAfterButtonSound()
    {
        yield return new WaitForSecondsRealtime(
            buttonActionDelay
        );

        // Restart without the title screen.
        MainMenuController.RestartGameplay();
    }

    // Wait for the button sound before returning.
    private IEnumerator MainMenuAfterButtonSound()
    {
        yield return new WaitForSecondsRealtime(
            buttonActionDelay
        );

        MainMenuController.ReturnToMainMenu();
    }
}
