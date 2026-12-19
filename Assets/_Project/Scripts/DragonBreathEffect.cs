using UnityEngine;

public class DragonBreathEffect : MonoBehaviour
{
    [Header("Fire Breath Effect")]
    [SerializeField] private ParticleSystem fireBreathPS;

    [Header("Breath Damage")]
    [SerializeField] private DragonBreathDamage breathDamage;

    // Dragon sound effects.
    private EnemyAudio enemyAudio;

    private void Awake()
    {
        if (breathDamage == null && fireBreathPS != null)
        {
            breathDamage =
                fireBreathPS.GetComponent<DragonBreathDamage>();
        }

        // Get the existing EnemyAudio component.
        enemyAudio = GetComponentInParent<EnemyAudio>();
    }

    public void PlayFireBreath()
    {
        if (fireBreathPS == null)
            return;

        fireBreathPS.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        breathDamage?.BeginBreath();

        fireBreathPS.Play(true);

        // Play the Dragon fire breath sound.
        enemyAudio?.PlayFireBreathSFX();
    }

    public void StopFireBreath()
    {
        if (fireBreathPS == null)
            return;

        fireBreathPS.Stop(
            true,
            ParticleSystemStopBehavior.StopEmitting
        );
    }

    private void LateUpdate()
    {
        if (fireBreathPS != null &&
            !fireBreathPS.IsAlive(true))
        {
            breathDamage?.EndBreath();
        }
    }

    private void OnDisable()
    {
        breathDamage?.EndBreath();

        if (fireBreathPS != null)
        {
            fireBreathPS.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}
