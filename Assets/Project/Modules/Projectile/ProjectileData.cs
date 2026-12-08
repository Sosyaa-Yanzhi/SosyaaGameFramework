using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using GameFramework.Core;

namespace GameFramework.Projectile
{
    /// <summary>
    /// ProjectileData:
    /// 主要作为数据对接桥，最主要负责指定数据源，确保数据读取的稳定性。
    /// </summary>
    public class ProjectileData : MonoBehaviour
    {
        /// <summary>
        /// DataSource:
        /// 数据源种类（目前：SO、Json、Xml、二进制文件），当其他组件读取数据时，应当更具DataSource来判断数据源种类。
        /// </summary>
        [Header("数据源种类")]
        public DataSource dataSource = 0;

        public string filePath; // 数据源文件路径
        public ScriptableObject scriptableObject; // 数据源SO
    }

    [CustomEditor(typeof(ProjectileData))]
    public class ProjectileDataInspectorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var projectileData = (ProjectileData)target;

            projectileData.dataSource = (DataSource)EditorGUILayout.EnumPopup("数据源种类" , projectileData.dataSource);

            switch (projectileData.dataSource)
            {
                case DataSource.ScriptableObject:
                    projectileData.scriptableObject = EditorGUILayout.ObjectField(
                        "数据源SO" ,
                        projectileData.scriptableObject ,
                        typeof(ScriptableObject),
                        false
                    ) as ScriptableObject;
                break;

                case DataSource.JsonFile:
                    projectileData.filePath = EditorGUILayout.TextField(
                        "数据源文件路径",
                        projectileData.filePath
                    );
                break;

                case DataSource.BinaryFile:
                    projectileData.filePath = EditorGUILayout.TextField(
                        "数据源文件路径",
                        projectileData.filePath
                    );
                break;

                case DataSource.XmlFile:
                    projectileData.filePath = EditorGUILayout.TextField(
                        "数据源文件路径",
                        projectileData.filePath
                    );
                break;
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(projectileData);
            }
        }
    }
}
