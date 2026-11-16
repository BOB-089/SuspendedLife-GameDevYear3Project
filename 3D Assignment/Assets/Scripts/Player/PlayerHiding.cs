using UnityEngine;

public class PlayerHiding : MonoBehaviour
{
    private PlayerController playerController;

    [HideInInspector] public bool inHidingSpot;
    [HideInInspector] public bool hiding;

    void Start()
    {
        playerController = PlayerManager.Instance.PlayerController;
    }

    void Update()
    {
        hiding = playerController.crouching || inHidingSpot;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HidingSpot")) { inHidingSpot = true; }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("HidingSpot")) { inHidingSpot = false; }
    }
}