
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Persistent default-value storage.
// Stored in ProjectSettings and survives EditorWindow closure.
[FilePath("ProjectSettings/CargoClassPriceScannerDefaults.asset",
    FilePathAttribute.Location.ProjectFolder)]
public class CargoClassPriceScannerDefaults :
    ScriptableSingleton<CargoClassPriceScannerDefaults>
{
    [Serializable]
    public class DefaultEntry
    {
        public string Key;
        public int BasePrice;
        public float Volume;
    }

    public List<DefaultEntry> Values = new List<DefaultEntry>();

    public void SaveDefaults(List<CargoClassPriceScanner.CargoEntry> entries)
    {
        Values.Clear();

        foreach (var entry in entries)
        {
            Values.Add(new DefaultEntry
            {
                Key = entry.Key,
                BasePrice = entry.BasePrice,
                Volume = entry.Volume
            });
        }

        Save(true);
    }

    public DefaultEntry FindDefault(string key)
    {
        return Values.Find(x => x.Key == key);
    }
}

public class CargoClassPriceScanner : EditorWindow
{
    [Serializable]
    public class CargoEntry
    {
        public string ObjectName;
        public string ClassName;

        public int BasePrice;
        public float Volume;
        public float ValueDensity;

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
        BasePrice,
        Volume,
        ValueDensity
    }

    private List<CargoEntry> entries = new List<CargoEntry>();

    private Vector2 scrollPosition;
    private string searchFilter = "";

    private SortMode currentSort = SortMode.BasePrice;
    private bool ascending = false;

    private bool showMassEditing = true;

    [MenuItem("Tools/Cargo Class Price Scanner")]
    public static void ShowWindow()
    {
        CargoClassPriceScanner window =
            GetWindow<CargoClassPriceScanner>("Cargo Price Scanner");

        window.minSize = new Vector2(850, 500);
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

        List<CargoEntry> filtered = GetFilteredEntries();

        foreach (CargoEntry entry in filtered)
        {
            DrawEntry(entry);
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "Showing " + filtered.Count +
            " of " + entries.Count + " cargo classes",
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
                "No CargoClass components found.",
                MessageType.Info);

            return;
        }

        CargoEntry cheapest = entries[0];
        CargoEntry mostExpensive = entries[0];

        CargoEntry lowestDensity = entries[0];
        CargoEntry highestDensity = entries[0];

        foreach (CargoEntry entry in entries)
        {
            if (entry.BasePrice < cheapest.BasePrice)
                cheapest = entry;

            if (entry.BasePrice > mostExpensive.BasePrice)
                mostExpensive = entry;

            if (entry.ValueDensity < lowestDensity.ValueDensity)
                lowestDensity = entry;

            if (entry.ValueDensity > highestDensity.ValueDensity)
                highestDensity = entry;
        }

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            "Total Cargo Classes: " + entries.Count);

        EditorGUILayout.LabelField(
            "Cheapest: " + cheapest.ClassName +
            " (" + cheapest.BasePrice.ToString("N0") + ")");

        EditorGUILayout.LabelField(
            "Most Expensive: " + mostExpensive.ClassName +
            " (" + mostExpensive.BasePrice.ToString("N0") + ")");

        EditorGUILayout.LabelField(
            "Lowest Value Density: " + lowestDensity.ClassName +
            " (" + lowestDensity.ValueDensity.ToString("N2") + ")");

        EditorGUILayout.LabelField(
            "Highest Value Density: " + highestDensity.ClassName +
            " (" + highestDensity.ValueDensity.ToString("N2") + ")");

        EditorGUILayout.EndVertical();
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

        EditorGUILayout.LabelField(
            "Base Price",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Multiply ×10"))
            ApplyMassEdit("BasePrice", 10);

        if (GUILayout.Button("Divide ÷10"))
            ApplyMassEdit("BasePrice", 0);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "Volume",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Multiply ×10"))
            ApplyMassEdit("Volume", 10);

        if (GUILayout.Button("Divide ÷10"))
            ApplyMassEdit("Volume", 0);

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);

        EditorGUILayout.LabelField(
            "Default Values",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Set Defaults (Save Current Values)"))
        {
            if (EditorUtility.DisplayDialog(
                "Save Default Values",
                "Save the current BasePrice and Volume of all scanned cargo classes as defaults?",
                "Save Defaults",
                "Cancel"))
            {
                CargoClassPriceScannerDefaults.instance.SaveDefaults(entries);

                Debug.Log(
                    "Cargo Class Scanner: Default values saved.");
            }
        }

        if (GUILayout.Button("Restore Defaults"))
        {
            RestoreDefaults();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void ApplyMassEdit(string field, int operation)
    {
        if (entries.Count == 0)
            return;

        string operationName = operation == 10
            ? "multiply by 10"
            : "divide by 10";

        if (!EditorUtility.DisplayDialog(
            "Mass Edit Cargo Classes",
            "This will " + operationName +
            " the " + field +
            " of ALL " + entries.Count +
            " scanned cargo classes.\n\n" +
            "This modifies prefab assets. Continue?",
            "Apply",
            "Cancel"))
        {
            return;
        }

        int modified = ModifyPrefabs(entry =>
        {
            if (field == "BasePrice")
            {
                if (operation == 10)
                {
                    long result = (long)entry.BasePrice * 10L;

                    entry.BasePrice = (int)Math.Max(
                        int.MinValue,
                        Math.Min(int.MaxValue, result));
                }
                else
                {
                    entry.BasePrice =
                        Mathf.FloorToInt(entry.BasePrice / 10f);
                }
            }
            else if (field == "Volume")
            {
                entry.Volume = operation == 10
                    ? entry.Volume * 10f
                    : entry.Volume / 10f;
            }
        });

        ScanPrefabs();

        Debug.Log(
            "Cargo Class Scanner: Modified " +
            modified + " cargo classes. " +
            field + " " + operationName + ".");
    }

    private void RestoreDefaults()
    {
        var defaults = CargoClassPriceScannerDefaults.instance;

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
            "Restore BasePrice and Volume for cargo classes with saved defaults?\n\n" +
            "Cargo classes without saved defaults will remain unchanged.",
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
                entry.BasePrice = saved.BasePrice;
                entry.Volume = saved.Volume;
            }
        });

        ScanPrefabs();

        Debug.Log(
            "Cargo Class Scanner: Restored " +
            modified + " cargo classes to their saved defaults.");
    }

    // ---------------------------------------------------------
    // PREFAB MODIFICATION
    // ---------------------------------------------------------

    private int ModifyPrefabs(Action<CargoEntry> modification)
    {
        int modified = 0;

        Dictionary<string, List<CargoEntry>> grouped =
            new Dictionary<string, List<CargoEntry>>();

        foreach (CargoEntry entry in entries)
        {
            if (!grouped.ContainsKey(entry.AssetPath))
                grouped.Add(entry.AssetPath, new List<CargoEntry>());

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
                    "Editing Cargo Classes",
                    path,
                    (float)processed / total);

                root = PrefabUtility.LoadPrefabContents(path);

                foreach (CargoEntry entry in group.Value)
                {
                    Transform target = FindTransform(
                        root.transform,
                        entry.HierarchyPath);

                    if (target == null)
                        continue;

                    Component component =
                        FindCargoComponent(target, entry.ComponentIndex);

                    if (component == null)
                        continue;

                    int oldPrice = entry.BasePrice;
                    float oldVolume = entry.Volume;

                    modification(entry);

                    if (oldPrice == entry.BasePrice &&
                        Mathf.Approximately(oldVolume, entry.Volume))
                        continue;

                    if (!SetMemberValue(
                        component,
                        "BasePrice",
                        entry.BasePrice))
                    {
                        continue;
                    }

                    if (!SetMemberValue(
                        component,
                        "Volume",
                        entry.Volume))
                    {
                        continue;
                    }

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

        FieldInfo field = FindField(type, memberName);

        if (field != null)
        {
            field.SetValue(component, Convert.ChangeType(
                value, field.FieldType));

            return true;
        }

        PropertyInfo property = type.GetProperty(
            memberName,
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic);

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
                        "Scanning Cargo Classes",
                        path,
                        (float)i / prefabGUIDs.Length);

                    root = PrefabUtility.LoadPrefabContents(path);

                    Component[] components =
                        root.GetComponentsInChildren<Component>(true);

                    foreach (Component component in components)
                    {
                        if (component == null ||
                            component.GetType().Name != "CargoClass")
                            continue;

                        object priceValue =
                            GetMemberValue(component, "BasePrice");

                        object volumeValue =
                            GetMemberValue(component, "Volume");

                        object classNameValue =
                            GetMemberValue(component, "ClassName");

                        if (priceValue == null || volumeValue == null)
                            continue;

                        int basePrice =
                            Convert.ToInt32(priceValue);

                        float volume =
                            Convert.ToSingle(volumeValue);

                        float density = volume > 0f
                            ? basePrice / volume
                            : 0f;

                        int componentIndex = GetCargoComponentIndex(
                            component);

                        entries.Add(new CargoEntry
                        {
                            ObjectName = component.gameObject.name,

                            ClassName = classNameValue != null
                                ? classNameValue.ToString()
                                : "(Unknown)",

                            BasePrice = basePrice,
                            Volume = volume,
                            ValueDensity = density,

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
            "Cargo Class Scanner: Found " +
            entries.Count + " CargoClass components.");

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

    private int GetCargoComponentIndex(Component target)
    {
        Component[] components =
            target.gameObject.GetComponents<Component>();

        int index = 0;

        foreach (Component component in components)
        {
            if (component == null ||
                component.GetType().Name != "CargoClass")
                continue;

            if (component == target)
                return index;

            index++;
        }

        return -1;
    }

    private Component FindCargoComponent(
        Transform target,
        int componentIndex)
    {
        Component[] components =
            target.gameObject.GetComponents<Component>();

        int index = 0;

        foreach (Component component in components)
        {
            if (component == null ||
                component.GetType().Name != "CargoClass")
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

        FieldInfo field = FindField(type, memberName);

        if (field != null)
            return field.GetValue(component);

        PropertyInfo property = type.GetProperty(
            memberName,
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic);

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

        DrawSortButton("GameObject Name", SortMode.ObjectName, 140);
        DrawSortButton("Class Name", SortMode.ClassName, 150);
        DrawSortButton("Base Price", SortMode.BasePrice, 85);
        DrawSortButton("Volume", SortMode.Volume, 75);
        DrawSortButton("Value Density", SortMode.ValueDensity, 100);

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
                ascending = mode != SortMode.BasePrice;
            }

            SortEntries();
        }
    }

    private void DrawEntry(CargoEntry entry)
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            entry.ObjectName,
            GUILayout.Width(140));

        EditorGUILayout.LabelField(
            entry.ClassName,
            GUILayout.Width(150));

        EditorGUILayout.LabelField(
            entry.BasePrice.ToString("N0"),
            GUILayout.Width(85));

        EditorGUILayout.LabelField(
            entry.Volume.ToString("N4"),
            GUILayout.Width(75));

        EditorGUILayout.LabelField(
            entry.ValueDensity.ToString("N2"),
            GUILayout.Width(100));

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

    private List<CargoEntry> GetFilteredEntries()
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

                case SortMode.BasePrice:
                    result = a.BasePrice.CompareTo(b.BasePrice);
                    break;

                case SortMode.Volume:
                    result = a.Volume.CompareTo(b.Volume);
                    break;

                case SortMode.ValueDensity:
                    result = a.ValueDensity.CompareTo(b.ValueDensity);
                    break;
            }

            return ascending ? result : -result;
        });

        Repaint();
    }
}
