
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using OpenFrontier.IP.Engine;

public class UnitPrefabInspector : EditorWindow
{
    private class UnitInfo
    {
        public string prefabPath;
        public string objectPath;
        public Vector3 scale;
        public float unitRadius;
        public string colliderInfo;
    }

    private readonly List<UnitInfo> results = new List<UnitInfo>();

    private Vector2 scrollPosition;
    private int prefabCount;

    [MenuItem("Window/Open Frontier/Unit Prefab Inspector")]
    public static void ShowWindow()
    {
        GetWindow<UnitPrefabInspector>("Unit Prefab Inspector");
    }

    private void OnEnable()
    {
        ScanPrefabs();
    }

    private void OnProjectChange()
    {
        ScanPrefabs();
        Repaint();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField(
            "Unit Prefab Inspector",
            EditorStyles.boldLabel
        );

        EditorGUILayout.LabelField(
            $"Prefabs scanned: {prefabCount} | Matching objects: {results.Count}"
        );

        if (GUILayout.Button("Refresh"))
        {
            ScanPrefabs();
        }

        EditorGUILayout.Space();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        foreach (UnitInfo info in results)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField(
                info.objectPath,
                EditorStyles.boldLabel
            );

            EditorGUILayout.LabelField("Prefab", info.prefabPath);

            EditorGUILayout.LabelField(
                "Transform Scale",
                info.scale.ToString("F3")
            );

            EditorGUILayout.LabelField(
                "Unit Radius",
                info.unitRadius.ToString("F3")
            );

            EditorGUILayout.LabelField(
                "Colliders",
                info.colliderInfo
            );

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndScrollView();
    }


    private void ScanPrefabs()
    {
        results.Clear();
        prefabCount = 0;

        string folder = "Assets/InterstellarPilot2/Extracted/GameObject";

        string[] prefabGuids = AssetDatabase.FindAssets(
            "t:Prefab",
            new[] { folder }
        );

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            // Filter by PREFAB ASSET filename, not child GameObject name.
            string prefabName =
                System.IO.Path.GetFileNameWithoutExtension(path);

            if (!prefabName.StartsWith(
                "Unit",
                StringComparison.OrdinalIgnoreCase))
                continue;

            GameObject prefab = null;

            try
            {
                prefab = PrefabUtility.LoadPrefabContents(path);

                if (prefab == null)
                    continue;

                prefabCount++;

                Transform[] transforms =
                    prefab.GetComponentsInChildren<Transform>(true);

                foreach (Transform t in transforms)
                {
                    GameObject go = t.gameObject;

                    Unit unit = go.GetComponent<Unit>();

                    UnitComponentHolder holder =
                        go.GetComponent<UnitComponentHolder>();

                    if (unit == null || holder == null)
                        continue;

                    Collider[] colliders =
                        go.GetComponents<Collider>();

                    string colliderInfo = "";

                    if (colliders.Length == 0)
                    {
                        colliderInfo = "None";
                    }
                    else
                    {
                        foreach (Collider col in colliders)
                        {
                            colliderInfo += col.GetType().Name;

                            if (col is CapsuleCollider capsule)
                            {
                                colliderInfo +=
                                    $" (Radius: {capsule.radius:F3}, " +
                                    $"Height: {capsule.height:F3})";
                            }
                            else if (col is SphereCollider sphere)
                            {
                                colliderInfo +=
                                    $" (Radius: {sphere.radius:F3})";
                            }

                            colliderInfo += "\n";
                        }
                    }

                    results.Add(new UnitInfo
                    {
                        prefabPath = path,
                        objectPath = GetHierarchyPath(t),
                        scale = go.transform.localScale,
                        unitRadius = unit.Radius,
                        colliderInfo = colliderInfo
                    });
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to scan prefab: {path}\n{e}");
            }
            finally
            {
                if (prefab != null)
                    PrefabUtility.UnloadPrefabContents(prefab);
            }
        }

        // Alphabetical sorting by GameObject hierarchy path.
        results.Sort((a, b) =>
            string.Compare(
                a.objectPath,
                b.objectPath,
                StringComparison.OrdinalIgnoreCase
            )
        );

        Debug.Log(
            $"Unit Prefab Inspector: Scanned {prefabCount} Unit prefabs. " +
            $"Found {results.Count} matching GameObjects."
        );

        Repaint();
    }


    private string GetHierarchyPath(Transform t)
    {
        string path = t.name;

        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }

        return path;
    }
}
