using UnityEngine;

/// <summary>
/// Attach to each dental tool. When the procedure step requires this tool,
/// it will glow/pulse to guide the player to pick it up.
/// Works with both URP and Standard shaders.
/// </summary>
public class ToolHighlighter : MonoBehaviour
{
    [Header("Highlight Settings")]
    public Color highlightColor = new Color(0.2f, 1f, 0.4f, 1f); // Green glow
    public float pulseSpeed = 2f;
    public float emissionIntensity = 2f;

    private Renderer toolRenderer;
    private Material originalMaterial;
    private Material highlightMaterial;
    private bool isHighlighted = false;
    private DentalTool dentalTool;
    private bool isURP;

    private void Start()
    {
        dentalTool = GetComponent<DentalTool>();
        toolRenderer = GetComponentInChildren<Renderer>();
        isURP = Shader.Find("Universal Render Pipeline/Lit") != null;

        if (toolRenderer != null)
        {
            originalMaterial = toolRenderer.material;

            // Create the glow material using the correct shader
            Shader shader = isURP ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
            highlightMaterial = new Material(shader);
            highlightMaterial.EnableKeyword("_EMISSION");

            if (isURP)
            {
                highlightMaterial.SetColor("_EmissionColor", highlightColor * emissionIntensity);
                highlightMaterial.SetColor("_BaseColor", originalMaterial.HasProperty("_BaseColor") 
                    ? originalMaterial.GetColor("_BaseColor") : Color.white);
            }
            else
            {
                highlightMaterial.SetColor("_EmissionColor", highlightColor * emissionIntensity);
                highlightMaterial.color = originalMaterial.color;
            }
        }
    }

    private void Update()
    {
        if (ProcedureManager.Instance == null || dentalTool == null) return;

        bool shouldHighlight = ShouldHighlight();

        if (shouldHighlight && !isHighlighted)
            EnableHighlight();
        else if (!shouldHighlight && isHighlighted)
            DisableHighlight();

        // Pulse the emission while highlighted
        if (isHighlighted && highlightMaterial != null)
        {
            float pulse = Mathf.Abs(Mathf.Sin(Time.time * pulseSpeed));
            highlightMaterial.SetColor("_EmissionColor", highlightColor * pulse * emissionIntensity);
        }
    }

    private bool ShouldHighlight()
    {
        ProcedureStep step = ProcedureManager.Instance.CurrentStep;
        return (step == ProcedureStep.Examination && dentalTool.toolType == ToolType.Mirror) ||
               (step == ProcedureStep.PlaqueRemoval && dentalTool.toolType == ToolType.Scaler) ||
               (step == ProcedureStep.CavityDrilling && dentalTool.toolType == ToolType.Drill) ||
               (step == ProcedureStep.Filling && dentalTool.toolType == ToolType.Filling);
    }

    private void EnableHighlight()
    {
        isHighlighted = true;
        if (toolRenderer != null && highlightMaterial != null)
            toolRenderer.material = highlightMaterial;
    }

    private void DisableHighlight()
    {
        isHighlighted = false;
        if (toolRenderer != null && originalMaterial != null)
            toolRenderer.material = originalMaterial;
    }
}
