using UnityEngine;
using TMPro;

public class WeaponHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private TMP_Text weaponText;

    private void Awake()
    {
        if (playerWeapon == null)
        {
            playerWeapon =
                FindFirstObjectByType<PlayerWeapon>();
        }
    }

    private void OnEnable()
    {
        if (playerWeapon == null)
            return;

        playerWeapon.OnWeaponChanged += UpdateWeapon;

        UpdateWeapon(playerWeapon.CurrentWeapon);
    }

    private void OnDisable()
    {
        if (playerWeapon != null)
        {
            playerWeapon.OnWeaponChanged -= UpdateWeapon;
        }
    }

    private void UpdateWeapon(WeaponData weapon)
    {
        if (weaponText == null)
            return;

        if (weapon == null)
        {
            weaponText.text = "Weapon: None";
            return;
        }

        weaponText.text =
            $"Weapon: {weapon.weaponName}";
    }
}
