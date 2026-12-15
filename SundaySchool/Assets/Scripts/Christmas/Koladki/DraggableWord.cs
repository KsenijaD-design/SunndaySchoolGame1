using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableWord : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string word;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalPosition;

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
        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;

        // Делаем слово поверх всего и отключаем блокировку лучей
        canvasGroup.blocksRaycasts = false;
        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Двигаем слово точно за курсором
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        bool droppedOnSlot = false;

        // Проверяем все объекты под курсором
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            WordSlot slot = result.gameObject.GetComponent<WordSlot>();
            if (slot == null)
                slot = result.gameObject.GetComponentInParent<WordSlot>();

            if (slot != null)
            {
                WordInsertMiniGame miniGame = FindObjectOfType<WordInsertMiniGame>();
                if (miniGame != null)
                {
                    miniGame.OnWordDropped(word, slot);
                    droppedOnSlot = true;
                }
                break;
            }
        }

        // Возвращаем слово обратно вниз в любом случае
        // (если слово правильное — слот сам его отобразит)
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = originalPosition;
    }
}
