using System.Collections.Generic;
using UnityEngine;

public class TroparReorderMiniGame : MonoBehaviour
{
    [Header("Правильный порядок строчек")]
    public List<string> correctOrder = new List<string>();

    [Header("Все строчки (панели)")]
    public List<TroparLine> lines = new List<TroparLine>();

    private List<Vector2> originalPositions = new List<Vector2>();

    void Start()
    {
        // Запоминаем позиции, которые ты расставила
        originalPositions.Clear();
        foreach (var line in lines)
        {
            originalPositions.Add(line.GetComponent<RectTransform>().anchoredPosition);
        }

        ShuffleLines();
    }

    void ShuffleLines()
    {
        // Перемешиваем список
        for (int i = 0; i < lines.Count; i++)
        {
            int rnd = Random.Range(i, lines.Count);
            (lines[i], lines[rnd]) = (lines[rnd], lines[i]);
        }

        // Расставляем по сохранённым позициям
        ApplyPositions();
    }

    void ApplyPositions()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            lines[i].GetComponent<RectTransform>().anchoredPosition = originalPositions[i];
        }
    }

    public void OnLineDropped(TroparLine dragged, TroparLine target)
    {
        if (dragged == null || target == null || dragged == target)
        {
            ApplyPositions();
            return;
        }

        int draggedIndex = lines.IndexOf(dragged);
        int targetIndex = lines.IndexOf(target);

        if (draggedIndex < 0 || targetIndex < 0) return;

        // Меняем местами в списке
        (lines[draggedIndex], lines[targetIndex]) = (lines[targetIndex], lines[draggedIndex]);

        ApplyPositions();
        CheckOrder();
    }

    void CheckOrder()
    {
        bool correct = true;
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].lineText != correctOrder[i])
            {
                correct = false;
                break;
            }
        }

        if (correct)
        {
            Debug.Log("Тропарь в правильном порядке!");
            var container = FindObjectOfType<MiniGameContainer>();
            if (container != null)
                container.MiniGameFinished();
        }
    }
}
