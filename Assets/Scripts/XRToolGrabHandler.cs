using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Bridges the XR Interaction Toolkit grab events to our custom DentalTool system.
/// Attach this to any dental tool that has both a DentalTool and XRGrabInteractable component.
/// 
/// This script automatically connects to the XR Grab Interactable events,
/// so you do NOT need to manually wire anything in the Inspector events section.
/// </summary>
[RequireComponent(typeof(DentalTool))]
public class XRToolGrabHandler : MonoBehaviour
{
    private DentalTool dentalTool;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    private void Awake()
    {
        dentalTool = GetComponent<DentalTool>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrab);
            grabInteractable.selectExited.AddListener(OnRelease);
        }
        else
        {
            Debug.LogWarning($"[DENTAVERSE] {gameObject.name} is missing XRGrabInteractable!");
        }
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
            grabInteractable.selectExited.RemoveListener(OnRelease);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        dentalTool.OnGrabbed();
        Debug.Log($"[DENTAVERSE] Grabbed: {dentalTool.toolType}");

        // If it's the drill, start drilling effect
        DrillEffect drillEffect = GetComponent<DrillEffect>();
        if (drillEffect != null)
        {
            drillEffect.StartDrilling();
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        dentalTool.OnReleased();
        Debug.Log($"[DENTAVERSE] Released: {dentalTool.toolType}");

        // If it's the drill, stop drilling effect
        DrillEffect drillEffect = GetComponent<DrillEffect>();
        if (drillEffect != null)
        {
            drillEffect.StopDrilling();
        }
    }
}
