using UnityEngine;
using TMPro;

public class DialogLines : MonoBehaviour
{
    [SerializeField] string[] timelineTextLines;
    [SerializeField] TMP_Text dialogueText;

    public int currentLine;

    public void NextDialogue()
    {
        currentLine++;
        dialogueText.text = timelineTextLines[currentLine];
    }
}
