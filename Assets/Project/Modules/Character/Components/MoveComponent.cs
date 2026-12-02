using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character
{
    public class MoveComponent : MonoBehaviour
    {
        [Header("角色属性数据SO")]
        public CharacterDataSO characterDataSO;

        [Space]
        private float _maxMoveSpeed; // 最大移动速度
        private float _minMoveSpeed; // 最小移动速度（ > 0 , 代表玩家以最慢移动姿态时移动的速度）
        private float _currentMoveSpeed; // 当前移动速度
    
        #region 获取速度
        public float GetMaxMoveSpeed() => _maxMoveSpeed;
        public float GetMinMoveSpeed() => _minMoveSpeed;
        public float GetCurrentMoveSpeed() => _currentMoveSpeed;
        #endregion

        #region 变更速度
        /// <summary>
        /// 直接更改当前速度
        /// </summary>
        /// <param name="targetValue"></param>
        public void ChangeSpeed(float targetValue)
        {
            _currentMoveSpeed = targetValue;
        }
        #endregion
    }
}
