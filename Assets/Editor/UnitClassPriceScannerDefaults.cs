using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Persistent default-value storage.
// Stored in ProjectSettings and survives EditorWindow closure.
[FilePath("ProjectSettings/UnitClassPriceScannerDefaults.asset",
    FilePathAttribute.Location.ProjectFolder)]
public class UnitClassPriceScannerDefaults :
    ScriptableSingleton<UnitClassPriceScannerDefaults>
{
    [Serializable]
    public class DefaultEntry
    {
        public string Key;
        public int BaseCost;
        public int RpCost;
        public int SaleCost;
    }

    public List<DefaultEntry> Values = new List<DefaultEntry>();

    public void SaveDefaults(List<UnitClassPriceScanner.UnitEntry> entries)
    {
        Values.Clear();

        foreach (var entry in entries)
        {
            Values.Add(new DefaultEntry
            {
                Key = entry.Key,
                BaseCost = entry.BaseCost,
                RpCost = entry.RpCost,
                SaleCost = entry.SaleCost
            });
        }

        Save(true);
    }

    public DefaultEntry FindDefault(string key)
    {
        return Values.Find(x => x.Key == key);
    }
}

public class UnitClassPriceScanner : EditorWindow
{
    [Serializable]
    public class UnitEntry
    {
        public string ObjectName;
        public string ClassName;

        public int BaseCost;
        public int RpCost;
        public int SaleCost;

        public string AssetPath;
        public string HierarchyPath;
        public int ComponentIndex;

        public string Key
        {
            get
            {
                return AssetPath + "|" +
                       HierarchyPath + "|" +
                       ComponentIndex;
            }
        }
    }

    private enum SortMode
    {
        ObjectName,
        ClassName,
        BaseCost,
        RpCost,
        SaleCost
    }

    private List<UnitEntry> entries = new List<UnitEntry>();

    private Vector2 scrollPosition;
    private string searchFilter = "";

    private SortMode currentSort = SortMode.BaseCost;
    private bool ascending = false;

    private bool showMassEditing = true;

    [MenuItem("Tools/Unit Class Price Scanner")]
    public static void ShowWindow()
    {
        UnitClassPriceScanner window =
            GetWindow<UnitClassPriceScanner>("Unit Price Scanner");

        window.minSize = new Vector2(880, 520);
        window.ScanPrefabs();
    }

    private void OnGUI()
    {
        DrawToolbar();

        EditorGUILayout.Space(5);

        DrawStatistics();

        EditorGUILayout.Space(5);

        DrawMassEditing();

        EditorGUILayout.Space(5);

        DrawTableHeader();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        List<UnitEntry> filtered = GetFilteredEntries();

        foreach (UnitEntry entry in filtered)
        {
            DrawEntry(entry);
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "Showing " + filtered.Count +
            " of " + entries.Count + " unit classes",
            EditorStyles.miniLabel);
    }

    // ---------------------------------------------------------
    // TOOLBAR
    // ---------------------------------------------------------

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        if (GUILayout.Button("Scan Prefabs", EditorStyles.toolbarButton))
        {
            ScanPrefabs();
        }

        GUILayout.Space(10);

        GUILayout.Label("Search:", GUILayout.Width(45));

        searchFilter = GUILayout.TextField(
            searchFilter,
            EditorStyles.toolbarSearchField);

        if (GUILayout.Button("Clear", EditorStyles.toolbarButton))
        {
            searchFilter = "";
            GUI.FocusControl(null);
        }

        EditorGUILayout.EndHorizontal();
    }

    // ---------------------------------------------------------
    // STATISTICS
    // ---------------------------------------------------------

    private void DrawStatistics()
    {
        if (entries.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No UnitClass components found.",
                MessageType.Info);

            return;
        }

        UnitEntry lowestBase = entries[0];
        UnitEntry highestBase = entries[0];

        UnitEntry lowestRp = entries[0];
        UnitEntry highestRp = entries[0];

        UnitEntry lowestSale = entries[0];
        UnitEntry highestSale = entries[0];

        foreach (UnitEntry entry in entries)
        {
            if (entry.BaseCost < lowestBase.BaseCost)
                lowestBase = entry;

            if (entry.BaseCost > highestBase.BaseCost)
                highestBase = entry;

            if (entry.RpCost < lowestRp.RpCost)
                lowestRp = entry;

            if (entry.RpCost > highestRp.RpCost)
                highestRp = entry;

            if (entry.SaleCost < lowestSale.SaleCost)
                lowestSale = entry;

            if (entry.SaleCost > highestSale.SaleCost)
                highestSale = entry;
        }

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            "Total Unit Classes: " + entries.Count);

        EditorGUILayout.LabelField(
            "Base Cost Range: " + lowestBase.BaseCost.ToString("N0") +
            " (" + GetDisplayName(lowestBase) + ")  —  " +
            highestBase.BaseCost.ToString("N0") +
            " (" + GetDisplayName(highestBase) + ")");

        EditorGUILayout.LabelField(
            "RP Cost Range: " + lowestRp.RpCost.ToString("N0") +
            " (" + GetDisplayName(lowestRp) + ")  —  " +
            highestRp.RpCost.ToString("N0") +
            " (" + GetDisplayName(highestRp) + ")");

        EditorGUILayout.LabelField(
            "Sale Cost Range: " + lowestSale.SaleCost.ToString("N0") +
            " (" + GetDisplayName(lowestSale) + ")  —  " +
            highestSale.SaleCost.ToString("N0") +
            " (" + GetDisplayName(highestSale) + ")");

        EditorGUILayout.EndVertical();
    }

    private string GetDisplayName(UnitEntry entry)
    {
        return string.IsNullOrWhiteSpace(entry.ClassName) || entry.ClassName == "(Unknown)"
            ? entry.ObjectName
            : entry.ClassName;
    }

    // ---------------------------------------------------------
    // MASS EDITING
    // ---------------------------------------------------------

    private void DrawMassEditing()
    {
        showMassEditing = EditorGUILayout.Foldout(
            showMassEditing,
            "Mass Editing / Default Values",
            true);

        if (!showMassEditing)
            return;

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        DrawFieldMassButtons("Base Cost", "BaseCost");
        EditorGUILayout.Space(5);

        DrawFieldMassButtons("RP Cost", "RpCost");
        EditorGUILayout.Space(5);

        DrawFieldMassButtons("Sale Cost", "SaleCost");
        EditorGUILayout.Space(8);

        EditorGUILayout.LabelField(
            "Default Values",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Set Defaults (Save Current Values)"))
        {
            if (EditorUtility.DisplayDialog(
                "Save Default Values",
                "Save the current BaseCost, RpCost, and SaleCost of all scanned unit classes as defaults?",
                "Save Defaults",
                "Cancel"))
            {
                UnitClassPriceScannerDefaults.instance.SaveDefaults(entries);

                Debug.Log(
                    "Unit Class Scanner: Default values saved.");
            }
        }

        if (GUILayout.Button("Restore Defaults"))
        {
            RestoreDefaults();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void DrawFieldMassButtons(string label, string fieldKey)
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Multiply ×10"))
            ApplyMassEdit(fieldKey, 10);

        if (GUILayout.Button("Divide ÷10 (Floor Int)"))
            ApplyMassEdit(fieldKey, 0);

        EditorGUILayout.EndHorizontal();
    }

    private void ApplyMassEdit(string field, int operation)
    {
        if (entries.Count == 0)
            return;

        string operationName = operation == 10
            ? "multiply by 10"
            : "divide by 10 (rounded down to nearest int)";

        if (!EditorUtility.DisplayDialog(
            "Mass Edit Unit Classes",
            "This will " + operationName +
            " the " + field +
            " of ALL " + entries.Count +
            " scanned unit classes.\n\n" +
            "This modifies prefab assets. Continue?",
            "Apply",
            "Cancel"))
        {
            return;
        }

        int modified = ModifyPrefabs(entry =>
        {
            if (field == "BaseCost")
                entry.BaseCost = CalculateIntEdit(entry.BaseCost, operation);
            else if (field == "RpCost")
                entry.RpCost = CalculateIntEdit(entry.RpCost, operation);
            else if (field == "SaleCost")
                entry.SaleCost = CalculateIntEdit(entry.SaleCost, operation);
        });

        ScanPrefabs();

        Debug.Log(
            "Unit Class Scanner: Modified " +
            modified + " unit classes. " +
            field + " " + operationName + ".");
    }

    private int CalculateIntEdit(int currentValue, int operation)
    {
        if (operation == 10)
        {
            long result = (long)currentValue * 10L;

            return (int)Math.Max(
                int.MinValue,
                Math.Min(int.MaxValue, result));
        }

        return Mathf.FloorToInt(currentValue / 10f);
    }

    private void RestoreDefaults()
    {
        var defaults = UnitClassPriceScannerDefaults.instance;

        if (defaults.Values.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "No Defaults Found",
                "No saved default values exist. Use Set Defaults first.",
                "OK");

            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Restore Default Values",
            "Restore BaseCost, RpCost, and SaleCost for unit classes with saved defaults?\n\n" +
            "Unit classes without saved defaults will remain unchanged.",
            "Restore",
            "Cancel"))
        {
            return;
        }

        int modified = ModifyPrefabs(entry =>
        {
            var saved = defaults.FindDefault(entry.Key);

            if (saved != null)
            {
                entry.BaseCost = saved.BaseCost;
                entry.RpCost = saved.RpCost;
                entry.SaleCost = saved.SaleCost;
            }
        });

        ScanPrefabs();

        Debug.Log(
            "Unit Class Scanner: Restored " +
            modified + " unit classes to their saved defaults.");
    }

    // ---------------------------------------------------------
    // PREFAB MODIFICATION
    // ---------------------------------------------------------

    private int ModifyPrefabs(Action<UnitEntry> modification)
    {
        int modified = 0;

        Dictionary<string, List<UnitEntry>> grouped =
            new Dictionary<string, List<UnitEntry>>();

        foreach (UnitEntry entry in entries)
        {
            if (!grouped.ContainsKey(entry.AssetPath))
                grouped.Add(entry.AssetPath, new List<UnitEntry>());

            grouped[entry.AssetPath].Add(entry);
        }

        int total = grouped.Count;
        int processed = 0;

        foreach (var group in grouped)
        {
            processed++;

            string path = group.Key;
            GameObject root = null;
            bool changed = false;

            try
            {
                EditorUtility.DisplayProgressBar(
                    "Editing Unit Classes",
                    path,
                    (float)processed / total);

                root = PrefabUtility.LoadPrefabContents(path);

                foreach (UnitEntry entry in group.Value)
                {
                    Transform target = FindTransform(
                        root.transform,
                        entry.HierarchyPath);

                    if (target == null)
                        continue;

                    Component component =
                        FindUnitComponent(target, entry.ComponentIndex);

                    if (component == null)
                        continue;

                    int oldBaseCost = entry.BaseCost;
                    int oldRpCost = entry.RpCost;
                    int oldSaleCost = entry.SaleCost;

                    modification(entry);

                    if (oldBaseCost == entry.BaseCost &&
                        oldRpCost == entry.RpCost &&
                        oldSaleCost == entry.SaleCost)
                        continue;

                    if (!SetMemberValue(component, "BaseCost", entry.BaseCost))
                        continue;

                    if (!SetMemberValue(component, "RpCost", entry.RpCost))
                        continue;

                    if (!SetMemberValue(component, "SaleCost", entry.SaleCost))
                        continue;

                    EditorUtility.SetDirty(component);

                    changed = true;
                    modified++;
                }

                if (changed)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    "Failed modifying prefab: " +
                    path + "\n" + exception);
            }
            finally
            {
                if (root != null)
                    PrefabUtility.UnloadPrefabContents(root);
            }
        }

        EditorUtility.ClearProgressBar();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return modified;
    }

    private bool SetMemberValue(
        Component component,
        string memberName,
        object value)
    {
        Type type = component.GetType();
        string camelCaseName = char.ToLowerInvariant(memberName[0]) + memberName.Substring(1);

        FieldInfo field = FindField(type, memberName) ?? FindField(type, camelCaseName);

        if (field != null)
        {
            field.SetValue(component, Convert.ChangeType(
                value, field.FieldType));

            return true;
        }

        PropertyInfo property =
            type.GetProperty(memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ??
            type.GetProperty(camelCaseName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (property != null && property.CanWrite)
        {
            property.SetValue(component, Convert.ChangeType(
                value, property.PropertyType));

            return true;
        }

        Debug.LogError(
            "Could not find writable member: " + memberName);

        return false;
    }

    // ---------------------------------------------------------
    // SCANNING
    // ---------------------------------------------------------

    private void ScanPrefabs()
    {
        entries.Clear();

        string[] prefabGUIDs =
            AssetDatabase.FindAssets("t:Prefab");

        try
        {
            for (int i = 0; i < prefabGUIDs.Length; i++)
            {
                string path =
                    AssetDatabase.GUIDToAssetPath(prefabGUIDs[i]);

                GameObject root = null;

                try
                {
                    EditorUtility.DisplayProgressBar(
                        "Scanning Unit Classes",
                        path,
                        (float)i / prefabGUIDs.Length);

                    root = PrefabUtility.LoadPrefabContents(path);

                    Component[] components =
                        root.GetComponentsInChildren<Component>(true);

                    foreach (Component component in components)
                    {
                        if (component == null ||
                            component.GetType().Name != "UnitClass")
                            continue;

                        object baseCostValue =
                            GetMemberValue(component, "BaseCost");

                        object rpCostValue =
                            GetMemberValue(component, "RpCost");

                        object saleCostValue =
                            GetMemberValue(component, "SaleCost");

                        object classNameValue =
                            GetMemberValue(component, "ClassName");

                        if (baseCostValue == null ||
                            rpCostValue == null ||
                            saleCostValue == null)
                            continue;

                        int baseCost = Convert.ToInt32(baseCostValue);
                        int rpCost = Convert.ToInt32(rpCostValue);
                        int saleCost = Convert.ToInt32(saleCostValue);

                        int componentIndex = GetUnitComponentIndex(
                            component);

                        string parsedClassName = classNameValue != null
                            ? classNameValue.ToString()
                            : "";

                        entries.Add(new UnitEntry
                        {
                            ObjectName = component.gameObject.name,

                            ClassName = string.IsNullOrWhiteSpace(parsedClassName)
                                ? "(Empty)"
                                : parsedClassName,

                            BaseCost = baseCost,
                            RpCost = rpCost,
                            SaleCost = saleCost,

                            AssetPath = path,
                            HierarchyPath = GetHierarchyPath(
                                component.transform,
                                root.transform),

                            ComponentIndex = componentIndex
                        });
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogError(
                        "Failed scanning prefab: " +
                        path + "\n" + exception);
                }
                finally
                {
                    if (root != null)
                        PrefabUtility.UnloadPrefabContents(root);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        SortEntries();

        Debug.Log(
            "Unit Class Scanner: Found " +
            entries.Count + " UnitClass components.");

        Repaint();
    }

    // ---------------------------------------------------------
    // HIERARCHY IDENTIFICATION
    // ---------------------------------------------------------

    private string GetHierarchyPath(
        Transform target,
        Transform root)
    {
        List<string> indices = new List<string>();

        Transform current = target;

        while (current != null && current != root)
        {
            indices.Insert(
                0,
                current.GetSiblingIndex().ToString());

            current = current.parent;
        }

        return string.Join("/", indices.ToArray());
    }

    private Transform FindTransform(
        Transform root,
        string hierarchyPath)
    {
        if (string.IsNullOrEmpty(hierarchyPath))
            return root;

        string[] indices = hierarchyPath.Split('/');

        Transform current = root;

        foreach (string indexString in indices)
        {
            int index;

            if (!int.TryParse(indexString, out index))
                return null;

            if (index < 0 || index >= current.childCount)
                return null;

            current = current.GetChild(index);
        }

        return current;
    }

    private int GetUnitComponentIndex(Component target)
    {
        Component[] components =
            target.gameObject.GetComponents<Component>();

        int index = 0;

        foreach (Component component in components)
        {
            if (component == null ||
                component.GetType().Name != "UnitClass")
                continue;

            if (component == target)
                return index;

            index++;
        }

        return -1;
    }

    private Component FindUnitComponent(
        Transform target,
        int componentIndex)
    {
        Component[] components =
            target.gameObject.GetComponents<Component>();

        int index = 0;

        foreach (Component component in components)
        {
            if (component == null ||
                component.GetType().Name != "UnitClass")
                continue;

            if (index == componentIndex)
                return component;

            index++;
        }

        return null;
    }

    // ---------------------------------------------------------
    // REFLECTION
    // ---------------------------------------------------------

    private object GetMemberValue(
        Component component,
        string memberName)
    {
        Type type = component.GetType();
        string camelCaseName = char.ToLowerInvariant(memberName[0]) + memberName.Substring(1);

        FieldInfo field = FindField(type, memberName) ?? FindField(type, camelCaseName);

        if (field != null)
            return field.GetValue(component);

        PropertyInfo property =
            type.GetProperty(memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ??
            type.GetProperty(camelCaseName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (property != null)
            return property.GetValue(component);

        return null;
    }

    private FieldInfo FindField(Type type, string memberName)
    {
        while (type != null)
        {
            FieldInfo field = type.GetField(
                memberName,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly);

            if (field != null)
                return field;

            type = type.BaseType;
        }

        return null;
    }

    // ---------------------------------------------------------
    // TABLE
    // ---------------------------------------------------------

    private void DrawTableHeader()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        DrawSortButton("GameObject Name", SortMode.ObjectName, 160);
        DrawSortButton("Class Name", SortMode.ClassName, 140);
        DrawSortButton("Base Cost", SortMode.BaseCost, 95);
        DrawSortButton("RP Cost", SortMode.RpCost, 85);
        DrawSortButton("Sale Cost", SortMode.SaleCost, 95);

        GUILayout.Label("Prefab", EditorStyles.toolbarButton);

        EditorGUILayout.EndHorizontal();
    }

    private void DrawSortButton(
        string label,
        SortMode mode,
        float width)
    {
        string arrow = "";

        if (currentSort == mode)
            arrow = ascending ? " ▲" : " ▼";

        if (GUILayout.Button(
            label + arrow,
            EditorStyles.toolbarButton,
            GUILayout.Width(width)))
        {
            if (currentSort == mode)
                ascending = !ascending;
            else
            {
                currentSort = mode;
                ascending = mode == SortMode.ObjectName || mode == SortMode.ClassName;
            }

            SortEntries();
        }
    }

    private void DrawEntry(UnitEntry entry)
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            entry.ObjectName,
            GUILayout.Width(160));

        EditorGUILayout.LabelField(
            entry.ClassName,
            GUILayout.Width(140));

        EditorGUILayout.LabelField(
            entry.BaseCost.ToString("N0"),
            GUILayout.Width(95));

        EditorGUILayout.LabelField(
            entry.RpCost.ToString("N0"),
            GUILayout.Width(85));

        EditorGUILayout.LabelField(
            entry.SaleCost.ToString("N0"),
            GUILayout.Width(95));

        if (GUILayout.Button("Select", GUILayout.Width(55)))
        {
            UnityEngine.Object asset =
                AssetDatabase.LoadMainAssetAtPath(entry.AssetPath);

            if (asset != null)
            {
                Selection.activeObject = asset;
                EditorGUIUtility.PingObject(asset);
            }
        }

        EditorGUILayout.EndHorizontal();
    }

    private List<UnitEntry> GetFilteredEntries()
    {
        if (string.IsNullOrWhiteSpace(searchFilter))
            return entries;

        return entries.FindAll(entry =>
            entry.ObjectName.IndexOf(
                searchFilter,
                StringComparison.OrdinalIgnoreCase) >= 0 ||

            entry.ClassName.IndexOf(
                searchFilter,
                StringComparison.OrdinalIgnoreCase) >= 0 ||

            entry.AssetPath.IndexOf(
                searchFilter,
                StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // ---------------------------------------------------------
    // SORTING
    // ---------------------------------------------------------

    private void SortEntries()
    {
        entries.Sort((a, b) =>
        {
            int result = 0;

            switch (currentSort)
            {
                case SortMode.ObjectName:
                    result = string.Compare(
                        a.ObjectName, b.ObjectName,
                        StringComparison.OrdinalIgnoreCase);
                    break;

                case SortMode.ClassName:
                    result = string.Compare(
                        a.ClassName, b.ClassName,
                        StringComparison.OrdinalIgnoreCase);
                    break;

                case SortMode.BaseCost:
                    result = a.BaseCost.CompareTo(b.BaseCost);
                    break;

                case SortMode.RpCost:
                    result = a.RpCost.CompareTo(b.RpCost);
                    break;

                case SortMode.SaleCost:
                    result = a.SaleCost.CompareTo(b.SaleCost);
                    break;
            }

            return ascending ? result : -result;
        });

        Repaint();
    }
}