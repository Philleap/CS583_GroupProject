using Omission.Common;
using System;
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
        /// <summary>
        /// Raised when magazine or reserve ammunition changes.
        /// Arguments: magazine ammunition, reserve ammunition.
        /// </summary>
        public event Action<int, int> AmmoChanged;

        /// <summary>
        /// Raised whenever a shot is successfully fired.
        /// </summary>
        public event Action Fired;
        
        /// <summary>
        /// Raised when firing is attempted with an empty magazine.
        /// </summary>
        public event Action DryFired;

        /// <summary>
        /// Raised when reloading begins.
        /// </summary>
        public event Action ReloadStarted;

        /// <summary>
        /// Raised when reloading completes successfully.
        /// </summary>
        public event Action ReloadCompleted;

        /// <summary>
        /// Raised when an active reload is cancelled.
        /// </summary>
        public event Action ReloadCancelled;
        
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
        
        [Tooltip("Optional weapon reference point used for obstruction checks.")]
        [SerializeField]
        private Transform muzzle;
        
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
        
        [Tooltip("Minimum time between empty-magazine firing attempts.")]
        [SerializeField, Min(0f)]
        private float dryFireCooldown = 0.25f;
        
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
        
        private float _nextDryFireTime;
        
        private readonly RaycastHit[] _raycastBuffer =
            new RaycastHit[32];

        public float Damage => damage;
        public float Range => range;

        public Transform Muzzle => muzzle;
        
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
        /// Resolves the intended target of a camera aiming ray,
        /// ignoring colliders belonging to the firearm's owner.
        /// </summary>
        public Vector3 GetAimPoint(
            Ray ray,
            Transform owner,
            out bool cameraHit,
            out RaycastHit aimHit)
        {
            cameraHit = TryGetFirstHit(
                ray,
                range,
                owner,
                out aimHit
            );

            return cameraHit
                ? aimHit.point
                : ray.GetPoint(range);
        }

        /// <summary>
        /// Fires along the supplied ray, ignoring colliders
        /// belonging to the weapon's owner.
        /// </summary>
        public void Fire(Ray ray, Transform owner)
        {
            if (!CanFire)
            {
                TryDryFire();
                return;
            }

            // Consume ammunition for every accepted shot,
            // regardless of whether it hits a target.
            _currentMagazineAmmo--;

            _nextFireTime = Time.time + fireCooldown;
            
            NotifyAmmoChanged();
            Fired?.Invoke();

            Debug.Log(
                $"Firearm fired. " +
                $"Ammo: {_currentMagazineAmmo}/{magazineCapacity} " +
                $"| Reserve: {_reserveAmmo}"
            );
            
            // Determine the intended target using the gameplay camera.
            Vector3 aimPoint = GetAimPoint(
                ray,
                owner,
                out bool cameraHit,
                out RaycastHit aimHit
            );

            // Preserve the original behavior when no muzzle is configured.
            if (muzzle == null)
            {
                if (cameraHit)
                {
                    ProcessHit(aimHit);

                    Debug.DrawLine(
                        ray.origin,
                        aimHit.point,
                        Color.red,
                        1f
                    );
                }
                else
                {
                    Debug.DrawLine(
                        ray.origin,
                        aimPoint,
                        Color.yellow,
                        1f
                    );

                    Debug.Log("Firearm missed.");
                }

                return;
            }

            // Check the path between the virtual weapon and intended target.
            Vector3 direction = aimPoint - muzzle.position;

            float distance = Mathf.Min(
                direction.magnitude + 0.01f,
                range
            );

            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            Ray weaponRay = new Ray(
                muzzle.position,
                direction.normalized
            );

            if (TryGetFirstHit(
                    weaponRay,
                    distance,
                    owner,
                    out RaycastHit weaponHit))
            {
                ProcessHit(weaponHit);

                Debug.DrawLine(
                    muzzle.position,
                    weaponHit.point,
                    Color.red,
                    1f
                );
            }
            else
            {
                Debug.DrawRay(
                    muzzle.position,
                    weaponRay.direction * distance,
                    Color.yellow,
                    1f
                );

                Debug.Log("Firearm missed.");
            }
        }
        
        /// <summary>
        /// Provides feedback for an eligible firing attempt
        /// when the magazine is empty.
        /// </summary>
        private void TryDryFire()
        {
            if (!isActiveAndEnabled ||
                _isReloading ||
                !IsMagazineEmpty ||
                Time.timeScale <= 0f ||
                Time.time < _nextFireTime ||
                Time.time < _nextDryFireTime)
            {
                return;
            }

            _nextDryFireTime = Time.time + dryFireCooldown;

            DryFired?.Invoke();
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
            
            ReloadStarted?.Invoke();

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
            
            NotifyAmmoChanged();
            ReloadCompleted?.Invoke();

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
            
            ReloadCancelled?.Invoke();

            Debug.Log("Reload cancelled.");
        }
        
        /// <summary>
        /// Adds ammunition to the firearm's reserve.
        /// Returns whether ammunition was successfully added.
        /// </summary>
        public bool AddReserveAmmo(int amount)
        {
            if (amount <= 0 ||
                amount > int.MaxValue - _reserveAmmo)
            {
                return false;
            }

            _reserveAmmo += amount;

            NotifyAmmoChanged();

            Debug.Log(
                $"Added {amount} reserve rounds. " +
                $"Reserve: {_reserveAmmo}"
            );

            return true;
        }
        
        private void NotifyAmmoChanged()
        {
            AmmoChanged?.Invoke(
                _currentMagazineAmmo,
                _reserveAmmo
            );
        }
        
        /// <summary>
        /// Finds the nearest collider that does not belong to the owner.
        /// Uses a reusable buffer to avoid allocations during normal aiming.
        /// </summary>
        private bool TryGetFirstHit(
            Ray ray,
            float distance,
            Transform owner,
            out RaycastHit result)
        {
            int hitCount = Physics.RaycastNonAlloc(
                ray,
                _raycastBuffer,
                distance,
                hitLayers,
                QueryTriggerInteraction.Ignore
            );

            RaycastHit[] hits = _raycastBuffer;

            // Fall back to a complete query if the buffer is saturated.
            // NonAlloc does not guarantee that the closest hits are retained.
            if (hitCount == _raycastBuffer.Length)
            {
                hits = Physics.RaycastAll(
                    ray,
                    distance,
                    hitLayers,
                    QueryTriggerInteraction.Ignore
                );

                hitCount = hits.Length;
            }

            result = default;

            float closestDistance = float.PositiveInfinity;
            bool found = false;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = hits[i];

                if (owner != null &&
                    (hit.transform == owner ||
                     hit.transform.IsChildOf(owner)))
                {
                    continue;
                }

                if (hit.distance >= closestDistance)
                {
                    continue;
                }

                closestDistance = hit.distance;
                result = hit;
                found = true;
            }

            return found;
        }
        
        /// <summary>
        /// Processes the first valid collision detected by a shot.
        /// </summary>
        private void ProcessHit(RaycastHit hit)
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

            target?.TakeDamage(damage);

            Debug.Log($"Firearm hit: {hit.collider.name}");
        }
    }
}