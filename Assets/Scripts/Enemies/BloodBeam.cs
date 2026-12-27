using System.Collections;
using UnityEngine;

namespace RunicArcana
{
    /// <summary>
    /// The sorcerer's beam. A thin line follows the player, holds still for a moment as a warning, then fires.
    /// Walls and the Uruz shield both stop it.
    /// </summary>
    public class BloodBeam : MonoBehaviour
    {
        private const float MaxLength = 40f;

        [Header("Parts, all pointing right with their pivot on the left edge")]
        [SerializeField] private SpriteRenderer warningLine;
        [SerializeField] private SpriteRenderer start;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer impact;

        [Header("Timing")]
        [SerializeField] private float aimDuration = 0.8f;
        [Tooltip("The line stops following the player for this long before the beam fires. This is the time to dodge.")]
        [SerializeField] private float lockDuration = 0.4f;
        [SerializeField] private float fireDuration = 0.45f;

        [Header("Damage")]
        [SerializeField] private int damage = 1;
        [SerializeField] private float hitWidth = 0.4f;
        [SerializeField] private AudioClip fireSound;

        private float length;
        private Barrier blockedBy;

        private void Awake() => ShowBeam(false);

        public IEnumerator Fire(Transform target)
        {
            warningLine.enabled = true;
            for (float t = 0f; t < aimDuration; t += Time.deltaTime)
            {
                AimAt(target.position);
                SetWarningAlpha(Mathf.Lerp(0.1f, 0.45f, t / aimDuration));
                yield return null;
            }
            for (float t = 0f; t < lockDuration; t += Time.deltaTime)
            {
                Extend();
                SetWarningAlpha(Mathf.PingPong(t * 14f, 1f) > 0.5f ? 1f : 0.5f);
                yield return null;
            }
            warningLine.enabled = false;

            Sfx.Play(fireSound);
            ShowBeam(true);
            var step = new WaitForFixedUpdate();
            for (float t = 0f; t < fireDuration; t += Time.fixedDeltaTime)
            {
                // Rechecked every step, so raising a shield mid-beam still helps.
                Extend();
                if (blockedBy != null) blockedBy.Block(isHeavy: true);
                HurtPlayer();
                yield return step;
            }
            Destroy(gameObject);
        }

        private void AimAt(Vector2 point)
        {
            var direction = point - (Vector2)transform.position;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            Extend();
        }

        private void Extend()
        {
            length = MaxLength;
            blockedBy = null;
            foreach (var hit in Physics2D.RaycastAll(transform.position, transform.right, MaxLength))
            {
                hit.collider.TryGetComponent(out blockedBy);
                if (blockedBy == null && !Cover.Blocks(hit.collider)) continue;
                length = hit.distance;
                break;
            }

            Stretch(warningLine, 0f, length);
            float startWidth = Width(start);
            Stretch(body, startWidth, Mathf.Max(0f, length - startWidth));
            impact.transform.localPosition = new Vector3(length, 0f, 0f);
        }

        private void HurtPlayer()
        {
            var centre = transform.position + transform.right * (length * 0.5f);
            var size = new Vector2(length, hitWidth);
            foreach (var hit in Physics2D.OverlapBoxAll(centre, size, transform.eulerAngles.z))
                if (hit.TryGetComponent<PlayerHealth>(out var player)) player.TakeDamage(damage);
        }

        private static float Width(SpriteRenderer part) => part.sprite.bounds.size.x * part.transform.localScale.x;

        private static void Stretch(SpriteRenderer part, float from, float width)
        {
            part.transform.localPosition = new Vector3(from, 0f, 0f);
            var scale = part.transform.localScale;
            scale.x = width / part.sprite.bounds.size.x;
            part.transform.localScale = scale;
        }

        private void SetWarningAlpha(float alpha)
        {
            var color = warningLine.color;
            color.a = alpha;
            warningLine.color = color;
        }

        private void ShowBeam(bool visible)
        {
            start.enabled = body.enabled = impact.enabled = visible;
            if (visible) return;
            warningLine.enabled = false;
        }
    }
}
