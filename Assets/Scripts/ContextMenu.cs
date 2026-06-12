using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ContextMenu : MonoBehaviour
{
    [SerializeField] Image highlightPanel;
    [SerializeField] int totalOptions;

    Tween highlightPanelTween;

    Transform mainPanel;
    int currentOption = 0;

    RectTransform rt;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        mainPanel = GetComponent<Transform>();
    }

    private void Start()
    {
        gameObject.SetActive(false);
        HighlightPanel();
    }

    public void OpenContextMenu(RectTransform gridItem)
    {
        gameObject.SetActive(true);
        mainPanel.DOScaleX(0, 0);
        mainPanel.DOScaleX(1, 0.25f).SetEase(Ease.OutBack);

        Debug.Log(gridItem.sizeDelta.x);
        rt.DOLocalMoveX(gridItem.sizeDelta.x, 0);

        currentOption = 0;
        MoveToPos();
    }

    public void CloseContextMenu()
    {
        mainPanel.DOScaleX(0, 0.25f).SetEase(Ease.InBack).OnComplete(()=> gameObject.SetActive(true));
    }

    public void CycleThroughOptions(Vector2 dir)
    {
        //MoveUp
        if (dir.y == 1)
        {
            if (currentOption > 0)
            {
                currentOption--;
            }
            else
            {
                currentOption = totalOptions - 1;

            }
        }
        //Move Down
        else
        {
            if (currentOption < totalOptions - 1)
            {
                currentOption++;
            }
            else
            {
                currentOption = 0;
            }
        }

        MoveToPos();
    }

    private void MoveToPos()
    {
        float newPos = (-currentOption * 50);
        highlightPanel.GetComponent<RectTransform>().DOAnchorPosY(newPos, 0.25f);
    }

    void HighlightPanel(bool selected = false)
    {
        highlightPanelTween = highlightPanel.DOColor(new Color(0, 0, 0, 0), 0.75f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
    }

    public void UnhighlightPanel()
    {
        highlightPanelTween.Kill();
        highlightPanel = null;
    }
}
