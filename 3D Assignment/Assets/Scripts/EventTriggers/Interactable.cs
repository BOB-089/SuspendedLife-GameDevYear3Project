using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [SerializeField] private UnityEvent onInteracted;

    public void Interact()
    {
        onInteracted.Invoke();
    }
}