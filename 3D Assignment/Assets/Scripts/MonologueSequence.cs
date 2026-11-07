using System.Collections.Generic;
using UnityEngine;

public class MonologueSequence : MonoBehaviour
{
    [SerializeField] private List<string> lines;
    private int currentLine;

    public void ShowNextLine()
    {
        if (currentLine >= lines.Count) { currentLine = 0; }
        MonologueManager.Instance.SetText(lines[currentLine]);
        currentLine++;
    }
}