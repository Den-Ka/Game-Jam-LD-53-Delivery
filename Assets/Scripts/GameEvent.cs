using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Option
{
    public string TextEn;
    public string TextRu;
    public string Text => GameManager.GameLanguage == "en" ? TextEn : TextRu;
    public List<ResourcesEvent> Resources;
    public bool UseResponse;
    public GameEvent Response;
    public Action Action;
    public BattleUnit SpawnEnemyPrefab;
    public int SpawnEnemyCount;
    public BattleUnit SpawnTeammatePrefab;
    public int SpawnTeammateCount;
    public AudioClip _audio;

    public void Activate()
    {
        ApplyResources();
        Action?.Invoke();
        TryToSpawnEnemy();
        TryToAddTeammate();
        TryToPlayAudio();
        if (UseResponse) Response.Activate();
    }

    private void TryToSpawnEnemy()
    {
        if(SpawnEnemyPrefab != null)
        {
            MapCell cell = GameManager.Instance.CurrentCell;
            if (cell.Enemies == null)
            {
                SquadPresets presets = UnityEngine.Object.Instantiate(cell.PresetsPrefab, cell.transform);
                cell.Enemies = UnityEngine.Object.Instantiate(cell.SquadPrefab, cell.transform);
                cell.Enemies.DefaultPresets = presets;
            }
            for (int i = 0; i < SpawnEnemyCount; i++)
            {
                cell.Enemies.TryToSpawnMember(SpawnEnemyPrefab);
                cell.Enemies.SetDefaultPositionsQuick();
            }
            BattleGround bg = UnityEngine.Object.Instantiate(cell.BGPrefab, cell.transform);
            bg.StartBattle(cell.Enemies, GameManager.Instance.PlayerSquad);
        }
    }
    private void TryToAddTeammate()
    {
        if(SpawnTeammatePrefab != null)
        {
            for (int i = 0; i < SpawnTeammateCount; i++)
            {
                GameManager.Instance.PlayerSquad.TryToSpawnMember(SpawnTeammatePrefab);
            }
            GameManager.Instance.PlayerSquad.SetDefaultPositions();
        }
    }

    private void TryToPlayAudio()
    {
        if(_audio != null)
        {
            GameManager.Instance.PlayerSquad.gameObject.GetComponent<AudioSource>().PlayOneShot(_audio);
        }
    }

    public string GetText()
    {
        string text = GameManager.GameLanguage == "en" ? TextEn : TextRu;
        if (Resources != null && Resources.Count > 0)
        {
            text += " [ ";
            foreach (var res in Resources)
            {
                if (res.Change == 0) continue;



                //text += global::Resources.GetName(res.Type);
                if (res.Change > 0)
                {
                    text += $"<color=\"green\"> +{res.Change}</color> ";
                }
                else
                {
                    text += $"<color=\"red\"> {res.Change}</color> ";
                }
                text += global::Resources.GetTextIcon(res.Type);
            }
            text += "]";
        }
        return text;
    }
    public bool CheckForRequiredResources()
    {
        if (Resources == null || Resources.Count == 0) return true;

        foreach (var res in Resources)
        {
            if (res.Change >= 0) continue;
            if (res.Stock == ResourceStock.Player)
            {
                if (GameManager.Instance.PlayerResources.GetValue(res.Type) < -res.Change) return false;
            }
            else
            {
                if (GameManager.Instance.ColonyResources.GetValue(res.Type) < -res.Change) return false;
            }
        }
        return true;
    }
    public void ApplyResources()
    {
        if (Resources == null || Resources.Count == 0) return;

        foreach (var res in Resources)
        {
            if (res.Change == 0) continue;

            if(res.Stock == ResourceStock.Player)
            {
                if(res.Change > 0)
                {
                    GameManager.Instance.PlayerResources.Add(res.Type, res.Change);
                }
                else
                {
                    GameManager.Instance.PlayerResources.Take(res.Type, -res.Change);
                }
            }
            else
            {
                if (res.Change > 0)
                {
                    GameManager.Instance.ColonyResources.Add(res.Type, res.Change);
                }
                else
                {
                    GameManager.Instance.ColonyResources.Take(res.Type, -res.Change);
                }
            }
        }
    }

    public List<ResourcesEvent> GetRequiredResources()
    {
        List<ResourcesEvent> res = new List<ResourcesEvent>(Resources);
        ResourcesEvent r = null;
        for (int i = 0; i < res.Count; i++)
        {
            r = res[res.Count - 1 - i];
            if(r.Change >= 0)
            {
                res.Remove(r);
            }
        }
        return res;
    }
}

[System.Serializable]
public class ResourcesEvent
{
    public ResourceStock Stock;
    public ResourceType Type;
    public int Change;
}

[System.Serializable]
public class GameEvent
{
    [TextArea(5, 40)] public string MessageEn;
    [TextArea(5, 40)] public string MessageRu;
    public string Message => GameManager.GameLanguage == "en" ? MessageEn : MessageRu;
    public List<Option> Options = new List<Option>();


    public void Activate()
    {
        GameManager.Instance.ShowDialog(this);
    }
}
