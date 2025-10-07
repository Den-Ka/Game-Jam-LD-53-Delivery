using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Codice.CM.WorkspaceServer.WorkspaceTreeDataStore;

[CustomEditor(typeof(MapCell)), CanEditMultipleObjects]
public class MapCellEditor : Editor
{

    public override void OnInspectorGUI()
    {
        

        MapCell cell = (MapCell)target;
        
        if(GUILayout.Button("Enabled"))
        {
            EnableCell(true);
        }
        if (GUILayout.Button("Disable"))
        {
            EnableCell(false);
        }

        GUILayout.Space(EditorGUIUtility.singleLineHeight);

        foreach(GameObject prefab in cell.ContentPrefabs)
        {
            if(GUILayout.Button($"Set {prefab.name}"))
            {
                SetContent(prefab);
            }
        }
        if (GUILayout.Button($"Set empty"))
        {
            SetContent(null);
        }

        GUILayout.Space(EditorGUIUtility.singleLineHeight);

        if (GUILayout.Button("Add Zombie"))
        {
            AddEnemy(cell.PrefabZombie);
        }
        if (GUILayout.Button("Add Bandit"))
        {
            AddEnemy(cell.PrefabBandit);
        }
        if (GUILayout.Button("Clear Enemies"))
        {
            ClearEnemies();
        }

        base.OnInspectorGUI();

    }

    private void AddEnemy(BattleUnit unit)
    {
        foreach (MapCell cell in targets)
        {
            if(cell.Enemies == null)
            {
                SquadPresets presets = Instantiate(cell.PresetsPrefab, cell.transform);
                cell.Enemies = Instantiate(cell.SquadPrefab, cell.transform);
                cell.Enemies.DefaultPresets = presets;
            }
            cell.Enemies.TryToSpawnMember(unit);
            cell.Enemies.SetDefaultPositionsQuick();

            EditorUtility.SetDirty(cell);
        }
    }
    private void ClearEnemies()
    {
        foreach (MapCell cell in targets)
        {
            if (cell.Enemies != null)
            {
                foreach (var unit in cell.Enemies.Members)
                {
                    DestroyImmediate(unit.gameObject);
                }
                DestroyImmediate(cell.Enemies.DefaultPresets.gameObject);
                DestroyImmediate(cell.Enemies.gameObject);
            }

            EditorUtility.SetDirty(cell);
        }
    }

    private void SetContent(GameObject content)
    {
        foreach (MapCell cell in targets)
        {
            cell.SetContent(content);
            EditorUtility.SetDirty(cell);
        }
    }
    private void EnableCell(bool enabled)
    {
        foreach (MapCell cell in targets)
        {
            cell.SetEnabled(enabled);
            EditorUtility.SetDirty(cell);
        }
    }
}
