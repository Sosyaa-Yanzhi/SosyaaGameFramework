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
        public bool isActive;
        public void SetActive(bool state) => isActive = state;
    }
}
