using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(WorldMap))]
public class WorldMapEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        WorldMap map = (WorldMap)target;

        if (GUILayout.Button("Regenerate"))
        {
            EditorGUI.BeginChangeCheck();
            map.Generate();
            EditorUtility.SetDirty(target);
            if (EditorGUI.EndChangeCheck())
            {
                Debug.Log("aada");
                
                serializedObject.ApplyModifiedProperties();
            }
        }
        if (GUILayout.Button("Clear"))
        {
            
            map.ClearAllChildren();
        }
        if (GUILayout.Button("Log"))
        {
            map.Log();
        }
        MapCell cell = map.GetCellAt(3, 3);
        GUILayout.Label(cell == null ? "Null" : "Cell");
    }
}