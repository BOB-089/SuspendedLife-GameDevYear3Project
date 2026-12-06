using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [Header("Input Values")]
    public Vector2 move;
    public Vector2 look;
    public bool jump;
    public bool sprint;
    public bool crouch;

    [Header("Settings")]
    public bool cursorLocked = true;
    public bool cursorInputForLook = true;
    public bool analogMovement = true;

    private void OnApplicationFocus(bool hasFocus)
    {
        SetCursorState(cursorLocked);
    }

    private void SetCursorState(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        if (cursorInputForLook) { look = value.Get<Vector2>(); }
    }

    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    public void OnSprint(InputValue value)
    {
        sprint = value.isPressed;
    }

    public void OnInteract()
    {
        PlayerManager.Instance.PlayerInteract.TryInteract();
    }

    public void OnDrop()
    {
        PlayerManager.Instance.HeldItemManager.DropItem();
    }

    public void OnChargeThrow()
    {
        PlayerManager.Instance.HeldItemManager.ChargeThrow();
    }

    public void OnThrow()
    {
        PlayerManager.Instance.HeldItemManager.StartThrowingItem();
    }

    public void OnUse()
    {
        PlayerManager.Instance.HeldItemManager.UseItem();
    }

    public void OnCrouch()
    {
        crouch = !crouch;
    }
}
