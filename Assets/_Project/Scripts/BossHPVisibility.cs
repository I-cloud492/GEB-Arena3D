using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class BossHPVisibility : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth bossHealth;
    [SerializeField] private EnemyFSM bossFSM;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool hasEnteredCombat;
    private bool isVisible;

    private void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        hasEnteredCombat = false;
        isVisible = false;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (bossHealth == null || bossFSM == null)
        {
            Debug.LogError(
                "BossHPVisibility: Missing boss references.",
                this
            );

            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (bossHealth == null || bossFSM == null)
        {
            SetVisible(false);
            return;
        }

        // Hide the UI after the boss is disabled.
        if (!bossHealth.gameObject.activeInHierarchy)
        {
            SetVisible(false);
            return;
        }

        // Keep the HP bar visible during the death animation.
        if (bossHealth.IsDead)
        {
            SetVisible(hasEnteredCombat);
            return;
        }

        // Detect the beginning of boss combat.
        if (!hasEnteredCombat)
        {
            EnemyFSM.EnemyState state =
                bossFSM.CurrentState;

            if (state == EnemyFSM.EnemyState.Chase ||
                state == EnemyFSM.EnemyState.Attack ||
                bossHealth.CurrentHealth < bossHealth.MaxHealth)
            {
                hasEnteredCombat = true;
            }
        }

        SetVisible(hasEnteredCombat);
    }

    private void SetVisible(bool visible)
    {
        if (isVisible == visible)
            return;

        isVisible = visible;

        canvasGroup.alpha = visible ? 1f : 0f;

        if (showDebugLogs)
        {
            Debug.Log(
                visible
                    ? "Boss HP UI displayed."
                    : "Boss HP UI hidden.",
                this
            );
        }
    }
}
