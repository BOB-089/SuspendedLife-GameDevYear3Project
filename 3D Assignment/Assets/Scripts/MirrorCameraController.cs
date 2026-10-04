using UnityEngine;

public class MirrorBounce : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform mirror;

    void LateUpdate()
    {
        Vector3 incoming = (mirror.position - playerCamera.position).normalized;
        Vector3 outgoing = Vector3.Reflect(incoming, mirror.forward);

        Vector3 right = Vector3.Cross(mirror.up, outgoing).normalized;
        Vector3 up = Vector3.Cross(outgoing, right).normalized;

        transform.rotation = Quaternion.LookRotation(outgoing, up);
    }
}