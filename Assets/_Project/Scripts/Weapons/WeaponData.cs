using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeapon",
    menuName = "Ashen Arena/Weapon Data"
)]
public class WeaponData : ScriptableObject
{
    [Header("Weapon Information")]
    public string weaponName = "New Weapon";

    [Header("Attack Settings")]
    [Min(0f)] public float attackDamage = 25f;
    [Min(0.1f)] public float attackRange = 1.2f;
    [Min(0f)] public float attackOffset = 1.2f;
    [Range(1f, 360f)] public float attackAngle = 120f;
    [Min(0.05f)] public float attackCooldown = 0.5f;
}
