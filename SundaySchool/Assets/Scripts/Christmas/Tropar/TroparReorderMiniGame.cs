using System.Collections.Generic;
using UnityEngine;

public class TroparReorderMiniGame : MonoBehaviour
{
    [Header("Правильный порядок строчек")]
    public List<string> correctOrder = new List<string>();

    [Header("Все строчки (панели)")]
    public List<TroparLine> lines = new List<TroparLine>();

    private List<Vector2> savedPositions = new List<Vector2>();

    void Start()
    {
        savedPositions.Clear();
        foreach (var line in lines)
        {
            savedPositions.Add(line.GetComponent<RectTransform>().anchoredPosition);
        }
        Shuffle();
    }

    void Shuffle()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            int rnd = Random.Range(i, lines.Count);
            (lines[i], lines[rnd]) = (lines[rnd], lines[i]);
        }
        ApplyPositions();
    }

    public void ApplyPositions()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            var rt = lines[i].GetComponent<RectTransform>();
            rt.anchoredPosition = savedPositions[i];
            lines[i].transform.SetSiblingIndex(i);
        }
    }

    public void OnLineDropped(TroparLine dragged, TroparLine target)
    {
        if (dragged == null || target == null || dragged == target)
        {
            ApplyPositions();
            return;
        }

        int from = lines.IndexOf(dragged);
        int to = lines.IndexOf(target);

        if (from >= 0 && to >= 0)
        {
            (lines[from], lines[to]) = (lines[to], lines[from]);
        }

        ApplyPositions();
        CheckOrder();
    }

    void CheckOrder()
    {
        for (int i = 0; i < lines.Count && i < correctOrder.Count; i++)
        {
            if (lines[i].lineText != correctOrder[i])
                return;
        }

        Debug.Log("Тропарь собран правильно!");
        var container = FindObjectOfType<MiniGameContainer>();
        if (container != null)
            container.MiniGameFinished();
    }
}
