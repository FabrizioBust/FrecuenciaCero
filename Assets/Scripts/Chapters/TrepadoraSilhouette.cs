using UnityEngine;

namespace FrecuenciaCero
{
    // Silueta Trepadora: avanza siempre hacia Leo. No se esquiva por sigilo; el ruido de una botella la distrae unos segundos.
    public sealed class TrepadoraSilhouette : MonoBehaviour
    {
        [SerializeField] private float speed = 1.25f, contactRadius = .55f, distractSeconds = 4f, hearRadius = 10f;
        private SurvivalPlayer player;
        private SpriteRenderer art;
        private Vector2 lure;
        private float lureUntil, appear;
        public bool Rushing { get; set; }

        public void Configure(SurvivalPlayer target, Material material)
        {
            player = target;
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
        private void Update()
        {
            if (player == null || art == null || GameplayPause.IsPaused) return;
            appear = Mathf.MoveTowards(appear, 1f, Time.deltaTime * .8f);
            Color c = art.color; c.a = .92f * appear; art.color = c;
            Vector2 position = transform.position;
            bool lured = Time.time < lureUntil;
            Vector2 target = lured ? lure : (Vector2)player.transform.position;
            float velocity = speed * (Rushing ? 1.45f : 1f);
            if (player.Dead || (lured && Vector2.Distance(position, lure) < .3f)) velocity = 0f;
            Vector2 next = Vector2.MoveTowards(position, target, velocity * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, transform.position.z);
            art.flipX = target.x < position.x;
            art.sortingOrder = Mathf.RoundToInt(-next.y * 32f);
            if (!lured && !player.Dead && !player.Cinematic && Vector2.Distance(next, player.transform.position) < contactRadius)
                player.TakeDamage(1);
        }
    }
}
