using OpenFrontier.IP.Engine;
using UnityEditor;
using UnityEngine;

public class BulkScanRangeEditor : EditorWindow
{
    private float newScanRange = 100f;
    private float multiplier = 2f;
    private bool useMultiplier = false;

    [MenuItem("Tools/Bulk Modify Scan Range")]
    public static void ShowWindow()
    {
        GetWindow<BulkScanRangeEditor>("Bulk Scan Range");
    }

    private void OnGUI()
    {
        GUILayout.Label("Modify UnitComponentHolder Scan Range", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        useMultiplier = EditorGUILayout.Toggle("Multiply Existing Value", useMultiplier);

        if (useMultiplier)
        {
            multiplier = EditorGUILayout.FloatField("Multiplier", multiplier);
        }
        else
        {
            newScanRange = EditorGUILayout.FloatField("New Scan Range", newScanRange);
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("Apply to All Prefabs in Project", GUILayout.Height(30)))
        {
            ModifyAllPrefabs();
        }

        if (GUILayout.Button("Apply to All Objects in Open Scene", GUILayout.Height(30)))
        {
            ModifySceneObjects();
        }
    }

    private void ModifyAllPrefabs()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        int modifiedCount = 0;

        try
        {
            AssetDatabase.StartAssetEditing();

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                EditorUtility.DisplayProgressBar("Updating Prefabs", path, (float)i / guids.Length);

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                // Includes children in case UnitComponentHolder is on a child object
                UnitComponentHolder[] holders = prefab.GetComponentsInChildren<UnitComponentHolder>(true);
                bool prefabModified = false;

                foreach (var holder in holders)
                {
                    if (UpdateHolder(holder))
                    {
                        prefabModified = true;
                        modifiedCount++;
                    }
                }

                if (prefabModified)
                {
                    PrefabUtility.SavePrefabAsset(prefab);
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
        }

        Debug.Log($"[BulkScanRange] Updated {modifiedCount} UnitComponentHolder components across project prefabs.");
    }

    private void ModifySceneObjects()
    {
        UnitComponentHolder[] holders = FindObjectsByType<UnitComponentHolder>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int modifiedCount = 0;

        foreach (var holder in holders)
        {
            Undo.RecordObject(holder, "Bulk Modify Scan Range");
            if (UpdateHolder(holder))
            {
                EditorUtility.SetDirty(holder);
                modifiedCount++;
            }
        }

        Debug.Log($"[BulkScanRange] Updated {modifiedCount} UnitComponentHolder components in the active scene.");
    }

    private bool UpdateHolder(UnitComponentHolder holder)
    {
        SerializedObject so = new SerializedObject(holder);
        // Unity serializes "Scan Range" from either "scanRange" or "ScanRange"
        SerializedProperty prop = so.FindProperty("scanRange") ?? so.FindProperty("ScanRange");

        if (prop == null)
        {
            Debug.LogWarning($"Could not find 'scanRange' property on {holder.name}. Check the exact variable name in UnitComponentHolder.cs.");
            return false;
        }

        if (prop.propertyType == SerializedPropertyType.Float)
        {
            prop.floatValue = useMultiplier ? prop.floatValue * multiplier : newScanRange;
        }
        else if (prop.propertyType == SerializedPropertyType.Integer)
        {
            prop.intValue = useMultiplier ? Mathf.RoundToInt(prop.intValue * multiplier) : Mathf.RoundToInt(newScanRange);
        }

        so.ApplyModifiedProperties();
        return true;
    }
}