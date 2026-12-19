using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemyHealth bossHealth;
    [SerializeField] private GameObject victoryPanel;

    [Header("Settings")]
    [SerializeField] private float showDelay = 2f;

    // UI button sound delay.
    [SerializeField] private float buttonActionDelay = 0.2f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool victoryPending;
    private bool isVictory;

    // Prevent repeated scene transitions.
    private bool isTransitioning;

    private void Awake()
    {
        // Hide the victory panel initially.
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // Prevent repeated victory detection.
        if (victoryPending || isVictory)
            return;

        // Check required references.
        if (playerHealth == null ||
            bossHealth == null ||
            victoryPanel == null)
            return;

        // Game Over takes priority.
        if (playerHealth.IsDead)
            return;

        // Detect the boss's death.
        if (bossHealth.IsDead)
        {
            victoryPending = true;

            StartCoroutine(ShowVictoryAfterDelay());
        }
    }

    private IEnumerator ShowVictoryAfterDelay()
    {
        // Wait for the boss death animation.
        yield return new WaitForSeconds(showDelay);

        // Cancel victory if the player has died.
        if (playerHealth.IsDead)
        {
            victoryPending = false;
            yield break;
        }

        ShowVictory();
    }

    private void ShowVictory()
    {
        isVictory = true;
        victoryPending = false;

        // Display the victory screen.
        victoryPanel.SetActive(true);

        // Play victory BGM.
        AudioManager.Instance?.PlayVictoryBGM();

        // Pause the game.
        Time.timeScale = 0f;

        // Enable the mouse cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (showDebugLogs)
        {
            Debug.Log("VICTORY - Dragon defeated!");
        }
    }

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

        // Return to the title screen.
        MainMenuController.ReturnToMainMenu();
    }
}
