using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Provides audio feedback for the player's equipped firearm.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerCombatAudio : MonoBehaviour
    {
        [Header("Audio Source")]

        [SerializeField]
        private AudioSource weaponAudioSource;

        [Header("Firing Audio")]

        [SerializeField]
        private AudioClip firingClip;

        [SerializeField, Range(0f, 1f)]
        private float firingVolume = 0.8f;

        private PlayerCombat _combat;
        private Firearm _subscribedFirearm;

        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
        }

        private void OnEnable()
        {
            _combat.WeaponChanged += HandleWeaponChanged;

            HandleWeaponChanged(_combat.EquippedFirearm);
        }

        private void Start()
        {
            HandleWeaponChanged(_combat.EquippedFirearm);
        }

        private void OnDisable()
        {
            _combat.WeaponChanged -= HandleWeaponChanged;

            SubscribeToFirearm(null);
        }

        /// <summary>
        /// Updates audio event subscriptions when equipment changes.
        /// </summary>
        private void HandleWeaponChanged(Firearm firearm)
        {
            SubscribeToFirearm(firearm);
        }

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

        /// <summary>
        /// Plays firing audio for each accepted shot.
        /// </summary>
        private void HandleFired()
        {
            if (!isActiveAndEnabled ||
                weaponAudioSource == null ||
                !weaponAudioSource.isActiveAndEnabled ||
                firingClip == null)
            {
                return;
            }

            weaponAudioSource.PlayOneShot(
                firingClip,
                firingVolume
            );
        }
    }
}