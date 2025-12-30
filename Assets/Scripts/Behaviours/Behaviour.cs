using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public abstract class Behaviour
    {
        public bool enabled;
        public float weight = 1;
        public int priority;
    
        public abstract Vector3 CalculateSteer(Agent agent);

        public virtual float GetPerceptionRadius() { return 0; }
    }


    [System.Serializable]
    public abstract class PerceptiveBehaviour : Behaviour
    {
        public float radius;

        public override float GetPerceptionRadius() { return radius; }
    }
}