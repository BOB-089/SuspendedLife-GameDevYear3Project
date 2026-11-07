using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    private Transform player;
    private Holdable heldItem;
    private Camera mainCamera;
    private Vector3 offsetToCamera;

    private void Awake()
    {
        player = PlayerManager.Instance.transform;
        mainCamera = Camera.main;
        offsetToCamera = player.position - mainCamera.transform.position;
        Debug.Log(offsetToCamera);
    }
    public void StartCutscene()
    {
        PlayerManager.Instance.DisablePlayerControls();
        heldItem = PlayerManager.Instance.HeldItemManager.heldItem;
        PlayerManager.Instance.HeldItemManager.DropItem();
    }

    public void EndCutscene()
    {
        PlayerManager.Instance.EnablePlayerControls();
        PlayerManager.Instance.HeldItemManager.EquipItem(heldItem);
    }

    public void AlignPlayerToCamera()
    {
        player.position = mainCamera.transform.position + offsetToCamera;
        Vector3 lookDirection = mainCamera.transform.forward;
        lookDirection.y = 0f;
        player.rotation = Quaternion.LookRotation(lookDirection);
        PlayerManager.Instance.PlayerController.SetCameraRotation(mainCamera.transform.rotation);
    }
}