using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }
    [HideInInspector] public HeldItemManager HeldItemManager { get; private set; }
    [HideInInspector] public PlayerInteract PlayerInteract { get; private set; }
    [HideInInspector] public Animator Animator { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        HeldItemManager = GetComponent<HeldItemManager>();
        PlayerInteract = GetComponent<PlayerInteract>();
        Animator = GetComponentInChildren<Animator>();
    }
}