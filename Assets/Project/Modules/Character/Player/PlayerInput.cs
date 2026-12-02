using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameFramework.Character.Player;
using UnityEngine.InputSystem;
using System;
using System.Linq;

/// <summary>
/// 由于可能出现的热更新需要（如：新增玩家键位输入功能），将在开始游戏时进行对于InputActionAsset的读取，
/// 存储每个玩家操作相关键位。玩家的键位 + 对应行为逻辑目前将尝试使用xLua来进行编写。
/// </summary>
namespace GameFramework.Character.Player
{
    public class PlayerInput : MonoBehaviour
    {
        [Header("Input Actions 资源")]
        public InputActionAsset _currentAsset;
        [Header("玩家输入动作表名称")]
        public string _playerInputActionMapName;

        /// <summary>
        /// 通过名字获取到的对应的玩家 InputActionMap 
        /// </summary>
        private InputActionMap playerInputActionMap;
        /// <summary>
        /// 从 InputActionMap 中获取到的 Actions
        /// </summary>
        public List<InputAction> playerInputActions;

        void OnEnable()
        {
            playerInputActionMap = _currentAsset.FindActionMap(_playerInputActionMapName);
            if (playerInputActionMap == null)
            {
                Debug.LogError("Player Error: 无法获取到 InputActionMap");
                return;
            }
            playerInputActionMap.Enable();

            playerInputActions = playerInputActionMap.actions.ToList();

            PlayerActions playerActions = GetComponent<PlayerActions>();
            if (playerActions != null)
            {
                playerActions.BindPlayerActions();
            }
            else
            {
                Debug.LogWarning("Player Warning: 无法获取 PlayerActions 脚本组件");
            }
        }

        void OnDisable()
        {
            if (playerInputActionMap != null)
            {
                playerInputActionMap.Disable();
            }
        }

        /// <summary>
        /// 获取 InputAction 方法
        /// </summary>
        /// <param name="mapName"></param>
        /// <param name="actionName"></param>
        /// <returns></returns>
        public InputAction GetAction(string mapName , string actionName)
        {
            return _currentAsset.FindActionMap(mapName)?.FindAction(actionName);
        }

        public Vector2 ReadVector2(InputAction action)
        {
            return action.ReadValue<Vector2>();
        }

        /// <summary>
        /// 为 InputAction 注册事件
        /// </summary>
        /// <param name="action"></param>
        /// <param name="onPerformed"></param>
        public void RegisterActionCallback(InputAction action , Action onPerformed)
        {
            action.performed += ctx => onPerformed?.Invoke();
        }

        /// <summary>
        /// 为 InputAction 注册开始时事件
        /// </summary>
        /// <param name="action"></param>
        /// <param name="onStarted"></param>
        public void RegisterStarted(InputAction action , Action onStarted)
        {
            action.started += _ => onStarted?.Invoke();
        }

        /// <summary>
        /// 为 InputAction 注册结束/取消时事件
        /// </summary>
        /// <param name="action"></param>
        /// <param name="onCanceled"></param>
        public void RegisterCanceled(InputAction action , Action onCanceled)
        {
            action.canceled += _ => onCanceled?.Invoke();
        }
    }
}

