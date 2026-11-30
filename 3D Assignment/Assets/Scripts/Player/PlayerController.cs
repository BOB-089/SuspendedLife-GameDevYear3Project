using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
[RequireComponent(typeof(PlayerInput))]
#endif
public class PlayerController : MonoBehaviour
{
    [Header("Player")]
    [Tooltip("Move speed of the character in m/s")]
    [SerializeField] private float moveSpeed = 2.0f;
    [Tooltip("Sprint speed of the character in m/s")]
    [SerializeField] private float sprintSpeed = 5.335f;
    [Tooltip("Decides how low the move and sprint speed can be set due to effects, eg damage slow")]
    [SerializeField, Range(0f, 1f)] private float minSpeedMultiplier = 0.25f;
    [Tooltip("How fast the character turns to face movement direction")]
    [Range(0.0f, 0.3f)]
    [SerializeField] private float rotationSmoothTime = 0.12f;
    [Tooltip("Acceleration and deceleration")]
    [SerializeField] private float speedChangeRate = 10.0f;

    [SerializeField] private AudioClip landingAudioClip;
    [SerializeField] private AudioClip[] footstepAudioClips;
    [Range(0, 1)]
    [SerializeField] private float footstepAudioVolume = 0.5f;

    [Header("Jump")]
    [Tooltip("Should the player be able to jump")]
    [SerializeField] private bool canJump = false;
    [Tooltip("The height the player can jump")]
    [SerializeField] private float jumpHeight = 1.2f;
    [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
    [SerializeField] private float gravity = -15.0f;
    [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
    [SerializeField] private float jumpTimeout = 0.50f;
    [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
    [SerializeField] private float fallTimeout = 0.15f;

    [Header("Player Grounded")]
    [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
    [SerializeField] private bool grounded = true;
    [Tooltip("Useful for rough ground")]
    [SerializeField] private float groundedOffset = -0.14f;
    [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
    [SerializeField] private float groundedRadius = 0.28f;
    [Tooltip("What layers the character uses as ground")]
    [SerializeField] private LayerMask groundLayers;

    [Header("Crouch")]
    [Tooltip("Should the player be able to crouch")]
    [SerializeField] private bool canCrouch = true;
    [SerializeField] private float crouchForwardOffset = 0.2f;
    private float currentCenterZ = 0f;
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float standingHeight = 2f;
    private float currentHeight;
    [Tooltip("How fast the player crouches and uncrouches")]
    [SerializeField] private float crouchSpeed = 10f;
    [HideInInspector] public bool crouching;

    [Header("Cinemachine")]
    [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
    [SerializeField] private GameObject cinemachineCameraTarget;
    [Tooltip("Free look limit")]
    [SerializeField] private float freeLookLimit = 100f;
    [SerializeField] private float freeLookCatchupSpeed = 100f;
    [Tooltip("How far in degrees can you move the camera up")]
    [SerializeField] private float pitchTopClamp = 70.0f;
    [Tooltip("How far in degrees can you move the camera down")]
    [SerializeField] private float pitchBottomClamp = -30.0f;
    [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
    [SerializeField] private float cameraAngleOverride = 0.0f;
    [Tooltip("For locking the camera position on all axis")]
    [SerializeField] private bool lockCameraPosition = false;

    // cinemachine
    private float cinemachineTargetYaw;
    private float cinemachineTargetPitch;

    // player
    private float speed;
    private float baseMoveSpeed;
    private float baseSprintSpeed;
    private float animationBlend;
    private float targetRotation = 0.0f;
    private float rotationVelocity;
    private float verticalVelocity;
    private float terminalVelocity = 53.0f;

    // timeout deltatime
    private float jumpTimeoutDelta;
    private float fallTimeoutDelta;

    // animation IDs
    private int animIDSpeed;
    private int animIDGrounded;
    private int animIDJump;
    private int animIDFreeFall;
    private int animIDMotionSpeed;

#if ENABLE_INPUT_SYSTEM
    private PlayerInput playerInput;
#endif
    private Animator animator;
    private CharacterController controller;
    private PlayerInputManager input;
    private GameObject mainCamera;

    private const float threshold = 0.01f;

    private bool hasAnimator;

    private bool IsCurrentDeviceMouse
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return playerInput.currentControlScheme == "KeyboardMouse";
#else
				return false;
#endif
        }
    }


    private void Awake()
    {
        if (mainCamera == null) {  mainCamera = GameObject.FindGameObjectWithTag("MainCamera"); }
    }

    private void Start()
    {
        cinemachineTargetYaw = cinemachineCameraTarget.transform.rotation.eulerAngles.y;
        animator = PlayerManager.Instance.Animator;
        hasAnimator = animator != null;
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputManager>();
#if ENABLE_INPUT_SYSTEM
        playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif
        AssignAnimationIDs();
        jumpTimeoutDelta = jumpTimeout;
        fallTimeoutDelta = fallTimeout;
        currentHeight = standingHeight;
        baseMoveSpeed = moveSpeed;
        baseSprintSpeed = sprintSpeed;
    }

    private void Update()
    {
        GroundedCheck();
        Crouch();
        JumpAndGravity();
        Move();
    }

    private void LateUpdate()
    {
        CameraRotation();
        BodyRotationClamp();
    }

    private void AssignAnimationIDs()
    {
        animIDSpeed = Animator.StringToHash("Speed");
        animIDGrounded = Animator.StringToHash("Grounded");
        animIDJump = Animator.StringToHash("Jump");
        animIDFreeFall = Animator.StringToHash("FreeFall");
        animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    }

    private void GroundedCheck()
    {
        // set sphere position, with offset
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
        grounded = Physics.CheckSphere(spherePosition, groundedRadius, groundLayers, QueryTriggerInteraction.Ignore);
        // update animator if using character
        if (hasAnimator)
        {
            animator.SetBool(animIDGrounded, grounded);
        }
    }

    private void CameraRotation()
    {
        // if there is an input and camera position is not fixed
        if (input.look.sqrMagnitude >= threshold && !lockCameraPosition)
        {
            //Don't multiply mouse input by Time.deltaTime;
            float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;
            cinemachineTargetYaw += input.look.x * deltaTimeMultiplier;
            cinemachineTargetPitch += input.look.y * deltaTimeMultiplier;
        }

        if (crouching)
        {
            cinemachineTargetYaw = Mathf.Clamp(cinemachineTargetYaw, transform.eulerAngles.y - freeLookLimit, transform.eulerAngles.y + freeLookLimit);
        }
        else
        {
            // clamp our rotations so our values are limited 360 degrees
            cinemachineTargetYaw = ClampAngle( cinemachineTargetYaw, float.MinValue, float.MaxValue);
        }
        cinemachineTargetPitch = ClampAngle(cinemachineTargetPitch, pitchBottomClamp, pitchTopClamp);
        // Cinemachine will follow this target
        cinemachineCameraTarget.transform.rotation = Quaternion.Euler(cinemachineTargetPitch + cameraAngleOverride, cinemachineTargetYaw, 0.0f);
    }

    public void ApplySpeedReduction(float currentSpeedReduction)
    {
        moveSpeed = Mathf.Max(baseMoveSpeed * minSpeedMultiplier, baseMoveSpeed - currentSpeedReduction);
        sprintSpeed = Mathf.Max(baseSprintSpeed * minSpeedMultiplier, baseSprintSpeed - currentSpeedReduction);
    }

    private void Move()
    {
        if (crouching) { return; }
        // set target speed based on move speed, sprint speed and if sprint is pressed
        float targetSpeed = input.sprint ? sprintSpeed : moveSpeed;
        // a simplistic acceleration and deceleration designed to be easy to remove, replace, or iterate upon
        // note: Vector2's == operator uses approximation so is not floating point error prone, and is cheaper than magnitude
        // if there is no input, set the target speed to 0
        if (input.move == Vector2.zero) targetSpeed = 0.0f;
        // a reference to the players current horizontal velocity
        float currentHorizontalSpeed = new Vector3(controller.velocity.x, 0.0f, controller.velocity.z).magnitude;
        float speedOffset = 0.1f;
        float inputMagnitude = input.analogMovement ? input.move.magnitude : 1f;
        // accelerate or decelerate to target speed
        if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
        {
            // creates curved result rather than a linear one giving a more organic speed change
            // note T in Lerp is clamped, so we don't need to clamp our speed
            speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * speedChangeRate);
            // round speed to 3 decimal places
            speed = Mathf.Round(speed * 1000f) / 1000f;
        }
        else { speed = targetSpeed; }
        animationBlend = Mathf.Lerp(animationBlend, targetSpeed, Time.deltaTime * speedChangeRate);
        if (animationBlend < 0.01f) animationBlend = 0f;
        // normalise input direction
        Vector3 inputDirection = new Vector3(input.move.x, 0.0f, input.move.y).normalized;
        // note: Vector2's != operator uses approximation so is not floating point error prone, and is cheaper than magnitude
        // if there is a move input rotate player when the player is moving
        if (input.move != Vector2.zero)
        {
            targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + mainCamera.transform.eulerAngles.y;
            // If moving backwards face opposite of movement.
            float visualRotation = targetRotation;
            if (input.move.y < 0f) { visualRotation += 180f; }
            // Prevent large turns from rotating behind the player
            float angleDifference = Mathf.DeltaAngle(transform.eulerAngles.y, visualRotation);
            if (Mathf.Abs(angleDifference) > 100f) { visualRotation = cinemachineTargetYaw; }
            // rotate to face input direction relative to camera position
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, visualRotation, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
        }
        Vector3 targetDirection = Quaternion.Euler(0.0f, targetRotation, 0.0f) * Vector3.forward;
        // move the player
        controller.Move(targetDirection.normalized * (speed * Time.deltaTime) + new Vector3(0.0f, verticalVelocity, 0.0f) * Time.deltaTime);
        // update animator if using character
        if (hasAnimator)
        {
            animator.SetFloat(animIDSpeed, animationBlend);
            animator.SetFloat(animIDMotionSpeed, inputMagnitude);
        }
    }

    private void BodyRotationClamp()
    {
        float yawDifference = Mathf.DeltaAngle(transform.eulerAngles.y, cinemachineTargetYaw);
        if (Mathf.Abs(yawDifference) > freeLookLimit)
        {
            float excessYaw = Mathf.Abs(yawDifference) - freeLookLimit;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, cinemachineTargetYaw, 0f), excessYaw * freeLookCatchupSpeed * Time.deltaTime);
        }
    }

    private void JumpAndGravity()
    {
        if (grounded)
        {
            // reset the fall timeout timer
            fallTimeoutDelta = fallTimeout;
            // update animator if using character
            if (hasAnimator)
            {
                animator.SetBool(animIDJump, false);
                animator.SetBool(animIDFreeFall, false);
            }
            // stop our velocity dropping infinitely when grounded
            if (verticalVelocity < 0.0f) {  verticalVelocity = -2f; }
            // Jump
            if (canJump &&  input.jump && jumpTimeoutDelta <= 0.0f)
            {
                // the square root of H * -2 * G = how much velocity needed to reach desired height
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                // update animator if using character
                if (hasAnimator) { animator.SetBool(animIDJump, true); }
            }
            // jump timeout
            if (jumpTimeoutDelta >= 0.0f) { jumpTimeoutDelta -= Time.deltaTime; }
        }
        else
        {
            // reset the jump timeout timer
            jumpTimeoutDelta = jumpTimeout;
            // fall timeout
            if (fallTimeoutDelta >= 0.0f)
            {
                fallTimeoutDelta -= Time.deltaTime;
            }
            else
            {
                // update animator if using character
                if (hasAnimator) { animator.SetBool(animIDFreeFall, true); }
            }
            // if we are not grounded, do not jump
            input.jump = false;
        }
        // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
        if (verticalVelocity < terminalVelocity) { verticalVelocity += gravity * Time.deltaTime; }
    }

    private void Crouch()
    {
        if (!canCrouch) return;
        crouching = input.crouch;
        if (hasAnimator) { animator.SetBool("Crouching", crouching); }
        float targetHeight = crouching ? crouchHeight : standingHeight;
        float targetCenterZ = crouching ? crouchForwardOffset : 0f;
        currentHeight = Mathf.Lerp(currentHeight, targetHeight, crouchSpeed * Time.deltaTime);
        currentCenterZ = Mathf.Lerp(currentCenterZ,  targetCenterZ, crouchSpeed * Time.deltaTime);
        controller.height = currentHeight;
        controller.center = new Vector3(controller.center.x, currentHeight * 0.5f,  currentCenterZ);
    }

    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    private void OnDrawGizmosSelected()
    {
        Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
        Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

        if (grounded) Gizmos.color = transparentGreen;
        else Gizmos.color = transparentRed;

        // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
        Gizmos.DrawSphere(new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z), groundedRadius);
    }

    public void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            if (footstepAudioClips.Length > 0)
            {
                var index = Random.Range(0, footstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(footstepAudioClips[index], transform.TransformPoint(controller.center), footstepAudioVolume);
            }
        }
    }

    public void OnLand(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.3f)
        {
            AudioSource.PlayClipAtPoint(landingAudioClip, transform.TransformPoint(controller.center), footstepAudioVolume);
        }
    }

    public void SetCameraRotation(Quaternion cameraRotation)
    {
        cinemachineTargetYaw = cameraRotation.eulerAngles.y;
        cinemachineTargetPitch = cameraRotation.eulerAngles.x;
        cinemachineCameraTarget.transform.rotation = Quaternion.Euler(cinemachineTargetPitch + cameraAngleOverride,  cinemachineTargetYaw, 0.0f);
    }
}