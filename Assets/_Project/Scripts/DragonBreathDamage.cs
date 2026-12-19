using UnityEngine;

public class DragonBreathDamage : MonoBehaviour
{
    [Header("Breath Damage")]
    [SerializeField] private float damage = 15f;

    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool hasDamagedPlayer;
    private bool breathActive;

    private void Awake()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponentInParent<EnemyHealth>();
        }
    }

    public void BeginBreath()
    {
        hasDamagedPlayer = false;
        breathActive = true;

        if (showDebugLogs)
        {
            Debug.Log("Dragon breath damage activated.", this);
        }
    }

    public void EndBreath()
    {
        breathActive = false;
    }

    private void OnParticleCollision(GameObject other)
    {
        if (!breathActive || hasDamagedPlayer)
            return;

        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null || playerHealth.IsDead)
            return;

        hasDamagedPlayer = true;

        playerHealth.TakeDamage(damage);

        if (showDebugLogs)
        {
            Debug.Log(
                $"Dragon breath hit Player! Damage: {damage}",
                this
            );
        }
    }

    private void OnDisable()
    {
        breathActive = false;
        hasDamagedPlayer = false;
    }
}

