using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEditor.Rendering.MaterialUpgrader;

public class MonologueManager : MonoBehaviour
{
    public static MonologueManager Instance { get; private set; }
    public TMP_Text monologueText;

    [SerializeField] private float defaultDuration = 5f;
    private Coroutine clearTextCoroutine;

    private void Awake()
    {
        Instance = this;
    }

    public void SetText(string text)
    {
        if (clearTextCoroutine != null) { StopCoroutine(clearTextCoroutine); }
        monologueText.text = text;
        clearTextCoroutine = StartCoroutine(ClearAfterDelay(defaultDuration));
    }

    public void SetText(string text, float duration)
    {
        StopCoroutine(clearTextCoroutine);
        monologueText.text = text;
        clearTextCoroutine = StartCoroutine(ClearAfterDelay(duration));
    }

    private System.Collections.IEnumerator ClearAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        monologueText.text = "";
    }
}
