using UnityEngine;

public class EnemyAnimationEventRelay : MonoBehaviour
{
    [SerializeField] private EnemyAttack enemyAttack;

    private void Awake()
    {
        if (enemyAttack == null)
        {
            enemyAttack =
                GetComponentInParent<EnemyAttack>();
        }
    }

    public void ApplyAttackDamage()
    {
        if (enemyAttack != null)
        {
            enemyAttack.ApplyAttackDamage();
        }
    }

    // Dragon scream damage Animation Event.
    public void ApplyScreamDamage()
    {
        if (enemyAttack != null)
        {
            enemyAttack.ApplyScreamDamage();
        }
    }
}
