using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Вешается на пустой объект (например, GameManager).
/// Перемешивает панели в начале и проверяет, правильный ли порядок.
/// </summary>
public class OrderChecker : MonoBehaviour
{
    [Header("Объект со Vertical Layout Group, в котором лежат панели")]
    public RectTransform container;

    [Header("Текст для сообщения о результате (необязательно)")]
    public TMP_Text resultText;

    [Header("Проверять автоматически после каждого перемещения")]
    public bool autoCheck = true;

    private void OnEnable()  { DraggableItem.OnItemDropped += OnItemDropped; }
    private void OnDisable() { DraggableItem.OnItemDropped -= OnItemDropped; }

    private void Start()
    {
        Shuffle();
        if (resultText != null) resultText.text = "";
    }

    private void OnItemDropped()
    {
        if (autoCheck) CheckOrder();
    }

    /// <summary>Можно повесить на кнопку "Проверить".</summary>
    public void CheckOrder()
    {
        bool correct = IsOrderCorrect();

        if (resultText != null)
            resultText.text = correct ? "Верно! Все панели на своих местах." : "Порядок пока неправильный.";

        if (correct)
            Debug.Log("Победа!");
    }

    private bool IsOrderCorrect()
    {
        for (int i = 0; i < container.childCount; i++)
        {
            DraggableItem item = container.GetChild(i).GetComponent<DraggableItem>();
            if (item == null) continue;
            if (item.correctIndex != i) return false;
        }
        return true;
    }

    /// <summary>Можно повесить на кнопку "Перемешать".</summary>
    public void Shuffle()
    {
        List<Transform> children = new List<Transform>();
        foreach (Transform child in container) children.Add(child);

        do
        {
            // тасование Фишера-Йетса
            for (int i = children.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (children[i], children[j]) = (children[j], children[i]);
            }
            for (int i = 0; i < children.Count; i++)
                children[i].SetSiblingIndex(i);
        }
        while (IsOrderCorrect()); // чтобы после перемешивания не оказалось уже решённым
    }
}
