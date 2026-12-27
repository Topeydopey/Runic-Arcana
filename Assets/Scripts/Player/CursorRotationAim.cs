using UnityEngine;

namespace RunicArcana
{
    /// <summary>Rotates the staff's aim point towards the mouse and tells spells where they should go.</summary>
    public class CursorRotationAim : MonoBehaviour
    {
        [SerializeField] private GameObject fireballPrefab;
        [SerializeField] private GameObject projectileSpawnPoint;

        private Camera mainCamera;

        public GameObject FireballPrefab => fireballPrefab;
        public Vector3 SpawnPosition => projectileSpawnPoint.transform.position;
        public Vector2 PointerPosition { get; private set; }
        public Vector2 AimDirection { get; private set; } = Vector2.right;
        public float AimAngle => Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;

        private void Start() => mainCamera = Camera.main;

        private void Update()
        {
            if (TimeControl.IsPaused) return;

            PointerPosition = GameInput.PointerWorldPosition(mainCamera);
            var offset = PointerPosition - (Vector2)transform.position;
            if (offset.sqrMagnitude > 0.0001f) AimDirection = offset.normalized;
            transform.rotation = Quaternion.Euler(0f, 0f, AimAngle);
        }
    }
}
