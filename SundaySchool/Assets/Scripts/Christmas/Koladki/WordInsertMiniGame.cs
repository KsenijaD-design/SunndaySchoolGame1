using System.Collections.Generic;
using UnityEngine;

public class WordInsertMiniGame : MonoBehaviour
{
    [Header("Правильные слова по порядку пропусков")]
    public List<string> correctWords = new List<string>();

    [Header("Слоты в тексте")]
    public List<WordSlot> slots = new List<WordSlot>();

    private int filledCount = 0;

    public void TryPlaceWord(string word, WordSlot slot)
    {
        int index = slots.IndexOf(slot);
        if (index < 0 || index >= correctWords.Count) return;

        if (!slot.IsFilled && word == correctWords[index])
        {
            slot.Fill(word);
            filledCount++;

            if (filledCount >= slots.Count)
            {
                Debug.Log("Все слова вставлены правильно");
                var container = FindObjectOfType<MiniGameContainer>();
                if (container != null)
                    container.MiniGameFinished();
            }
        }
    }
}
