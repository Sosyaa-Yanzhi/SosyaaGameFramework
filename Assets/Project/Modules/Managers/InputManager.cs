using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Profile;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;



namespace GameFramework.Manager.InputManager
{
    public struct InputModule
    {
        public string moduleName;
        /// <summary>
        /// InputModule.actionBindings:
        /// <string actionDiscription , string bindingDislayString>
        /// </summary>
        public Dictionary<string , string> actionBindings;
    }

    /// <summary>
    /// Input Manager: 负责向不同模块（如Player、UI界面等）发出请求（如键位更改、禁用等），并在开始游戏时，负责
    /// 进行对不同模块的键位进行接收，并展示给其他需要的模块（如UI设置界面）。
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public List<InputModule> inputModules = new List<InputModule>();

        #region 单例实现
        static private InputManager _instance;
        static public InputManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<InputManager>();

                    if (_instance == null)
                    {
                        GameObject inputManagerObject = new GameObject("InputManager");
                        _instance = inputManagerObject.AddComponent<InputManager>();
                        DontDestroyOnLoad(inputManagerObject);
                    }
                }
                return _instance;   
            }
        }
        #endregion

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        #region 接收键位信息
        public void ProvideInputInfo(string moduleName , string actionDiscription , string bindingDispalyString)
        {
            bool isInputModuleExist = false;
            int index = 0;

            for (int i = 0 ; i < inputModules.Count ; i++)
            {
                if (inputModules[i].moduleName == moduleName)
                {
                    isInputModuleExist = true;
                    index = i;
                    return;
                }
            }

            if (isInputModuleExist)
            {
                inputModules[index].actionBindings.Add(actionDiscription , bindingDispalyString);
            }
            else
            {
                InputModule newInputModule = new InputModule
                {
                    moduleName = moduleName,
                    actionBindings = new Dictionary<string, string>()
                };
                newInputModule.actionBindings.Add(actionDiscription , bindingDispalyString);

                inputModules.Add(newInputModule);
            }
        }
        #endregion
    
        #region 发送键位修改请求
        public void SendRebindRequest()
        {
            
        }
        #endregion
    }
}
