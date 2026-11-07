using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEditor.Rendering.MaterialUpgrader;

public class MonologueManager : MonoBehaviour
{
    public static MonologueManager Instance { get; private set; }
    public TMP_Text monologueText;

    private void Awake()
    {
        Instance = this;
    }

    public void SetText(string text)
    {
        monologueText.text = text;
    }
}
