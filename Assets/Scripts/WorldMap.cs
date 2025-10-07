using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMap : MonoBehaviour
{
    [SerializeField] private MapCell _cellPrefab;
    [SerializeField] private float _hexRadius = 1;
    [SerializeField] private int _width = 100;
    [SerializeField] private int _height = 10;
    [SerializeField] private MapCell[] _cells;

    private MapCell _PlayerCell;
    private List<MapCell> _neighbourCells = new List<MapCell>();

    public void Generate()
    {
        Generate(_width, _height);
    }
    public void Generate(int w, int h)
    {
        ClearAllChildren();

        float xScale = _hexRadius * 1.5f;
        float yScale = _hexRadius * Mathf.Sqrt(3);
        
        _cells = new MapCell[w * h];

        for (int x = 0; x < w; x++)
        {
            for(int y = 0; y < h; y++)
            {
                float xPos = xScale * x;
                float yPos = yScale * y;
                if (x % 2 == 1) yPos += yScale * _hexRadius * 0.5f;

                MapCell cell = Instantiate(_cellPrefab, new Vector3(xPos, 0, yPos), Quaternion.identity, transform);
                cell.gameObject.name = $"Cell {x}:{y}";
                cell.Init(this, x, y);
                _cells[x * _height + y] = cell;
            }
        }
    }
    public void ClearAllChildren()
    {
        while(transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }
    public void SetCurrentCell(int x, int y)
    {
        if(_PlayerCell != null)
        {
            _PlayerCell.SetActive(false);
            foreach(MapCell cell in _neighbourCells)
            {
                cell.SetActive(false);
            }
            _neighbourCells.Clear();
        }

        _PlayerCell = GetCellAt(x, y);
        if (_PlayerCell == null) throw new System.Exception();
        _PlayerCell.SetActive(true);

        _neighbourCells = GetEnabledNeighboursAt(x, y);
        foreach(MapCell cell in _neighbourCells)
        {
            cell.SetActive(true);
        }

    }
    public MapCell GetCellAt(int x, int y)
    {
        try
        {
            return _cells[x * _height + y];
        }
        catch
        {
            return null;
        }
    }
    public List<MapCell> GetNeighboursAt(int x, int y)
    {
        List<MapCell> n = new List<MapCell>();
        MapCell cell = null;

        void TryToAddCell(int x, int y)
        {
            cell = GetCellAt(x, y);
            if(cell != null)
            {
                n.Add(cell);
            }
        }

        TryToAddCell(x, y + 1);
        TryToAddCell(x, y - 1);

        int deltaY = x % 2 == 1 ? 1 : -1;

        TryToAddCell(x - 1, y);
        TryToAddCell(x - 1, y + deltaY);
        TryToAddCell(x + 1, y);
        TryToAddCell(x + 1, y + deltaY);

        return n;
    }
    public List<MapCell> GetEnabledNeighboursAt(int x, int y)
    {
        List<MapCell> n = GetNeighboursAt(x, y);
        MapCell cell = null;
        for (int i = 0; i < n.Count; i++)
        {
            cell = n[n.Count - 1 - i];
            if(cell.IsEnabled == false)
            {
                n.Remove(cell);
            }
        }
        return n;
    }

    public void Log()
    {
        Debug.Log(GetCellAt(3, 3));
    }



}
