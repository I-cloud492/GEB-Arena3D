using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image hpFill;
    [SerializeField] private TMP_Text hpText;

    private void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHP;
            UpdateHP(
                playerHealth.CurrentHealth,
                playerHealth.MaxHealth
            );
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHP;
        }
    }

    private void UpdateHP(float current, float max)
    {
        float ratio = max > 0f
            ? Mathf.Clamp01(current / max)
            : 0f;

        if (hpFill != null)
        {
            hpFill.fillAmount = ratio;
        }

        if (hpText != null)
        {
            hpText.text =
                $"HP {Mathf.CeilToInt(current)} / " +
                $"{Mathf.CeilToInt(max)}";
        }
    }
}
