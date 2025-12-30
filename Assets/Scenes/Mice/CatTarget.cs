using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Scenes.Mice
{
    public class CatTarget : MonoBehaviour
    {
        public CatAgent cat;
        public float sceneSize = 50;
        public float targetReachedDistance = 3;
        public ParticleSystem particle;
        public float killRadius = 3;
        
        private void Update()
        {
            if (Vector3.Distance(cat.position, transform.position) < targetReachedDistance)
            {
                TryKillMouse();
               // MoveSelf();
            }
        }

        private void MoveSelf()
        {
            var agents = FindObjectsByType<Agent>(FindObjectsSortMode.None);
            var validTargets = new List<Vector3>();
            
            foreach (var agent in agents)
            {
                if (Math.Abs(agent.position.x) < sceneSize && Math.Abs(agent.position.y) < sceneSize && agent.gameObject != cat.gameObject)
                {
                    validTargets.Add(agent.transform.position);
                }
            }

            int index = Random.Range(0, validTargets.Count);
            transform.position = validTargets[index];
        }

        private void TryKillMouse()
        {
            var agents = FindObjectsByType<Agent>(FindObjectsSortMode.None);
            Agent nearest = null;
            var nearestDist = float.MaxValue;
            
            foreach (var agent in agents)
            {
                var dist = Vector3.Distance(cat.position, agent.position);
                if (dist < killRadius && dist < nearestDist && agent.gameObject != cat.gameObject)
                {
                    nearest = agent;
                    nearestDist = dist;
                }
            }

            if (nearest)
            {
                particle.transform.position = nearest.transform.position;
                particle.Play();
                transform.parent = null;
                Destroy(nearest.gameObject);
            }
        }
    }
}