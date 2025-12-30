using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public class Alignment : PerceptiveBehaviour
    {
        public override Vector3 CalculateSteer(Agent agent)
        {
            float sqrRadius = radius * radius;
        
            Vector3 headings = Vector3.zero;
            int count = 0;

            foreach (var neighbour in agent.neighbours)
            {
                if (neighbour.SqrDistance >= sqrRadius) continue;
            
                headings += neighbour.Agent.heading;
                count++;
            }
        
            if (count == 0) return Vector3.zero;
        
            Vector3 desiredDir = headings / count;
            Vector3 desiredVel = desiredDir * agent.settings.maxSpeed;
            Vector3 force = desiredVel - agent.velocity;
 
            return force;
        }
    }
}