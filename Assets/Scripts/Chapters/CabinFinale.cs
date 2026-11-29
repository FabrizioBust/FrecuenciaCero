using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace FrecuenciaCero
{
    // Estado del final del capítulo II, ligado a la sesión (Nueva partida lo reinicia).
    public static class CabinFinaleState
    {
        private static MissionProgress owner;
        private static bool introSeen, noteRead;
        private static void Sync()
        {
            MissionProgress session = RetenMission.Session;
            if (owner != session) { owner = session; introSeen = false; noteRead = false; }
        }
        public static bool IntroSeen { get { Sync(); return introSeen; } set { Sync(); introSeen = value; } }
        public static bool NoteRead { get { Sync(); return noteRead; } set { Sync(); noteRead = value; } }
    }

    // El Inquilino: se detiene mientras la linterna lo ilumina y avanza hacia Leo cuando no. Al tocarlo hiere y vuelve a su rincón.
    public sealed class InquilinoEntity : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer player = null;
        [SerializeField] private FlashlightController flashlight = null;
        [SerializeField] private Vector2 home = Vector2.zero;
        [SerializeField] private float speed = 1.15f, contactRadius = .5f, recoverSeconds = 2.5f;
        private SpriteRenderer art;
        private Light2D beam;
        private float appear, frozenUntil;
        private bool awake, wasDead;
        public bool IsAwake { get { return awake; } }

        private void Awake() { art = GetComponent<SpriteRenderer>(); if (art != null) art.enabled = false; }
        public void Wake() { awake = true; transform.position = new Vector3(home.x, home.y, transform.position.z); appear = 0f; }
        public void Sleep() { awake = false; if (art != null) art.enabled = false; }

        private bool IsLit()
        {
            if (flashlight == null || !flashlight.IsOn) return false;
            if (beam == null) beam = flashlight.GetComponent<Light2D>();
            if (beam == null || !beam.enabled) return false;
            Vector2 toward = (Vector2)transform.position - (Vector2)flashlight.transform.position;
            if (toward.magnitude > beam.pointLightOuterRadius) return false;
            return Vector2.Angle(flashlight.transform.up, toward) <= beam.pointLightOuterAngle * .5f + 8f;
        }

        private void Update()
        {
            if (art == null || player == null || GameplayPause.IsPaused) return;
            if (wasDead && !player.Dead && awake) Wake();
            wasDead = player.Dead;
            if (!awake) return;
            appear = Mathf.MoveTowards(appear, 1f, Time.deltaTime * .6f);
            art.enabled = true;
            SpriteRenderer source = player.GetComponent<SpriteRenderer>();
            art.sprite = source.sprite;
            Vector3 scale = player.transform.localScale;
            transform.localScale = new Vector3(scale.x * 1.05f, scale.y * 1.2f, 1f);
            bool lit = IsLit();
            art.color = lit ? new Color(.9f, .9f, 1f, .9f * appear) : new Color(.75f, .72f, .85f, .5f * appear);
            Vector2 position = transform.position;
            Vector2 target = player.transform.position;
            bool canMove = !lit && !player.Dead && !player.Cinematic && Time.time >= frozenUntil && appear >= 1f;
            Vector2 next = canMove ? Vector2.MoveTowards(position, target, speed * Time.deltaTime) : position;
            transform.position = new Vector3(next.x, next.y, transform.position.z);
            art.flipX = target.x < position.x;
            art.sortingOrder = Mathf.RoundToInt(-next.y * 32f);
            if (!player.Dead && !player.Cinematic && Vector2.Distance(next, target) < contactRadius)
            {
                player.TakeDamage(1);
                transform.position = new Vector3(home.x, home.y, transform.position.z);
                frozenUntil = Time.time + recoverSeconds;
            }
        }
    }

    // Dirige el almacén: diálogo de entrada, lectura de la última nota y despertar de El Inquilino.
    public sealed class CabinFinaleController : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private InquilinoEntity inquilino = null;
        [SerializeField] private DialogueSequence entry = null, awaken = null;
        [SerializeField] private string noteDocumentName = "Almacen_UltimaNota";
        private bool waking;

        private IEnumerator Start()
        {
            while (RetenTravel.IsLoading) yield return null;
            yield return new WaitForSeconds(1f);
            if (!CabinFinaleState.IntroSeen)
            {
                CabinFinaleState.IntroSeen = true;
                RetenMission.Session.Objectives.Set("storage_search", "Buscar la salida del almacén");
                yield return LateChapterTravel.Speak(director, entry);
            }
            if (CabinFinaleState.NoteRead && inquilino != null) inquilino.Wake();
        }

        private void Update()
        {
            if (waking || director == null || director.Document == null) return;
            if (director.Document.name != noteDocumentName) return;
            waking = true;
            CabinFinaleState.NoteRead = true;
            StartCoroutine(Awaken());
        }

        private IEnumerator Awaken()
        {
            while (director.IsOpen) yield return null;
            yield return new WaitForSeconds(.6f);
            if (inquilino != null) inquilino.Wake();
            RetenMission.Session.Objectives.Set("storage_gate", "Forzar la compuerta de hierro sin que El Inquilino te alcance");
            yield return LateChapterTravel.Speak(director, awaken);
        }
    }

    // Compuerta de hierro hacia el funicular: se fuerza manteniendo E una vez leída la nota.
    public sealed class CabinPassageGate : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private SpriteRenderer artwork = null;
        [SerializeField] private InquilinoEntity inquilino = null;
        [SerializeField] private DialogueSequence ending = null;
        [SerializeField] private string nextScene = "Assets/Scenes/Nivel03/N3_Funicular.unity", nextSpawn = "funicular_entrada";
        [SerializeField, Min(1f)] private float holdSeconds = 4f;
        [SerializeField] private float range = 1.4f;
        private InteractionProbe probe;
        private float progress;
        private bool finishing;

        public override string Prompt
        {
            get
            {
                if (!CabinFinaleState.NoteRead) return "[E] Compuerta de hierro";
                return "Mantén [E] — Forzar la compuerta (" + Mathf.RoundToInt(progress * 100f) + "%)";
            }
        }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !finishing && leo != null && player.CanReach(InteractionPoint, range, Vector2.down, range);
        }
        public override void Interact(NarrativeDirector narrative)
        {
            if (finishing) return;
            if (!CabinFinaleState.NoteRead) SurvivalPlayer.Notify("La compuerta está atrancada desde dentro. Alguien la selló.");
            else SurvivalPlayer.Notify("Mantén E para forzarla.");
        }
        private void Start() { if (leo != null) probe = new InteractionProbe(leo.transform); }
        private void Update()
        {
            if (finishing || leo == null || probe == null || GameplayPause.IsPaused) return;
            Keyboard keyboard = Keyboard.current;
            bool holding = keyboard != null && keyboard.eKey.isPressed;
            if (CabinFinaleState.NoteRead && holding && leo.CanAct && !leo.Aiming && probe.CanReach(InteractionPoint, range, Vector2.down, range))
            {
                progress = Mathf.Min(1f, progress + Time.deltaTime / holdSeconds);
                if (progress >= 1f) StartCoroutine(Finish());
            }
            else progress = Mathf.Max(0f, progress - .2f * Time.deltaTime);
            if (artwork != null) artwork.color = Color.Lerp(new Color(.5f, .55f, .62f), new Color(.9f, .75f, .5f), progress);
        }
        private IEnumerator Finish()
        {
            finishing = true;
            leo.Cinematic = true;
            if (inquilino != null) inquilino.Sleep();
            RetenMission.Session.Objectives.Set("storage_done", "Bajar hacia el funicular");
            yield return LateChapterTravel.Speak(director, ending);
            if (SceneUtility.GetBuildIndexByScenePath(nextScene) < 0)
            {
                SurvivalPlayer.Notify("El capítulo III no está instalado todavía (falta construir sus escenas).");
                leo.Cinematic = false;
                progress = .5f;
                finishing = false;
                if (inquilino != null) inquilino.Wake();
                yield break;
            }
            yield return LateChapterTravel.Go(leo, "CAPÍTULO III", "DESCENSO EN FUNICULAR", nextScene, nextSpawn);
            if (leo != null) leo.Cinematic = false;
        }
    }
}
