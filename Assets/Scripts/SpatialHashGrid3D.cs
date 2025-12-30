using System.Collections.Generic;
using UnityEngine;

public class SpatialHashGrid3D<T> where T : class
{
    public readonly float CellSize;
    
    private readonly Dictionary<Vector3Int, List<T>> _cells = new();
    private readonly List<T> _empty = new(); // returned when no cell exists

    public SpatialHashGrid3D(float cellSize)
    {
        CellSize = Mathf.Max(0.001f, cellSize);
    }

    public static Vector3Int Hash(Vector3 p, float cellSize)
    {
        return new Vector3Int(
            Mathf.FloorToInt(p.x / cellSize),
            Mathf.FloorToInt(p.y / cellSize),
            Mathf.FloorToInt(p.z / cellSize));
    }

    public void Clear()
    {
        foreach (var kv in _cells)
            kv.Value.Clear();
    }

    public void Insert(Vector3 position, T item)
    {
        var key = Hash(position, CellSize);
        if (!_cells.TryGetValue(key, out var list))
        {
            list = new List<T>(16);
            _cells.Add(key, list);
        }
        list.Add(item);
    }
    
    public List<T> Query(Vector3 position, float radius)
    {
        List<T> results = new();
        
        var center = Hash(position, CellSize);
        int r = Mathf.CeilToInt(radius / CellSize);

        for (int z = -r; z <= r; z++)
        for (int y = -r; y <= r; y++)
        for (int x = -r; x <= r; x++)
        {
            var key = new Vector3Int(center.x + x, center.y + y, center.z + z);
            if (_cells.TryGetValue(key, out var list))
                results.AddRange(list);
        }

        return results;
    }
    
    public IReadOnlyList<T> GetCell(Vector3Int key)
        => _cells.TryGetValue(key, out var list) ? list : _empty;

    public IEnumerable<KeyValuePair<Vector3Int, List<T>>> Cells => _cells;
}