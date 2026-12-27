using UnityEngine;

namespace RunicArcana
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(PlayerFootsteps))]
    public class PlayerMovement : MonoBehaviour
    {
        // Thresholds of the animator's direction blend trees. Side covers both ways, using flipX.
        private const float FacingSide = 0f;
        private const float FacingUp = 1f;
        private const float FacingDown = 2f;

        [SerializeField] private float speed = 5f;

        private static readonly int FacingParam = Animator.StringToHash("Facing");
        private static readonly int IsWalkingParam = Animator.StringToHash("isWalking");

        private Animator animator;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private PlayerFootsteps footsteps;
        private Vector2 movement;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            footsteps = GetComponent<PlayerFootsteps>();
        }

        private void OnDisable() => SetMovement(Vector2.zero);

        private void Update()
        {
            SetMovement(GameInput.Move);
            if (movement == Vector2.zero) return;

            Face(movement);
            footsteps.Walk();
        }

        private void FixedUpdate() => body.MovePosition(body.position + movement * (speed * Time.fixedDeltaTime));

        private void SetMovement(Vector2 value)
        {
            movement = value;
            animator.SetBool(IsWalkingParam, movement != Vector2.zero);
        }

        /// <summary>Diagonals count as sideways. The facing is kept when the player stops.</summary>
        private void Face(Vector2 direction)
        {
            if (direction.x != 0f) spriteRenderer.flipX = direction.x < 0f;

            bool isVertical = Mathf.Abs(direction.y) > Mathf.Abs(direction.x) + 0.01f;
            animator.SetFloat(FacingParam, !isVertical ? FacingSide : direction.y > 0f ? FacingUp : FacingDown);
        }
    }
}
