using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWord : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string word;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Vector2 startAnchoredPosition;
    private Transform startParent;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startAnchoredPosition = rectTransform.anchoredPosition;
        startParent = transform.parent;

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        WordSlot hitSlot = null;
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            hitSlot = result.gameObject.GetComponent<WordSlot>();
            if (hitSlot == null)
                hitSlot = result.gameObject.GetComponentInParent<WordSlot>();
            if (hitSlot != null) break;
        }

        if (hitSlot != null)
        {
            var miniGame = FindObjectOfType<WordInsertMiniGame>();
            if (miniGame != null)
                miniGame.TryPlaceWord(word, hitSlot);
        }

        // Возвращаем слово на исходное место
        transform.SetParent(startParent);
        rectTransform.anchoredPosition = startAnchoredPosition;
    }
}