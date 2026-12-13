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

        private static readonly int AimPitchHash =
            Animator.StringToHash("AimPitch");

        private static readonly int IsAimingHash =
            Animator.StringToHash("IsAiming");

        private Animator _animator;
        private PlayerCombat _combat;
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

            if (_health != null)
            {
                _health.Died -= HandleDeath;
            }

            if (_combatLayerIndex >= 0)
            {
                _animator.SetLayerWeight(_combatLayerIndex, 0f);
                _animator.SetBool(IsAimingHash, false);
                _animator.SetFloat(AimPitchHash, 0f);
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
            bool isDead = _health is not null && _health.IsDead;

            _targetLayerWeight =
                firearm is not null && !isDead ? 1f : 0f;
        }

        private void HandleAimingChanged(bool isAiming)
        {
            _animator.SetBool(
                IsAimingHash,
                isAiming && _combat.HasWeapon &&
                (_health is null || !_health.IsDead)
            );
        }

        private void HandleDeath()
        {
            _targetLayerWeight = 0f;

            _animator.SetBool(IsAimingHash, false);
            _animator.SetFloat(AimPitchHash, 0f);
            _animator.SetLayerWeight(_combatLayerIndex, 0f);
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
    }
}