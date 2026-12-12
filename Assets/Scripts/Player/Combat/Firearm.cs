using Omission.Common;
using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Represents a hitscan firearm and handles hit detection
    /// and damage delivery.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Firearm : MonoBehaviour
    {
        [Header("Firearm")]

        [Tooltip("Damage applied to a target per successful hit.")]
        [SerializeField, Min(0f)]
        private float damage = 25f;

        [Tooltip("Maximum firing distance.")]
        [SerializeField, Min(0.1f)]
        private float range = 50f;

        [Tooltip("Layers that can be hit by the firearm.")]
        [SerializeField]
        private LayerMask hitLayers = ~0;
        
        [Header("Ammunition")]

        [Tooltip("Maximum number of rounds in the magazine.")]
        [SerializeField, Min(1)]
        private int magazineCapacity = 8;

        [Tooltip("Number of rounds initially loaded into the magazine.")]
        [SerializeField, Min(0)]
        private int startingMagazineAmmo = 8;

        [Tooltip("Number of reserve rounds available at startup.")]
        [SerializeField, Min(0)]
        private int startingReserveAmmo = 16;

        [Header("Fire Rate")]

        [Tooltip("Minimum time between consecutive shots in seconds.")]
        [SerializeField, Min(0f)]
        private float fireCooldown = 0.35f;
        
        [Header("Reloading")]

        [Tooltip("Time required to reload the firearm in seconds.")]
        [SerializeField, Min(0f)]
        private float reloadDuration = 3f;

        [Header("Runtime State")]

        [SerializeField]
        private int _currentMagazineAmmo;

        [SerializeField]
        private int _reserveAmmo;
        
        [SerializeField]
        private bool _isReloading;

        private float _reloadCompletionTime;

        private float _nextFireTime;

        public float Damage => damage;
        public float Range => range;
        
        public int MagazineCapacity => magazineCapacity;

        public int CurrentMagazineAmmo => _currentMagazineAmmo;

        public int ReserveAmmo => _reserveAmmo;

        public float FireCooldown => fireCooldown;

        public bool IsMagazineEmpty => _currentMagazineAmmo <= 0;
        
        public float ReloadDuration => reloadDuration;

        public bool IsReloading => _isReloading;

        public bool CanReload =>
            isActiveAndEnabled &&
            !_isReloading &&
            _currentMagazineAmmo < magazineCapacity &&
            _reserveAmmo > 0 &&
            Time.timeScale > 0f;

        public bool CanFire =>
            isActiveAndEnabled &&
            !_isReloading &&
            !IsMagazineEmpty &&
            Time.timeScale > 0f &&
            Time.time >= _nextFireTime;
        
        private void Awake()
        {
            _currentMagazineAmmo = Mathf.Clamp(
                startingMagazineAmmo,
                0,
                magazineCapacity
            );

            _reserveAmmo = Mathf.Max(0, startingReserveAmmo);
        }
        
        private void Update()
        {
            if (_isReloading &&
                Time.time >= _reloadCompletionTime)
            {
                CompleteReload();
            }
        }

        private void OnDisable()
        {
            CancelReload();
        }

        /// <summary>
        /// Fires along the supplied ray, ignoring colliders
        /// belonging to the weapon's owner.
        /// </summary>
        public void Fire(Ray ray, Transform owner)
        {
            if (!CanFire)
            {
                return;
            }

            // Consume ammunition for every accepted shot,
            // regardless of whether it hits a target.
            _currentMagazineAmmo--;

            _nextFireTime = Time.time + fireCooldown;

            Debug.Log(
                $"Firearm fired. " +
                $"Ammo: {_currentMagazineAmmo}/{magazineCapacity} " +
                $"| Reserve: {_reserveAmmo}"
            );
            
            RaycastHit[] hits = Physics.RaycastAll(
                ray,
                range,
                hitLayers,
                QueryTriggerInteraction.Ignore
            );

            // RaycastAll does not guarantee distance ordering.
            System.Array.Sort(
                hits,
                (a, b) => a.distance.CompareTo(b.distance)
            );

            foreach (RaycastHit hit in hits)
            {
                // Ignore the player and their child objects.
                if (owner is not null &&
                    (hit.transform == owner ||
                     hit.transform.IsChildOf(owner)))
                {
                    continue;
                }

                IDamageable target =
                    hit.collider.GetComponentInParent<IDamageable>();

                if (target != null)
                {
                    target.TakeDamage(damage);
                }

                Debug.Log($"Firearm hit: {hit.collider.name}");

                Debug.DrawLine(
                    ray.origin,
                    hit.point,
                    Color.red,
                    1f
                );

                // The first valid collider stops the shot.
                return;
            }

            Debug.DrawRay(
                ray.origin,
                ray.direction * range,
                Color.yellow,
                1f
            );

            Debug.Log("Firearm missed.");
        }
        
        /// <summary>
        /// Begins reloading if the magazine has available space
        /// and reserve ammunition is available.
        /// </summary>
        public void Reload()
        {
            if (!CanReload)
            {
                return;
            }

            _isReloading = true;
            _reloadCompletionTime = Time.time + reloadDuration;

            Debug.Log($"Reloading firearm ({reloadDuration}s).");

            if (reloadDuration <= 0f)
            {
                CompleteReload();
            }
        }
        
        /// <summary>
        /// Transfers available reserve ammunition into the magazine
        /// without exceeding its configured capacity.
        /// </summary>
        private void CompleteReload()
        {
            int missingAmmo = magazineCapacity - _currentMagazineAmmo;

            int ammoToLoad = Mathf.Min(
                missingAmmo,
                _reserveAmmo
            );

            _currentMagazineAmmo += ammoToLoad;
            _reserveAmmo -= ammoToLoad;

            _isReloading = false;
            _reloadCompletionTime = 0f;

            Debug.Log(
                $"Reload complete. " +
                $"Ammo: {_currentMagazineAmmo}/{magazineCapacity} " +
                $"| Reserve: {_reserveAmmo}"
            );
        }
        
        /// <summary>
        /// Cancels an active reload without transferring ammunition.
        /// </summary>
        public void CancelReload()
        {
            if (!_isReloading)
            {
                return;
            }

            _isReloading = false;
            _reloadCompletionTime = 0f;

            Debug.Log("Reload cancelled.");
        }
    }
}