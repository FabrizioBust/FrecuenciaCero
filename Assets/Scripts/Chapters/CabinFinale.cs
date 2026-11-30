using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
        public void Configure(SurvivalPlayer target, FlashlightController light, Vector2 corner)
        {
            player = target; flashlight = light; home = corner;
        }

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
        public void Configure(SurvivalPlayer target, NarrativeDirector narrative, InquilinoEntity entity, DialogueSequence entryDialogue, DialogueSequence awakenDialogue)
        {
            leo = target; director = narrative; inquilino = entity; entry = entryDialogue; awaken = awakenDialogue;
        }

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

    // Compuerta de hierro hacia el funicular: se fuerza manteniendo E una vez leída la nota y dispara el cierre del capítulo II.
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
        private bool finishing, realArt;
        private Sprite openSprite;

        public void Configure(SurvivalPlayer target, NarrativeDirector narrative, SpriteRenderer art, InquilinoEntity entity, DialogueSequence endingDialogue)
        {
            leo = target; director = narrative; artwork = art; inquilino = entity; ending = endingDialogue;
        }

        // Aplica el arte definitivo (Puerta_Acerradero_3 cerrada / Puerta_Acerradero_Abierta_4 abierta).
        public void ApplySprites(Sprite closed, Sprite open, float width)
        {
            if (artwork == null || closed == null) return;
            openSprite = open; realArt = true;
            artwork.sprite = closed;
            artwork.color = Color.white;
            float scale = width / (closed.rect.width / closed.pixelsPerUnit);
            artwork.transform.localScale = new Vector3(scale, scale, 1f);
            Transform frame = artwork.transform.Find("Marco de la compuerta");
            if (frame != null) Destroy(frame.gameObject);
        }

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
                if (progress >= 1f) Finish();
            }
            else progress = Mathf.Max(0f, progress - .2f * Time.deltaTime);
            if (artwork != null)
                artwork.color = realArt ? Color.Lerp(Color.white, new Color(1f, .86f, .62f), progress)
                                        : Color.Lerp(new Color(.5f, .55f, .62f), new Color(.9f, .75f, .5f), progress);
        }
        private void Finish()
        {
            finishing = true;
            if (inquilino != null) inquilino.Sleep();
            CabinChapterEnding.Begin(leo, director, artwork, openSprite, ending, nextScene, nextSpawn);
        }
    }

    // Documento simple para el final del almacén (se crea por código, sin tocar la escena).
    public sealed class FinaleDocument : WorldInteraction
    {
        private DocumentDefinition document;
        private string title;
        private Vector2 point;
        private float range = 1.15f;
        public void Configure(string label, DocumentDefinition definition, Vector2 interactionPoint)
        {
            title = label; document = definition; point = interactionPoint;
        }
        public override string Prompt { get { return "E — Examinar: " + title; } }
        public override Vector2 InteractionPoint { get { return point; } }
        public override bool IsAvailable(InteractionProbe player) { return document != null && player.CanReach(point, range, Vector2.down, range); }
        public override void Interact(NarrativeDirector director) { director.OpenDocument(document, null); }
    }

    // Instala el final del capítulo II al cargar N2_CabanaAlmacen. No requiere menús ni editar la escena.
    public static class CabinFinaleBootstrap
    {
        private const string SceneName = "N2_CabanaAlmacen";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Hook()
        {
            SceneManager.sceneLoaded -= OnLoaded;
            SceneManager.sceneLoaded += OnLoaded;
            TryBuild(SceneManager.GetActiveScene());
        }
        private static void OnLoaded(Scene scene, LoadSceneMode mode) { TryBuild(scene); }

        private static DialogueSequence Dialogue(params string[] lines)
        {
            DialogueSequence sequence = ScriptableObject.CreateInstance<DialogueSequence>();
            sequence.lines = new DialogueLine[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                int split = lines[i].IndexOf('|');
                sequence.lines[i] = new DialogueLine { speaker = lines[i].Substring(0, split), text = lines[i].Substring(split + 1), soundCue = "" };
            }
            return sequence;
        }

        private static Sprite Square()
        {
            Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
            texture.SetPixels32(pixels); texture.Apply();
            texture.filterMode = FilterMode.Point;
            return Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(.5f, .5f), 4f);
        }

        private static void TryBuild(Scene scene)
        {
            if (scene.name != SceneName) return;
            CabinGateSprites art = Resources.Load<CabinGateSprites>("FrecuenciaCero/CabinGateSprites");
            if (Object.FindAnyObjectByType<CabinFinaleController>() != null)
            {
                // Final ya instalado en la escena (versión con menú): solo se actualiza el arte de la compuerta.
                CabinPassageGate baked = Object.FindAnyObjectByType<CabinPassageGate>();
                if (baked != null && art != null) baked.ApplySprites(art.closed, art.open, 1.3f);
                return;
            }
            SurvivalPlayer player = Object.FindAnyObjectByType<SurvivalPlayer>();
            NarrativeDirector director = Object.FindAnyObjectByType<NarrativeDirector>();
            if (player == null || director == null) { Debug.LogWarning("Final del almacén: faltan Leo o el director narrativo."); return; }
            PlayerInteraction interaction = director.GetComponent<PlayerInteraction>();
            SpriteRenderer leoArt = player.GetComponent<SpriteRenderer>();
            Material litMaterial = leoArt != null ? leoArt.sharedMaterial : null;
            Shader unlitShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            Material unlitMaterial = unlitShader != null ? new Material(unlitShader) : litMaterial;
            Sprite square = Square();
            Transform root = new GameObject("Final del capítulo II (generado)").transform;
            List<WorldInteraction> targets = new List<WorldInteraction>();

            targets.Add(AddDocument(root, "Almacen_Inventario", "Inventario del almacén",
                "Cuerda, 40 m.\nBidones de aceite, 6.\nFrascos de conserva, 12.\nPilas para linterna, 4 (faltan 3).\nLlave inglesa grande.\n\nLlave de la compuerta: perdida. La atranqué por dentro y la tiré.\n\nFunicular: no lo uses sin revisar los frenos. Son tres, en el carro.",
                "Estante de suministros y mantenimiento", new Vector2(-2.15f, 1.0f)));
            targets.Add(AddDocument(root, "Almacen_UltimaNota", "Nota sobre la leña",
                "«Lo que se sienta a mi mesa no está vivo. Se quedó en la casa porque cree que sigue siendo suya. Repite mi rutina: la cocina, las tazas, las tres de la madrugada.\n\nNo soporta la luz. Si la linterna lo toca, se detiene. Si miras a otro lado, camina.\n\nLa compuerta de hierro lleva al funicular. La atranqué desde dentro la noche que bajé... y volví. No sé por qué volví.\n\nSi llegaste hasta aquí con el código, perdóname: no pude llevármelo conmigo».",
                "Madera seca almacenada", new Vector2(.2f, .5f)));

            // Compuerta de hierro (esquina noreste)
            GameObject gateObject = new GameObject("Compuerta de hierro", typeof(SpriteRenderer));
            gateObject.transform.SetParent(root, false);
            gateObject.transform.position = new Vector3(2.55f, 2.15f, 0f);
            gateObject.transform.localScale = new Vector3(1.1f, 1.5f, 1f);
            SpriteRenderer gateArt = gateObject.GetComponent<SpriteRenderer>();
            gateArt.sprite = square; gateArt.sharedMaterial = litMaterial; gateArt.color = new Color(.5f, .55f, .62f);
            gateArt.sortingOrder = Mathf.RoundToInt(-2.15f * 32f);
            GameObject frame = new GameObject("Marco de la compuerta", typeof(SpriteRenderer));
            frame.transform.SetParent(gateObject.transform, false);
            frame.transform.localScale = new Vector3(1.12f, 1.07f, 1f);
            SpriteRenderer frameArt = frame.GetComponent<SpriteRenderer>();
            frameArt.sprite = square; frameArt.sharedMaterial = litMaterial; frameArt.color = new Color(.18f, .19f, .22f);
            frameArt.sortingOrder = gateArt.sortingOrder - 1;
            GameObject glow = new GameObject("Corriente fría de la compuerta", typeof(Light2D));
            glow.transform.SetParent(root, false); glow.transform.position = new Vector3(2.55f, 1.9f, 0f);
            Light2D glowLight = glow.GetComponent<Light2D>();
            glowLight.lightType = Light2D.LightType.Point; glowLight.color = new Color(.55f, .75f, 1f);
            glowLight.intensity = .45f; glowLight.pointLightOuterRadius = 2.4f; glowLight.pointLightInnerRadius = .12f;

            // El Inquilino
            Vector2 corner = new Vector2(-2.9f, 2.3f);
            GameObject inquilinoObject = new GameObject("El Inquilino", typeof(SpriteRenderer), typeof(InquilinoEntity));
            inquilinoObject.transform.SetParent(root, false);
            inquilinoObject.transform.position = new Vector3(corner.x, corner.y, 0f);
            inquilinoObject.GetComponent<SpriteRenderer>().sharedMaterial = unlitMaterial;
            InquilinoEntity inquilino = inquilinoObject.GetComponent<InquilinoEntity>();
            inquilino.Configure(player, player.GetComponentInChildren<FlashlightController>(), corner);

            DialogueSequence entry = Dialogue(
                "LEO|Aceite, humedad... y el candado estaba echado por fuera. Aquí no entra nadie desde hace años.",
                "LEO|Hay una compuerta de hierro al fondo. Y una nota sobre la leña.");
            DialogueSequence awaken = Dialogue(
                "LEO|Algo se ha levantado en la esquina. Si la luz lo toca, se queda quieto.",
                "LEO|Tengo que forzar esa compuerta antes de que me alcance.");
            DialogueSequence ending = Dialogue(
                "LEO|Cede. Una escalera baja hacia el funicular.",
                "INQUILINO|¿Ya te vas? Todavía nadie ha venido a buscarme.",
                "LEO|Si salgo de esta montaña, avisaré a alguien.",
                "INQUILINO|Eso dijo el otro.");

            GameObject pointObject = new GameObject("Forzar — compuerta de hierro", typeof(CabinPassageGate));
            pointObject.transform.SetParent(root, false);
            pointObject.transform.position = new Vector3(2.55f, 1.55f, 0f);
            CabinPassageGate gate = pointObject.GetComponent<CabinPassageGate>();
            gate.Configure(player, director, gateArt, inquilino, ending);
            if (art != null) gate.ApplySprites(art.closed, art.open, 1.3f);
            targets.Add(gate);

            GameObject controllerObject = new GameObject("Control del final del almacén", typeof(CabinFinaleController));
            controllerObject.transform.SetParent(root, false);
            controllerObject.GetComponent<CabinFinaleController>().Configure(player, director, inquilino, entry, awaken);

            RegisterTargets(interaction, targets);
        }

        private static WorldInteraction AddDocument(Transform root, string id, string title, string body, string propName, Vector2 fallback)
        {
            GameObject prop = GameObject.Find(propName);
            Vector2 at = prop != null ? (Vector2)prop.transform.position : fallback;
            DocumentDefinition definition = ScriptableObject.CreateInstance<DocumentDefinition>();
            definition.name = id; definition.title = title; definition.body = body;
            GameObject obj = new GameObject("Examinar — " + title, typeof(FinaleDocument));
            obj.transform.SetParent(root, false);
            FinaleDocument document = obj.GetComponent<FinaleDocument>();
            document.Configure(title, definition, at + Vector2.down * .5f);
            return document;
        }

        private static void RegisterTargets(PlayerInteraction interaction, List<WorldInteraction> added)
        {
            if (interaction == null) { Debug.LogWarning("Final del almacén: falta PlayerInteraction."); return; }
            FieldInfo field = typeof(PlayerInteraction).GetField("targets", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null) { Debug.LogWarning("Final del almacén: no se pudo registrar las interacciones."); return; }
            List<WorldInteraction> all = new List<WorldInteraction>((WorldInteraction[])field.GetValue(interaction));
            all.AddRange(added);
            field.SetValue(interaction, all.ToArray());
        }
    }
}
