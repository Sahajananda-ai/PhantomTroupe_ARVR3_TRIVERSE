using UnityEngine;

public enum ToolType
{
    Mirror,
    Scaler,
    Drill,
    Filling
}

public class DentalTool : MonoBehaviour
{
    public ToolType toolType;
    public bool isGrabbed = false;

    // This method will be called by the XR Grab Interactable events
    public void OnGrabbed()
    {
        isGrabbed = true;
    }

    public void OnReleased()
    {
        isGrabbed = false;
    }
}
