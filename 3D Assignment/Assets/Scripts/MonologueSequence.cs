using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MonologueSequence : MonoBehaviour
{
    [SerializeField] private List<string> lines;
    [SerializeField] private bool cycle = true;
    private int currentLine;

    public void ShowNextLine()
    {
        if (currentLine >= lines.Count)
        {
            if (cycle) { currentLine = 0; } else { return; }
        }
        MonologueManager.Instance.SetText(lines[currentLine]);
        currentLine++;
    }
}
