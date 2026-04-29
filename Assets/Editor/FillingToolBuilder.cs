using UnityEngine;
using UnityEditor;
using UnityEditor.ProBuilder;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using System.Linq;

/// <summary>
/// Builds a dental filling tool using ProBuilder with URP-compatible materials.
/// Access via: VR Dentist > Build Filling Tool
/// </summary>
public class FillingToolBuilder : EditorWindow
{
    [MenuItem("VR Dentist/Build Filling Tool")]
    public static void BuildFillingTool()
    {
        // Delete old one if it exists in scene
        var old = GameObject.Find("FillingTool");
        if (old != null) DestroyImmediate(old);

        GameObject root = new GameObject("FillingTool");
        root.transform.position = Vector3.zero;

        // ====== 1. HANDLE ======
        ProBuilderMesh handle = ShapeGenerator.GenerateCylinder(
            PivotLocation.Center, 12, 0.006f, 0.14f, 1, -1);
        handle.gameObject.name = "Handle";
        handle.transform.SetParent(root.transform);
        handle.transform.localPosition = Vector3.zero;
        handle.transform.localRotation = Quaternion.Euler(90, 0, 0);

        Material handleMat = CreateURPMetal("FillingTool_HandleMat", new Color(0.75f, 0.75f, 0.78f), 0.85f, 0.3f);
        handle.GetComponent<Renderer>().sharedMaterial = handleMat;
        handle.ToMesh();
        handle.Refresh();

        // ====== 2. GRIP ======
        ProBuilderMesh grip = ShapeGenerator.GenerateCylinder(
            PivotLocation.Center, 16, 0.009f, 0.04f, 4, -1);
        grip.gameObject.name = "Grip";
        grip.transform.SetParent(root.transform);
        grip.transform.localPosition = Vector3.zero;
        grip.transform.localRotation = Quaternion.Euler(90, 0, 0);

        // Knurling effect
        Vector3[] positions = grip.positions.ToArray();
        for (int i = 0; i < positions.Length; i++)
        {
            float angle = Mathf.Atan2(positions[i].x, positions[i].z);
            float h = positions[i].y;
            float knurl = Mathf.Sin(angle * 8f + h * 80f) * 0.001f;
            float dist = Mathf.Sqrt(positions[i].x * positions[i].x + positions[i].z * positions[i].z);
            if (dist > 0.001f)
            {
                float scale = 1f + knurl / dist;
                positions[i].x *= scale;
                positions[i].z *= scale;
            }
        }
        grip.positions = positions;
        grip.ToMesh();
        grip.Refresh();

        Material gripMat = CreateURPMetal("FillingTool_GripMat", new Color(0.4f, 0.4f, 0.45f), 0.7f, 0.5f);
        grip.GetComponent<Renderer>().sharedMaterial = gripMat;

        // ====== 3. NECK TAPER ======
        ProBuilderMesh neck = ShapeGenerator.GenerateCylinder(
            PivotLocation.Center, 10, 0.006f, 0.03f, 0, -1);
        neck.gameObject.name = "Neck";
        neck.transform.SetParent(root.transform);
        neck.transform.localPosition = new Vector3(0, 0, 0.085f);
        neck.transform.localRotation = Quaternion.Euler(90, 0, 0);

        Vector3[] neckPos = neck.positions.ToArray();
        for (int i = 0; i < neckPos.Length; i++)
        {
            if (neckPos[i].y > 0.01f)
            {
                neckPos[i].x *= 0.5f;
                neckPos[i].z *= 0.5f;
            }
        }
        neck.positions = neckPos;
        neck.ToMesh();
        neck.Refresh();

        Material neckMat = CreateURPMetal("FillingTool_NeckMat", new Color(0.72f, 0.72f, 0.75f), 0.9f, 0.25f);
        neck.GetComponent<Renderer>().sharedMaterial = neckMat;

        // ====== 4. PLUGGER TIP ======
        ProBuilderMesh tip = ShapeGenerator.GenerateCylinder(
            PivotLocation.Center, 12, 0.004f, 0.02f, 0, -1);
        tip.gameObject.name = "PluggerTip";
        tip.transform.SetParent(root.transform);
        tip.transform.localPosition = new Vector3(0, 0, 0.11f);
        tip.transform.localRotation = Quaternion.Euler(90, 0, 0);

        Vector3[] tipPos = tip.positions.ToArray();
        for (int i = 0; i < tipPos.Length; i++)
        {
            if (tipPos[i].y > 0.009f)
            {
                tipPos[i].y = 0.01f;
                tipPos[i].x *= 1.4f;
                tipPos[i].z *= 1.4f;
            }
        }
        tip.positions = tipPos;
        tip.ToMesh();
        tip.Refresh();

        Material tipMat = CreateURPMetal("FillingTool_TipMat", new Color(0.85f, 0.85f, 0.88f), 1f, 0.1f);
        tip.GetComponent<Renderer>().sharedMaterial = tipMat;

        // ====== 5. REAR CAP ======
        ProBuilderMesh rearCap = ShapeGenerator.GenerateCylinder(
            PivotLocation.Center, 8, 0.007f, 0.008f, 0, -1);
        rearCap.gameObject.name = "RearCap";
        rearCap.transform.SetParent(root.transform);
        rearCap.transform.localPosition = new Vector3(0, 0, -0.07f);
        rearCap.transform.localRotation = Quaternion.Euler(90, 0, 0);
        rearCap.GetComponent<Renderer>().sharedMaterial = handleMat;
        rearCap.ToMesh();
        rearCap.Refresh();

        // ====== 6. FINALIZE ======
        BoxCollider col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 0, 0.02f);
        col.size = new Vector3(0.02f, 0.02f, 0.22f);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        DentalTool dt = root.AddComponent<DentalTool>();
        dt.toolType = ToolType.Filling;
        root.AddComponent<ToolHighlighter>();

        // Save prefabs
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, "Assets/PreFabs/FillingTool.prefab", InteractionMode.AutomatedAction);
        PrefabUtility.SaveAsPrefabAsset(root, "Assets/Models/Dental Tools/FillingTool.prefab");

        Selection.activeGameObject = root;
        SceneView.FrameLastActiveSceneView();

        Debug.Log("[DENTAVERSE] ✅ Filling Tool rebuilt with URP materials!");
    }

    /// <summary>
    /// Creates a URP-compatible metallic material. Falls back to Standard if URP shader not found.
    /// </summary>
    private static Material CreateURPMetal(string name, Color color, float metallic, float smoothness)
    {
        string matPath = "Assets/Materials/" + name + ".mat";

        // Try URP Lit shader first
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.name = name;

        if (shader.name.Contains("Universal"))
        {
            // URP properties
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
        }
        else
        {
            // Standard shader properties
            mat.color = color;
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Glossiness", smoothness);
        }

        // Save or update existing
        var existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (existing != null)
        {
            UnityEditor.EditorUtility.CopySerialized(mat, existing);
            return existing;
        }

        AssetDatabase.CreateAsset(mat, matPath);
        return mat;
    }
}
