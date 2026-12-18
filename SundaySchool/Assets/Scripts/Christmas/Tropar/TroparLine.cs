using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TroparLine : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string lineText;

    private RectTransform rect;
    private Canvas canvas;
    private CanvasGroup group;
    private TroparReorderMiniGame miniGame;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();

        miniGame = FindObjectOfType<TroparReorderMiniGame>();

        if (string.IsNullOrEmpty(lineText))
        {
            var t = GetComponentInChildren<Text>();
            if (t != null) lineText = t.text;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        group.blocksRaycasts = false;
        group.alpha = 1f;
        transform.SetParent(canvas.transform); // выносим на самый верхний уровень
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        group.blocksRaycasts = true;

        TroparLine target = null;
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var hit in results)
        {
            if (hit.gameObject == gameObject) continue;

            target = hit.gameObject.GetComponent<TroparLine>();
            if (target == null)
                target = hit.gameObject.GetComponentInParent<TroparLine>();

            if (target != null && target != this)
                break;

            target = null;
        }

        // Возвращаем обратно в родителя мини-игры
        transform.SetParent(miniGame.transform);

        if (miniGame != null)
            miniGame.OnLineDropped(this, target);
    }
}