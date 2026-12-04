using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character.AI
{
    /// <summary>
    /// AIAction：AI实际单个动作，仅承载单个AI动作（如开火、追逐等）；动作开始由AIActionSlot发起请求，
    /// 并在动作满足结束/中止条件时，由AIActionSlot发起结束/中止请求，当动作结束后，AIAction向AIActionSlot
    /// 发送信号告知自身已经结束（补充：AIAction开始执行逻辑时，也应向AIActionSlot发起开始信号）。
    /// </summary>
    public class AIAction : ScriptableObject
    {
        /// <summary>
        /// 包含实际动作逻辑函数的lua脚本TextAsset（要注意是只读的），由AI行为树进行读取调用
        /// </summary>
        public TextAsset _luaActionScript;

        /// <summary>
        /// 此AIAction正处于的AIActionSlot
        /// </summary>
        public AIActionSlot _currentActionSlot;
    }
}
