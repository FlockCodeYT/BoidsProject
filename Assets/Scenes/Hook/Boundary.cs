using System;
using UnityEngine;

public class Boundary : MonoBehaviour
{
    private Agent[] _agents;

    public Vector2 bounds;
    
    void Start()
    {
        _agents = GetComponentsInChildren<Agent>();
    }
    
    void LateUpdate()
    {
        foreach (var agent in _agents)
        {
            if (agent.position.x < -bounds.x)
            {
                Debug.Log("SETING" + agent.transform.position);
                agent.transform.position += Vector3.right * (bounds.x * 2);
                Debug.Log("SETING2" + agent.transform.position);
            }
            if (agent.position.x > bounds.x) agent.transform.position -= Vector3.right * (bounds.x * 2);
            
            if (agent.position.z < -bounds.y) agent.transform.position += Vector3.forward * (bounds.y * 2);
            if (agent.position.z > bounds.y) agent.transform.position -= Vector3.forward * (bounds.y * 2);
            
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(bounds.x * 2, 0, bounds.y * 2));
    }
}
