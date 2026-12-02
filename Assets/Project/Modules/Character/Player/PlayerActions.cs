using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Character;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace GameFramework.Character.Player
{
    public class PlayerActions : MonoBehaviour , ICharacterAction
    {
        [Header("Lua脚本文件路径")]
        public string _scriptPath = "Assets/Project/Modules/Character/Player/PlayerActions.lua";

        private LuaEnv _luaEnv = new LuaEnv();

        private Action _onLuaUpdate;

        public void BindPlayerActions()
        {
            _luaEnv.AddLoader((ref string filePath) =>
            {
                filePath = _scriptPath;
                if (System.IO.File.Exists(filePath))
                {
                    return System.IO.File.ReadAllBytes(filePath);
                }
                return null;
            });

            _luaEnv.DoString("require 'PlayerActions'");

            _luaEnv.DoString("BindActions()");

            _onLuaUpdate = _luaEnv.Global.Get<Action>("OnUpdate");
        }

        void Update()
        {
            _onLuaUpdate?.Invoke();
        }
    }
}
