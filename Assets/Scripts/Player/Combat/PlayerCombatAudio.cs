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
        [Header("Firing Audio")]

        [SerializeField]
        private AudioSource weaponAudioSource;

        [SerializeField]
        private AudioClip firingClip;

        [SerializeField, Range(0f, 1f)]
        private float firingVolume = 0.8f;

        [Header("Reload Audio")]

        [SerializeField]
        private AudioSource reloadAudioSource;

        [SerializeField]
        private AudioClip reloadClip;

        [SerializeField, Range(0f, 1f)]
        private float reloadVolume = 0.5f;
        
        [Header("Dry Fire Audio")]

        [SerializeField]
        private AudioClip dryFireClip;

        [SerializeField, Range(0f, 1f)]
        private float dryFireVolume = 0.5f;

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
            if (_subscribedFirearm == firearm)
            {
                return;
            }

            StopReloadAudio();

            if (_subscribedFirearm != null)
            {
                _subscribedFirearm.Fired -= HandleFired;
                _subscribedFirearm.DryFired -= HandleDryFired;
                _subscribedFirearm.ReloadStarted -= HandleReloadStarted;
                _subscribedFirearm.ReloadCompleted -= StopReloadAudio;
                _subscribedFirearm.ReloadCancelled -= StopReloadAudio;
            }

            _subscribedFirearm = firearm;

            if (_subscribedFirearm != null)
            {
                _subscribedFirearm.Fired += HandleFired;
                _subscribedFirearm.DryFired += HandleDryFired;
                _subscribedFirearm.ReloadStarted += HandleReloadStarted;
                _subscribedFirearm.ReloadCompleted += StopReloadAudio;
                _subscribedFirearm.ReloadCancelled += StopReloadAudio;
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
        
        /// <summary>
        /// Plays empty-magazine feedback for each accepted
        /// dry-fire attempt.
        /// </summary>
        private void HandleDryFired()
        {
            if (!isActiveAndEnabled ||
                weaponAudioSource == null ||
                !weaponAudioSource.isActiveAndEnabled ||
                dryFireClip == null)
            {
                return;
            }

            weaponAudioSource.PlayOneShot(
                dryFireClip,
                dryFireVolume
            );
        }

        /// <summary>
        /// Plays reload audio when a timed reload begins.
        /// </summary>
        private void HandleReloadStarted()
        {
            if (!isActiveAndEnabled ||
                _subscribedFirearm == null ||
                _subscribedFirearm.ReloadDuration <= 0f ||
                reloadAudioSource == null ||
                !reloadAudioSource.isActiveAndEnabled ||
                reloadClip == null)
            {
                return;
            }

            StopReloadAudio();

            reloadAudioSource.PlayOneShot(
                reloadClip,
                reloadVolume
            );
        }

        /// <summary>
        /// Stops reload audio when reloading ends,
        /// is cancelled, or equipment changes.
        /// </summary>
        private void StopReloadAudio()
        {
            if (reloadAudioSource != null)
            {
                reloadAudioSource.Stop();
            }
        }
    }
}