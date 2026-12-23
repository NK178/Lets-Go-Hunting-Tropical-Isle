// Put in an Editor folder
using UnityEditor;
using UnityEngine;
using System;

[CustomPropertyDrawer(typeof(OptionalPart))]
public class OptionalPartDrawer : PropertyDrawer
{
    public override void OnGUI(Rect pos, SerializedProperty prop, GUIContent label)
    {
        var has = prop.FindPropertyRelative("hasPart");
        var part = prop.FindPropertyRelative("part");

        var names = new string[part.enumNames.Length + 1];
        names[0] = "None";
        Array.Copy(part.enumNames, 0, names, 1, part.enumNames.Length);

        int current = has.boolValue ? part.enumValueIndex + 1 : 0;

        EditorGUI.BeginProperty(pos, label, prop);
        int picked = EditorGUI.Popup(pos, label.text, current, names);
        EditorGUI.EndProperty();

        has.boolValue = picked != 0;
        if (picked != 0) part.enumValueIndex = picked - 1;
    }
}