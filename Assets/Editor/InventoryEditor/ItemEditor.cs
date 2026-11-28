using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Search;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using GameFramework.GameplaySystem.InventorySystem;
using System.Linq;
using UnityEditor.Graphs;
using Unity.VisualScripting;

namespace GameFramework.Editor.Inventory
{
    public struct SlotP
    {
        public int x;
        public bool isGivenValue;
    }

    public class ItemEditor : EditorWindow
    {
        [SerializeField]private VisualTreeAsset itemEditorTreeAsset;

        /// <summary>
        /// 当前已经在编辑器上创建出的网格按钮
        /// </summary>
        private List<InventorySlotButton> existedSlotButtons = new List<InventorySlotButton>();
        
        [MenuItem("Window/Tools/ItemEditor")]
        public static void ShowWindow()
        {
            var MainWindow = GetWindow<ItemEditor>();
        }

        void CreateGUI()
        {
            #region 加载 UXML 构建视觉树
            if (itemEditorTreeAsset == null)
            {
                Debug.LogError("未指定 UXML 资源，请在脚本 Inspector 中赋值！");
                return;
            }
            else
            {
                itemEditorTreeAsset.CloneTree(rootVisualElement);
            }
            #endregion

            #region 编辑器窗口控件设置
            // Button
            var clearSelectedButton = rootVisualElement.Q<Button>("button-clearselected");
            var selectAllButton = rootVisualElement.Q<Button>("button-selectallslots");
            var hideShowButton = rootVisualElement.Q<Button>("button-hideorshowslot");
            var deleteSlotButton = rootVisualElement.Q<Button>("button-deleteslot");
            
            // ObjectField
            var itemObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-item");
            var itemParentObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-parentobject");
            var itemIconObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-itemicon");
            
            itemObjectField.objectType = typeof(GameObject);
            itemParentObjectField.objectType = typeof(GameObject);
            itemIconObjectField.objectType = typeof(Image);
            
            // ColorField
            var slotColorField = rootVisualElement.Q<ColorField>("colorfield-slotcolor");
            
            // View
            var slotPreviewScrollView = rootVisualElement.Q<ScrollView>("scrollview-slotpreview");
            var createPreviewScrollView = rootVisualElement.Q<ScrollView>("scrollview-slotpreview-autocreate");
            #endregion

            #region 预览物品网格排布
            itemObjectField.RegisterValueChangedCallback(evt =>
            {
                if (itemObjectField.value != null)
                {
                    // 清空旧列表缓存
                    if (existedSlotButtons != null)
                    {
                        foreach (var button in existedSlotButtons)
                        {
                            button._slotElement.RemoveFromHierarchy();
                        }
                        existedSlotButtons.Clear();
                    }

                    Item itemComp = itemObjectField.value.GetComponent<Item>();
                    if (itemComp != null)
                    {
                        itemComp.itemSlots.Clear();
                        itemComp.itemSlots.AddRange(itemComp.gameObject.GetComponentsInChildren<InventorySlot>(true));
                        PreviewItemSlots(itemComp);
                    }
                    else
                    {
                        Debug.LogWarning("无法获取对象的 Item 组件，无法进行网格预览！");
                    }
                }
                else
                {
                    existedSlotButtons.Clear();
                }
            });
            #endregion

            #region 隐藏 / 显示物品网格
            hideShowButton.clicked += () =>
            {
                if (itemObjectField.value != null)
                {
                    var itemComp = (itemObjectField.value as GameObject).GetComponent<Item>();
                    if (itemComp == null)
                    {
                        Debug.LogError("无法执行操作：未能获取 Item 组件！");
                        return;
                    }

                    var selectedSlotPositions = new HashSet<Vector2>(
                        existedSlotButtons
                            .Where(button => button.isSlotSelected)
                            .Select(button => button._slotRelativePosition));

                    foreach (var slot in itemComp.itemSlots)
                    {
                        if (slot != null && selectedSlotPositions.Contains(slot.slotPosition))
                        {
                            slot.gameObject.SetActive(!slot.gameObject.activeSelf);
                        }
                    }
                }
            };
            #endregion

            #region 全选 & 清空选中
            selectAllButton.clicked += () =>
            {
                if (itemObjectField.value == null)
                {
                    return;
                }
                foreach (var button in existedSlotButtons)
                {
                    if (!button.isSlotSelected)
                    {
                        button.ApplyButtonSelectionState(true);
                    }
                }
            };

            clearSelectedButton.clicked += () =>
            {
                if (itemObjectField.value == null)
                {
                    return;
                }
                foreach (var button in existedSlotButtons)
                {
                    if (button.isSlotSelected)
                    {
                        button.ApplyButtonSelectionState(false);
                    }
                }
            };
            #endregion

            #region 删除选中网格
            deleteSlotButton.clicked += () =>
            {
                if (itemObjectField.value == null || existedSlotButtons.Count <= 0)
                {
                    return;
                }
                var itemComp = (itemObjectField.value as GameObject).GetComponent<Item>();
                if (itemComp == null)
                {
                    Debug.LogError("无法执行操作：未能获取 Item 组件！");
                    return;
                }

                var selectedSlotPositions = new HashSet<Vector2>(
                    existedSlotButtons
                        .Where(button => button.isSlotSelected)
                        .Select(button => button._slotRelativePosition));

                for (int i = 0 ; i < itemComp.itemSlots.Count ; i++)
                {
                    var slot = itemComp.itemSlots[i];
                    if (slot != null && selectedSlotPositions.Contains(slot.slotPosition))
                    {
                        itemComp.itemSlots.Remove(slot);
                        DestroyImmediate(slot.gameObject);
                    }
                }
            };
            #endregion
        }

        #region 显示预览网格
        void PreviewItemSlots(Item item)
        {
            var slotPreviewScrollView = rootVisualElement.Q<ScrollView>("scrollview-slotpreview");
            if (slotPreviewScrollView == null)
            {
                Debug.LogError("无法显示网格预览：未找到槽位预览 ScrollView！");
                return;
            }

            slotPreviewScrollView.contentContainer.Clear();

            if (item == null || item.itemSlots == null || item.itemSlots.Count == 0)
            {
                return;
            }

            // 根据坐标升序对网格进行排序
            List<InventorySlot> tempList = item.itemSlots
            .Where(s => s != null)
            .OrderBy(s => s.slotPosition.y)
            .ThenBy(s => s.slotPosition.x)
            .ToList();

            if (tempList.Count == 0)
            {
                return;
            }

            int maxY = (int)tempList.Max(s => s.slotPosition.y) ,
            maxX = (int)tempList.Max(s => s.slotPosition.x) ,
            minY = (int)tempList.Min(s => s.slotPosition.y) ,
            minX = (int)tempList.Min(s => s.slotPosition.x);

            int col = maxX - minX + 1, row = maxY - minY + 1;
            SlotP[ , ] slotPositions = new SlotP[row , col];
            for (int i = 0 ; i < row ; i++)
            {
                for (int j = 0 ; j < col ; j++)
                {
                    slotPositions[i , j].isGivenValue = false;
                }
            }
            
            // 根据网格实际排布生成预览图
            foreach (var slot in tempList)
            {
                int indexY = (int)(slot.slotPosition.y - minY) , indexX = (int)(slot.slotPosition.x - minX);
                slotPositions[indexY , indexX].x = indexX;
                slotPositions[indexY , indexX].isGivenValue = true;
            }

            int searchCount = 0;

            for (int i = 0 ; i < row ; i++)
            {
                var visualElement = new VisualElement();
                visualElement.style.height = 35;
                visualElement.style.flexDirection = FlexDirection.Row;
                slotPreviewScrollView.Add(visualElement);

                for (int j = 0 ; j < col ; j++)
                {
                    if (!slotPositions[i , j].isGivenValue)
                    {
                        continue;
                    }

                    // 按钮样式 & 属性设置
                    var slotButton = new Button();
                    slotButton.style.width = 32;
                    slotButton.style.marginBottom = 0f;
                    slotButton.style.marginTop = 0f;
                    slotButton.style.marginLeft = 0f;
                    slotButton.style.marginRight = 0f;
                    slotButton.text = "";

                    InventorySlotButton newButton = new InventorySlotButton(slotButton ,
                    tempList[searchCount].slotPosition , false);
                    newButton._slotElement.clicked += () =>
                    {
                        newButton.isSlotSelected = !newButton.isSlotSelected;
                        newButton.ApplyButtonSelectionState(newButton.isSlotSelected);
                    };
                    
                    visualElement.Add(slotButton);
                    existedSlotButtons.Add(newButton);

                    searchCount++;
                }
            }
        }
        #endregion

        #region 自动化生成物品网格
        /// <summary>
        /// 根据物品图标/图片的尺寸生成网格，由于此限制，大多数情况下只会生成矩阵排布的网格
        /// </summary>
        void AutoCreateItemSlot()
        {
            
        }
        #endregion
    }
}
