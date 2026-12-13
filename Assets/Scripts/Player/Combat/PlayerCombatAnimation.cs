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
        
        [SerializeField]
        private string recoilLayerName = "Recoil";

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
        
        [Header("Reload Animation")]

        [Tooltip("Animation clip used by the reload state.")]
        [SerializeField]
        private AnimationClip reloadClip;

        private static readonly int AimPitchHash =
            Animator.StringToHash("AimPitch");

        private static readonly int IsAimingHash =
            Animator.StringToHash("IsAiming");
        
        private static readonly int FireHash =
            Animator.StringToHash("Fire");
        
        private static readonly int FireAnimationSpeedHash =
            Animator.StringToHash("FireAnimationSpeed");
        
        private static readonly int IsReloadingHash =
            Animator.StringToHash("IsReloading");

        private static readonly int ReloadAnimationSpeedHash =
            Animator.StringToHash("ReloadAnimationSpeed");

        private Animator _animator;
        private PlayerCombat _combat;
        private Firearm _subscribedFirearm;
        private PlayerMovementController _movement;
        private PlayerHealth _health;

        private int _combatLayerIndex;
        private int _recoilLayerIndex;
        private float _targetLayerWeight;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _combat = GetComponent<PlayerCombat>();
            _movement = GetComponent<PlayerMovementController>();
            _health = GetComponent<PlayerHealth>();

            _combatLayerIndex =
                _animator.GetLayerIndex(combatLayerName);
            
            _recoilLayerIndex =
                _animator.GetLayerIndex(recoilLayerName);

            if (_recoilLayerIndex < 0)
            {
                Debug.LogWarning(
                    $"Animator layer '{recoilLayerName}' not found.",
                    this
                );
            }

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
                CancelRecoil();
                _animator.SetBool(IsReloadingHash, false);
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
                _subscribedFirearm.ReloadStarted -= HandleReloadStarted;
                _subscribedFirearm.ReloadCompleted -= HandleReloadEnded;
                _subscribedFirearm.ReloadCancelled -= HandleReloadEnded;
            }

            _subscribedFirearm = firearm;

            if (_subscribedFirearm != null)
            {
                _subscribedFirearm.Fired += HandleFired;
                _subscribedFirearm.ReloadStarted += HandleReloadStarted;
                _subscribedFirearm.ReloadCompleted += HandleReloadEnded;
                _subscribedFirearm.ReloadCancelled += HandleReloadEnded;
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
            UpdateReloadAnimationSpeed();

            CancelRecoil();

            bool isDead = _health != null && _health.IsDead;

            _animator.SetBool(
                IsReloadingHash,
                firearm != null &&
                firearm.IsReloading &&
                !isDead
            );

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

            if (_recoilLayerIndex >= 0)
            {
                _animator.SetLayerWeight(
                    _recoilLayerIndex,
                    1f
                );
            }

            _animator.SetTrigger(FireHash);
        }
        
        /// <summary>
        /// Starts the reload animation when the firearm begins reloading.
        /// </summary>
        private void HandleReloadStarted()
        {
            if (!isActiveAndEnabled ||
                (_health != null && _health.IsDead) ||
                _subscribedFirearm == null)
            {
                return;
            }

            if (_subscribedFirearm.ReloadDuration <= 0f)
            {
                return;
            }

            UpdateReloadAnimationSpeed();

            // Prevent a pending firing trigger from playing after reload.
            CancelRecoil();

            _animator.SetBool(IsReloadingHash, true);
        }

        /// <summary>
        /// Ends the reload animation after completion or cancellation.
        /// </summary>
        private void HandleReloadEnded()
        {
            _animator.SetBool(IsReloadingHash, false);
        }

        private void HandleDeath()
        {
            _targetLayerWeight = 0f;

            _animator.SetBool(IsAimingHash, false);
            _animator.SetFloat(AimPitchHash, 0f);
            _animator.SetLayerWeight(_combatLayerIndex, 0f);
            CancelRecoil();
            _animator.SetBool(IsReloadingHash, false);
        }
        
        /// <summary>
        /// Cancels pending and active additive recoil.
        /// </summary>
        private void CancelRecoil()
        {
            _animator.ResetTrigger(FireHash);

            if (_recoilLayerIndex < 0)
            {
                return;
            }

            _animator.SetLayerWeight(
                _recoilLayerIndex,
                0f
            );

            _animator.Play(
                "Recoil.Idle",
                _recoilLayerIndex,
                0f
            );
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
        
        /// <summary>
        /// Synchronizes reload animation playback with the firearm's
        /// configured reload duration.
        /// </summary>
        private void UpdateReloadAnimationSpeed()
        {
            if (_subscribedFirearm == null ||
                reloadClip == null)
            {
                _animator.SetFloat(
                    ReloadAnimationSpeedHash,
                    1f
                );

                return;
            }

            float duration = Mathf.Max(
                0.01f,
                _subscribedFirearm.ReloadDuration
            );

            float animationSpeed =
                reloadClip.length / duration;

            _animator.SetFloat(
                ReloadAnimationSpeedHash,
                animationSpeed
            );
        }
    }
}