using System;
using System.Collections.Generic;
using UnityEngine;

namespace Behaviours
{
    [System.Serializable]
    public class AvoidObstacles : Behaviour
    {
        public int rayCount = 1000;
        public float rayLength = 3;
        public LayerMask obstacleMask;

        public float count = 100;
    
        public override Vector3 CalculateSteer(Agent agent)
        {
            List<Vector3> directions = GeneratePoints(agent);
        
            Quaternion rot = Quaternion.FromToRotation(directions[0], agent.heading);
        
            for (int i = 0; i < directions.Count; i++)
            {
                Vector3 dir = rot * directions[i];
                Vector3 origin = agent.position + dir * agent.settings.radius;
            
                if (Physics.SphereCast(origin, agent.settings.radius, dir, out var hit, rayLength, obstacleMask))
                {
                    continue;
                }
            
             
                if (i == 0) return Vector3.zero;
                var d = dir * agent.settings.maxSpeed - agent.velocity;
               
                return d;
            }

            return Vector3.zero;
        }

        private List<Vector3> GeneratePoints(Agent agent)
        {
            var space = agent.settings.coordinateSpace;
            
            return space == CoordinateSpace.XYZ
                ? GeneratePointsOnSphere(rayCount)
                : GeneratePointsOnCircle(space, rayCount);
        }
    
        private static List<Vector3> GeneratePointsOnSphere(int samples = 1000)
        {
            List<Vector3> points = new(samples);

            float phi = Mathf.PI * (Mathf.Sqrt(5f) - 1f); // golden angle in radians

            for (int i = 0; i < samples; i++)
            {
                float y = 1f - (i / (float)(samples - 1)) * 2f; // y goes from 1 to -1
                float radius = Mathf.Sqrt(1f - y * y);

                float theta = phi * i;

                float x = Mathf.Cos(theta) * radius;
                float z = Mathf.Sin(theta) * radius;

                points.Add(new Vector3(x, y, z));
            }

            return points;
        }
      
        public static List<Vector3> GeneratePointsOnCircle(CoordinateSpace space, int samples = 100)
        {
            var dirs = new List<Vector3>(samples) { To2DCoordinateSpace(0, 1, space) };
            float step = Mathf.PI * 2f / samples;
            int i = 1;

            while (dirs.Count < samples)
            {
                float a = step * i++;

                dirs.Add(To2DCoordinateSpace(-Mathf.Sin(a), Mathf.Cos(a), space));
                if (dirs.Count == samples) break;
                dirs.Add(To2DCoordinateSpace( Mathf.Sin(a), Mathf.Cos(a), space));
            }

            return dirs;
        }

        private static Vector3 To2DCoordinateSpace(float x, float y, CoordinateSpace space)
        {
            switch (space)
            {
                case CoordinateSpace.XZ:
                    return new Vector3(x, 0, y);
                case CoordinateSpace.YZ:
                    return new Vector3(0, x, y);
                case CoordinateSpace.XY:
                    return new Vector3(x, y, 0);
                default:
                    return new Vector3(x, y, 0);
            }
        }

    }
}