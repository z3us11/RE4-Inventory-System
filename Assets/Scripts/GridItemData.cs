using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GridItemData", menuName = "Scriptable Objects/GridItemData")]
public class GridItemData : ScriptableObject
{
    public GridItemDataValues itemDataValues;
}

[Serializable]
public class GridItemDataValues
{
    public string itemName;
    public Sprite itemSprite;
    public int itemWidth;
    public int itemHeight;
}
