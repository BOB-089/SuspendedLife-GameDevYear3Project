using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class DemonManager : DamageableCharacter
{
    [HideInInspector] public DemonMovement Movement { get; private set; }
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private float heartBeatVolume = 10f;

    private void Awake()
    {
        Movement = GetComponent<DemonMovement>();
    }

    private void OnEnable()
    {
        mixer.SetFloat("HeartBeatVolume", heartBeatVolume);
    }

    protected override void UpdateMovementSpeed()
    {
        Movement.ApplySpeedMultiplier(speedMultiplier);
    }

    public void Despawn()
    {
        mixer.SetFloat("HeartBeatVolume", 5f);
        gameObject.SetActive(false); // TODO add effects and sounds
    }
}
