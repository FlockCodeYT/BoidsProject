using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public class Cohesion : PerceptiveBehaviour
    {
        public override Vector3 CalculateSteer(Agent agent)
        {
            float sqrRadius = radius * radius;
        
            Vector3 positions = Vector3.zero;
            int count = 0;

            foreach (var neighbour in agent.neighbours)
            {
                if (neighbour.SqrDistance >= sqrRadius) continue;
            
                positions += neighbour.Agent.position;
                count++;
            }
        
            if (count == 0) return Vector3.zero;
        
            return Seek.Function(agent, positions / count);
        }
    }
}

