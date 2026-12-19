using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Animation")]
    [SerializeField]
    private EnemyAnimationController enemyAnimationController;

    [SerializeField] private float deathDisableDelay = 2f;

    private DragonDefense dragonDefense;

    // Enemy sound effects.
    private EnemyAudio enemyAudio;

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        if (enemyAnimationController == null)
        {
            enemyAnimationController =
                GetComponent<EnemyAnimationController>();
        }

        dragonDefense = GetComponent<DragonDefense>();

        // Get the existing EnemyAudio component.
        enemyAudio = GetComponent<EnemyAudio>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        // Dragon-specific defense check.
        if (dragonDefense != null &&
            dragonDefense.TryBlockDamage())
        {
            // Play the Dragon defense sound
            // only when incoming damage is blocked.
            enemyAudio?.PlayDefenseSFX();

            return;
        }

        currentHealth = Mathf.Max(
            currentHealth - damage,
            0f
        );

        Debug.Log(
            $"{gameObject.name} took {damage} damage. " +
            $"HP: {currentHealth}/{maxHealth}"
        );

        if (currentHealth <= 0f)
        {
            Die();
        }
        else
        {
            enemyAnimationController?.PlayGetHitAnimation();

            // Play the enemy hurt sound.
            enemyAudio?.PlayHurtSFX();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log($"{gameObject.name} defeated!");

        enemyAnimationController?.PlayDieAnimation();

        // Play the enemy death sound.
        enemyAudio?.PlayDeathSFX();

        StartCoroutine(DisableAfterDeath());
    }

    private IEnumerator DisableAfterDeath()
    {
        yield return new WaitForSeconds(deathDisableDelay);

        gameObject.SetActive(false);
    }
}
