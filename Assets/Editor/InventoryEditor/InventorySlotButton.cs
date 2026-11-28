using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace GameFramework.Editor.Inventory
{
    public class InventorySlotButton
    {
        public Button _slotElement;
        public Vector2 _slotRelativePosition;
        public bool isSlotSelected;

        public InventorySlotButton(Button newButton , Vector2 newPosition , bool newBoolean = false)
        {
            _slotElement = newButton;
            _slotRelativePosition = newPosition;
            isSlotSelected = newBoolean;

            ApplyButtonSelectionState(newBoolean);
        }

        public void ApplyButtonSelectionState(bool newState)
        {
            this.isSlotSelected = newState;
            if (!newState)
            {
                this._slotElement.style.backgroundColor = new StyleColor(new Color32(188 , 188 , 188 , 255));
            }
            else
            {
                this._slotElement.style.backgroundColor = new StyleColor(new Color32(4 , 160 , 0 , 255));
            }
        }
    }
}

