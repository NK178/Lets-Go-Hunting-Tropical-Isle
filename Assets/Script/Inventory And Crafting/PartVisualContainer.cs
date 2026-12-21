using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PartVisualContainer", menuName = "Scriptable Objects/PartVisualContainer")]
public class PartVisualContainer : ScriptableObject
{
    public List<PartVisual> list; 
}

[System.Serializable]
public struct PartVisual 
{
    public PartType type;
    public Sprite sprite; 
}