using System;
using System.Collections.Generic;
using UnityEngine;



public class World : MonoBehaviour
{
    [SerializeField] private float _cellSize;
    
    public static World instance {get ; private set;} = null;
    
    private SpatialHashGrid3D<Agent> _spatialHashGrid;
    
    void Awake()
    {
        if (instance == null) instance = this;
        else
        {
            Debug.LogError("An instance of World already exists! Destroying: ", this);
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        _spatialHashGrid = new SpatialHashGrid3D<Agent>(_cellSize);
    }
    
    void Update()
    {
        _spatialHashGrid.Clear();
        foreach (var agent in FindObjectsByType<Agent>(FindObjectsSortMode.None))
        {
            _spatialHashGrid.Insert(agent.position, agent);
        }
    }

    public List<Neighbour> GetNeighbours(Agent agent, float radius)
    {
        List<Neighbour> neighbours = new();

        _spatialHashGrid.Query(agent.position, radius)
            .ForEach(neighbour =>
            {
                if (neighbour == agent) return;
                if (!CheckLineOfSight(agent, neighbour, agent.settings.lineOfSight)) return;
                
                float sqrDistance = (neighbour.position - agent.position).sqrMagnitude;
                if (sqrDistance <= radius * radius) neighbours.Add(new Neighbour { Agent = neighbour, SqrDistance = sqrDistance });
            });
        
        
        
        return neighbours;
    }
    
    private bool CheckLineOfSight(Agent agent, Agent neighbour, float los)
    {
        return Vector3.Dot(agent.heading, (neighbour.position - agent.position).normalized) > los;
    }
}

