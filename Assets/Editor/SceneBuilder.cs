using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Comprehensive scene builder that uses actual project assets.
/// Access via: VR Dentist > Build Complete Scene
/// </summary>
public class SceneBuilder : EditorWindow
{
    [MenuItem("VR Dentist/Build Complete Scene")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Debug.Log("[DENTAVERSE] Building complete scene...");

        SetupLighting();
        BuildClinicRoom();
        GameObject chair = SetupChair();
        GameObject patient = SetupPatient();
        GameObject mouth = SetupMouthModel(patient.transform);
        SetupMouthZones(mouth.transform);
        SetupTools();
        SetupGreetingTrigger();
        GameObject managerObj = SetupManagers(patient);
        SetupUI(managerObj);
        SetupIntro(managerObj);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/DentistVR.unity");
        Debug.Log("[DENTAVERSE] ✅ Complete scene built and saved!");
    }

    static Shader GetShader()
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        return s;
    }

    static bool IsURP() { return Shader.Find("Universal Render Pipeline/Lit") != null; }

    static void SetMatColor(Material mat, Color c)
    {
        if (IsURP()) mat.SetColor("_BaseColor", c);
        else mat.color = c;
    }

    static void SetMatTexture(Material mat, Texture2D tex)
    {
        if (IsURP()) mat.SetTexture("_BaseMap", tex);
        else mat.mainTexture = tex;
    }

    static void SetMatNormal(Material mat, Texture2D tex)
    {
        if (tex == null) return;
        mat.EnableKeyword("_NORMALMAP");
        mat.SetTexture("_BumpMap", tex);
    }

    static void SetMatSmoothness(Material mat, float v)
    {
        if (IsURP()) mat.SetFloat("_Smoothness", v);
        else mat.SetFloat("_Glossiness", v);
    }

    static void BuildClinicRoom()
    {
        // Load textures
        Texture2D floorColor = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/FLOORTILE/Tiles107_1K-PNG_Color.png");
        Texture2D floorNormal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/FLOORTILE/Tiles107_1K-PNG_NormalGL.png");
        Texture2D wallColor = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/WALLSTEXTURE/Wallpaper001A_1K-PNG_Color.png");
        Texture2D wallNormal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/WALLSTEXTURE/Wallpaper001A_1K-PNG_NormalGL.png");

        // Floor material
        Material floorMat = new Material(GetShader());
        floorMat.name = "ClinicFloorMat";
        if (floorColor) SetMatTexture(floorMat, floorColor);
        SetMatNormal(floorMat, floorNormal);
        SetMatSmoothness(floorMat, 0.6f);
        floorMat.mainTextureScale = new Vector2(4, 4);
        SaveMat(floorMat, "Assets/Materials/ClinicFloorMat.mat");

        // Wall material
        Material wallMat = new Material(GetShader());
        wallMat.name = "ClinicWallMat";
        if (wallColor) SetMatTexture(wallMat, wallColor);
        SetMatNormal(wallMat, wallNormal);
        wallMat.mainTextureScale = new Vector2(4, 2);
        SaveMat(wallMat, "Assets/Materials/ClinicWallMat.mat");

        // Ceiling material
        Material ceilMat = new Material(GetShader());
        ceilMat.name = "CeilingMat";
        SetMatColor(ceilMat, new Color(0.95f, 0.95f, 0.97f));
        SaveMat(ceilMat, "Assets/Materials/CeilingMat.mat");

        // Floor (10x10 meters - default Plane is 10x10, so scale 1 is 10m)
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "ClinicFloor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = Vector3.one;
        floor.GetComponent<Renderer>().sharedMaterial = floorMat;

        // Walls (4 meters high, surrounding the 10x10 floor)
        MakeWall("WallBack",  new Vector3(0, 2f, 5),   new Vector3(10, 4, 0.2f), wallMat);
        MakeWall("WallLeft",  new Vector3(-5, 2f, 0),  new Vector3(0.2f, 4, 10), wallMat);
        MakeWall("WallRight", new Vector3(5, 2f, 0),   new Vector3(0.2f, 4, 10), wallMat);
        MakeWall("WallFront", new Vector3(0, 2f, -5),  new Vector3(10, 4, 0.2f), wallMat);

        // Ceiling (Using a Cube so it's visible from below)
        var ceil = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ceil.name = "Ceiling";
        ceil.transform.position = new Vector3(0, 4, 0); // 4 meters high
        ceil.transform.localScale = new Vector3(10, 0.2f, 10);
        ceil.GetComponent<Renderer>().sharedMaterial = ceilMat;
    }

    static void SetupLighting()
    {
        var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (var l in lights)
            if (l.type == LightType.Directional) { l.intensity = 1.0f; l.color = new Color(0.95f, 0.97f, 1f); }

        // Overhead clinic light
        var oh = new GameObject("ClinicLight");
        var pl = oh.AddComponent<Light>();
        pl.type = LightType.Point; pl.range = 10f; pl.intensity = 1f;
        pl.color = new Color(0.95f, 1f, 0.95f);
        oh.transform.position = new Vector3(0, 3.5f, 0);

        // Procedure spot lamp
        var lamp = new GameObject("ProcedureLamp");
        var sl = lamp.AddComponent<Light>();
        sl.type = LightType.Spot; sl.range = 5f; sl.spotAngle = 45f; sl.intensity = 2f;
        lamp.transform.position = new Vector3(0, 2.5f, 0.5f);
        lamp.transform.rotation = Quaternion.Euler(70, 0, 0);
    }

    static void MakeWall(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name; w.transform.position = pos; w.transform.localScale = scale;
        w.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static GameObject SetupChair()
    {
        // Load actual chair model
        string chairPath = "Assets/Models/Environment/Chair/DentalChair.obj";
        var chairPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(chairPath);
        
        GameObject chair;
        if (chairPrefab != null)
        {
            chair = (GameObject)PrefabUtility.InstantiatePrefab(chairPrefab);
            chair.name = "DentalChair";
            // The previous 0.015 was too small, original 1 was too big (10m). Let's use 0.2 (~2m long)
            chair.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f); 
        }
        else
        {
            chair = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chair.name = "DentalChairPlaceholder";
            chair.transform.localScale = new Vector3(0.8f, 0.5f, 2f);
        }

        chair.transform.position = new Vector3(0, 0, 0);
        chair.transform.rotation = Quaternion.Euler(0, 180, 0); // Face towards doctor

        // Fix materials
        Material chairMat = new Material(GetShader());
        SetMatColor(chairMat, new Color(0.85f, 0.9f, 0.95f)); // Light medical blue/white
        SetMatSmoothness(chairMat, 0.7f);
        SaveMat(chairMat, "Assets/Materials/ChairMatFixed.mat");
        
        foreach (var rend in chair.GetComponentsInChildren<Renderer>())
            rend.sharedMaterial = chairMat;

        Debug.Log("[DENTAVERSE] ✅ Dental Chair loaded and scaled");
        return chair;
    }

    static GameObject SetupPatient()
    {
        var root = new GameObject("Patient");
        // Place the patient on the chair. Chair is at 0,0,0. Patient body needs to be laying down.
        root.transform.position = new Vector3(0, 0.8f, -0.2f); 

        // Load patient body model
        string patientPath = "Assets/Models/Patient/anderson.fbx";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(patientPath);
        if (prefab != null)
        {
            var body = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            body.name = "PatientBody";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = Vector3.zero;
            // Rotate X by -70 to make them lie backwards in the chair
            body.transform.localRotation = Quaternion.Euler(-70, 180, 0);
            body.transform.localScale = new Vector3(1f, 1f, 1f); 
            Debug.Log("[DENTAVERSE] ✅ Patient body loaded and laid down");
        }

        root.AddComponent<Animator>();
        var pc = root.AddComponent<PatientController>();
        root.AddComponent<AudioSource>();

        return root;
    }

    static GameObject SetupMouthModel(Transform patientRoot)
    {
        // Load the detailed mouth model with texture
        string mouthPath = "Assets/Models/Patient/Meshy_AI_Full_Mouth_Dental_Mod_0427191407_texture_obj/Meshy_AI_Full_Mouth_Dental_Mod_0427191407_texture.obj";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(mouthPath);
        
        GameObject mouth = null;
        if (prefab != null)
        {
            mouth = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            mouth.name = "MouthModel";
            mouth.transform.SetParent(patientRoot);
            
            // Move up to where the head should be when laying back
            mouth.transform.localPosition = new Vector3(0, 0.7f, -0.8f); 
            mouth.transform.localRotation = Quaternion.Euler(70, 180, 0); // Straighten it out
            mouth.transform.localScale = Vector3.one * 0.05f; // Small scale to fit the head

            // Apply the included texture
            string texPath = "Assets/Models/Patient/Meshy_AI_Full_Mouth_Dental_Mod_0427191407_texture_obj/Meshy_AI_Full_Mouth_Dental_Mod_0427191407_texture.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                Material mouthMat = new Material(GetShader());
                SetMatTexture(mouthMat, tex);
                SetMatSmoothness(mouthMat, 0.4f);
                SaveMat(mouthMat, "Assets/Materials/MouthMat.mat");

                foreach (var rend in mouth.GetComponentsInChildren<Renderer>())
                    rend.sharedMaterial = mouthMat;

                Debug.Log("[DENTAVERSE] ✅ Mouth model loaded with texture");
            }
        }
        else
        {
            mouth = new GameObject("MouthModel");
            mouth.transform.SetParent(patientRoot);
            mouth.transform.localPosition = new Vector3(0, 0.7f, -0.8f);
        }
        return mouth;
    }

    static void SetupTools()
    {
        // Tool tray
        var tray = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tray.name = "ToolsTray";
        tray.transform.position = new Vector3(1.2f, 1.0f, 0.5f); // Next to the chair
        tray.transform.localScale = new Vector3(0.6f, 0.03f, 0.3f);
        var trayMat = new Material(GetShader());
        SetMatColor(trayMat, new Color(0.75f, 0.75f, 0.78f));
        trayMat.SetFloat("_Metallic", 0.9f);
        SetMatSmoothness(trayMat, 0.8f);
        SaveMat(trayMat, "Assets/Materials/TrayMat.mat");
        tray.GetComponent<Renderer>().sharedMaterial = trayMat;

        // Load actual tool models
        LoadTool("Mirror", ToolType.Mirror, "Assets/Models/Dental Tools/Mirror.fbx", new Vector3(1.0f, 1.05f, 0.5f));
        LoadTool("Scaler", ToolType.Scaler, "Assets/Models/Dental Tools/Scaler.obj", new Vector3(1.1f, 1.05f, 0.5f));
        LoadTool("Drill",  ToolType.Drill,  "Assets/Models/Dental Tools/Drill.fbx",  new Vector3(1.2f, 1.05f, 0.5f));

        // Filling tool from prefab or FBX
        var fillingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/PreFabs/FillingTool.prefab");
        if (fillingPrefab == null) fillingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Dental Tools/FillingTool.fbx");
        
        if (fillingPrefab != null)
        {
            var ft = (GameObject)PrefabUtility.InstantiatePrefab(fillingPrefab);
            ft.name = "FillingTool";
            ft.transform.position = new Vector3(1.3f, 1.05f, 0.5f);
            ft.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f); // Scale down massive tools
            
            var dt = ft.AddComponent<DentalTool>();
            dt.toolType = ToolType.Filling;
            ft.AddComponent<ToolHighlighter>();
            
            var rb = ft.GetComponent<Rigidbody>();
            if (!rb) rb = ft.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.useGravity = false;
            
            if (!ft.GetComponent<Collider>())
            {
                var col = ft.AddComponent<BoxCollider>();
                col.size = Vector3.one * 0.1f;
            }

            Debug.Log("[DENTAVERSE] ✅ Filling Tool loaded");
        }
    }

    static void LoadTool(string name, ToolType type, string path, Vector3 pos)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        GameObject tool;

        if (prefab != null)
        {
            tool = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            tool.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f); // Scale down massive tools!
            Debug.Log("[DENTAVERSE] ✅ Loaded and scaled down: " + name);
        }
        else
        {
            tool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tool.transform.localScale = new Vector3(0.02f, 0.08f, 0.02f);
            Debug.LogWarning("[DENTAVERSE] Using placeholder for: " + name);
        }

        tool.name = name;
        tool.transform.position = pos;

        var dt = tool.AddComponent<DentalTool>();
        dt.toolType = type;
        tool.AddComponent<ToolHighlighter>();

        var rb = tool.GetComponent<Rigidbody>();
        if (!rb) rb = tool.AddComponent<Rigidbody>();
        rb.isKinematic = true; rb.useGravity = false;

        if (!tool.GetComponent<Collider>())
        {
            var col = tool.AddComponent<BoxCollider>();
            col.size = Vector3.one * 0.1f;
        }

        if (type == ToolType.Drill)
        {
            var de = tool.AddComponent<DrillEffect>();
            de.drillAudioSource = tool.AddComponent<AudioSource>();
        }
    }

    static void SetupGreetingTrigger()
    {
        var go = new GameObject("GreetingTrigger");
        go.transform.position = new Vector3(0, 1, 1);
        var col = go.AddComponent<SphereCollider>();
        col.radius = 1.5f; col.isTrigger = true;
        go.AddComponent<GreetingTrigger>();
    }

    static void SetupMouthZones(Transform mouth)
    {
        // Attach zones to the mouth model itself, making them small
        MakeZone("PlaqueZone",  mouth, ZoneType.PlaqueArea,  new Vector3(0, 0, 0.1f),    new Vector3(0.1f, 0.1f, 0.1f));
        MakeZone("CavityZone",  mouth, ZoneType.CavityArea,  new Vector3(0.1f, 0, 0),    new Vector3(0.1f, 0.1f, 0.1f));
        MakeZone("FillingZone", mouth, ZoneType.FillingArea, new Vector3(-0.1f, 0, 0),   new Vector3(0.1f, 0.1f, 0.1f));
        MakeZone("HealthyZone", mouth, ZoneType.HealthyArea, new Vector3(0, 0.1f, 0),    new Vector3(0.1f, 0.1f, 0.1f));
    }

    static void MakeZone(string name, Transform parent, ZoneType type, Vector3 lp, Vector3 sz)
    {
        var zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = name;
        zone.transform.SetParent(parent);
        zone.transform.localPosition = lp;
        zone.transform.localScale = sz;

        var rend = zone.GetComponent<Renderer>();
        var mat = new Material(GetShader());
        Color c = type == ZoneType.HealthyArea ? new Color(0.3f, 1f, 0.3f, 0.3f) : new Color(1f, 0.3f, 0.3f, 0.4f);
        SetMatColor(mat, c);
        if (IsURP())
        {
            mat.SetFloat("_Surface", 1); // Transparent
            mat.SetFloat("_Blend", 0);   // Alpha
            mat.SetFloat("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
        else
        {
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
        rend.material = mat;

        zone.GetComponent<BoxCollider>().isTrigger = true;
        var mz = zone.AddComponent<MouthZone>();
        mz.zoneType = type;
        mz.zoneRenderer = rend;
    }

    static GameObject SetupManagers(GameObject patient)
    {
        var mgr = new GameObject("--- GAME MANAGERS ---");

        var pm = mgr.AddComponent<ProcedureManager>();
        var sm = mgr.AddComponent<ScoreManager>();
        var um = mgr.AddComponent<UIManager>();
        var am = mgr.AddComponent<AudioManager>();
        mgr.AddComponent<HapticFeedback>();

        pm.scoreManager = sm;
        pm.uiManager = um;
        sm.uiManager = um;
        pm.patient = patient.GetComponent<PatientController>();

        var audioChild = new GameObject("AudioSources");
        audioChild.transform.SetParent(mgr.transform);
        am.sirenSource = audioChild.AddComponent<AudioSource>();
        am.successSource = audioChild.AddComponent<AudioSource>();
        am.drillSource = audioChild.AddComponent<AudioSource>();
        am.patientAudioSource = patient.GetComponent<AudioSource>();

        // Auto-wire audio clips
        am.sirenClip = LoadAudioClip("siren");
        am.completionClip = LoadAudioClip("successful");
        am.painClip = LoadAudioClip("pain");

        // Wire drill loop to DrillEffect if found
        var drillClip = LoadAudioClip("dental_drill");
        var drillTool = Object.FindObjectsByType<DrillEffect>(FindObjectsSortMode.None);
        if (drillTool.Length > 0 && drillClip != null)
            drillTool[0].drillLoopClip = drillClip;

        Debug.Log("[DENTAVERSE] ✅ Audio clips auto-wired!");

        return mgr;
    }

    static void SetupUI(GameObject mgr)
    {
        var um = mgr.GetComponent<UIManager>();

        // Instructions canvas
        var canvas = new GameObject("InstructionsCanvas");
        var c = canvas.AddComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        var cr = canvas.GetComponent<RectTransform>();
        cr.position = new Vector3(0, 1.8f, 1.5f); // Floating in front of the user
        cr.sizeDelta = new Vector2(800, 300);
        cr.localScale = Vector3.one * 0.0015f; 

        // BG
        var bg = new GameObject("BG");
        bg.transform.SetParent(canvas.transform, false);
        var img = bg.AddComponent<UnityEngine.UI.Image>();
        img.color = new Color(0, 0.05f, 0.15f, 0.85f);
        Stretch(bg);

        // Instructions text
        um.instructionsText = MakeText("InstructionsText", canvas.transform, "Welcome to DENTAVERSE", 36, Color.white,
            new Vector2(0.05f, 0.4f), new Vector2(0.95f, 0.9f));

        // Score
        um.scoreText = MakeText("ScoreText", canvas.transform, "Score: 0", 28, new Color(0.3f, 1f, 0.5f),
            new Vector2(0.6f, 0.05f), new Vector2(0.95f, 0.35f));

        // Warning
        um.warningText = MakeText("WarningText", canvas.transform, "", 32, new Color(1f, 0.2f, 0.2f),
            new Vector2(0.05f, 0.05f), new Vector2(0.6f, 0.35f));
        um.warningText.gameObject.SetActive(false);

        // Completion panel
        var comp = new GameObject("CompletionCanvas");
        var cc = comp.AddComponent<Canvas>();
        cc.renderMode = RenderMode.WorldSpace;
        comp.AddComponent<UnityEngine.UI.CanvasScaler>();
        var ccr = comp.GetComponent<RectTransform>();
        ccr.position = new Vector3(0, 1.8f, 1.2f);
        ccr.sizeDelta = new Vector2(600, 400);
        ccr.localScale = Vector3.one * 0.002f;

        var cbg = new GameObject("CompBG");
        cbg.transform.SetParent(comp.transform, false);
        cbg.AddComponent<UnityEngine.UI.Image>().color = new Color(0.05f, 0.3f, 0.1f, 0.9f);
        Stretch(cbg);

        MakeText("Title", comp.transform, "Procedure Successful!", 48, new Color(0.5f, 1f, 0.6f),
            new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.9f));
        um.finalScoreText = MakeText("FinalScore", comp.transform, "Final Score: 0", 40, Color.white,
            new Vector2(0.1f, 0.15f), new Vector2(0.9f, 0.45f));
        um.completionPanel = comp;
        comp.SetActive(false);
    }

    static void SetupIntro(GameObject mgr)
    {
        var um = mgr.GetComponent<UIManager>();
        var introObj = new GameObject("IntroSequence");
        var intro = introObj.AddComponent<IntroSequence>();
        intro.uiManager = um;

        var fadeCanvas = new GameObject("FadeCanvas");
        var fc = fadeCanvas.AddComponent<Canvas>();
        fc.renderMode = RenderMode.WorldSpace;
        fadeCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        var fr = fadeCanvas.GetComponent<RectTransform>();
        fr.position = new Vector3(0, 1.6f, 0.5f);
        fr.sizeDelta = new Vector2(400, 400);
        fr.localScale = Vector3.one * 0.005f;

        var fp = new GameObject("FadePanel");
        fp.transform.SetParent(fadeCanvas.transform, false);
        fp.AddComponent<UnityEngine.UI.Image>().color = Color.black;
        Stretch(fp);

        var cg = fadeCanvas.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        intro.fadePanel = cg;
    }

    // --- Utilities ---
    static TextMeshProUGUI MakeText(string name, Transform parent, string text, int size, Color color, Vector2 aMin, Vector2 aMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return tmp;
    }

    static void Stretch(GameObject go)
    {
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    static void SaveMat(Material mat, string path)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) { UnityEditor.EditorUtility.CopySerialized(mat, existing); return; }
        AssetDatabase.CreateAsset(mat, path);
    }

    static AudioClip LoadAudioClip(string nameContains)
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" });
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.ToLower().Contains(nameContains.ToLower()))
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip != null)
                {
                    Debug.Log("[DENTAVERSE] 🔊 Loaded audio: " + path);
                    return clip;
                }
            }
        }
        Debug.LogWarning("[DENTAVERSE] Audio clip not found containing: " + nameContains);
        return null;
    }
}
