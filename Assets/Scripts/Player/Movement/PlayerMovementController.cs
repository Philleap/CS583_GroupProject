using StarterAssets;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/* Note: animations are called via the controller for both the character and capsule using animator null checks
 */

namespace Omission.Player
{
    /// <summary>
    /// Controls third-person locomotion, camera tracking, jumping and movement audio.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(StarterAssetsInputs))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class PlayerMovementController : MonoBehaviour
    {
        private const float _threshold = 0.01f;

        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;

        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        public AudioClip LandingAudioClip;

        public AudioClip[] FootstepAudioClips;

        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Space(10)]
        [Tooltip("The height the player can jump")]
        public float JumpHeight = 1.2f;

        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Space(10)]
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        public float JumpTimeout = 0.50f;

        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        public float FallTimeout = 0.15f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
        public bool Grounded = true;

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public GameObject CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        // cinemachine
        private float _cinemachineTargetYaw;

        private float _cinemachineTargetPitch;

        // player
        private float _speed;

        private float _animationBlend;

        private float _targetRotation = 0.0f;

        private float _rotationVelocity;

        private float _verticalVelocity;

        private float _terminalVelocity = -53.0f;

        // timeout deltatime
        private float _jumpTimeoutDelta;

        private float _fallTimeoutDelta;

        // animation IDs
        private int _animIDSpeed;

        private int _animIDGrounded;

        private int _animIDJump;

        private int _animIDFreeFall;

        private int _animIDMotionSpeed;

#if ENABLE_INPUT_SYSTEM
        private PlayerInput _playerInput;
#endif

        private Animator _animator;

        private CharacterController _controller;

        private StarterAssetsInputs _input;

        private GameObject _mainCamera;

        private bool _hasAnimator;

        /// <summary>
        /// Whether the character should face the camera's horizontal
        /// direction independently of movement input.
        /// </summary>
        public bool IsAiming { get; set; }

        /// <summary>
        /// Current vertical camera angle in degrees.
        /// </summary>
        public float CameraPitch =>
            _cinemachineTargetPitch + CameraAngleOverride;

        /// <summary>
        /// Indicates whether the active input control scheme is KeyboardMouse.
        /// </summary>
        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
				return false;
#endif
            }
        }

        /// <summary>
        /// Resolves the main camera reference if it has not been assigned.
        /// </summary>
        private void Awake()
        {
            // get a reference to our main camera
            if (_mainCamera == null)
            {
                _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            }
        }

        /// <summary>
        /// Completes initialization after Awake and OnEnable.
        /// </summary>
        private void Start()
        {

            
            _hasAnimator = TryGetComponent(out _animator);
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM
            _playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif

            if (CinemachineCameraTarget == null ||
                _mainCamera == null ||
                _controller == null ||
                _input == null)
            {
                Debug.LogError("PlayerMovementController is missing required references.", this);
                enabled = false;
                return;
            }

#if ENABLE_INPUT_SYSTEM
            if (_playerInput == null)
            {
                Debug.LogError("PlayerMovementController requires PlayerInput.", this);
                enabled = false;
                return;
            }
#endif

            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;

            AssignAnimationIDs();

            // reset our timeouts on start
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
        }

        /// <summary>
        /// Updates jumping, gravity, grounded state and movement.
        /// </summary>
        private void Update()
        {
            _hasAnimator = TryGetComponent(out _animator);

            JumpAndGravity();
            GroundedCheck();
            Move();
        }

        /// <summary>
        /// Updates camera or aiming transforms after regular frame updates.
        /// </summary>
        private void LateUpdate()
        {
            CameraRotation();

            if (IsAiming)
            {
                RotateTowardsAimDirection();

                // Preserve the camera target's world-space orientation
                // after rotating its parent.
                CinemachineCameraTarget.transform.rotation =
                    Quaternion.Euler(
                        _cinemachineTargetPitch + CameraAngleOverride,
                        _cinemachineTargetYaw,
                        0f
                    );
            }
        }

        /// <summary>
        /// Draws the ground-check sphere when the player is selected.
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            if (Grounded) Gizmos.color = transparentGreen;
            else Gizmos.color = transparentRed;

            // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
            Gizmos.DrawSphere(
                new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z),
                GroundedRadius);
        }

        /// <summary>
        /// Plays a randomly selected valid footstep clip for an eligible animation event.
        /// </summary>
        /// <param name="animationEvent">Animation event supplying the clip blend weight.</param>
        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (!isActiveAndEnabled ||
                animationEvent.animatorClipInfo.weight <= 0.5f ||
                _controller == null ||
                FootstepAudioClips == null ||
                FootstepAudioClips.Length == 0)
            {
                return;
            }

            int index = Random.Range(0, FootstepAudioClips.Length);
            AudioClip clip = FootstepAudioClips[index];

            if (clip == null)
            {
                return;
            }

            AudioSource.PlayClipAtPoint(
                clip,
                transform.TransformPoint(_controller.center),
                FootstepAudioVolume
            );
        }

        /// <summary>
        /// Plays the assigned landing clip for an eligible animation event.
        /// </summary>
        /// <param name="animationEvent">Animation event supplying the clip blend weight.</param>
        private void OnLand(AnimationEvent animationEvent)
        {
            if (!isActiveAndEnabled ||
                animationEvent.animatorClipInfo.weight <= 0.5f ||
                _controller == null ||
                LandingAudioClip == null)
            {
                return;
            }

            AudioSource.PlayClipAtPoint(
                LandingAudioClip,
                transform.TransformPoint(_controller.center),
                FootstepAudioVolume
            );
        }

        /// <summary>
        /// Aligns the character with the horizontal aiming direction
        /// without affecting camera pitch or movement direction.
        /// </summary>
        private void RotateTowardsAimDirection()
        {
            transform.rotation = Quaternion.Euler(
                0f,
                _cinemachineTargetYaw,
                0f
            );

            _rotationVelocity = 0f;
        }

        /// <summary>
        /// Caches Animator parameter hashes used by locomotion.
        /// </summary>
        private void AssignAnimationIDs()
        {
            _animIDSpeed = Animator.StringToHash("Speed");
            _animIDGrounded = Animator.StringToHash("Grounded");
            _animIDJump = Animator.StringToHash("Jump");
            _animIDFreeFall = Animator.StringToHash("FreeFall");
            _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        }

        /// <summary>
        /// Checks the configured ground sphere and updates the grounded animation parameter.
        /// </summary>
        private void GroundedCheck()
        {
            // set sphere position, with offset
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetBool(_animIDGrounded, Grounded);
            }
        }

        /// <summary>
        /// Applies look input and pitch limits to the camera tracking target.
        /// </summary>
        private void CameraRotation()
        {
            // if there is an input and camera position is not fixed
            if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                //Don't multiply mouse input by Time.deltaTime;
                float deltaTimeMultiplier = _input.lookFromTouch ? Time.deltaTime : 1.0f;

                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
            }

            // clamp our rotations so our values are limited 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine will follow this target
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        /// <summary>
        /// Calculates camera-relative movement, speed blending and character rotation.
        /// </summary>
        private void Move()
        {
            // set target speed based on move speed, sprint speed and if sprint is pressed
            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;

            // a simplistic acceleration and deceleration designed to be easy to remove, replace, or iterate upon

            // note: Vector2's == operator uses approximation so is not floating point error prone, and is cheaper than magnitude
            // if there is no input, set the target speed to 0
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            // a reference to the players current horizontal velocity
            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

            float speedOffset = 0.1f;
            float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

            // accelerate or decelerate to target speed
            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                // creates curved result rather than a linear one giving a more organic speed change
                // note T in Lerp is clamped, so we don't need to clamp our speed
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);

                // round speed to 3 decimal places
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
            if (_animationBlend < 0.01f) _animationBlend = 0f;

            // normalise input direction
            Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

            // Calculate movement direction independently of character facing.
            if (_input.move != Vector2.zero)
            {
                float movementYaw = IsAiming
                    ? _cinemachineTargetYaw
                    : _mainCamera.transform.eulerAngles.y;

                _targetRotation =
                    Mathf.Atan2(inputDirection.x, inputDirection.z) *
                    Mathf.Rad2Deg + movementYaw;

                // Normal locomotion faces the movement direction.
                if (!IsAiming)
                {
                    float rotation = Mathf.SmoothDampAngle(
                        transform.eulerAngles.y,
                        _targetRotation,
                        ref _rotationVelocity,
                        RotationSmoothTime
                    );

                    transform.rotation = Quaternion.Euler(
                        0f,
                        rotation,
                        0f
                    );
                }
            }

            Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;

            // move the player
            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) +
                             new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetFloat(_animIDSpeed, _animationBlend);
                _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
            }
        }

        /// <summary>
        /// Updates vertical velocity, jump and fall timers, and animation state.
        /// </summary>
        private void JumpAndGravity()
        {
            if (Grounded)
            {
                // reset the fall timeout timer
                _fallTimeoutDelta = FallTimeout;

                // update animator if using character
                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDJump, false);
                    _animator.SetBool(_animIDFreeFall, false);
                }

                // stop our velocity dropping infinitely when grounded
                if (_verticalVelocity < 0.0f)
                {
                    _verticalVelocity = -2f;
                }

                // Jump
                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    // the square root of H * -2 * G = how much velocity needed to reach desired height
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

                    // update animator if using character
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDJump, true);
                    }
                }

                // jump timeout
                if (_jumpTimeoutDelta >= 0.0f)
                {
                    _jumpTimeoutDelta -= Time.deltaTime;
                }
            }
            else
            {
                // reset the jump timeout timer
                _jumpTimeoutDelta = JumpTimeout;

                // fall timeout
                if (_fallTimeoutDelta >= 0.0f)
                {
                    _fallTimeoutDelta -= Time.deltaTime;
                }
                else
                {
                    // update animator if using character
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDFreeFall, true);
                    }
                }

                // if we are not grounded, do not jump
                _input.jump = false;
            }

            // apply gravity over time if above terminal (multiply by delta time twice to linearly speed up over time)
            if (_verticalVelocity > _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        /// <summary>
        /// Wraps angles outside a full revolution and clamps the result to the supplied limits.
        /// </summary>
        /// <param name="lfAngle">Angle to normalize.</param>
        /// <param name="lfMin">Minimum allowed angle.</param>
        /// <param name="lfMax">Maximum allowed angle.</param>
        /// <returns>The normalized and clamped angle.</returns>
        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }
    }
}