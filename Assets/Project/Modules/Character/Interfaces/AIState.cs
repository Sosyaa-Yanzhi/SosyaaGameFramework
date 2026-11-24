using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character.AI
{
    public abstract class AIState : MonoBehaviour
    {
        protected AIBrain brain;
        public AIState(AIBrain aiBrain) {this.brain = aiBrain;}
        
        /// <summary>
        /// 进入状态
        /// </summary>
        public virtual void EnterState() {}

        /// <summary>
        /// 每帧更新，执行状态
        /// </summary>
        public virtual void TickState() {}

        /// <summary>
        /// 离开状态
        /// </summary>
        public virtual void ExitState() {}
    }

    public class IdleState : AIState
    {
        public IdleState(AIBrain aiBrain) : base(aiBrain) {}

        public override void EnterState()
        {
            base.EnterState();
        }

        public override void TickState()
        {
            base.TickState();
        }

        public override void ExitState()
        {
            base.ExitState();
        }
    }
}
