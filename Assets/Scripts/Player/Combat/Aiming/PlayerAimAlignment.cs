using UnityEngine;

namespace Omission.Player
{
    /// <summary>
    /// Procedurally aligns the animated upper body
    /// with the firearm's intended aiming target.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerCombat))]
    [RequireComponent(typeof(Animator))]
    public sealed class PlayerAimAlignment : MonoBehaviour
    {
        [Header("References")]

        [SerializeField]
        private Camera aimCamera;

        [SerializeField]
        private Transform aimBone;

        [Header("Alignment")]

        [SerializeField, Range(0f, 1f)]
        private float alignmentWeight = 0.9f;

        [SerializeField, Range(0f, 180f)]
        private float maximumCorrection = 45f;

        [Tooltip("Local forward direction of the muzzle.")]
        [SerializeField]
        private Vector3 muzzleForwardAxis = Vector3.forward;

        [Header("Debug")]

        [SerializeField]
        private bool drawDebugRays = false;

        private PlayerCombat _combat;

        private Animator _animator;

        /// <summary>
        /// Caches required components and initializes local state.
        /// </summary>
        private void Awake()
        {
            _combat = GetComponent<PlayerCombat>();
            _animator = GetComponent<Animator>();

            if (aimBone == null && _animator.isHuman)
            {
                aimBone = _animator.GetBoneTransform(
                    HumanBodyBones.Chest
                );
            }
        }

        /// <summary>
        /// Updates camera or aiming transforms after regular frame updates.
        /// </summary>
        private void LateUpdate()
        {
            Firearm firearm = _combat.EquippedFirearm;

            if (!_combat.IsAiming ||
                firearm == null ||
                firearm.IsReloading ||
                firearm.Muzzle == null ||
                aimCamera == null ||
                aimBone == null ||
                Time.timeScale <= 0f)
            {
                return;
            }

            Transform muzzle = firearm.Muzzle;

            Ray cameraRay = aimCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

            Vector3 aimPoint = firearm.GetAimPoint(
                cameraRay,
                transform,
                out _,
                out _
            );

            Vector3 desiredDirection =
                aimPoint - muzzle.position;

            if (desiredDirection.sqrMagnitude <= 0.0001f ||
                muzzleForwardAxis.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            desiredDirection.Normalize();

            Vector3 currentDirection =
                muzzle.TransformDirection(
                    muzzleForwardAxis.normalized
                );

            Quaternion correction =
                Quaternion.FromToRotation(
                    currentDirection,
                    desiredDirection
                );

            correction = Quaternion.RotateTowards(
                Quaternion.identity,
                correction,
                maximumCorrection
            );

            correction = Quaternion.Slerp(
                Quaternion.identity,
                correction,
                alignmentWeight
            );

            aimBone.rotation =
                correction * aimBone.rotation;

            if (drawDebugRays)
            {
                Debug.DrawLine(
                    cameraRay.origin,
                    aimPoint,
                    Color.cyan
                );

                Debug.DrawLine(
                    muzzle.position,
                    aimPoint,
                    Color.green
                );

                Debug.DrawRay(
                    muzzle.position,
                    muzzle.TransformDirection(
                        muzzleForwardAxis.normalized
                    ) * 5f,
                    Color.magenta
                );
            }
        }
    }
}