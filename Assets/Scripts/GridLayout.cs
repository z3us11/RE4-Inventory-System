using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GridLayout : MonoBehaviour
{
    [SerializeField] List<GridItem> gridItems;
    [SerializeField] TMP_Text selectedItemName;

    int currentItem = -1;
    bool itemSelected = false;
    bool isContextMenuOpen = false;

    private InputSystem_Actions controls;
    void Awake()
    {
        controls = new InputSystem_Actions();
    }
    void OnEnable()
    {
        controls.UI.Enable();
    }
    private void Start()
    {
        selectedItemName.text = "";
        CycleThroughItems(true);
    }

    private void Update()
    {
        if (controls.UI.Navigate.WasPressedThisFrame())
        {
            Vector2 move = controls.UI.Navigate.ReadValue<Vector2>();

            if (isContextMenuOpen)
            {
                gridItems[currentItem].CycleThroughContextMenuOptions(move);
                return;
            }

            if (!itemSelected)
            {
                CycleThroughItems(move.x == 1 || move.y == 1);
            }
            else
            {
                gridItems[currentItem].MoveItem(move);
            }
            return;

        }

        if (controls.UI.Select.WasPressedThisFrame())
        {
            SelectItem();
        }

        if (controls.UI.Context.WasPressedThisFrame())
        {
            isContextMenuOpen = OpenContextMenu();
        }

        //if (itemSelected && controls.UI.Rotate.WasPressedThisFrame())
        //{
        //    gridItems[currentItem].RotateItem();
        //}

    }

    (int, int) CheckOverlappingItem()
    {
        int overlappingItems = 0;
        int overlappingItemIndex = -1;
        for (int i = 0; i < gridItems.Count; i++)
        {
            if (i != currentItem)
            {
                List<Vector2> currentItemGridSlots = CheckItemGridSlots(gridItems[currentItem]);
                List<Vector2> otherItemGridSlots = CheckItemGridSlots(gridItems[i]);
                foreach (Vector2 slot in currentItemGridSlots)
                {
                    if (otherItemGridSlots.Contains(slot))
                    {
                        overlappingItems++;
                        overlappingItemIndex = i;
                        Debug.Log("Overlapping item found at slot " + slot + " | " + gridItems[i]);
                        break;
                    }
                }
            }
        }

        return (overlappingItems, overlappingItemIndex);
    }

    List<Vector2> CheckItemGridSlots(GridItem item)
    {
        List<Vector2> gridSlots = new List<Vector2>();

        int itemStartX = (int)item.ItemStartIndices().x;
        int itemStartY = (int)item.ItemStartIndices().y;
        int itemWidth = (int)item.ItemSize().x;
        int itemHeight = (int)item.ItemSize().y;

        for (int i = itemStartX; i < itemWidth + itemStartX; i++)
        {
            for (int j = itemStartY; j < itemHeight + itemStartY; j++)
            {
                gridSlots.Add(new Vector2(i, j));
            }
        }

        return gridSlots;
    }

    void SelectItem()
    {
        if (itemSelected)
        {
            int overlappingItems = 0;
            int overlappingItemIndex = -1;
            (overlappingItems, overlappingItemIndex) = CheckOverlappingItem();
            if (overlappingItems > 1)
            {
                gridItems[currentItem].InvalidMove();
                return;
            }
            if (overlappingItems == 1)
            {
                gridItems[currentItem].SelectItem(true);
                currentItem = overlappingItemIndex;
            }
        }

        gridItems[currentItem].GetComponent<RectTransform>().SetAsLastSibling();
        itemSelected = gridItems[currentItem].SelectItem();

        if (itemSelected)
        {
            selectedItemName.text = gridItems[currentItem].GetItemName();
        }
        //else
        //{
        //    selectedItemName.text = "";
        //}

    }

    void CycleThroughItems(bool forward)
    {
        if (itemSelected)
            return;

        if (forward)
        {
            if (currentItem < gridItems.Count - 1)
            {
                currentItem++;
            }
            else
            {
                currentItem = 0;
            }

            gridItems[currentItem].HighlightItem();

            if (currentItem - 1 >= 0)
            {
                gridItems[currentItem - 1].UnhighlightItem();
            }
            else
            {
                gridItems[gridItems.Count - 1].UnhighlightItem();
            }
            Debug.Log("Highlighting item " + currentItem);
            Debug.Log("Unhighlighting item " + (currentItem - 1 >= 0 ? currentItem - 1 : gridItems.Count - 1));
        }
        else
        {
            if (currentItem > 0)
            {
                currentItem--;

            }
            else
            {
                currentItem = gridItems.Count - 1;
            }

            gridItems[currentItem].HighlightItem();

            if (currentItem + 1 <= gridItems.Count - 1)
            {
                gridItems[currentItem + 1].UnhighlightItem();
            }
            else
            {
                gridItems[0].UnhighlightItem();
            }

            Debug.Log("Highlighting item " + currentItem);
            Debug.Log("Unhighlighting item " + (currentItem + 1 <= gridItems.Count - 1 ? currentItem + 1 : 0));
        }
        selectedItemName.text = gridItems[currentItem].GetItemName();
    }

    bool OpenContextMenu()
    {
        return gridItems[currentItem].OpenContextMenu();
    }
}
