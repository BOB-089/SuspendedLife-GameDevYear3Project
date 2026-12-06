using UnityEngine;

public class MirrorCameraController : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform mirror;
    private Camera mirrorCamera;

    void Awake()
    {
        mirrorCamera = GetComponent<Camera>();
    }

    void Update()
    {
        float width = mirror.lossyScale.x;
        float height = mirror.lossyScale.y;
        mirrorCamera.aspect = width / height;
    }

    void LateUpdate()
    {
        Vector3 viewToMirror = (mirror.position - playerCamera.position).normalized;
        Vector3 reflectedViewDir = Vector3.Reflect(viewToMirror, mirror.forward);
        Vector3 reflectedRightAxis = Vector3.Cross(mirror.up, reflectedViewDir).normalized;
        Vector3 reflectedUpAxis = Vector3.Cross(reflectedViewDir, reflectedRightAxis).normalized;

        transform.rotation = Quaternion.LookRotation(reflectedViewDir, reflectedUpAxis);
    }
}
