using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class WordSlot : MonoBehaviour
{
    public TMP_Text slotText; // Текст внутри слота (изначально пустой или "____")

    public void SetWord(string word)
    {
        if (slotText != null)
            slotText.text = word;
    }
}
