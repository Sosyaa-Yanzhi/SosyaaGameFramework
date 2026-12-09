using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace GameFramework.UI
{
    public class InputSettingButton : MonoBehaviour
    {
        private Button buttonComp;
        private bool isChangingBinding = false;
        public TMP_Text disciptionTextComp;
        public TMP_Text bindingTextComp;

        /// <summary>
        /// moduleName: 键位设置按钮所属的模块名
        /// </summary>
        public string moduleName;
        public string actionDiscription;
        public string actionBindingDisplayText;


        void OnEnable()
        {
            isChangingBinding = false;
            if (buttonComp == null)
            {
                buttonComp = gameObject.GetComponent<Button>();
                if (buttonComp == null)
                {
                    Debug.LogError("UI Error: InputSettingButton 无法获取 Button 组件");
                    return;
                }
            }

            if (disciptionTextComp == null || bindingTextComp == null)
            {
                Debug.LogError("UI Error: InputSettingButton 缺少必要的 TMP_Text 组件");
                return;
            }

            disciptionTextComp.text = actionDiscription;
            bindingTextComp.text = actionBindingDisplayText;

            buttonComp.onClick.AddListener(OnInputSettingButtonClick);
        }

        void OnInputSettingButtonClick()
        {
            isChangingBinding = !isChangingBinding;
            if (isChangingBinding)
            {
                // 开始用户输入监听
            }
            else
            {
                
            }
        }
    }
}
