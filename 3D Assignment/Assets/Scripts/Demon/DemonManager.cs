using UnityEngine;

public class DemonManager : DamageableCharacter
{
    [HideInInspector] public DemonMovement Movement { get; private set; }

    private void Awake()
    {
        Movement = GetComponent<DemonMovement>();
    }

    protected override void UpdateMovementSpeed()
    {
        Movement.ApplySpeedReduction(currentSpeedReduction);
    }
}