using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHPBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Image hpFill;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Camera targetCamera;

    [Header("Display Settings")]
    [SerializeField] private bool useBillboard = true;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<EnemyHealth>();

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (enemyHealth == null)
            return;

        float current = enemyHealth.CurrentHealth;
        float max = enemyHealth.MaxHealth;

        float ratio = max > 0f
            ? Mathf.Clamp01(current / max)
            : 0f;

        if (hpFill != null)
            hpFill.fillAmount = ratio;

        if (hpText != null)
        {
            hpText.text =
                $"{Mathf.CeilToInt(current)} / " +
                $"{Mathf.CeilToInt(max)}";
        }

        // Face the camera only when Billboard is enabled.
        if (useBillboard && targetCamera != null)
        {
            transform.rotation =
                targetCamera.transform.rotation;
        }
    }
}
