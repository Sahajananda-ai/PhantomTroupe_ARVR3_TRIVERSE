using UnityEngine;
using UnityEditor;

public class FixPhysicsSetup : EditorWindow
{
    [MenuItem("VR Dentist/Fix Tool Physics & Colliders")]
    public static void FixPhysics()
    {
        Debug.Log("[DENTAVERSE] Fixing Physics Settings (No-Scatter Mode)...");

        // 1. Find the Tray
        GameObject tray = GameObject.Find("ToolsTray") ?? GameObject.Find("Tray") ?? GameObject.Find("DentalTray");
        
        if (tray != null)
        {
            // Remove tray rigidbody
            Rigidbody trayRb = tray.GetComponent<Rigidbody>();
            if (trayRb != null) DestroyImmediate(trayRb);

            // Ensure it has a box collider that is NOT a trigger
            BoxCollider trayCol = tray.GetComponent<BoxCollider>();
            if (trayCol == null) trayCol = tray.AddComponent<BoxCollider>();
            trayCol.isTrigger = false;
        }
        else
        {
            Debug.LogWarning("[DENTAVERSE] Could not find the Tray!");
        }

        // 2. Fix the Tools
        string[] toolNames = { "Mirror", "Scaler", "Drill", "FillingTool", "FillingTool (2)" };
        
        for (int i = 0; i < toolNames.Length; i++)
        {
            GameObject tool = GameObject.Find(toolNames[i]);
            if (tool != null)
            {
                // -- FIX SCATTERING BY MAKING THEM KINEMATIC --
                // In VR, it's best to have tools start as kinematic (floating/frozen in place)
                // When you grab them, the XR Grab Interactable will automatically handle the physics!
                Rigidbody rb = tool.GetComponent<Rigidbody>();
                if (rb == null) rb = tool.AddComponent<Rigidbody>();
                rb.useGravity = false;
                rb.isKinematic = true; 
                rb.mass = 1f;

                // -- DESTROY HIDDEN COLLIDERS --
                // FBX models sometimes import with giant invisible mesh colliders that cause explosions.
                foreach(var mc in tool.GetComponents<MeshCollider>()) DestroyImmediate(mc);
                foreach(var sc in tool.GetComponents<SphereCollider>()) DestroyImmediate(sc);

                // -- ADD ONE PERFECT TINY BOX COLLIDER --
                BoxCollider col = tool.GetComponent<BoxCollider>();
                if (col == null) col = tool.AddComponent<BoxCollider>();
                col.isTrigger = false;
                
                // Make the box incredibly small so they physically cannot touch each other
                col.size = new Vector3(0.02f, 0.02f, 0.02f); 
                col.center = Vector3.zero;

                // -- LINE THEM UP NEATLY --
                if (tray != null)
                {
                    // Place them exactly relative to the tray, regardless of where the tray is
                    // X offset to space them out, Y offset to lift them 5cm above the tray
                    tool.transform.position = tray.transform.position + new Vector3(-0.2f + (i * 0.1f), 0.05f, 0);
                    
                    // Lay them flat
                    tool.transform.rotation = Quaternion.Euler(0, 0, 90); 
                }

                Debug.Log($"[DENTAVERSE] ✅ Froze physics and aligned: {tool.name}");
            }
        }

        Debug.Log("[DENTAVERSE] Physics fixed! The tools are now frozen in place and will not scatter.");
    }
}
