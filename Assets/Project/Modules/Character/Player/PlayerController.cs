using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Character;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace GameFramework.Character.Player
{
    /// <summary>
    /// PlayerController : 
    /// 负责Lua脚本的读取，以及实际运行逻辑。
    /// </summary>
    public class PlayerController : MonoBehaviour , ICharacterAction
    {
        [Header("Lua脚本文件路径")]
        public string _folderPath = "Assets";
        [Header("入口脚本文件路径")]
        public string entryScriptPath;
        [Header("玩家数据SO")]
        public CharacterDataSO playerDataSO;

        private LuaEnv _luaEnv = new LuaEnv();
        private PlayerInput playerInputComp;
        private Action _onLuaUpdate;

        void OnEnable()
        {
            if (playerDataSO == null)
            {
                Debug.LogError("Player Error: 未能获取 CharacterDataSO");
                return;
            }

            playerInputComp = GetComponent<PlayerInput>();
            if (playerInputComp != null)
            {
                playerInputComp.InitializePlayerInput();
            }
            else
            {
                Debug.LogWarning("Player Warning: 未能获取 PlayerInput 脚本组件。");
            }

            _luaEnv.AddLoader((ref string moduleName) =>
            {
                string fullPath = System.IO.Path.Combine(_folderPath , moduleName + ".lua");
                if (System.IO.File.Exists(fullPath))
                {
                    moduleName = fullPath;
                    return System.IO.File.ReadAllBytes(fullPath);
                }
                return null;
            });

            if (!System.IO.File.Exists(entryScriptPath))
            {
                Debug.LogError($"入口脚本不存在: {entryScriptPath}");
                return;
            }
            _luaEnv.DoString(System.IO.File.ReadAllText(entryScriptPath), "PlayerControl");
            
            _luaEnv.DoString("OnPlayerEnable()");

            _onLuaUpdate = _luaEnv.Global.Get<Action>("OnUpdate");
            if (_onLuaUpdate == null)
            {
                Debug.LogWarning("Player Warning: 未能从lua脚本中获取每帧执行函数，角色可能不会有行为");
            }
        }

        void Update()
        {
            _onLuaUpdate?.Invoke();
        }
    }
}
