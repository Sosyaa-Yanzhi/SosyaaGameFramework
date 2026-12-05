using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GameFramework.Character.AI
{
    /// <summary>
    /// AIBrain：NPC角色的“大脑”，属于控制/决策层，负责情况判断并发送指令。
    /// </summary>
    public class AIBrain : MonoBehaviour
    {
        [Header("当前所指定的AI行为树")]
        public AIActionTree _actionTree;
    }
}
