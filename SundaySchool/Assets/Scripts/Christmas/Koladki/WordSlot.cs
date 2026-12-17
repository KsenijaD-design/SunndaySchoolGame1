using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WordSlot : MonoBehaviour
{
    public TMP_Text slotText;
    public bool IsFilled { get; private set; }

    public void Fill(string word)
    {
        IsFilled = true;
        if (slotText != null)
            slotText.text = word;
    }
}
