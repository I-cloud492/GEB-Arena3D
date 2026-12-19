using UnityEngine;

public class BossArenaController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject fogWall;
    [SerializeField] private EnemyHealth bossHealth;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool battleStarted;
    private bool battleCleared;

    private void Start()
    {
        battleStarted = false;
        battleCleared = false;

        // Keep the boss arena entrance open initially.
        if (fogWall != null)
        {
            fogWall.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Prevent repeated activation.
        if (battleStarted || battleCleared)
            return;

        // Check required references.
        if (player == null ||
            fogWall == null ||
            bossHealth == null)
            return;

        // Only the player can start the boss battle.
        if (other.transform != player &&
            !other.transform.IsChildOf(player))
            return;

        // Do not start the battle if the boss is dead.
        if (bossHealth.IsDead)
            return;

        StartBattle();
    }

    private void Update()
    {
        // Check the boss's existing death state.
        if (!battleStarted || battleCleared)
            return;

        if (bossHealth != null && bossHealth.IsDead)
        {
            ClearBattle();
        }
    }

    private void StartBattle()
    {
        battleStarted = true;

        // Close the boss arena entrance.
        fogWall.SetActive(true);

        // Play boss battle BGM.
        AudioManager.Instance?.PlayBossBGM();

        if (showDebugLogs)
        {
            Debug.Log("Boss battle started!");
        }
    }

    private void ClearBattle()
    {
        battleStarted = false;
        battleCleared = true;

        // Reopen the boss arena entrance.
        fogWall.SetActive(false);

        if (showDebugLogs)
        {
            Debug.Log("Boss battle cleared!");
        }
    }
}
