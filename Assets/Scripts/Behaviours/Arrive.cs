using UnityEngine;
using Behaviour = Behaviours.Behaviour;

namespace Behaviours
{
    [System.Serializable]
    public class Arrive : Behaviour
    {
        public float decelerationRate = 0.1f;
        
        public override Vector3 CalculateSteer(Agent agent)
        {
            Vector3 to = agent.target - agent.position;
            if (to.sqrMagnitude < 1e-12f) return Vector3.zero;
            
            float dist = to.magnitude;
            if (dist == 0) return Vector3.zero;

            float decelarationTweaker = 1;
            float speed = dist / (decelerationRate * decelarationTweaker);
            speed = Mathf.Min(speed, agent.settings.maxSpeed);
            
            Vector3 desiredVelocity = to * (speed / dist);
            return desiredVelocity - agent.velocity; 
        }
    }
}