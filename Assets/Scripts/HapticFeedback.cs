using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Provides haptic vibration feedback on the VR controller
/// when the player makes a mistake or completes a step.
/// Attach to the XR Rig or a manager object.
/// </summary>
public class HapticFeedback : MonoBehaviour
{
    public static HapticFeedback Instance;

    [Header("Haptic Settings")]
    [Range(0f, 1f)] public float mistakeAmplitude = 0.8f;
    public float mistakeDuration = 0.3f;

    [Range(0f, 1f)] public float successAmplitude = 0.3f;
    public float successDuration = 0.15f;

    [Range(0f, 1f)] public float drillAmplitude = 0.2f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Strong buzz when the player uses the wrong tool or hits healthy teeth.
    /// </summary>
    public void PlayMistakeHaptic(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        TriggerHaptic(interactor, mistakeAmplitude, mistakeDuration);
    }

    /// <summary>
    /// Light buzz when a step is completed successfully.
    /// </summary>
    public void PlaySuccessHaptic(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        TriggerHaptic(interactor, successAmplitude, successDuration);
    }

    /// <summary>
    /// Continuous light vibration while drilling.
    /// </summary>
    public void PlayDrillHaptic(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        TriggerHaptic(interactor, drillAmplitude, 0.05f);
    }

    private void TriggerHaptic(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor, float amplitude, float duration)
    {
        if (interactor == null) return;

        var controller = interactor.GetComponentInParent<ActionBasedController>();
        if (controller != null)
        {
            controller.SendHapticImpulse(amplitude, duration);
        }
    }
}
