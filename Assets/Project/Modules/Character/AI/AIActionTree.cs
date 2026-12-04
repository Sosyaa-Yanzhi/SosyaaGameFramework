using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character.AI
{
    /// <summary>
    /// AIActionTree: AI行为树，装载若干个AIActionSlot，并管理不同行为槽之间
    /// 的执行过渡、预选中、激活/中止，仅作为执行层，实际执行在AIBrain发出请求
    /// 后启动相应操作。
    /// </summary>
    public class AIActionTree : MonoBehaviour
    {
        
    }
}
