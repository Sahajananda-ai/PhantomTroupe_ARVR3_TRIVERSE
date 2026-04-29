using UnityEngine;

/// <summary>
/// Attach this to the Drill tool to handle vibration haptics,
/// drill spinning sound, and particle effects while drilling.
/// </summary>
public class DrillEffect : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource drillAudioSource;
    public AudioClip drillLoopClip;

    [Header("Particles")]
    public ParticleSystem drillParticles;

    [Header("Rotation")]
    public Transform drillBit;
    public float rotationSpeed = 1500f;

    private bool isDrilling = false;

    public void StartDrilling()
    {
        if (isDrilling) return;
        isDrilling = true;

        if (drillAudioSource != null && drillLoopClip != null)
        {
            drillAudioSource.clip = drillLoopClip;
            drillAudioSource.loop = true;
            drillAudioSource.Play();
        }

        if (drillParticles != null)
        {
            drillParticles.Play();
        }
    }

    public void StopDrilling()
    {
        isDrilling = false;

        if (drillAudioSource != null)
        {
            drillAudioSource.Stop();
        }

        if (drillParticles != null)
        {
            drillParticles.Stop();
        }
    }

    private void Update()
    {
        if (isDrilling && drillBit != null)
        {
            drillBit.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }
    }
}
