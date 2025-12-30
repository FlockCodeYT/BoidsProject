using System.Collections.Generic;
using System.Linq;
using Behaviours;
using UnityEngine;
using Behaviour = Behaviours.Behaviour;

public enum CoordinateSpace
{
    XYZ,
    XZ,
    YZ,
    XY
}

[CreateAssetMenu(fileName = "AgentSettings", menuName = "Agents/AgentSettings", order = 0)]
public class AgentSettings : ScriptableObject
{
    public float maxSpeed = 5;
    public float maxForce = 1;

    public float lineOfSight = 0.4f;

    public float radius = 0.1f;
    
    public int headingSmoothSteps = 5;
    
    public CoordinateSpace coordinateSpace = CoordinateSpace.XYZ;

    public Alignment alignmentBehaviour;
    public Arrive arriveBehaviour;
    public AvoidObstacles avoidObstaclesBehaviour;
    public Cohesion cohesionBehaviour;
    public Evade evadeBehaviour;
    public Seek seekBehaviour;
    public Separation separationBehaviour;
    public Wander wanderBehaviour;

    public Color forceDebugColor = Color.blue;
    public Color velocityDebugColor = Color.orange;

    public List<Behaviour> GetBehaviourList()
    {
        List<Behaviour> behaviours = new List<Behaviour>();
        behaviours.Add(alignmentBehaviour);
        behaviours.Add(evadeBehaviour);
        behaviours.Add(avoidObstaclesBehaviour);
        behaviours.Add(cohesionBehaviour);
        behaviours.Add(seekBehaviour);
        behaviours.Add(separationBehaviour);
        behaviours.Add(arriveBehaviour);
        behaviours.Add(wanderBehaviour);
        
        return behaviours.OrderByDescending(b => b.priority).ToList();
    }
}
