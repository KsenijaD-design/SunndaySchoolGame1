using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Вешается на каждую панель с текстом.
/// Позволяет перетаскивать панель мышью/пальцем внутри вертикального списка.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(RectTransform))]
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Правильная позиция этой панели в списке (0 = самая верхняя)")]
    public int correctIndex;

    /// <summary>Событие: игрок отпустил панель (порядок мог измениться).</summary>
    public static event Action OnItemDropped;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private RectTransform container;   // список, в котором лежит панель
    private RectTransform canvasRect;  // корневой Canvas, по нему панель летает при перетаскивании
    private GameObject placeholder;    // пустое место, показывающее, куда встанет панель
    private Vector3 grabOffset;        // смещение между курсором и центром панели

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        container = transform.parent as RectTransform;
        Canvas rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        canvasRect = rootCanvas.transform as RectTransform;

        Vector2 size = rect.rect.size;

        // 1. Создаём placeholder - невидимую "дырку" такого же размера, как панель
        placeholder = new GameObject("Placeholder", typeof(RectTransform), typeof(LayoutElement));
        placeholder.transform.SetParent(container, false);
        placeholder.transform.SetSiblingIndex(transform.GetSiblingIndex());

        LayoutElement le = placeholder.GetComponent<LayoutElement>();
        le.preferredWidth = size.x;
        le.preferredHeight = size.y;
        le.flexibleWidth = 1;
        le.flexibleHeight = 0;

        // 2. Вынимаем панель из списка и кладём на Canvas, чтобы Layout Group её не трогал
        rect.SetParent(canvasRect, true);
        rect.SetAsLastSibling(); // рисуется поверх всего
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;

        // 3. Запоминаем, за какое место схватили панель
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector3 worldPoint);
        grabOffset = rect.position - worldPoint;

        // 4. Панель не должна блокировать лучи, и чуть прозрачная
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.85f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Панель следует за курсором
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector3 worldPoint);
        rect.position = worldPoint + grabOffset;

        UpdatePlaceholderPosition();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Возвращаем панель в список на место placeholder'а
        rect.SetParent(container, false);
        rect.SetSiblingIndex(placeholder.transform.GetSiblingIndex());

        placeholder.SetActive(false); // чтобы Layout сразу его не учитывал
        Destroy(placeholder);

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        LayoutRebuilder.ForceRebuildLayoutImmediate(container);

        OnItemDropped?.Invoke();
    }

    /// <summary>
    /// Определяем, между какими панелями сейчас находится перетаскиваемая,
    /// и двигаем placeholder туда. Остальные панели "разъезжаются" сами
    /// благодаря Vertical Layout Group.
    /// </summary>
    private void UpdatePlaceholderPosition()
    {
        int newIndex = container.childCount;

        for (int i = 0; i < container.childCount; i++)
        {
            Transform child = container.GetChild(i);
            if (child == placeholder.transform) continue;

            // Если мы выше центра этой панели - встаём перед ней
            if (rect.position.y > child.position.y)
            {
                newIndex = i;
                break;
            }
        }

        // Поправка: placeholder сам занимает одно место в списке
        if (placeholder.transform.GetSiblingIndex() < newIndex)
            newIndex--;

        placeholder.transform.SetSiblingIndex(newIndex);
    }
}
