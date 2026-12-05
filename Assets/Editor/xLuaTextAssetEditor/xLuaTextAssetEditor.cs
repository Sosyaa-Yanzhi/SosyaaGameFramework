using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

namespace GameFramework.Editor
{
    public class xLuaTextAssetEditor : EditorWindow
    {
        [SerializeField]private VisualTreeAsset visualTreeAsset;
        
        /// <summary>
        /// 是否删除旧TextAsset资源（完全替换）
        /// </summary>
        private bool deleteOldTextAsset = false;


        [MenuItem("Window/Tools/xLuaTextAssetEditor")]
        public static void ShowWindow()
        {
            var MainWindow = GetWindow<xLuaTextAssetEditor>();
        }

        void CreateGUI()
        {
            #region 加载 UXML , 构建视觉树
            if (visualTreeAsset != null)
            {
                visualTreeAsset.CloneTree(rootVisualElement);
            }
            else
            {
                Debug.LogError("未指定 UXML 资源，请在脚本 Inspector 中赋值");
                return;
            }
            #endregion

            #region ObjectField 控件
            var objectField_LuaSourceFile = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-sourcefile");
            var objectfield_TextAssetFile = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-textassetfile");
            if (objectField_LuaSourceFile == null || objectfield_TextAssetFile == null)
            {
                Debug.LogError("UXML 中缺少必需的 ObjectField 控件");
                return;
            }

            objectField_LuaSourceFile.objectType = typeof(TextAsset);
            
            objectfield_TextAssetFile.objectType = typeof(TextAsset);
            #endregion

            #region TextField 控件
            var textField_CreateFilePath = rootVisualElement.Q<TextField>("textfield-createfilepath");
            textField_CreateFilePath.value = "Assets";
            #endregion

            #region “替换旧文件”勾选框
            var toggle_deleteOldFile = rootVisualElement.Q<Toggle>("toggle-deleteoldfile");
            toggle_deleteOldFile.value = false;
            toggle_deleteOldFile.RegisterValueChangedCallback(evt =>
            {
                deleteOldTextAsset = toggle_deleteOldFile.value;
            });
            #endregion

            #region 创建TextAsset按钮
            var button_createTextAsset = rootVisualElement.Q<Button>("button-createnewfile");
            button_createTextAsset.clicked += () =>
            {
                var luaTextAsset = objectField_LuaSourceFile.value as TextAsset;
                if (luaTextAsset == null)
                {
                    EditorUtility.DisplayDialog(
                        "操作无效",
                        "没有可用的.lua文件",
                        "确认"
                    );
                    return;
                }

                var createFilePath = textField_CreateFilePath.value;
                if (createFilePath == null || createFilePath == string.Empty)
                {
                    EditorUtility.DisplayDialog(
                        "操作无效",
                        "未指定文件创建路径",
                        "确认"
                    );
                    return;
                }

                if (AssetDatabase.IsValidFolder(createFilePath))
                {
                    string _scriptContent = luaTextAsset.text;
                    string path = $"{createFilePath}/{luaTextAsset.name}.txt";
                    File.WriteAllText(path , _scriptContent , System.Text.Encoding.UTF8);
                
                    AssetDatabase.Refresh();
                    TextAsset newTextAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);

                    Debug.Log(newTextAsset != null ? $"生成成功: {newTextAsset.name}" : "生成失败");
                }
                else
                {
                    EditorUtility.DisplayDialog(
                        "执行中止",
                        "指定的文件创建路径无效，请重新指定/预先创建文件夹",
                        "确认"
                    );
                    return;
                }
                
                var oldTextAsset = objectfield_TextAssetFile.value as TextAsset;
                if (oldTextAsset != null)
                {
                    var oldFilePath = AssetDatabase.GetAssetPath(oldTextAsset);
                    var confirmed = EditorUtility.DisplayDialog(
                        "确认请求",
                        $"是否要删除文件：{oldTextAsset.name}\n路径：{oldFilePath}",
                        "确认",
                        "取消"
                    );
                    
                    if (confirmed)
                    {
                        AssetDatabase.DeleteAsset(oldFilePath);
                        Debug.Log($"已删除文件：{oldFilePath}");
                    }
                }
            };
            #endregion
        }
    }
}
