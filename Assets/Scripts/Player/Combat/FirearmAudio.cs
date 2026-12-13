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

        private void Awake()
        {
            _firearm = GetComponent<Firearm>();
        }

        private void OnEnable()
        {
            _firearm.Fired += HandleFired;
            _firearm.DryFired += HandleDryFired;
            _firearm.ReloadStarted += HandleReloadStarted;
            _firearm.ReloadCompleted += StopReloadAudio;
            _firearm.ReloadCancelled += StopReloadAudio;
        }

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

        private void HandleFired()
        {
            PlayWeaponSound(firingClip, firingVolume);
        }

        private void HandleDryFired()
        {
            PlayWeaponSound(dryFireClip, dryFireVolume);
        }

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

        private void StopReloadAudio()
        {
            if (reloadAudioSource != null)
            {
                reloadAudioSource.Stop();
            }
        }
    }
}