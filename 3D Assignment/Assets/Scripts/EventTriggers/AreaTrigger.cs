using UnityEngine;
using UnityEngine.Events;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private UnityEvent onTriggered;
    [SerializeField] private bool hasTriggered;
    [SerializeField] private bool requiresFocus;
    [SerializeField] private Transform focusTarget;
    [SerializeField, Range(-1f, 1f)] private float focusThreshold = 0.8f;

    private void OnTriggerStay(Collider other)
    {
        if (hasTriggered || !other.CompareTag("Player")) { return; }
        if (requiresFocus && !IsFocused()) { return; }
        hasTriggered = true;
        onTriggered.Invoke();
    }

    private bool IsFocused()
    {
        if (focusTarget == null) return false;
        Transform cameraTransform = Camera.main.transform;
        Vector3 directionToTarget = (focusTarget.position - cameraTransform.position).normalized;
        float focusAmount = Vector3.Dot(cameraTransform.forward, directionToTarget);
        return focusAmount >= focusThreshold;
    }
}
