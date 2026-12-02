using System.Collections;
using System.Collections.Generic;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace GameFramework.Character
{
    public class HealthComponent : MonoBehaviour
    {
        [Header("角色属性数据SO")]
        public CharacterDataSO characterDataSO;

        [Space]
        private float _maxHealth; // 最大生命值
        private float _minHealth; // 最小生命值
        private float _currentHealth; // 当前生命值

        private float _defaultHealth; // 默认生命值

        #region 获取生命值
        public float GetMaxHP() => _maxHealth;
        public float GetMinHP() => _minHealth;
        public float GetCurrentHP() => _currentHealth;
        #endregion

        #region 变更生命值
        public void ChangeHealth(float changeValue)
        {
            _currentHealth += changeValue;
        }
        #endregion
    }
}
