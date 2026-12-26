using UnityEngine;

namespace RunicArcana
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(AudioSource))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private AudioClip[] walkingSounds;

        private static readonly int HorizontalParam = Animator.StringToHash("Horizontal");
        private static readonly int VerticalParam = Animator.StringToHash("Vertical");
        private static readonly int IsWalkingParam = Animator.StringToHash("isWalking");

        private Animator animator;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private AudioSource audioSource;
        private Vector2 movement;
        private float nextStepTime;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = false;
        }

        private void OnDisable() => SetMovement(Vector2.zero);

        private void Update()
        {
            SetMovement(GameInput.Move);
            if (movement.x != 0f) spriteRenderer.flipX = movement.x < 0f;
            if (movement != Vector2.zero && Time.time >= nextStepTime) PlayFootstep();
        }

        private void FixedUpdate() => body.MovePosition(body.position + movement * (speed * Time.fixedDeltaTime));

        private void SetMovement(Vector2 value)
        {
            movement = value;
            animator.SetFloat(HorizontalParam, Mathf.Abs(movement.x));
            animator.SetFloat(VerticalParam, movement.y);
            animator.SetBool(IsWalkingParam, movement != Vector2.zero);
        }

        private void PlayFootstep()
        {
            var clip = audioSource.PlayRandom(walkingSounds);
            if (clip != null) nextStepTime = Time.time + clip.length / (speed * movement.magnitude);
        }
    }
}
