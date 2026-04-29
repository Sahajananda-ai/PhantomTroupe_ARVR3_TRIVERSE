using UnityEngine;

public class ToolZone : MonoBehaviour
{
    public ToolType expectedTool;
    public ProcedureStep activeStep;

    private void OnTriggerEnter(Collider other)
    {
        DentalTool tool = other.GetComponentInParent<DentalTool>();
        if (tool != null && tool.isGrabbed)
        {
            // If the tool enters the zone, check if it's the correct tool for the current step
            if (ProcedureManager.Instance != null && ProcedureManager.Instance.CurrentStep == activeStep)
            {
                bool isCorrectTool = tool.toolType == expectedTool;
                ProcedureManager.Instance.OnToolUsed(tool.toolType, isCorrectTool);
                
                // If it was the right tool, maybe disable this zone
                if (isCorrectTool)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
