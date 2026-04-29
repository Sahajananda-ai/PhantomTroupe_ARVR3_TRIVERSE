using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource sirenSource;
    public AudioSource successSource;
    public AudioSource drillSource;
    public AudioSource patientAudioSource;

    public AudioClip sirenClip;
    public AudioClip completionClip;
    public AudioClip painClip;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayMistakeSiren()
    {
        if (sirenSource != null && sirenClip != null)
        {
            sirenSource.PlayOneShot(sirenClip);
        }
    }

    public void PlayCompletionSound()
    {
        if (successSource != null && completionClip != null)
        {
            successSource.PlayOneShot(completionClip);
        }
    }

    public void PlayPainSound()
    {
        if (patientAudioSource != null && painClip != null)
        {
            patientAudioSource.PlayOneShot(painClip);
        }
    }
}
