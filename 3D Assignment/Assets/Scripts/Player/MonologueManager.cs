using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEditor.Rendering.MaterialUpgrader;

public class MonologueManager : MonoBehaviour
{
    public TMP_Text monologueText;

    public void SetText(string text)
    {
        monologueText.text = text;
    }
}
