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

        /// <summary>
        /// Configured damage per successful hit.
        /// </summary>
        public float Damage => damage;

        /// <summary>
        /// Maximum firing distance.
        /// </summary>
        public float Range => range;

        /// <summary>
        /// Optional muzzle transform used for obstruction checks and aiming alignment.
        /// </summary>
        public Transform Muzzle => muzzle;

        /// <summary>
        /// Maximum number of rounds in the magazine.
        /// </summary>
        public int MagazineCapacity => magazineCapacity;

        /// <summary>
        /// Number of rounds currently loaded.
        /// </summary>
        public int CurrentMagazineAmmo => _currentMagazineAmmo;

        /// <summary>
        /// Number of spare rounds available for reloading.
        /// </summary>
        public int ReserveAmmo => _reserveAmmo;

        /// <summary>
        /// Minimum interval between accepted shots.
        /// </summary>
        public float FireCooldown => fireCooldown;

        /// <summary>
        /// Whether the magazine contains no rounds.
        /// </summary>
        public bool IsMagazineEmpty => _currentMagazineAmmo <= 0;

        /// <summary>
        /// Configured reload duration in seconds.
        /// </summary>
        public float ReloadDuration => reloadDuration;

        /// <summary>
        /// Whether a reload is currently active.
        /// </summary>
        public bool IsReloading => _isReloading;

        /// <summary>
        /// Whether the firearm currently meets all reload requirements.
        /// </summary>
        public bool CanReload =>
            isActiveAndEnabled &&
            !_isReloading &&
            _currentMagazineAmmo < magazineCapacity &&
            _reserveAmmo > 0 &&
            Time.timeScale > 0f;

        /// <summary>
        /// Whether the firearm currently meets all successful-shot requirements.
        /// </summary>
        public bool CanFire =>
            isActiveAndEnabled &&
            !_isReloading &&
            !IsMagazineEmpty &&
            Time.timeScale > 0f &&
            Time.time >= _nextFireTime;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _currentMagazineAmmo = Mathf.Clamp(
                startingMagazineAmmo,
                0,
                magazineCapacity
            );

            _reserveAmmo = Mathf.Max(0, startingReserveAmmo);
        }

        /// <summary>
        /// Completes an active reload when its scheduled completion time is reached.
        /// </summary>
        private void Update()
        {
            if (_isReloading &&
                Time.time >= _reloadCompletionTime)
            {
                CompleteReload();
            }
        }

        /// <summary>
        /// Releases active subscriptions or resets component state.
        /// </summary>
        private void OnDisable()
        {
            CancelReload();
        }

        /// <summary>
        /// Resolves the intended target of a camera aiming ray,
        /// ignoring colliders belonging to the firearm's owner.
        /// </summary>
        /// <param name="ray">Camera or firing ray used for the query.</param>
        /// <param name="owner">Owner transform whose hierarchy is excluded from hit detection.</param>
        /// <param name="cameraHit">Whether the camera ray hit an eligible collider.</param>
        /// <param name="aimHit">Hit information returned by the camera query.</param>
        /// <returns>Hit position, or the point at maximum range if no eligible collider is hit.</returns>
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
        /// <param name="ray">Camera or firing ray used for the query.</param>
        /// <param name="owner">Owner transform whose hierarchy is excluded from hit detection.</param>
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
        /// <param name="amount">Requested amount.</param>
        /// <returns>True if reserve ammunition was added.</returns>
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
        /// Publishes the current magazine and reserve ammunition counts.
        /// </summary>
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
        /// <param name="ray">Camera or firing ray used for the query.</param>
        /// <param name="distance">Maximum query distance.</param>
        /// <param name="owner">Owner transform whose hierarchy is excluded from hit detection.</param>
        /// <param name="result">Nearest eligible hit, if one exists.</param>
        /// <returns>True if an eligible collider was found.</returns>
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
        /// <param name="hit">Collision information for the accepted hit.</param>
        private void ProcessHit(RaycastHit hit)
        {
            Collider hitCollider = hit.collider;
            if (hitCollider == null)
            {
                return;
            }

            string hitName = hitCollider.name;
            IDamageable target = hitCollider.GetComponentInParent<IDamageable>();

            if (target != null &&
                (!(target is UnityEngine.Object unityTarget) || unityTarget != null))
            {
                target.TakeDamage(damage);
            }

            Debug.Log($"Firearm hit: {hitName}");
        }
    }
}