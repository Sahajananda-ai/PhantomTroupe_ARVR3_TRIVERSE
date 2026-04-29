using UnityEngine;

/// <summary>
/// Place this on an invisible trigger collider near the patient.
/// When the doctor (XR Rig) walks into range, the greeting step begins.
/// </summary>
[RequireComponent(typeof(Collider))]
public class GreetingTrigger : MonoBehaviour
{
    private bool hasTriggered = false;

    private void Start()
    {
        // Ensure collider is a trigger
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger once, and only during the Intro step
        if (hasTriggered) return;
        if (ProcedureManager.Instance == null) return;
        if (ProcedureManager.Instance.CurrentStep != ProcedureStep.Intro) return;

        // Check if it's the player (XR Rig main camera or controller)
        if (other.CompareTag("Player") || other.CompareTag("MainCamera"))
        {
            hasTriggered = true;
            ProcedureManager.Instance.SetStep(ProcedureStep.Greeting);
        }
    }
}
