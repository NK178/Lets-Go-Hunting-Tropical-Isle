using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EditorAssignSignalContainer : EditorWindow
{

    private GameSignalGroup targetGroup;
    private readonly List<DefaultAsset> sourceFolders = new();
    private Vector2 scroll;

    [MenuItem("Tools/Signals/Signal Group Collector")]
    public static void Open()
    {
        GetWindow<EditorAssignSignalContainer>("Signal Collector");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(4);
        targetGroup = (GameSignalGroup)EditorGUILayout.ObjectField(
            "Target Group", targetGroup, typeof(GameSignalGroup), false);

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Source Folders", EditorStyles.boldLabel);

        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.MaxHeight(180));
        for (int i = 0; i < sourceFolders.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            sourceFolders[i] = (DefaultAsset)EditorGUILayout.ObjectField(
                sourceFolders[i], typeof(DefaultAsset), false);
            if (GUILayout.Button("X", GUILayout.Width(24)))
            {
                sourceFolders.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("+ Add Folder Slot"))
            sourceFolders.Add(null);

        // Drag-and-drop area: drop folders straight from the Project window
        DrawDropArea();

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(targetGroup == null))
        {
            if (GUILayout.Button("Collect Signals Into Group", GUILayout.Height(28)))
                Collect();
        }
    }

    private void DrawDropArea()
    {
        Rect dropRect = GUILayoutUtility.GetRect(0, 40, GUILayout.ExpandWidth(true));
        GUI.Box(dropRect, "Drop folders here", EditorStyles.helpBox);

        Event e = Event.current;
        if (!dropRect.Contains(e.mousePosition)) return;

        if (e.type == EventType.DragUpdated)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            e.Use();
        }
        else if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();
            foreach (Object obj in DragAndDrop.objectReferences)
            {
                if (obj is DefaultAsset folder
                    && AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(folder))
                    && !sourceFolders.Contains(folder))
                {
                    sourceFolders.Add(folder);
                }
            }
            e.Use();
        }
    }

    private void Collect()
    {
        var folderPaths = new List<string>();
        foreach (var folder in sourceFolders)
        {
            if (folder == null) continue;
            string path = AssetDatabase.GetAssetPath(folder);
            if (AssetDatabase.IsValidFolder(path))
                folderPaths.Add(path);
        }

        if (folderPaths.Count == 0)
        {
            Debug.LogWarning("No valid folders linked.");
            return;
        }

        Undo.RecordObject(targetGroup, "Collect Signals");
        targetGroup.signals.Clear();

        foreach (string guid in AssetDatabase.FindAssets("t:GameSignal", folderPaths.ToArray()))
        {
            var signal = AssetDatabase.LoadAssetAtPath<GameSignal>(AssetDatabase.GUIDToAssetPath(guid));
            if (signal != null && !targetGroup.signals.Contains(signal))
                targetGroup.signals.Add(signal);
        }

        targetGroup.signals.Sort((a, b) =>
            string.Compare(a.name, b.name, System.StringComparison.Ordinal));

        EditorUtility.SetDirty(targetGroup);
        AssetDatabase.SaveAssets();

        Debug.Log($"Collected {targetGroup.signals.Count} signals from {folderPaths.Count} folder(s).", targetGroup);
    }
}