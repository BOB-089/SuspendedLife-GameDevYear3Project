using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Holdable : MonoBehaviour
{
    [SerializeField] public Transform attachPoint;
    [SerializeField] public bool isHoldable = true;
    [HideInInspector] public Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void Use()
    {
        Debug.Log($"{name} used");
    }
}
