using UnityEngine;
using TMPro;

public class WordSlot : MonoBehaviour
{
    public TMP_Text slotText; // Текст внутри слота (изначально пустой или "____")

    [HideInInspector]
    public bool isFilled = false;

    public void SetWord(string word)
    {
        if (slotText != null)
            slotText.text = word;

        isFilled = true;
    }

    public void Clear()
    {
        if (slotText != null)
            slotText.text = "____"; // или пустою строку

        isFilled = false;
    }
}
