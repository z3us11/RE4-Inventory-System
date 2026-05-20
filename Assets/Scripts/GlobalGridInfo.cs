using UnityEngine;

[CreateAssetMenu(fileName = "GlobalGridInfo", menuName = "Scriptable Objects/GlobalGridInfo")]
public class GlobalGridInfo : ScriptableObject
{
    public Color itemHighlightColor;
    public Color itemSelectedColor;
    public Color itemDeselectedColor;
    public Color invalidMoveColor;
    public int gridLengthX;
    public int gridLengthY;
    public int xPadding;
    public int yPadding;
}
