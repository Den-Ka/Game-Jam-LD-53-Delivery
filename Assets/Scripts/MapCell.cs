using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class MapCell : MonoBehaviour
{
    [SerializeField, HideInInspector] private WorldMap _map;
    [SerializeField, ReadOnly(true)] private Vector2Int _coordinates;
    [Header("Game Events")]
    [SerializeField] private List<GameEventData> _events;
    [Header("Content")]
    [SerializeField] private List<GameObject> _contentPrefabs;
    [SerializeField] private GameObject _content;
    [Header("Materials")]
    [SerializeField] private Material _defaultMaterial;
    [SerializeField] private Material _activeMaterial;
    [SerializeField] private Material _disabledMaterial;
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private MeshCollider _meshCollider;

    [SerializeField, HideInInspector] private bool _isEnabled = true;

    public BattleUnit PrefabZombie;
    public BattleUnit PrefabBandit;
    public Squad Enemies;
    public Squad SquadPrefab;
    public SquadPresets PresetsPrefab;
    public BattleGround BGPrefab;

    public IReadOnlyList<GameObject> ContentPrefabs => _contentPrefabs;
    public Vector2Int Coordinates => _coordinates;
    public int X => _coordinates.x;
    public int Y => _coordinates.y;
    public bool IsEnabled => _isEnabled;
    public bool IsActive { get; private set; }
    private bool _isVisited = false;

    public bool IsForest {
        get {
            if(_content.transform.childCount == 0) return false;

            GameObject content = _content.transform.GetChild(0).gameObject;
            return content.name.Contains("Forest");
        }
    }

    public void Init(WorldMap map, int x, int y)
    {
        _map = map;
        _coordinates = new Vector2Int(x, y);
    }

    public void SetContent(GameObject content)
    {
        ClearContent();

        if (content == null)
        {
            return;
        }
        else
        {
            Instantiate(content, _content.transform);
        }
    }
    private void ClearContent()
    {
        while (_content.transform.childCount > 0)
        {
            DestroyImmediate(_content.transform.GetChild(0).gameObject);
        }
    }

    public void SetEnabled(bool enabled)
    {
        _isEnabled = enabled;
        _meshCollider.enabled = enabled;

        if (enabled)
        {
            _meshRenderer.material = IsActive ? _activeMaterial : _defaultMaterial;
        }
        else
        {
            IsActive = false;
            _meshRenderer.material = _disabledMaterial;
        }
        
    }
    public void SetActive(bool active)
    {
        if (IsEnabled == false) return;
        IsActive = active;
        _meshRenderer.material = active ? _activeMaterial : _defaultMaterial;
    }

    public void OnMouseDown()
    {
        if (IsActive && GameManager.Instance.PlayerCanControl)
        {
            GameManager.Instance.PlayerMoveToCell(this);
        }
    }

    public void Visit()
    {
        if (IsForest) GameManager.Instance.PassDay();

        if(_isVisited) return;

        foreach (var gameEvent in _events)
        {
            gameEvent.Activate();
        }

        if (Enemies != null)
        {
            BattleGround bg = Instantiate(BGPrefab, transform);
            bg.StartBattle(Enemies, GameManager.Instance.PlayerSquad);
        }

        _isVisited = true;
    }
}