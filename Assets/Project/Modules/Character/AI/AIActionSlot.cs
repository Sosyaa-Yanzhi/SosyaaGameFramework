using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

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

        #region 读取行为列表中的行为逻辑方法
        /// <summary>
        /// 读取 actionNodes 中 AIAction 的行为逻辑方法。
        /// </summary>
        /// <param name="luaEnv"></param>
        void GetActionFunc(LuaEnv luaEnv)
        {
            foreach (var actionNode in actionNodes)
            {
                // 如果此 ActionNode 已经被读取过，则直接调用其lua脚本中的StartAction函数
                if (actionNode.hasBeenRead)
                {
                    luaEnv.DoString("");
                }

                var luaScriptTextAsset = actionNode.m_aiAction._luaActionScript;
                if (luaScriptTextAsset != null)
                {
                    luaEnv.DoString(luaScriptTextAsset.text , luaScriptTextAsset.name);
                }
                actionNode.ChangeReadState(true);
            }
        }
        #endregion

        #region 激活动作槽
        public void ActiveActionSlot()
        {
            
        }
        #endregion
    }
}
