using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(PlayerWeapon))]
public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Target Detection")]
    [SerializeField] private LayerMask enemyLayer;

    [Header("Debug")]
    [SerializeField] private bool showAttackLogs = true;

    [SerializeField] private PlayerAnimationController playerAnimationController;


    private PlayerWeapon playerWeapon;
    private InputAction attackAction;
    private PlayerHealth playerHealth;

    // Player sound effects.
    private PlayerAudio playerAudio;

    private float nextAttackTime;

    private WeaponData pendingAttackWeapon;
    private bool attackPending;

    private void Awake()
    {
        playerWeapon = GetComponent<PlayerWeapon>();
        playerHealth = GetComponent<PlayerHealth>();

        // Get the player audio component.
        playerAudio = GetComponent<PlayerAudio>();

        if (playerWeapon == null || inputActions == null)
        {
            Debug.LogError(
                "PlayerCombat: Required reference is missing."
            );

            enabled = false;
            return;
        }

        attackAction =
            inputActions.FindAction("Player/Attack");

        if (attackAction == null)
        {
            Debug.LogError(
                "PlayerCombat: Player/Attack action not found."
            );

            enabled = false;
        }

        if (playerAnimationController == null)
        {
            playerAnimationController =
                GetComponent<PlayerAnimationController>();
        }

    }

    private void OnEnable()
    {
        attackAction?.Enable();
    }

    private void OnDisable()
    {
        attackAction?.Disable();
    }

    private void Update()
    {
        if (attackAction == null)
            return;

        if (attackAction.WasPressedThisFrame())
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        WeaponData weapon = playerWeapon.CurrentWeapon;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (weapon == null)
        {
            Debug.LogWarning(
                "PlayerCombat: No weapon equipped."
            );

            return;
        }

        if (Time.time < nextAttackTime)
        {
            if (showAttackLogs)
            {
                Debug.Log("Attack blocked: Cooldown");
            }

            return;
        }

        nextAttackTime =
        Time.time + weapon.attackCooldown;

        // Store the weapon used when the attack started.
        pendingAttackWeapon = weapon;
        attackPending = true;

        // Play animation. Damage will be applied by Animation Event.
        playerAnimationController?.PlayAttackAnimation();
    }

    public void ApplyAttackDamage()
    {
        if (!attackPending)
            return;

        attackPending = false;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (pendingAttackWeapon == null)
            return;

        // Play the swing sound of the weapon used for the attack.
        playerAudio?.PlayAttackSFX(pendingAttackWeapon);

        PerformAttack(pendingAttackWeapon);

        pendingAttackWeapon = null;
    }


    private void PerformAttack(WeaponData weapon)
    {
        Vector3 attackCenter =
            transform.position +
            Vector3.up * 0.8f +
            transform.forward * weapon.attackOffset;

        Collider[] hits = Physics.OverlapSphere(
            attackCenter,
            weapon.attackRange,
            enemyLayer,
            QueryTriggerInteraction.Ignore
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            if (damagedEnemies.Contains(enemy))
                continue;

            Vector3 directionToEnemy =
                enemy.transform.position - transform.position;

            directionToEnemy.y = 0f;

            if (directionToEnemy.sqrMagnitude < 0.0001f)
                continue;

            float angle = Vector3.Angle(
                transform.forward,
                directionToEnemy.normalized
            );

            if (angle > weapon.attackAngle * 0.5f)
            {
                if (showAttackLogs)
                {
                    Debug.Log(
                        $"Attack missed: Angle {angle:F1}"
                    );
                }

                continue;
            }

            damagedEnemies.Add(enemy);
            enemy.TakeDamage(weapon.attackDamage);
        }

        if (showAttackLogs)
        {
            Debug.Log(
                $"[{weapon.weaponName}] Attack! " +
                $"Damage: {weapon.attackDamage}, " +
                $"Targets hit: {damagedEnemies.Count}"
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        PlayerWeapon weaponComponent =
            GetComponent<PlayerWeapon>();

        if (weaponComponent == null)
            return;

        WeaponData weapon = weaponComponent.CurrentWeapon;

        if (weapon == null)
            return;

        Vector3 attackCenter =
            transform.position +
            Vector3.up * 0.8f +
            transform.forward * weapon.attackOffset;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            attackCenter,
            weapon.attackRange
        );

        float halfAngle = weapon.attackAngle * 0.5f;

        Vector3 leftDirection =
            Quaternion.Euler(0f, -halfAngle, 0f) *
            transform.forward;

        Vector3 rightDirection =
            Quaternion.Euler(0f, halfAngle, 0f) *
            transform.forward;

        float visualLength =
            weapon.attackOffset + weapon.attackRange;

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            transform.position,
            transform.position +
            leftDirection * visualLength
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position +
            rightDirection * visualLength
        );
    }
}
