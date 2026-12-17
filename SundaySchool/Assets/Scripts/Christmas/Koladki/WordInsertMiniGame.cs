using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
        PrepareSlots();
        SpawnWords();
    }

    void PrepareSlots()
    {
        foreach (var slot in slots)
        {
            if (slot == null) continue;

            // Очищаем текст слота
            if (slot.slotText != null)
                slot.slotText.text = "";

            // Делаем фон слота прозрачным
            Image img = slot.GetComponent<Image>();
            if (img != null)
            {
                Color c = img.color;
                c.a = 0f;
                img.color = c;
            }
        }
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

            // Убираем белый прямоугольник (фон)
            Image wordImage = wordObj.GetComponent<Image>();
            if (wordImage != null)
            {
                Color c = wordImage.color;
                c.a = 0f; // прозрачный фон
                wordImage.color = c;
            }

            TMP_Text text = wordObj.GetComponentInChildren<TMP_Text>();
            if (text != null)
                text.text = word;

            DraggableWord draggable = wordObj.GetComponent<DraggableWord>();
            if (draggable != null)
                draggable.word = word;
        }
    }

    /// <summary>
    /// Вызывается из DraggableWord. Возвращает true, если слово принято (правильное).
    /// </summary>
    public bool OnWordDropped(string word, WordSlot slot, GameObject wordObject)
    {
        if (slot == null || slot.isFilled)
            return false;

        int slotIndex = slots.IndexOf(slot);

        if (slotIndex >= 0 && slotIndex < correctWords.Count && word == correctWords[slotIndex])
        {
            // Правильно
            slot.SetWord(word);
            correctCount++;

            // Удаляем слово из пула доступных
            if (wordObject != null)
                Destroy(wordObject);

            if (correctCount >= correctWords.Count)
            {
                Debug.Log("Все слова вставлены правильно!");
                MiniGameFinished();
            }

            return true;
        }

        // Неправильно
        Debug.Log("Неправильное слово");
        return false;
    }

    void MiniGameFinished()
    {
        MiniGameContainer container = FindObjectOfType<MiniGameContainer>();
        if (container != null)
            container.MiniGameFinished();
    }
}
