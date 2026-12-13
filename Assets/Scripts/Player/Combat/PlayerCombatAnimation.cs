using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Synchronizes upper-body combat animations with
    /// the player's equipment and aiming state.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(PlayerCombat))]
    [RequireComponent(typeof(PlayerMovementController))]
    public sealed class PlayerCombatAnimation : MonoBehaviour
    {
        [Header("Animation Configuration")]

        [SerializeField]
        private string combatLayerName = "Combat";

        [Tooltip("Smoothing time for vertical aiming animations.")]
        [SerializeField, Min(0f)]
        private float aimPitchDampTime = 0.08f;

        [Tooltip("Speed at which the combat layer blends in and out.")]
        [SerializeField, Min(0.1f)]
        private float layerBlendSpeed = 8f;
        
        [Header("Firing Animation")]

        [Tooltip("Animation clip used by the firing state.")]
        [SerializeField]
        private AnimationClip firingClip;

        [Tooltip("Time reserved for firing animation transitions.")]
        [SerializeField, Min(0f)]
        private float fireTransitionAllowance = 0.1f;

        private static readonly int AimPitchHash =
            Animator.StringToHash("AimPitch");

        private static readonly int IsAimingHash =
            Animator.StringToHash("IsAiming");
        
        private static readonly int FireHash =
            Animator.StringToHash("Fire");
        
        private static readonly int FireAnimationSpeedHash =
            Animator.StringToHash("FireAnimationSpeed");

        private Animator _animator;
        private PlayerCombat _combat;
        private Firearm _subscribedFirearm;
        private PlayerMovementController _movement;
        private PlayerHealth _health;

        private int _combatLayerIndex;
        private float _targetLayerWeight;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _combat = GetComponent<PlayerCombat>();
            _movement = GetComponent<PlayerMovementController>();
            _health = GetComponent<PlayerHealth>();

            _combatLayerIndex =
                _animator.GetLayerIndex(combatLayerName);

            if (_combatLayerIndex < 0)
            {
                Debug.LogError(
                    $"Animator layer '{combatLayerName}' not found.",
                    this
                );

                enabled = false;
            }
        }

        private void OnEnable()
        {
            _combat.WeaponChanged += HandleWeaponChanged;
            _combat.AimingChanged += HandleAimingChanged;

            if (_health != null)
            {
                _health.Died += HandleDeath;
            }

            SynchronizeState();
        }

        private void Start()
        {
            SynchronizeState();
        }

        private void Update()
        {
            UpdateLayerWeight();
            UpdateAimPitch();
        }

        private void OnDisable()
        {
            _combat.WeaponChanged -= HandleWeaponChanged;
            _combat.AimingChanged -= HandleAimingChanged;
            
            SubscribeToFirearm(null);

            if (_health != null)
            {
                _health.Died -= HandleDeath;
            }

            if (_combatLayerIndex >= 0)
            {
                _animator.SetLayerWeight(_combatLayerIndex, 0f);
                _animator.SetBool(IsAimingHash, false);
                _animator.SetFloat(AimPitchHash, 0f);
                _animator.ResetTrigger(FireHash);
            }
        }
        
        /// <summary>
        /// Updates event subscriptions when the equipped firearm changes.
        /// </summary>
        private void SubscribeToFirearm(Firearm firearm)
        {
            if (_subscribedFirearm != null)
            {
                _subscribedFirearm.Fired -= HandleFired;
            }

            _subscribedFirearm = firearm;

            if (_subscribedFirearm != null)
            {
                _subscribedFirearm.Fired += HandleFired;
            }
        }

        private void SynchronizeState()
        {
            HandleWeaponChanged(_combat.EquippedFirearm);
            HandleAimingChanged(_combat.IsAiming);

            _animator.SetLayerWeight(
                _combatLayerIndex,
                _targetLayerWeight
            );
        }

        private void HandleWeaponChanged(Firearm firearm)
        {
            SubscribeToFirearm(firearm);
            
            UpdateFireAnimationSpeed();

            _animator.ResetTrigger(FireHash);

            bool isDead = _health != null && _health.IsDead;

            _targetLayerWeight =
                firearm != null && !isDead ? 1f : 0f;
        }

        private void HandleAimingChanged(bool isAiming)
        {
            _animator.SetBool(
                IsAimingHash,
                isAiming && _combat.HasWeapon &&
                (_health is null || !_health.IsDead)
            );
        }
        
        /// <summary>
        /// Plays the firing animation after an accepted shot.
        /// </summary>
        private void HandleFired()
        {
            if (!isActiveAndEnabled ||
                (_health != null && _health.IsDead))
            {
                return;
            }

            UpdateFireAnimationSpeed();

            _animator.SetTrigger(FireHash);
        }

        private void HandleDeath()
        {
            _targetLayerWeight = 0f;

            _animator.SetBool(IsAimingHash, false);
            _animator.SetFloat(AimPitchHash, 0f);
            _animator.SetLayerWeight(_combatLayerIndex, 0f);
            _animator.ResetTrigger(FireHash);
        }

        private void UpdateLayerWeight()
        {
            float currentWeight =
                _animator.GetLayerWeight(_combatLayerIndex);

            float newWeight = Mathf.MoveTowards(
                currentWeight,
                _targetLayerWeight,
                layerBlendSpeed * Time.deltaTime
            );

            _animator.SetLayerWeight(
                _combatLayerIndex,
                newWeight
            );
        }

        private void UpdateAimPitch()
        {
            float normalizedPitch = 0f;

            if (_combat.IsAiming &&
                (_health is null || !_health.IsDead))
            {
                float pitch = _movement.CameraPitch;

                // Unity's positive X rotation points downward.
                if (pitch >= 0f)
                {
                    normalizedPitch = -pitch /
                        Mathf.Max(0.01f, _movement.TopClamp);
                }
                else
                {
                    normalizedPitch = -pitch /
                        Mathf.Max(0.01f, -_movement.BottomClamp);
                }

                normalizedPitch = Mathf.Clamp(
                    normalizedPitch,
                    -1f,
                    1f
                );
            }

            _animator.SetFloat(
                AimPitchHash,
                normalizedPitch,
                aimPitchDampTime,
                Time.deltaTime
            );
        }
        
        /// <summary>
        /// Synchronizes firing animation speed with the equipped
        /// firearm's configured cooldown.
        /// </summary>
        private void UpdateFireAnimationSpeed()
        {
            if (_subscribedFirearm == null || firingClip == null)
            {
                _animator.SetFloat(FireAnimationSpeedHash, 1f);
                return;
            }

            float availableDuration = Mathf.Max(
                0.01f,
                _subscribedFirearm.FireCooldown -
                fireTransitionAllowance
            );

            float animationSpeed =
                firingClip.length / availableDuration;

            _animator.SetFloat(
                FireAnimationSpeedHash,
                animationSpeed
            );
        }
    }
}