using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [Header("Weapon Data")]
    [SerializeField] private WeaponData straightSword;
    [SerializeField] private WeaponData greatsword;

    [Header("Weapon Models")]
    [SerializeField] private GameObject straightSwordModel;
    [SerializeField] private GameObject greatswordModel;

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction equipStraightSwordAction;
    private InputAction equipGreatswordAction;

    private WeaponData currentWeapon;

    public WeaponData CurrentWeapon => currentWeapon;

    public event Action<WeaponData> OnWeaponChanged;

    private void Awake()
    {
        if (straightSword == null || greatsword == null ||
            straightSwordModel == null || greatswordModel == null)
        {
            Debug.LogError(
                "PlayerWeapon: Weapon Data or Models are missing."
            );

            enabled = false;
            return;
        }

        if (inputActions == null)
        {
            Debug.LogError(
                "PlayerWeapon: Input Actions is missing."
            );

            enabled = false;
            return;
        }

        equipStraightSwordAction =
            inputActions.FindAction("Player/EquipStraightSword");

        equipGreatswordAction =
            inputActions.FindAction("Player/EquipGreatsword");

        if (equipStraightSwordAction == null ||
            equipGreatswordAction == null)
        {
            Debug.LogError(
                "PlayerWeapon: Equip actions not found."
            );

            enabled = false;
            return;
        }

        currentWeapon = straightSword;
        UpdateWeaponModels();
    }

    private void OnEnable()
    {
        equipStraightSwordAction?.Enable();
        equipGreatswordAction?.Enable();
    }

    private void OnDisable()
    {
        equipStraightSwordAction?.Disable();
        equipGreatswordAction?.Disable();
    }

    private void Start()
    {
        if (currentWeapon != null)
        {
            Debug.Log(
                $"Starting Weapon: {currentWeapon.weaponName}"
            );
        }
    }

    private void Update()
    {
        if (equipStraightSwordAction == null ||
            equipGreatswordAction == null)
            return;

        if (equipStraightSwordAction.WasPressedThisFrame())
        {
            EquipWeapon(straightSword);
        }

        if (equipGreatswordAction.WasPressedThisFrame())
        {
            EquipWeapon(greatsword);
        }
    }


    private void EquipWeapon(WeaponData weapon)
    {
        if (weapon == null)
            return;

        if (currentWeapon == weapon)
            return;

        currentWeapon = weapon;

        UpdateWeaponModels();

        // Notify HUD when the equipped weapon changes.
        OnWeaponChanged?.Invoke(currentWeapon);

        Debug.Log(
            $"Weapon Equipped: {currentWeapon.weaponName}"
        );

        Debug.Log(
            $"Damage: {currentWeapon.attackDamage}, " +
            $"Range: {currentWeapon.attackRange}, " +
            $"Cooldown: {currentWeapon.attackCooldown}"
        );
    }


    private void UpdateWeaponModels()
    {
        if (straightSwordModel != null)
        {
            straightSwordModel.SetActive(
                currentWeapon == straightSword
            );
        }

        if (greatswordModel != null)
        {
            greatswordModel.SetActive(
                currentWeapon == greatsword
            );
        }
    }
}
