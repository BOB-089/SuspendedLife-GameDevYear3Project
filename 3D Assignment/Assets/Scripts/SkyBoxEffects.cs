using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SkyBoxEffects : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private float lookingAtSkyExposure = 10f;
    [SerializeField] private float normalExposure = 0f;
    [SerializeField] private float exposureSpeed = 3f;

    private Camera mainCamera;
    private int visibleMask;
    private ColorAdjustments color;
    private bool exposureMessagePlayed;

    private void Awake()
    {
        mainCamera = Camera.main;
        visibleMask = ~LayerMask.GetMask("Transparent");
        volume.profile.TryGet(out color);
    }

    private void Update()
    {
        HandleLookingAtSky();
    }

    private void HandleLookingAtSky()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        bool hitSomething = Physics.Raycast(ray, out RaycastHit hit, 1000f, visibleMask, QueryTriggerInteraction.Ignore);
        if (hitSomething && hit.collider.CompareTag("Window")) { hitSomething = false; }

        float exposureTarget = hitSomething ? normalExposure : lookingAtSkyExposure;
        color.postExposure.value = Mathf.Lerp(color.postExposure.value, exposureTarget, Time.deltaTime * exposureSpeed);

        if (!exposureMessagePlayed && color.postExposure.value >= 2f)
        {
            exposureMessagePlayed = true;
            MonologueManager.Instance.SetText("God it's bright...");
        }
    }
}
