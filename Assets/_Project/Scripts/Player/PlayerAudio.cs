using UnityEngine;

[RequireComponent(typeof(PlayerWeapon))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Weapon Data")]
    [SerializeField] private WeaponData straightSword;
    [SerializeField] private WeaponData greatsword;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip straightSwordSwingSFX;
    [SerializeField] private AudioClip greatswordSwingSFX;
    [SerializeField] private AudioClip weaponEquipSFX;
    [SerializeField] private AudioClip hurtSFX;
    [SerializeField] private AudioClip deathSFX;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)]
    private float straightSwordVolume = 0.6f;

    [SerializeField, Range(0f, 1f)]
    private float greatswordVolume = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float weaponEquipVolume = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float hurtVolume = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float deathVolume = 0.8f;

    private PlayerWeapon playerWeapon;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        // Get existing player components.
        playerWeapon = GetComponent<PlayerWeapon>();
        playerHealth = GetComponent<PlayerHealth>();

        // Check the AudioSource reference.
        if (sfxSource == null)
        {
            Debug.LogError(
                "PlayerAudio: AudioSource is missing."
            );
        }
    }

    private void OnEnable()
    {
        // Subscribe to existing player events.
        if (playerWeapon != null)
        {
            playerWeapon.OnWeaponChanged += HandleWeaponChanged;
        }

        if (playerHealth != null)
        {
            playerHealth.OnDamaged += HandleDamaged;
            playerHealth.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from player events.
        if (playerWeapon != null)
        {
            playerWeapon.OnWeaponChanged -= HandleWeaponChanged;
        }

        if (playerHealth != null)
        {
            playerHealth.OnDamaged -= HandleDamaged;
            playerHealth.OnDied -= HandleDied;
        }
    }

    // Play the swing sound of the weapon used for the attack.
    public void PlayAttackSFX(WeaponData weapon)
    {
        if (weapon == null)
            return;

        if (weapon == straightSword)
        {
            PlaySFX(
                straightSwordSwingSFX,
                straightSwordVolume
            );
        }
        else if (weapon == greatsword)
        {
            PlaySFX(
                greatswordSwingSFX,
                greatswordVolume
            );
        }
    }

    // Play the weapon equip sound.
    private void HandleWeaponChanged(WeaponData weapon)
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        PlaySFX(
            weaponEquipSFX,
            weaponEquipVolume
        );
    }

    // Play the player hurt sound.
    private void HandleDamaged()
    {
        PlaySFX(
            hurtSFX,
            hurtVolume
        );
    }

    // Play the player death sound.
    private void HandleDied()
    {
        PlaySFX(
            deathSFX,
            deathVolume
        );
    }

    // Play a sound without interrupting other sound effects.
    private void PlaySFX(AudioClip clip, float volume)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip, volume);
    }
}
