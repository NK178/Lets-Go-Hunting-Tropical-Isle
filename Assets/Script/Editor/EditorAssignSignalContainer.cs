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

            if (targetGroup != null)
                Collect();          // fills as soon as you drop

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

        // Group signals by the folder they sit directly in
        var grouped = new SortedDictionary<string, List<GameSignal>>();

        foreach (string guid in AssetDatabase.FindAssets("t:GameSignal", folderPaths.ToArray()))
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var signal = AssetDatabase.LoadAssetAtPath<GameSignal>(assetPath);
            if (signal == null) continue;

            string groupName = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(assetPath));

            if (!grouped.TryGetValue(groupName, out var list))
                grouped[groupName] = list = new List<GameSignal>();

            if (!list.Contains(signal))
                list.Add(signal);
        }

        Undo.RecordObject(targetGroup, "Collect Signals");
        targetGroup.areas.Clear();

        int nextIndex = 0;

        // Each folder can hold several waves; every START signal begins one SectionSignals entry
        foreach (var pair in grouped)
        {
            var starts = new List<GameSignal>();
            var mids = new List<GameSignal>();
            var ends = new List<GameSignal>();

            // Classify by the signal's own type, not by its name
            foreach (var signal in pair.Value)
            {
                switch (signal.GetSignalType())
                {
                    case GAMESIGNALTYPE.START_SECTION: starts.Add(signal); break;
                    case GAMESIGNALTYPE.MID_SECTION: mids.Add(signal); break;
                    case GAMESIGNALTYPE.END_SECTION: ends.Add(signal); break;
                }
            }

            // pair.Value is already name-sorted, so starts and ends line up in order
            var entries = new List<AreaSignal>();
            for (int i = 0; i < starts.Count; i++)
            {
                entries.Add(new AreaSignal
                {
                    sectionIndex = nextIndex++,
                    startSignal = starts[i],
                    endSignal = i < ends.Count ? ends[i] : null
                });
            }

            if (starts.Count != ends.Count)
                Debug.LogWarning($"'{pair.Key}' has {starts.Count} start and {ends.Count} end signals; check the pairing.", targetGroup);

            // Mids go to the wave whose start name they share the most words with
            foreach (var mid in mids)
            {
                if (entries.Count == 0) break;

                AreaSignal best = entries[0];
                int bestScore = -1;
                foreach (var entry in entries)
                {
                    int score = SharedWords(mid.name, entry.startSignal.name);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = entry;
                    }
                }
                best.midSignals.Add(mid);
            }

            targetGroup.areas.AddRange(entries);
        }

        EditorUtility.SetDirty(targetGroup);
        AssetDatabase.SaveAssets();

        Debug.Log($"Collected {targetGroup.areas.Count} wave entries from {grouped.Count} folder(s).", targetGroup);
    }

    private static readonly HashSet<string> ignoredWords = new() { "signal", "start", "mid", "end" };

    private static int SharedWords(string a, string b)
    {
        var wordsA = new HashSet<string>(a.ToLowerInvariant().Split(' ', '_', '-'));
        int score = 0;
        foreach (string w in b.ToLowerInvariant().Split(' ', '_', '-'))
        {
            if (w.Length == 0 || ignoredWords.Contains(w)) continue;
            if (wordsA.Contains(w)) score++;
        }
        return score;
    }
}
