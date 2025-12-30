using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

public class Agent : MonoBehaviour
{
    public Vector3 position => ToCoordinateSpace(transform.position);
    public Vector3 velocity;
    public Vector3 heading;

    [FormerlySerializedAs("target")] public Transform targetTransform;
    public Vector3 target => ToCoordinateSpace(targetTransform.position);
  
    public AgentSettings settings;

    private List<Neighbour> _neighbours = new();
    public IReadOnlyList<Neighbour> neighbours => _neighbours;  
    
    private List<Behaviours.Behaviour> _behaviours = new();

    private Vector3 force = Vector3.zero;
    
    private Queue<Vector3> headings = new();
    
    protected virtual void Start()
    {
        _behaviours = settings.GetBehaviourList();
    }
    
    protected virtual void Update()
    {
        _behaviours = settings.GetBehaviourList();
        force = CalculateForce();
        velocity += force * Time.deltaTime;

        velocity = ToCoordinateSpace(velocity);
      
        var sqrMaxSpeed = settings.maxSpeed * settings.maxSpeed;
        if (velocity.sqrMagnitude > sqrMaxSpeed) 
            velocity = velocity.normalized * settings.maxSpeed;
        
        transform.position += velocity * Time.deltaTime;

        PerceiveNeighbours();
        
        heading = velocity.sqrMagnitude > 1e-6f 
            ? velocity.normalized 
            : ToCoordinateSpace(transform.forward).normalized;
       
        UpdateLookAt();
    }

    private void UpdateLookAt()
    {
        headings.Enqueue(heading);
        if (headings.Count > settings.headingSmoothSteps)
            headings.Dequeue();

        Vector3 average = Vector3.zero;
        foreach (var vector3 in headings)
        {
            average += vector3;
        }
        average /= headings.Count;
        
        transform.LookAt(transform.position + average);
    }

    private void PerceiveNeighbours()
    {
        float radius = 0;
        foreach (var behaviour in _behaviours)
        {
            radius = Mathf.Max(radius, behaviour.GetPerceptionRadius());
        }

        _neighbours = World.instance.GetNeighbours(this, radius);
    }
    
    private Vector3 CalculateForce()
    {
        var newForce = new Vector3(0, 0, 0);
        var count = 0;
        
        
        foreach (var behaviour in _behaviours.Where(behaviour => behaviour.enabled))
        {
            var steer = behaviour.CalculateSteer(this) * behaviour.weight;
            count++;
            if (!AccumulateForce(ref newForce, steer))
                break;
        }

        return newForce;
    }

    private bool AccumulateForce(ref Vector3 force, Vector3 forceToAdd)
    {
        var eps = 1e-12f;
        
        if (forceToAdd.sqrMagnitude <= eps) return true;
        
        var sqrMaxForce = settings.maxForce * settings.maxForce;
        
        if (forceToAdd.sqrMagnitude > sqrMaxForce)
            forceToAdd = Vector3.ClampMagnitude(forceToAdd, settings.maxForce);
        
        var sqrRemaining = sqrMaxForce - force.sqrMagnitude;
        if (sqrRemaining <= eps) return false;
            
        if (forceToAdd.sqrMagnitude < sqrRemaining) 
            force += forceToAdd;
        else
        {
            force += forceToAdd.normalized * Mathf.Sqrt(sqrRemaining);
            return false;
        }
         

        return true;
    }

    private Vector3 ToCoordinateSpace(Vector3 pos)
    {
        switch (settings.coordinateSpace)
        {
            case CoordinateSpace.XYZ:
                return new Vector3(pos.x, pos.y, pos.z);
            case CoordinateSpace.XZ:
                return new Vector3(pos.x, 0, pos.z);
            case CoordinateSpace.YZ:
                return new Vector3(0, pos.y, pos.z);
            case CoordinateSpace.XY:
                return new Vector3(pos.x, pos.y, 0);
            default:
                return new Vector3(pos.x, pos.y, pos.z);
        }
    }

    private void OnDrawGizmos()
    {
        /*Debug.DrawLine(position, position + force, settings.forceDebugColor);
        Debug.DrawLine(position, position + velocity, settings.velocityDebugColor);
        Gizmos.DrawWireSphere(position, settings.radius);*/
    }
}