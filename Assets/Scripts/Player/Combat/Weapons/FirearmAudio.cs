using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Provides event-driven audio feedback for a firearm.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Firearm))]
    public sealed class FirearmAudio : MonoBehaviour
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

        private Firearm _firearm;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _firearm = GetComponent<Firearm>();
        }

        /// <summary>
        /// Restores active event subscriptions and component state.
        /// </summary>
        private void OnEnable()
        {
            _firearm.Fired += HandleFired;
            _firearm.DryFired += HandleDryFired;
            _firearm.ReloadStarted += HandleReloadStarted;
            _firearm.ReloadCompleted += StopReloadAudio;
            _firearm.ReloadCancelled += StopReloadAudio;
        }

        /// <summary>
        /// Releases active subscriptions or resets component state.
        /// </summary>
        private void OnDisable()
        {
            _firearm.Fired -= HandleFired;
            _firearm.DryFired -= HandleDryFired;
            _firearm.ReloadStarted -= HandleReloadStarted;
            _firearm.ReloadCompleted -= StopReloadAudio;
            _firearm.ReloadCancelled -= StopReloadAudio;

            StopReloadAudio();

            if (weaponAudioSource != null)
            {
                weaponAudioSource.Stop();
            }
        }

        /// <summary>
        /// Plays feedback for an accepted firearm shot.
        /// </summary>
        private void HandleFired()
        {
            PlayWeaponSound(firingClip, firingVolume);
        }

        /// <summary>
        /// Plays feedback for an accepted empty-magazine attempt.
        /// </summary>
        private void HandleDryFired()
        {
            PlayWeaponSound(dryFireClip, dryFireVolume);
        }

        /// <summary>
        /// Plays the supplied clip on the weapon audio source when available.
        /// </summary>
        /// <param name="clip">Audio clip to play.</param>
        /// <param name="volume">Playback volume multiplier.</param>
        private void PlayWeaponSound(
            AudioClip clip,
            float volume)
        {
            if (!isActiveAndEnabled ||
                weaponAudioSource == null ||
                !weaponAudioSource.isActiveAndEnabled ||
                clip == null)
            {
                return;
            }

            weaponAudioSource.PlayOneShot(clip, volume);
        }

        /// <summary>
        /// Starts feedback for an accepted timed reload.
        /// </summary>
        private void HandleReloadStarted()
        {
            if (!isActiveAndEnabled ||
                _firearm.ReloadDuration <= 0f ||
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
        /// Stops playback on the dedicated reload audio source.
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