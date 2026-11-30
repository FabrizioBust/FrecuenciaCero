using UnityEngine;

namespace FrecuenciaCero
{
    // Imitación de Leo: refleja sus movimientos en espejo respecto a una línea vertical de la sala.
    // Permanecer junto a ella durante unos instantes hiere a Leo.
    public sealed class LeoImitation : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer player = null;
        [SerializeField] private float pivotX = 0f, followSpeed = 7f, contactDistance = .5f, contactSeconds = .4f;
        [SerializeField, Min(0)] private int activeFromSwitches = 0;
        private SpriteRenderer art, source;
        private float overlap, appear;
        private bool noticed;

        private void Awake()
        {
            art = GetComponent<SpriteRenderer>();
            if (player != null) source = player.GetComponent<SpriteRenderer>();
        }
        private void Update()
        {
            if (player == null || source == null || art == null || GameplayPause.IsPaused) return;
            bool active = LateChapters.Progress.SwitchesOn >= activeFromSwitches && !player.Dead;
            appear = Mathf.MoveTowards(appear, active ? 1f : 0f, Time.deltaTime * .7f);
            art.enabled = appear > .01f;
            if (!art.enabled) return;
            Vector3 leoPosition = player.transform.position;
            art.sprite = source.sprite;
            art.flipX = !source.flipX;
            art.color = new Color(.1f, .13f, .24f, .85f * appear);
            transform.localScale = player.transform.localScale;
            Vector2 target = new Vector2(2f * pivotX - leoPosition.x, leoPosition.y);
            Vector2 next = Vector2.MoveTowards(transform.position, target, followSpeed * Time.deltaTime);
            transform.position = new Vector3(next.x, next.y, leoPosition.z);
            art.sortingOrder = Mathf.RoundToInt(-next.y * 32f);
            if (!noticed && Vector2.Distance(next, leoPosition) < 6f)
            {
                noticed = true;
                LateChapters.Progress.SeeImitation();
                SurvivalPlayer.Notify("Alguien en la sala se mueve como tú.");
            }
            bool touching = active && !player.Cinematic &&
                Mathf.Abs(next.x - leoPosition.x) < contactDistance && Mathf.Abs(next.y - leoPosition.y) < contactDistance * 1.6f;
            overlap = touching ? overlap + Time.deltaTime : 0f;
            if (overlap >= contactSeconds) { overlap = 0f; player.TakeDamage(1); }
        }
    }
}
