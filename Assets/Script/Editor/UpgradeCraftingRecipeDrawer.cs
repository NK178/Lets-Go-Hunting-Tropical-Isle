// Editor folder
using UnityEditor;
using UnityEngine;
using System;

[CustomPropertyDrawer(typeof(UpgradeCraftingRecipe))]
public class UpgradeCraftingRecipeDrawer : PropertyDrawer
{
    const int Size = 3;          // 3x3
    const float Pad = 2f;
    static string[] options;

    static float Line => EditorGUIUtility.singleLineHeight;

    public override float GetPropertyHeight(SerializedProperty prop, GUIContent label)
    {
        if (!prop.isExpanded) return Line;
        // foldout + grid + output + tier
        return Line + Pad + Size * (Line + Pad) + 2 * (Line + Pad);
    }

    public override void OnGUI(Rect pos, SerializedProperty prop, GUIContent label)
    {
        EditorGUI.BeginProperty(pos, label, prop);

        var foldRect = new Rect(pos.x, pos.y, pos.width, Line);
        prop.isExpanded = EditorGUI.Foldout(foldRect, prop.isExpanded, label, true);

        if (prop.isExpanded)
        {
            BuildOptions();

            var recipe = prop.FindPropertyRelative("recipe");
            if (recipe.arraySize != Size * Size) recipe.arraySize = Size * Size;

            int oldIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            float x0 = pos.x + 15f;
            float gridW = pos.width - 15f;
            float cellW = (gridW - Pad * (Size - 1)) / Size;
            float y = pos.y + Line + Pad;

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    var cell = new Rect(x0 + c * (cellW + Pad), y, cellW, Line);
                    DrawCell(cell, recipe.GetArrayElementAtIndex(r * Size + c));
                }
                y += Line + Pad;
            }

            EditorGUI.indentLevel = oldIndent + 1;

            var outRect = new Rect(pos.x, y, pos.width, Line);
            EditorGUI.PropertyField(outRect, prop.FindPropertyRelative("output"));
            y += Line + Pad;

            var tierRect = new Rect(pos.x, y, pos.width, Line);
            EditorGUI.PropertyField(tierRect, prop.FindPropertyRelative("tier"));

            EditorGUI.indentLevel = oldIndent;
        }

        EditorGUI.EndProperty();
    }

    static void DrawCell(Rect rect, SerializedProperty element)
    {
        var has = element.FindPropertyRelative("hasPart");
        var part = element.FindPropertyRelative("part");

        int current = has.boolValue ? part.enumValueIndex + 1 : 0;
        int picked = EditorGUI.Popup(rect, current, options);

        if (picked != current)
        {
            has.boolValue = picked != 0;
            if (picked != 0) part.enumValueIndex = picked - 1;
        }
    }

    static void BuildOptions()
    {
        if (options != null) return;
        var names = Enum.GetNames(typeof(PartType));
        options = new string[names.Length + 1];
        options[0] = "None";
        Array.Copy(names, 0, options, 1, names.Length);
    }
}