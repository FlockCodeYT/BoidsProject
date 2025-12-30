using UnityEngine;
using Behaviour = Behaviours.Behaviour;

namespace Behaviours
{
    [System.Serializable]
    public class Wander : Behaviour
    {
        public float wanderRadius = 1;
        public float wanderDistance = 1;
        public float wanderJitter = 1;

        private Vector3 _wanderTarget = Vector3.zero;
        
        public override Vector3 CalculateSteer(Agent agent)
        {
            _wanderTarget += new Vector3(
                GetRandomValue() * wanderJitter,
                GetRandomValue() * wanderJitter,
                GetRandomValue() * wanderJitter);

            _wanderTarget = ToCoordinateSpace(_wanderTarget, agent.settings.coordinateSpace);
            
            _wanderTarget.Normalize();
            _wanderTarget *= wanderRadius;

            Vector3 targetLocal = _wanderTarget * wanderDistance; // + new Vector3(0, 0, wanderDistance);
            Vector3 targetWorld = agent.position + targetLocal;
            return targetWorld - agent.position;
        }
        
        private static Vector3 ToCoordinateSpace(Vector3 pos, CoordinateSpace space)
        {
            switch (space)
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

        public static float GetRandomValue()
        {
            return Random.Range(-1f, 1f);
        }
    }
}