using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class WordInsertMiniGame : MonoBehaviour
{
    [Header("Слова, которые нужно вставить (в правильном порядке)")]
    public List<string> correctWords = new List<string>();

    [Header("Места, куда вставлять слова")]
    public List<WordSlot> slots = new List<WordSlot>();

    [Header("Префаб слова (кнопка/текст внизу)")]
    public GameObject wordPrefab;

    [Header("Родитель для слов внизу экрана")]
    public Transform wordsContainer;

    private int correctCount = 0;

    void Start()
    {
        SpawnWords();
    }

    void SpawnWords()
    {
        // Перемешиваем слова
        List<string> shuffled = new List<string>(correctWords);
        for (int i = 0; i < shuffled.Count; i++)
        {
            string temp = shuffled[i];
            int randomIndex = Random.Range(i, shuffled.Count);
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        // Создаём слова внизу
        foreach (string word in shuffled)
        {
            GameObject wordObj = Instantiate(wordPrefab, wordsContainer);
            wordObj.GetComponentInChildren<TMP_Text>().text = word;

            DraggableWord draggable = wordObj.GetComponent<DraggableWord>();
            if (draggable != null)
                draggable.word = word;
        }
    }

    public void OnWordDropped(string word, WordSlot slot)
    {
        int slotIndex = slots.IndexOf(slot);

        if (slotIndex >= 0 && slotIndex < correctWords.Count && word == correctWords[slotIndex])
        {
            // Правильно
            slot.SetWord(word);
            correctCount++;

            if (correctCount >= correctWords.Count)
            {
                Debug.Log("Все слова вставлены правильно!");
                MiniGameFinished();
            }
        }
        else
        {
            // Неправильно — слово само вернётся (это делает DraggableWord)
            Debug.Log("Неправильное слово");
        }
    }

    void MiniGameFinished()
    {
        MiniGameContainer container = FindObjectOfType<MiniGameContainer>();
        if (container != null)
            container.MiniGameFinished();
    }
}
