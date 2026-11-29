using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Search;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using GameFramework.GameplaySystem.InventorySystem;
using System.Linq;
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
        /// <summary>
        /// 自动化生成预览中当前创建出的网格按钮
        /// </summary>
        private List<InventorySlotButton> autoCreateSlotButtons = new List<InventorySlotButton>();
        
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
            var generateSlotButton = rootVisualElement.Q<Button>("button-generateslot");
            var showPreviewSlotButton = rootVisualElement.Q<Button>("button-previewslot-autocreate");
            
            // ObjectField
            var itemObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-item");
            var itemParentObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-parentobject");
            var itemIconObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-itemicon");
            var slotPrefabObjectField = rootVisualElement.Q<UnityEditor.UIElements.ObjectField>("objectfield-inventoryslotprefab");
            
            itemObjectField.objectType = typeof(GameObject);
            itemParentObjectField.objectType = typeof(GameObject);
            itemIconObjectField.objectType = typeof(UnityEngine.UI.Image);
            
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

            #region 自动化生成网格
            System.Action updateAutoCreatePreview = () =>
            {
                var parentObject = itemParentObjectField.value as GameObject;
                var itemIcon = itemIconObjectField.value as UnityEngine.UI.Image;
                var slotPrefab = slotPrefabObjectField.value as GameObject;
                var createPreviewScrollView = rootVisualElement.Q<ScrollView>("scrollview-slotpreview-autocreate");
                var itemComp = parentObject != null ? parentObject.GetComponent<Item>() : null;

                if (parentObject != null && itemComp != null && itemIcon != null && slotPrefab != null)
                {
                    var itemRect = itemIcon.GetComponent<RectTransform>();
                    if (itemRect == null)
                    {
                        Debug.LogWarning("未获取物品图标的RectTransform组件，中止网格预览显示");
                        createPreviewScrollView?.contentContainer.Clear();
                        return;
                    }

                    var iconHeight = itemRect.rect.height * itemRect.localScale.y;
                    var iconWidth = itemRect.rect.width * itemRect.localScale.x;
                    if (iconHeight <= 0f || iconWidth <= 0f ||
                        float.IsNaN(iconHeight) || float.IsNaN(iconWidth))
                    {
                        Debug.LogWarning("物品图标尺寸无效，中止网格预览显示");
                        createPreviewScrollView?.contentContainer.Clear();
                        return;
                    }

                    var slotImage = slotPrefab.GetComponentInChildren<UnityEngine.UI.Image>();

                    if (slotImage == null)
                    {
                        Debug.LogWarning("未获取网格预制体的Image组件，中止网格预览显示");
                        createPreviewScrollView?.contentContainer.Clear();
                        return;
                    }

                    var slotRect = slotImage.GetComponent<RectTransform>();
                    if (slotRect == null)
                    {
                        Debug.LogWarning("未获取网格预制体的RectTransform组件，中止网格预览显示");
                        createPreviewScrollView?.contentContainer.Clear();
                        return;
                    }

                    var slotHeight = slotRect.rect.height * slotRect.localScale.y;
                    var slotWidth = slotRect.rect.width * slotRect.localScale.x;
                    if (slotHeight <= 0f || slotWidth <= 0f)
                    {
                        Debug.LogWarning("网格预制体尺寸无效，中止网格预览显示");
                        createPreviewScrollView?.contentContainer.Clear();
                        return;
                    }

                    int rowNumber = Mathf.Max(1 , Mathf.RoundToInt(iconHeight / slotHeight));
                    int colNumber = Mathf.Max(1 , Mathf.RoundToInt(iconWidth / slotWidth));
                    ShowAutoCreateSlot(iconHeight , iconWidth , rowNumber , colNumber);
                }
                else
                {
                    createPreviewScrollView?.contentContainer.Clear();
                }
            };

            itemParentObjectField.RegisterValueChangedCallback(evt => updateAutoCreatePreview());
            itemIconObjectField.RegisterValueChangedCallback(evt => updateAutoCreatePreview());
            slotPrefabObjectField.RegisterValueChangedCallback(evt => updateAutoCreatePreview());
            if (showPreviewSlotButton != null)
            {
                showPreviewSlotButton.clicked += updateAutoCreatePreview;
            }

            generateSlotButton.clicked += () =>
            {
                var parentObject = itemParentObjectField.value as GameObject;
                var itemIcon = itemIconObjectField.value as UnityEngine.UI.Image;
                var slotPrefab = slotPrefabObjectField.value as GameObject;

                AutoCreateItemSlot(parentObject , itemIcon , slotPrefab);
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

        #region 显示自动化生成预览网格
        void ShowAutoCreateSlot(float height , float width , int rowNumber , int colNumber)
        {
            var createPreviewScrollView = rootVisualElement.Q<ScrollView>("scrollview-slotpreview-autocreate");
            if (createPreviewScrollView == null)
            {
                Debug.LogError("无法显示自动化生成网格预览：未找到预览 ScrollView！");
                return;
            }

            createPreviewScrollView.contentContainer.Clear();
            autoCreateSlotButtons.Clear();
            rowNumber = Mathf.Max(1 , rowNumber);
            colNumber = Mathf.Max(1 , colNumber);

            const float previewSlotSize = 32f;
            float previewFrameWidth = previewSlotSize * colNumber;
            float previewFrameHeight = previewSlotSize * rowNumber;

            // 根据物品图片宽高生成预览外框
            var iconVisualElement = new VisualElement();
            iconVisualElement.style.flexDirection = FlexDirection.Column;
            iconVisualElement.style.flexShrink = 0;
            iconVisualElement.style.height = previewFrameHeight;
            iconVisualElement.style.width = previewFrameWidth;
            iconVisualElement.style.marginTop = 0f;
            iconVisualElement.style.marginBottom = 0f;
            iconVisualElement.style.marginLeft = 0f;
            iconVisualElement.style.marginRight = 0f;
            iconVisualElement.style.overflow = Overflow.Hidden;
            iconVisualElement.style.borderTopWidth = 1f;
            iconVisualElement.style.borderBottomWidth = 1f;
            iconVisualElement.style.borderLeftWidth = 1f;
            iconVisualElement.style.borderRightWidth = 1f;
            iconVisualElement.style.borderTopColor = Color.white;
            iconVisualElement.style.borderBottomColor = Color.white;
            iconVisualElement.style.borderLeftColor = Color.white;
            iconVisualElement.style.borderRightColor = Color.white;

            // 先显示外框，再以外框作为网格按钮的父级填充内容
            createPreviewScrollView.contentContainer.Add(iconVisualElement);

            for (int i = 0 ; i < rowNumber ; i++)
            {
                var rowVisualElement = new VisualElement();
                rowVisualElement.style.height = previewSlotSize;
                rowVisualElement.style.width = previewFrameWidth;
                rowVisualElement.style.flexDirection = FlexDirection.Row;
                rowVisualElement.style.flexShrink = 0;
                rowVisualElement.style.marginTop = 0f;
                rowVisualElement.style.marginBottom = 0f;
                rowVisualElement.style.marginLeft = 0f;
                rowVisualElement.style.marginRight = 0f;

                for (int j = 0 ; j < colNumber ; j++)
                {
                    var slotButton = new Button();
                    slotButton.style.width = previewSlotSize;
                    slotButton.style.height = previewSlotSize;
                    slotButton.style.marginBottom = 0f;
                    slotButton.style.marginTop = 0f;
                    slotButton.style.marginLeft = 0f;
                    slotButton.style.marginRight = 0f;
                    slotButton.text = "";

                    InventorySlotButton newButton = new InventorySlotButton(
                        slotButton ,
                        new Vector2(j , i) ,
                        true
                    );
                    newButton._slotElement.clicked += () =>
                    {
                        newButton.isSlotSelected = !newButton.isSlotSelected;
                        newButton.ApplyButtonSelectionState(newButton.isSlotSelected);
                    };

                    rowVisualElement.Add(slotButton);
                    autoCreateSlotButtons.Add(newButton);
                }

                iconVisualElement.Add(rowVisualElement);
            }
        }
        #endregion

        #region 自动化生成物品网格
        /// <summary>
        /// 根据物品图标/图片的尺寸生成网格，由于此限制，大多数情况下只会生成矩阵排布的网格
        /// </summary>
        void AutoCreateItemSlot(GameObject parentObject , UnityEngine.UI.Image itemIcon , GameObject slotPrefab)
        {
            if (parentObject == null || itemIcon == null || slotPrefab == null)
            {
                EditorUtility.DisplayDialog(
                    "错误",
                    "未指定 父级对象、物品图标图片或网格预制体",
                    "确定"
                );
                return;
            }

            var itemComp = parentObject.GetComponent<Item>();
            if (itemComp == null)
            {
                EditorUtility.DisplayDialog(
                    "错误",
                    "未能从父级对象获取 Item 组件",
                    "确定"
                );
                return;
            }

            var selectedSlotButtons = autoCreateSlotButtons
                .Where(button => button != null && button.isSlotSelected)
                .Distinct()
                .ToList();

            if (selectedSlotButtons.Count <= 0)
            {
                EditorUtility.DisplayDialog(
                    "错误",
                    "没有选中的自动化生成网格！",
                    "确定"
                );
                return;
            }

            var slotRect = slotPrefab.GetComponent<RectTransform>();
            if (slotRect == null)
            {
                EditorUtility.DisplayDialog(
                    "错误",
                    "网格预制体未包含 RectTransform 组件",
                    "确定"
                );
                return;
            }

            float slotHeight = slotRect.rect.height * slotRect.localScale.y;
            float slotWidth = slotRect.rect.width * slotRect.localScale.x;
            if (slotHeight <= 0f || slotWidth <= 0f ||
                float.IsNaN(slotHeight) || float.IsNaN(slotWidth))
            {
                EditorUtility.DisplayDialog(
                    "错误",
                    "网格预制体尺寸无效",
                    "确定"
                );
                return;
            }

            float pivotX = selectedSlotButtons.Min(button => button._slotRelativePosition.x);
            float pivotY = selectedSlotButtons.Min(button => button._slotRelativePosition.y);

            foreach (var selectedSlotButton in selectedSlotButtons)
            {
                Vector2 slotPosition = new Vector2(
                    (selectedSlotButton._slotRelativePosition.x - pivotX) * slotWidth,
                    (pivotY - selectedSlotButton._slotRelativePosition.y) * slotHeight
                );
                Vector2 logicSlotPosition = new Vector2(
                    selectedSlotButton._slotRelativePosition.x - pivotX,
                    pivotY - selectedSlotButton._slotRelativePosition.y
                );

                var newSlotObject = Instantiate(
                    slotPrefab ,
                    slotPrefab.transform.position ,
                    slotPrefab.transform.rotation ,
                    parentObject.transform
                );
                var newSlotRect = newSlotObject.GetComponent<RectTransform>();

                if (newSlotRect != null)
                {
                    newSlotRect.anchorMax = new Vector2(0.5f , 0.5f);
                    newSlotRect.anchorMin = new Vector2(0.5f , 0.5f);
                    newSlotRect.pivot = new Vector2(0.5f , 0.5f);
                    newSlotRect.anchoredPosition = slotPosition;
                }

                var slotComp = newSlotObject.GetComponent<InventorySlot>();
                if (slotComp != null)
                {
                    slotComp.slotPosition = logicSlotPosition;
                    slotComp.bIsSlotMatched = false;
                    if (!itemComp.itemSlots.Contains(slotComp))
                    {
                        itemComp.itemSlots.Add(slotComp);
                    }
                }
            }

            if (itemComp.pivotSlot == null)
            {
                var pivotSlot = itemComp.itemSlots.FirstOrDefault(slot =>
                    slot != null && slot.slotPosition == Vector2.zero);

                if (pivotSlot == null)
                {
                    pivotSlot = itemComp.itemSlots
                        .Where(slot => slot != null)
                        .OrderBy(slot => slot.slotPosition.sqrMagnitude)
                        .FirstOrDefault();
                }

                itemComp.pivotSlot = pivotSlot;
            }

            EditorUtility.SetDirty(parentObject);
        }
        #endregion
    }
}
