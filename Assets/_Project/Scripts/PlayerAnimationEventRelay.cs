using UnityEngine;

public class PlayerAnimationEventRelay : MonoBehaviour
{
    [SerializeField] private PlayerCombat playerCombat;

    private void Awake()
    {
        if (playerCombat == null)
        {
            playerCombat =
                GetComponentInParent<PlayerCombat>();
        }
    }

    public void ApplyAttackDamage()
    {
        if (playerCombat != null)
        {
            playerCombat.ApplyAttackDamage();
        }
    }
}

