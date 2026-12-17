using Omission.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace StarterAssets
{
    /// <summary>
    /// Mounts and toggles the player's flashlight.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerSpotlight : MonoBehaviour
    {
        [Header("Flashlight")]
        [SerializeField] private Light _spotlight;

        [SerializeField]
        private Vector3 _mountOffset = new Vector3(0f, 1.5f, 0.35f);

        [Header("Input")]
        [SerializeField] private Key toggleKey = Key.T;

        private PlayerHealth _health;

        private void Awake()
        {
            _health = GetComponentInParent<PlayerHealth>();

            if (_spotlight == null)
                return;

            _spotlight.enabled = false;

            Transform mount = _spotlight.transform;

            mount.SetParent(transform, false);
            mount.SetLocalPositionAndRotation(
                _mountOffset,
                Quaternion.identity
            );
        }

        private void Update()
        {
            if (_spotlight == null ||
                toggleKey == Key.None ||
                Time.timeScale <= 0f ||
                (_health != null && _health.IsDead))
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            if (keyboard != null &&
                keyboard[toggleKey].wasPressedThisFrame)
            {
                _spotlight.enabled = !_spotlight.enabled;
            }
        }
    }
}
