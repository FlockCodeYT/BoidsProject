using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scenes.Mice
{
    public class CatAgent : Agent
    {
        [Header("Animator")]
        [SerializeField]
        private string m_VerticalID = "Vert";
        [SerializeField]
        private string m_StateID = "State";
        
        private AnimationHandler m_Animation;
        private Animator m_Animator;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_Animation = new AnimationHandler(m_Animator, m_VerticalID, m_StateID);
        }

        protected override void Update()
        {
            base.Update();
            
            GenAnimationAxis(velocity, out var animAxis);
            if (velocity.magnitude > 3f)
                m_Animation.Animate(in animAxis, velocity.magnitude > settings.maxSpeed * 0.5f ? 1f : 0f, Time.deltaTime);
        }
        
        private void GenAnimationAxis(Vector3 movement, out Vector2 animAxis)
        {
            animAxis = new Vector2(Vector3.Dot(movement, transform.right), Vector3.Dot(movement, transform.forward));
        }
        
        private class AnimationHandler
        {
            private readonly Animator m_Animator;
            private readonly string m_VerticalID;
            private readonly string m_StateID;

            private readonly float k_InputFlow = 4.5f;

            private float m_FlowState;
            private Vector2 m_FlowAxis;

            public AnimationHandler(Animator animator, string verticalID, string stateID)
            {
                m_Animator = animator;
                m_VerticalID = verticalID;
                m_StateID = stateID;
            }

            public void Animate(in Vector2 axis, float state, float deltaTime)
            {
                m_Animator.SetFloat(m_VerticalID, m_FlowAxis.magnitude);
                m_Animator.SetFloat(m_StateID, Mathf.Clamp01(m_FlowState));

                m_FlowAxis = Vector2.ClampMagnitude(m_FlowAxis + k_InputFlow * deltaTime * (axis - m_FlowAxis).normalized, 1f);
                m_FlowState = Mathf.Clamp01(m_FlowState + k_InputFlow * deltaTime * Mathf.Sign(state - m_FlowState));
            }
        }
    
    }
}