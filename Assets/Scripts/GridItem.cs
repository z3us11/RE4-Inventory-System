using DG.Tweening;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GridItem : MonoBehaviour
{
    [SerializeField] GlobalGridInfo gridInfo;
    [SerializeField] GridItemData gridItemData;
    [SerializeField] Image itemImageBG;
    [SerializeField] Image itemSelection;
    [SerializeField] Image itemSpriteImage;
    [Header("Positions")]
    [SerializeField] int startIndexX;
    [SerializeField] int startIndexY;
    [Header("Conmtext Menu")]
    [SerializeField] ContextMenu contextMenu;

    Color itemHighlightColor;
    Color itemSelectedColor;
    Color itemDeselectedColor;
    Color invalidMoveColor;

    int itemWidth;
    int itemHeight;

    int gridLengthX;
    int gridLengthY;
    int xPadding;
    int yPadding;

    int xSize;
    int ySize;

    RectTransform rt;
    RectTransform selectionRt;

    bool isRotated = false;
    bool isContextMenuOpen = false;

    bool itemHighlighted = false;
    bool isSelected = false;

    Tween highlightColorTween;

    bool canMove = true;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        selectionRt = itemSelection.GetComponent<RectTransform>();
    }

    private void Start()
    {
        itemHighlightColor = gridInfo.itemHighlightColor;
        itemSelectedColor = gridInfo.itemSelectedColor;
        itemDeselectedColor = gridInfo.itemDeselectedColor;
        invalidMoveColor = gridInfo.invalidMoveColor;

        itemWidth = gridItemData.itemDataValues.itemWidth;
        itemHeight = gridItemData.itemDataValues.itemHeight;

        gridLengthX = gridInfo.gridLengthX;
        gridLengthY = gridInfo.gridLengthY;
        xPadding = gridInfo.xPadding;
        yPadding = gridInfo.yPadding;

        SetItemInGrid();
        itemSpriteImage.sprite = gridItemData.itemDataValues.itemSprite;

        DeselectItem(0);
    }

    void SetItemInGrid()
    {
        SetupItemSize(itemWidth, itemHeight, xPadding, yPadding);
        rt.sizeDelta = new Vector2(xSize, ySize);
        rt.anchoredPosition = new Vector2(startIndexX * (100 + xPadding), -1 * startIndexY * (100 + yPadding));
    }
    void SetupItemSize(int x, int y, int xPadding, int yPadding)
    {
        xSize = x * 100 + (x - 1) * xPadding;
        ySize = y * 100 + (y - 1) * yPadding;
    }

    public string GetItemName()
    {
        return gridItemData.itemDataValues.itemName;
    }
    public Vector2 ItemStartIndices()
    {
        return new Vector2(startIndexX, startIndexY);
    }

    public Vector2 ItemSize()
    {
        return new Vector2(itemWidth, itemHeight);
    }

   

    public void HighlightItem(bool selected = false)
    {
        if (!itemHighlighted || selected)
        {
            itemHighlighted = true;
            highlightColorTween = itemSelection.DOColor(itemHighlightColor, 0.5f).SetLoops(-1, LoopType.Yoyo);
        }
    }

    public void UnhighlightItem()
    {
        if (itemHighlighted)
        {
            itemHighlighted = false;
            itemSelection.color = itemDeselectedColor;

            StopHighlightTween();
        }
    }

    void StopHighlightTween()
    {
        highlightColorTween?.Kill();
        highlightColorTween = null;
    }

    public void InvalidMove()
    {
        canMove = false;
        itemSelection.DOColor(invalidMoveColor, 0.05f).SetLoops(5, LoopType.Yoyo)
            .OnComplete(()=>
            {
                canMove = true;
                itemSelection.color = itemSelectedColor; 
            } );
    }

    public bool SelectItem(bool overlapping = false)
    {
        UnhighlightItem();

        if (!isSelected)
        {
            canMove = false;
            isSelected = true;
            itemImageBG.enabled = true;
            itemSelection.color = itemSelectedColor;
            DOTween.To(() => selectionRt.offsetMin, x => selectionRt.offsetMin = x,
        new Vector2(20, 20), 0.15f);
            DOTween.To(() => selectionRt.offsetMax, x => selectionRt.offsetMax = x,
        new Vector2(20, 20), 0.15f).OnComplete(() =>
                {
                    canMove = true;

                });
            return true;
        }
        else
        {
            if (overlapping)
                DeselectItem(0);
            else
                DeselectItem(0.15f);
            return false;
        }
    }

    public void DeselectItem(float time)
    {
        canMove = false;
        isSelected = false;
        DOTween.To(() => selectionRt.offsetMin, x => selectionRt.offsetMin = x,
    new Vector2(0, 0), time);
        DOTween.To(() => selectionRt.offsetMax, x => selectionRt.offsetMax = x,
    new Vector2(0, 0), time)
            .OnComplete(() =>
                {
                    itemImageBG.enabled = false;
                    itemSelection.color = itemDeselectedColor;
                    if (time > 0)
                        HighlightItem(true);
                    canMove = true;
                });
    }

    public void MoveItem(Vector2 dir)
    {
        if (!canMove)
            return;

        //Move Left
        if (dir.x == -1)
        {
            if (startIndexX > 0)
            {
                startIndexX--;
            }
        }
        //Move Right
        else if (dir.x == 1)
        {
            if (startIndexX + itemWidth <= gridLengthX - 1)
            {
                startIndexX++;
            }
        }
        //Move Up
        else if (dir.y == 1)
        {
            if (startIndexY > 0)
            {
                startIndexY--;
            }
        }
        //Move Down
        else if (dir.y == -1)
        {
            if (startIndexY + itemHeight <= gridLengthY - 1)
            {
                startIndexY++;
            }
        }
        rt.anchoredPosition = new Vector2(startIndexX * (100 + xPadding), -1 * startIndexY * (100 + yPadding));

    }

    //public void RotateItem()
    //{
    //    //SetItemInGrid();
    //    if (!isRotated)
    //    {
    //        isRotated = true;
    //        rt.localRotation = Quaternion.Euler(0, 0, -90);
    //        rt.localPosition = new Vector2(rt.localPosition.x + ySize, rt.localPosition.y);
    //    }
    //    else
    //    {
    //        isRotated = false;
    //        rt.localRotation = Quaternion.Euler(0, 0, 0);
    //        rt.localPosition = new Vector2(rt.localPosition.x - ySize, rt.localPosition.y);
    //    }
    //    (itemWidth, itemHeight) = (itemHeight, itemWidth);
    //}

    public bool OpenContextMenu()
    {
        if(!isContextMenuOpen)
        {
            isContextMenuOpen = true;
            contextMenu.OpenContextMenu(rt);

            UnhighlightItem();
            itemSelection.color = itemHighlightColor;

        }
        else
        {
            isContextMenuOpen= false;
            contextMenu.CloseContextMenu();


            UnhighlightItem();
            HighlightItem();
        }
        return isContextMenuOpen;
    }

    public void CycleThroughContextMenuOptions(Vector2 dir)
    {
        contextMenu.CycleThroughOptions(dir);
    }
}
