using UnityEngine;

public enum ZoneType
{
    PlaqueArea,
    CavityArea,
    FillingArea,
    HealthyArea
}

/// <summary>
/// Attach to trigger colliders on specific areas of the patient's teeth.
/// Each zone represents a different area that needs a specific tool.
/// </summary>
[RequireComponent(typeof(Collider))]
public class MouthZone : MonoBehaviour
{
    public ZoneType zoneType;
    public bool isCompleted = false;

    [Header("Visual Feedback")]
    public Renderer zoneRenderer;
    public Color defaultColor = new Color(1f, 0.3f, 0.3f, 0.5f);   // Red-ish for problem area
    public Color completedColor = new Color(0.3f, 1f, 0.3f, 0.5f);  // Green for done

    private void Start()
    {
        GetComponent<Collider>().isTrigger = true;
        if (zoneRenderer != null)
        {
            zoneRenderer.material.color = defaultColor;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (isCompleted) return;

        DentalTool tool = other.GetComponentInParent<DentalTool>();
        if (tool == null || !tool.isGrabbed) return;

        bool isCorrect = IsCorrectToolForZone(tool.toolType);

        if (isCorrect)
        {
            isCompleted = true;

            // Visual feedback — turn green
            if (zoneRenderer != null)
                zoneRenderer.material.color = completedColor;

            ProcedureManager.Instance.OnToolUsed(tool.toolType, true);
        }
        else
        {
            // Wrong tool on this zone — mistake!
            ProcedureManager.Instance.OnToolUsed(tool.toolType, false);
        }
    }

    private bool IsCorrectToolForZone(ToolType toolType)
    {
        switch (zoneType)
        {
            case ZoneType.PlaqueArea: return toolType == ToolType.Scaler;
            case ZoneType.CavityArea: return toolType == ToolType.Drill;
            case ZoneType.FillingArea: return toolType == ToolType.Filling;
            case ZoneType.HealthyArea: return false; // No tool should touch healthy areas
            default: return false;
        }
    }
}
