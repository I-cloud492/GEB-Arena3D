using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Common Sound Effects")]
    [SerializeField] private AudioClip attackSFX;
    [SerializeField] private AudioClip hurtSFX;
    [SerializeField] private AudioClip deathSFX;

    [Header("Dragon Sound Effects")]
    [SerializeField] private AudioClip biteRoarSFX;
    [SerializeField] private AudioClip biteImpactSFX;
    [SerializeField] private AudioClip fireBreathSFX;
    [SerializeField] private AudioClip screamSFX;
    [SerializeField] private AudioClip defenseSFX;

    [Header("Common Volume")]
    [SerializeField, Range(0f, 1f)]
    private float attackVolume = 0.6f;

    [SerializeField, Range(0f, 1f)]
    private float hurtVolume = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float deathVolume = 0.8f;

    [Header("Dragon Volume")]
    [SerializeField, Range(0f, 1f)]
    private float biteRoarVolume = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float biteImpactVolume = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float fireBreathVolume = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float screamVolume = 0.9f;

    [SerializeField, Range(0f, 1f)]
    private float defenseVolume = 0.7f;

    private void Awake()
    {
        // Check the AudioSource reference.
        if (sfxSource == null)
        {
            Debug.LogError(
                "EnemyAudio: AudioSource is missing.",
                this
            );
        }
    }

    // Play the normal enemy attack sound.
    public void PlayAttackSFX()
    {
        PlaySFX(
            attackSFX,
            attackVolume
        );
    }

    // Play the enemy hurt sound.
    public void PlayHurtSFX()
    {
        PlaySFX(
            hurtSFX,
            hurtVolume
        );
    }

    // Play the enemy death sound.
    public void PlayDeathSFX()
    {
        PlaySFX(
            deathSFX,
            deathVolume
        );
    }

    // Play the Dragon bite attack roar.
    public void PlayBiteRoarSFX()
    {
        PlaySFX(
            biteRoarSFX,
            biteRoarVolume
        );
    }

    // Play the Dragon bite impact sound.
    public void PlayBiteImpactSFX()
    {
        PlaySFX(
            biteImpactSFX,
            biteImpactVolume
        );
    }

    // Play the Dragon fire breath sound.
    public void PlayFireBreathSFX()
    {
        PlaySFX(
            fireBreathSFX,
            fireBreathVolume
        );
    }

    // Play the Dragon scream sound.
    public void PlayScreamSFX()
    {
        PlaySFX(
            screamSFX,
            screamVolume
        );
    }

    // Play the Dragon defense sound.
    public void PlayDefenseSFX()
    {
        PlaySFX(
            defenseSFX,
            defenseVolume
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
