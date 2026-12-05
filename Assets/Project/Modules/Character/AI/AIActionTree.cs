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
        [Header("承载的AIActionSlot")]
        public List<AIActionSlot> aiActionSlots = new List<AIActionSlot>();

        [Header("当前所预选中的AIActionSlot的编号")]
        [SerializeField]private int _currentSlotIndex = 0;
        [Header("当前所预选中的AIActionSlot")]
        [SerializeField]private AIActionSlot _currentSlot;

        #region 获取动作槽
        public AIActionSlot GetActionSlot(int targetIndex)
        {
            foreach (var actionSlot in aiActionSlots)
            {
                if (actionSlot.slotIndex == targetIndex)
                {
                    return actionSlot;
                }
            }
            return null;
        }
        #endregion

        #region 选中动作槽
        public void SelectActionSlot(int targetIndex)
        {
            var targetSlot = GetActionSlot(targetIndex);
            if (targetSlot != null)
            {
                _currentSlotIndex = targetSlot.slotIndex;
                _currentSlot = targetSlot;
            }
        }
        #endregion

        #region 激活 / 中止选中的动作槽
        public void SetSlotActive(bool activeState)
        {
            
        }
        #endregion
    }
}
