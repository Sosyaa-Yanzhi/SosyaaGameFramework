using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character.AI
{
    /// <summary>
    /// AIActionSlot: AI动作槽。在每个ai角色各自的行为树上，会有若干个AI动作槽“装载”一个或多个
    /// AIAction，并由此槽来进行对于其中的AIAction的顺序、激活、中断等行为进行管理。
    /// </summary>
    public class AIActionSlot : MonoBehaviour
    {
        [Header("AI行为列表")]
        public List<ActionNode> actionNodes;
        [Header("行为槽编号")]
        public int slotIndex = 0;
        [Header("是否处于选中状态")]
        public bool isSelected = false;
    }
}
