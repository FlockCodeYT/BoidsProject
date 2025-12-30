using System.Linq;
using Behaviours;
using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public class Separation : PerceptiveBehaviour
    {
        public override Vector3 CalculateSteer(Agent agent)
        {
            float sqrRadius = radius * radius;        
            const float eps = 1e-6f;

            Vector3 accum = Vector3.zero;
            float weightSum = 0f;

            foreach (var n in agent.neighbours)
            {
                if (n.SqrDistance > sqrRadius) continue;

                // Direction away from neighbor
                Vector3 away = agent.position - n.Agent.position;
                if (away.sqrMagnitude < 1e-12f) continue;
            
                // Inverse-square falloff (very strong when close, gentle near the edge)
                float w = 1f / Mathf.Max(n.SqrDistance, eps);

                accum += away * w;
                weightSum += w;
            }

            if (weightSum <= 0f) return Vector3.zero;

            // Average “away” direction
            Vector3 desiredDir = (accum / weightSum).normalized;

            // Convert to desired velocity and then to a steering delta
            Vector3 desiredVel = desiredDir * agent.settings.maxSpeed;
            Vector3 steer = desiredVel - agent.velocity;
        
            if (steer.sqrMagnitude > 1)
                steer.Normalize();

            return steer;
        }
    }
}


/*
public class Separation : PerceptiveBehaviour
{
    public override Vector3 CalculateSteer(Agent agent)
    {
        Vector3 totalVector = Vector3.zero;
        float weightSum = 0f;

        foreach (var neighbour in agent.neighbours)
        {
            Vector3 awayVector = (agent.position - neighbour.position).normalized;
            float weight = 1f / neighbour.distance;

            totalVector += awayVector * weight;
        }
        
        Vector3 desiredDir = (totalVector / weightSum).normalized;

        // Convert to desired velocity and then to a steering delta
        Vector3 desiredVel = desiredDir * agent.settings.maxSpeed;
        Vector3 steer = desiredVel - agent.velocity;

        return steer;
    }
}*/