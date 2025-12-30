using UnityEngine;
using Behaviour = Behaviours.Behaviour;

namespace Behaviours
{
    [System.Serializable]
    public class Seek : Behaviour
    {
        public override Vector3 CalculateSteer(Agent agent)
        {
            return Function(agent, agent.target); 
        }

        public static Vector3 Function(Agent agent, Vector3 target)
        {
            Vector3 to = target - agent.position;
            if (to.sqrMagnitude < 1e-12f) return Vector3.zero;
            
            Vector3 desiredVelocity = to.normalized * agent.settings.maxSpeed;
            return desiredVelocity - agent.velocity; 
        }
    }
}