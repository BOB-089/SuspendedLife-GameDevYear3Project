using UnityEngine;
using UnityEngine.Events;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent onTriggered;
    [SerializeField] private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered || !other.CompareTag("Player")) { return; }
        hasTriggered = true;
        onTriggered.Invoke();
    }
}