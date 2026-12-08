using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Character
{
    [CreateAssetMenu(menuName = "ScriptableObject/Character" , fileName = "NewCharacterDataSO")]
    public class CharacterDataSO : ScriptableObject
    {
        [Header("最大生命值")]
        public float maxHealth = 100f;
        [Header("最小生命值")]
        public float minHealth = 0f;
        [Header("默认生命值")]
        public float defaultHealth = 100f;
        [Header("最大移动速度")]
        public float maxMoveSpeed = 5f;
        [Header("最小移动速度")]
        public float minMoveSpeed = 0f;
        [Header("平滑变化速率（每秒）")]
        public float deltaSpeed = 10f;
    }
}
