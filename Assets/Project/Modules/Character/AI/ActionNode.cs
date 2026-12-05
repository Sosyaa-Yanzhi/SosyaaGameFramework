using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character.AI
{
    [SerializeField]
    public struct ActionNode
    {
        public int order;
        public AIAction m_aiAction;

        /// <summary>
        /// 动作是否被激活 / 处于激活执行中
        /// </summary>
        public bool isActive;

        /// <summary>
        /// ActionNode 是否已经被读取（主要是被 AIActionSlot 进行读取其中的具体行为方法）；
        /// 此方法按理来说只因被调用一次且传参为true
        /// </summary>
        public bool hasBeenRead;
        public void SetActive(bool state) => isActive = state;
        public void ChangeReadState(bool state) => hasBeenRead = state;
    }
}
