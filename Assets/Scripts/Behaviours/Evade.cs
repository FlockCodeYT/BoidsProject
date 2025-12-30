using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public class Evade : Behaviour
    {
        public float radius = 10;
        
        public override Vector3 CalculateSteer(Agent agent)
        {
            if (!agent.targetTransform.TryGetComponent<Agent>(out var pursuer)) return Vector3.zero;

            if (Vector3.Distance(pursuer.position, agent.position) > radius) return Vector3.zero;
                
            Vector3 toPursuer = pursuer.position - agent.position;

            float lookAheadTime = toPursuer.magnitude / (agent.settings.maxSpeed + pursuer.settings.maxSpeed);
            return -Seek.Function(agent, pursuer.position + pursuer.velocity * lookAheadTime);
        }
    }
}
