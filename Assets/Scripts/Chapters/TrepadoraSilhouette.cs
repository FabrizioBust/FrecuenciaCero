using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Silueta Trepadora: persigue a Leo; las botellas la distraen y la luz directa la repele.
    [DefaultExecutionOrder(250)]
    public sealed class TrepadoraSilhouette : MonoBehaviour
    {
        [SerializeField] private float speed = 1.25f, contactRadius = .55f, distractSeconds = 4f, hearRadius = 10f;
        [SerializeField, Min(.1f)] private float lightExposureSeconds = 1f, retreatSeconds = .8f;
        private FlashlightController flashlight;
        private Light2D beam;
        private Collider2D playerFeet;
        private float exposure, retreatAge, retreatAlpha;
        private bool retreating;
        private Vector2 retreatDirection;
        public bool IsRetreating => retreating;
        public event System.Action Repelled;
        private SurvivalPlayer player;
        private SpriteRenderer art;
        private Vector2 lure;
        private float lureUntil, appear;
        public bool Rushing { get; set; }

        public void Configure(SurvivalPlayer target, Material material)
        {
            player = target;
            playerFeet = target.GetComponent<Collider2D>();
            flashlight = target.GetComponentInChildren<FlashlightController>();
            beam = flashlight != null ? flashlight.GetComponent<Light2D>() : null;
            art = GetComponent<SpriteRenderer>();
            SpriteRenderer source = target.GetComponent<SpriteRenderer>();
            art.sprite = source.sprite;
            if (material != null) art.sharedMaterial = material;
            Vector3 scale = target.transform.localScale;
            transform.localScale = new Vector3(scale.x * .9f, scale.y * 1.5f, 1f);
            art.color = new Color(.02f, .02f, .05f, 0f);
        }
        private void OnEnable() { NoiseEvents.Emitted += Hear; }
        private void OnDisable() { NoiseEvents.Emitted -= Hear; }
        private void Hear(NoiseEvent noise)
        {
            if (noise.Kind != NoiseKind.Bottle) return;
            if (Vector2.Distance(transform.position, noise.Position) > Mathf.Max(hearRadius, noise.Radius)) return;
            lure = noise.Position;
            lureUntil = Time.time + distractSeconds;
        }
        // After the flashlight's LateUpdate: use the light's actual, smoothed orientation.
        private void LateUpdate()
        {
            if (player == null || art == null || GameplayPause.IsPaused) return;
            if (retreating)
            {
                retreatAge += Time.deltaTime;
                transform.position += (Vector3)(retreatDirection * speed * 1.5f * Time.deltaTime);
                art.color = new Color(.25f,.3f,.35f,retreatAlpha * Mathf.Clamp01(1f-retreatAge/retreatSeconds));
                art.sortingOrder = Mathf.RoundToInt(-transform.position.y * 32f);
                if (retreatAge >= retreatSeconds) Destroy(gameObject);
                return;
            }
            appear = Mathf.MoveTowards(appear, 1f, Time.deltaTime * .8f);
            bool illuminated = !player.Dead && !player.Cinematic && DirectlyLit();
            exposure = illuminated ? exposure + Time.deltaTime : 0;
            float reaction = Mathf.Clamp01(exposure / lightExposureSeconds);
            Color c = Color.Lerp(new Color(.02f,.02f,.05f), new Color(.25f,.3f,.35f), reaction);
            c.a = (.92f - reaction * .25f) * appear; art.color = c;
            if (exposure >= lightExposureSeconds)
            {
                retreating = true;
                retreatAlpha = art.color.a;
                retreatDirection = ((Vector2)transform.position - (Vector2)player.transform.position).normalized;
                if (retreatDirection.sqrMagnitude < .001f) retreatDirection = flashlight.transform.up;
                Repelled?.Invoke();
                return;
            }
            Vector2 position = transform.position;
            bool lured = Time.time < lureUntil;
            Vector2 target = lured ? lure : (Vector2)player.transform.position;
            float velocity = speed * (Rushing ? 1.45f : 1f);
            if (illuminated) velocity *= .35f;
            if (player.Dead || (lured && Vector2.Distance(position, lure) < .3f)) velocity = 0f;
            Vector2 next = Vector2.MoveTowards(position, target, velocity * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, transform.position.z);
            art.flipX = target.x < position.x;
            art.sortingOrder = Mathf.RoundToInt(-next.y * 32f);
            if (!lured && !player.Dead && !player.Cinematic && Vector2.Distance(next, player.transform.position) < contactRadius)
                player.TakeDamage(1);
        }
        private bool DirectlyLit()
        {
            if (flashlight == null || !flashlight.isActiveAndEnabled || !flashlight.IsOn ||
                beam == null || !beam.isActiveAndEnabled || beam.intensity <= 0) return false;
            Vector2 origin = beam.transform.position, target = art.bounds.center;
            Vector2 direction = target-origin;
            if (direction.magnitude > beam.pointLightOuterRadius ||
                Vector2.Angle(beam.transform.up, direction) > Mathf.Min(14f, beam.pointLightOuterAngle*.5f)) return false;
            // Solid colliders describe the floor plane, not the height of the drawn sprite.
            // Test obstacles at the feet so the walkable band's edge cannot mask its head.
            Vector2 floorOffset = playerFeet != null ? (Vector2)playerFeet.bounds.center - (Vector2)player.transform.position : Vector2.zero;
            foreach (var hit in Physics2D.LinecastAll((Vector2)player.transform.position + floorOffset, (Vector2)transform.position + floorOffset))
            {
                if (hit.collider.isTrigger || hit.collider.transform.IsChildOf(player.transform) || hit.collider.transform.IsChildOf(transform)) continue;
                return false;
            }
            return true;
        }
    }
}
