using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Unity Editor tool to automatically assemble the VR Dentist scene.
/// Access via: VR Dentist > Setup Scene (menu bar)
/// </summary>
public class VRSceneSetup : EditorWindow
{
    [MenuItem("VR Dentist/Setup Full Scene")]
    public static void SetupScene()
    {
        // ---------- 1. FRESH SCENE ----------
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Debug.Log("[DENTAVERSE] Setting up VR Dentist scene...");

        // ---------- 2. LIGHTING ----------
        SetupLighting();

        // ---------- 3. FLOOR ----------
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "ClinicFloor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(3, 1, 3);
        SetColor(floor, new Color(0.85f, 0.88f, 0.85f)); // Light clinic green

        // ---------- 4. WALLS ----------
        CreateWall("WallBack",  new Vector3(0, 2.5f, 15),   new Vector3(30, 5, 0.2f));
        CreateWall("WallLeft",  new Vector3(-15, 2.5f, 0),   new Vector3(0.2f, 5, 30));
        CreateWall("WallRight", new Vector3(15, 2.5f, 0),    new Vector3(0.2f, 5, 30));
        CreateWall("WallFront", new Vector3(0, 2.5f, -15),   new Vector3(30, 5, 0.2f));

        // ---------- 5. MANAGERS ----------
        GameObject managerObj = new GameObject("--- GAME MANAGERS ---");

        ProcedureManager pm = managerObj.AddComponent<ProcedureManager>();
        ScoreManager sm = managerObj.AddComponent<ScoreManager>();
        UIManager um = managerObj.AddComponent<UIManager>();
        AudioManager am = managerObj.AddComponent<AudioManager>();

        pm.scoreManager = sm;
        pm.uiManager = um;
        sm.uiManager = um;

        // Haptic feedback manager
        managerObj.AddComponent<HapticFeedback>();

        // Audio sources on a child
        GameObject audioObj = new GameObject("AudioSources");
        audioObj.transform.SetParent(managerObj.transform);
        am.sirenSource = audioObj.AddComponent<AudioSource>();
        am.successSource = audioObj.AddComponent<AudioSource>();
        am.drillSource = audioObj.AddComponent<AudioSource>();

        // ---------- 6. PATIENT ----------
        GameObject patientRoot = new GameObject("Patient");
        patientRoot.transform.position = new Vector3(0, 0, 2);

        // Try loading the actual patient model
        GameObject patientModel = LoadModel("Assets/Models/Patient/anderson.fbx");
        if (patientModel != null)
        {
            patientModel.transform.SetParent(patientRoot.transform);
            patientModel.transform.localPosition = Vector3.zero;
        }

        PatientController pc = patientRoot.AddComponent<PatientController>();
        patientRoot.AddComponent<Animator>();
        am.patientAudioSource = patientRoot.AddComponent<AudioSource>();
        pm.patient = pc;

        // ---------- 7. CHAIR ----------
        GameObject chairModel = LoadModel("Assets/Models/Environment/Chair");
        if (chairModel != null)
        {
            chairModel.name = "DentalChair";
            chairModel.transform.position = new Vector3(0, 0, 2);
        }
        else
        {
            // Fallback placeholder chair
            GameObject chair = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chair.name = "DentalChair_Placeholder";
            chair.transform.position = new Vector3(0, 0.5f, 2);
            chair.transform.localScale = new Vector3(0.8f, 0.4f, 1.5f);
            SetColor(chair, new Color(0.3f, 0.5f, 0.7f));
        }

        // ---------- 8. TOOL TRAY ----------
        GameObject tray = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tray.name = "ToolsTray";
        tray.transform.position = new Vector3(0.8f, 0.9f, 1.5f);
        tray.transform.localScale = new Vector3(0.6f, 0.03f, 0.3f);
        SetColor(tray, new Color(0.75f, 0.75f, 0.78f)); // Stainless steel

        // ---------- 9. DENTAL TOOLS ----------
        CreateToolFromModel("Mirror", ToolType.Mirror,
            "Assets/Models/Dental Tools/Mirror.fbx",
            new Vector3(0.6f, 0.95f, 1.5f));

        CreateToolFromModel("Scaler", ToolType.Scaler,
            "Assets/Models/Dental Tools/Scaler.obj",
            new Vector3(0.75f, 0.95f, 1.5f));

        CreateToolFromModel("Drill", ToolType.Drill,
            "Assets/Models/Dental Tools/Drill.fbx",
            new Vector3(0.9f, 0.95f, 1.5f));

        // Filling tool — will load if model exists, otherwise placeholder
        CreateToolFromModel("FillingTool", ToolType.Filling,
            "Assets/Models/Dental Tools/FillingTool.fbx",
            new Vector3(1.05f, 0.95f, 1.5f));

        // ---------- 10. GREETING TRIGGER ----------
        GameObject greetTrigger = new GameObject("GreetingTrigger");
        greetTrigger.transform.position = new Vector3(0, 1, 1);
        SphereCollider greetCol = greetTrigger.AddComponent<SphereCollider>();
        greetCol.radius = 1.5f;
        greetCol.isTrigger = true;
        greetTrigger.AddComponent<GreetingTrigger>();

        // ---------- 11. MOUTH ZONES (on patient) ----------
        CreateMouthZone("PlaqueZone", patientRoot.transform, ZoneType.PlaqueArea,
            new Vector3(0, 0.1f, 0.15f), new Vector3(0.05f, 0.03f, 0.05f));
        CreateMouthZone("CavityZone", patientRoot.transform, ZoneType.CavityArea,
            new Vector3(0.03f, 0.1f, 0.12f), new Vector3(0.03f, 0.03f, 0.03f));
        CreateMouthZone("FillingZone", patientRoot.transform, ZoneType.FillingArea,
            new Vector3(0.03f, 0.1f, 0.12f), new Vector3(0.03f, 0.03f, 0.03f));

        // ---------- 12. INSTRUCTIONS UI CANVAS ----------
        SetupUICanvas(um);

        // ---------- 13. COMPLETION PANEL ----------
        SetupCompletionPanel(um);

        // ---------- 14. INTRO SEQUENCE + FADE PANEL ----------
        SetupIntroSequence(um);

        // ---------- 15. SAVE ----------
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/DentistVR.unity");
        Debug.Log("[DENTAVERSE] ✅ Scene setup complete!");
        Debug.Log("[DENTAVERSE] NEXT STEPS:");
        Debug.Log("  1. Add audio clips to Assets/Audio/ (siren.wav, completion.wav, pain.wav, drill_loop.wav)");
        Debug.Log("  2. Drag audio clips onto the AudioManager component in the Inspector");
        Debug.Log("  3. Add XRGrabInteractable + XRToolGrabHandler to each tool in Inspector");
        Debug.Log("  4. Tag your XR Rig as 'Player'");
    }

    // ===== HELPER METHODS =====

    private static void SetupLighting()
    {
        // Remove default light
        Light[] existingLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (Light l in existingLights)
        {
            if (l.type == LightType.Directional)
            {
                l.color = new Color(0.95f, 0.97f, 1f); // Cool white clinic light
                l.intensity = 1.2f;
            }
        }

        // Overhead point light for clinic feel
        GameObject overhead = new GameObject("ClinicLight");
        Light pointLight = overhead.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.range = 15f;
        pointLight.intensity = 2f;
        pointLight.color = new Color(0.95f, 1f, 0.95f); // Slight green-white
        overhead.transform.position = new Vector3(0, 4, 2);

        // Procedure lamp over patient
        GameObject lamp = new GameObject("ProcedureLamp");
        Light spotLight = lamp.AddComponent<Light>();
        spotLight.type = LightType.Spot;
        spotLight.range = 5f;
        spotLight.spotAngle = 60f;
        spotLight.intensity = 3f;
        spotLight.color = Color.white;
        lamp.transform.position = new Vector3(0, 3, 2);
        lamp.transform.rotation = Quaternion.Euler(90, 0, 0);
    }

    private static void CreateWall(string name, Vector3 pos, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        SetColor(wall, new Color(0.92f, 0.94f, 0.92f)); // Off-white walls
    }

    private static GameObject LoadModel(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Debug.Log($"[DENTAVERSE] Loaded model: {path}");
            return instance;
        }

        // Try as a folder (for Chair which is a subfolder)
        string[] guids = AssetDatabase.FindAssets("t:Model", new[] { path });
        if (guids.Length > 0)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab != null)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                Debug.Log($"[DENTAVERSE] Loaded model from folder: {assetPath}");
                return instance;
            }
        }

        Debug.LogWarning($"[DENTAVERSE] Model not found at: {path} — using placeholder");
        return null;
    }

    private static void CreateToolFromModel(string name, ToolType type, string modelPath, Vector3 position)
    {
        GameObject toolObj = LoadModel(modelPath);

        if (toolObj == null)
        {
            // Placeholder cylinder
            toolObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            toolObj.transform.localScale = new Vector3(0.02f, 0.08f, 0.02f);
            SetColor(toolObj, new Color(0.6f, 0.6f, 0.65f));
        }

        toolObj.name = name;
        toolObj.transform.position = position;

        // Add core components
        DentalTool dt = toolObj.AddComponent<DentalTool>();
        dt.toolType = type;

        // Rigidbody for grabbing
        Rigidbody rb = toolObj.GetComponent<Rigidbody>();
        if (rb == null) rb = toolObj.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // Ensure a collider exists on the tool
        if (toolObj.GetComponent<Collider>() == null)
        {
            BoxCollider col = toolObj.AddComponent<BoxCollider>();
            col.size = Vector3.one * 0.1f;
        }

        // Add tool highlighter to every tool
        toolObj.AddComponent<ToolHighlighter>();

        // Add drill effect if it's the drill
        if (type == ToolType.Drill)
        {
            DrillEffect de = toolObj.AddComponent<DrillEffect>();
            de.drillAudioSource = toolObj.AddComponent<AudioSource>();
        }
    }

    private static void CreateMouthZone(string name, Transform parent, ZoneType zoneType, Vector3 localPos, Vector3 size)
    {
        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = name;
        zone.transform.SetParent(parent);
        zone.transform.localPosition = localPos;
        zone.transform.localScale = size;

        // Make it semi-transparent
        Renderer rend = zone.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(1f, 0.3f, 0.3f, 0.4f);
        mat.SetFloat("_Mode", 3); // Transparent mode
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        rend.material = mat;

        // Collider as trigger
        BoxCollider col = zone.GetComponent<BoxCollider>();
        col.isTrigger = true;

        // Add MouthZone component
        MouthZone mz = zone.AddComponent<MouthZone>();
        mz.zoneType = zoneType;
        mz.zoneRenderer = rend;
    }

    private static void SetupUICanvas(UIManager um)
    {
        // World-space canvas for instructions (floating above the patient area)
        GameObject canvasObj = new GameObject("InstructionsCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.position = new Vector3(0, 2.5f, 3f);
        canvasRect.sizeDelta = new Vector2(800, 300);
        canvasRect.localScale = Vector3.one * 0.002f;

        // Background panel
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(canvasObj.transform, false);
        UnityEngine.UI.Image bgImg = bg.AddComponent<UnityEngine.UI.Image>();
        bgImg.color = new Color(0, 0.05f, 0.15f, 0.85f); // Dark blue panel
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Instructions text
        GameObject instrObj = new GameObject("InstructionsText");
        instrObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI instrText = instrObj.AddComponent<TextMeshProUGUI>();
        instrText.text = "Welcome to DENTAVERSE";
        instrText.fontSize = 36;
        instrText.alignment = TextAlignmentOptions.Center;
        instrText.color = Color.white;
        RectTransform instrRect = instrObj.GetComponent<RectTransform>();
        instrRect.anchorMin = new Vector2(0.05f, 0.4f);
        instrRect.anchorMax = new Vector2(0.95f, 0.9f);
        instrRect.offsetMin = Vector2.zero;
        instrRect.offsetMax = Vector2.zero;
        um.instructionsText = instrText;

        // Score text (top right corner)
        GameObject scoreObj = new GameObject("ScoreText");
        scoreObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI scoreText = scoreObj.AddComponent<TextMeshProUGUI>();
        scoreText.text = "Score: 0";
        scoreText.fontSize = 28;
        scoreText.alignment = TextAlignmentOptions.TopRight;
        scoreText.color = new Color(0.3f, 1f, 0.5f);
        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.6f, 0.05f);
        scoreRect.anchorMax = new Vector2(0.95f, 0.35f);
        scoreRect.offsetMin = Vector2.zero;
        scoreRect.offsetMax = Vector2.zero;
        um.scoreText = scoreText;

        // Warning text (bottom center, hidden by default)
        GameObject warnObj = new GameObject("WarningText");
        warnObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI warnText = warnObj.AddComponent<TextMeshProUGUI>();
        warnText.text = "";
        warnText.fontSize = 32;
        warnText.alignment = TextAlignmentOptions.Center;
        warnText.color = new Color(1f, 0.2f, 0.2f);
        RectTransform warnRect = warnObj.GetComponent<RectTransform>();
        warnRect.anchorMin = new Vector2(0.05f, 0.05f);
        warnRect.anchorMax = new Vector2(0.6f, 0.35f);
        warnRect.offsetMin = Vector2.zero;
        warnRect.offsetMax = Vector2.zero;
        um.warningText = warnText;
        warnObj.SetActive(false);
    }

    private static void SetupCompletionPanel(UIManager um)
    {
        // Completion panel (world space, hidden by default)
        GameObject panelCanvas = new GameObject("CompletionCanvas");
        Canvas canvas = panelCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        panelCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();

        RectTransform panelRect = panelCanvas.GetComponent<RectTransform>();
        panelRect.position = new Vector3(0, 2f, 2.5f);
        panelRect.sizeDelta = new Vector2(600, 400);
        panelRect.localScale = Vector3.one * 0.003f;

        // Green background
        GameObject bg = new GameObject("CompletionBG");
        bg.transform.SetParent(panelCanvas.transform, false);
        UnityEngine.UI.Image bgImg = bg.AddComponent<UnityEngine.UI.Image>();
        bgImg.color = new Color(0.05f, 0.3f, 0.1f, 0.9f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // "Procedure Successful!" title
        GameObject titleObj = new GameObject("SuccessTitle");
        titleObj.transform.SetParent(panelCanvas.transform, false);
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "✅ Procedure Successful!";
        titleText.fontSize = 48;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = new Color(0.5f, 1f, 0.6f);
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.05f, 0.5f);
        titleRect.anchorMax = new Vector2(0.95f, 0.9f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        // Final score
        GameObject scoreObj = new GameObject("FinalScoreText");
        scoreObj.transform.SetParent(panelCanvas.transform, false);
        TextMeshProUGUI scoreText = scoreObj.AddComponent<TextMeshProUGUI>();
        scoreText.text = "Final Score: 0";
        scoreText.fontSize = 40;
        scoreText.alignment = TextAlignmentOptions.Center;
        scoreText.color = Color.white;
        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.1f, 0.15f);
        scoreRect.anchorMax = new Vector2(0.9f, 0.45f);
        scoreRect.offsetMin = Vector2.zero;
        scoreRect.offsetMax = Vector2.zero;
        um.finalScoreText = scoreText;

        um.completionPanel = panelCanvas;
        panelCanvas.SetActive(false);
    }

    private static void SetupIntroSequence(UIManager um)
    {
        // Intro manager
        GameObject introObj = new GameObject("IntroSequence");
        IntroSequence intro = introObj.AddComponent<IntroSequence>();
        intro.uiManager = um;

        // Full-screen fade canvas (Screen Space Overlay for VR fade-from-black)
        GameObject fadeCanvas = new GameObject("FadeCanvas");
        Canvas fadeC = fadeCanvas.AddComponent<Canvas>();
        fadeC.renderMode = RenderMode.WorldSpace;
        fadeCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();

        RectTransform fadeRect = fadeCanvas.GetComponent<RectTransform>();
        fadeRect.position = new Vector3(0, 1.6f, 0.5f); // Close to player face
        fadeRect.sizeDelta = new Vector2(400, 400);
        fadeRect.localScale = Vector3.one * 0.005f;

        // Black panel
        GameObject fadePanel = new GameObject("FadePanel");
        fadePanel.transform.SetParent(fadeCanvas.transform, false);
        UnityEngine.UI.Image fadeImg = fadePanel.AddComponent<UnityEngine.UI.Image>();
        fadeImg.color = Color.black;
        RectTransform fadePanelRect = fadePanel.GetComponent<RectTransform>();
        fadePanelRect.anchorMin = Vector2.zero;
        fadePanelRect.anchorMax = Vector2.one;
        fadePanelRect.offsetMin = Vector2.zero;
        fadePanelRect.offsetMax = Vector2.zero;

        CanvasGroup cg = fadeCanvas.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        intro.fadePanel = cg;
    }

    private static void SetColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            rend.material = mat;
        }
    }
}
