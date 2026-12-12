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

        public float Damage => damage;
        public float Range => range;

        /// <summary>
        /// Fires along the supplied ray, ignoring colliders
        /// belonging to the weapon's owner.
        /// </summary>
        public void Fire(Ray ray, Transform owner)
        {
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
                if (owner != null &&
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
    }
}