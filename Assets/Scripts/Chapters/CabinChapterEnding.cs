using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Cierre cinematográfico del capítulo II (equivalente al del capítulo I):
    // la compuerta se abre, diálogo final, Leo entra en la oscuridad, fundido a negro,
    // tarjeta "Capítulo II completado" con CONTINUAR y transición al capítulo III.
    public sealed class CabinChapterEnding : MonoBehaviour
    {
        private SurvivalPlayer leo;
        private NarrativeDirector director;
        private SpriteRenderer gate;
        private Sprite openSprite;
        private DialogueSequence dialogue;
        private string nextScene, nextSpawn;
        private CanvasGroup blackout, card;
        private Text note;
        private bool continueRequested;
        private System.IDisposable hud;

        public static void Begin(SurvivalPlayer player, NarrativeDirector narrative, SpriteRenderer gateArt, Sprite opened,
            DialogueSequence endingDialogue, string scenePath, string spawnId)
        {
            GameObject host = new GameObject("Cierre del capítulo II", typeof(CabinChapterEnding));
            CabinChapterEnding ending = host.GetComponent<CabinChapterEnding>();
            ending.leo = player; ending.director = narrative; ending.gate = gateArt; ending.openSprite = opened;
            ending.dialogue = endingDialogue; ending.nextScene = scenePath; ending.nextSpawn = spawnId;
            ending.StartCoroutine(ending.Routine());
        }

        private IEnumerator Routine()
        {
            LeoMovement movement = leo.GetComponent<LeoMovement>();
            leo.Cinematic = true; leo.Aiming = false; movement.enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hud = HudVisibility.HideForCinematic();
            RetenMission.Session.Objectives.Set("storage_done", "Bajar hacia el funicular");

            // 1. La compuerta cede
            yield return new WaitForSeconds(.4f);
            if (gate != null && openSprite != null) gate.sprite = openSprite;
            yield return new WaitForSeconds(1.1f);

            // 2. Último diálogo con El Inquilino
            yield return LateChapterTravel.Speak(director, dialogue);

            // 3. Leo entra en la oscuridad
            CinematicWalk walker = leo.GetComponent<CinematicWalk>();
            if (walker == null) walker = leo.gameObject.AddComponent<CinematicWalk>();
            LeoSpriteAnimator animator = leo.GetComponent<LeoSpriteAnimator>();
            if (animator != null) animator.Face(Vector2.up);
            yield return walker.Walk(Vector2.up, 1.3f, .7f);
            walker.Stop();
            yield return new WaitForSeconds(.6f);

            // 4. Fundido a negro y tarjeta de capítulo completado
            BuildCard();
            yield return Blend(blackout, 1f, 3f);
            RetenMission.Session.Objectives.Set("level_two_complete", "La Cabaña del Guardabosques — completado");
            yield return Blend(card, 1f, .8f);
            EnsureEventSystem();

            // 5. Continuar hacia el capítulo III
            while (true)
            {
                while (!continueRequested && !PressedContinue()) yield return null;
                continueRequested = false;
                if (SceneUtility.GetBuildIndexByScenePath(nextScene) < 0)
                {
                    note.text = "El capítulo III aún no está construido. En Unity: Frecuencia Cero ▸ Capítulos III y IV ▸ Construir escenas.";
                    continue;
                }
                note.text = "";
                yield return LateChapterTravel.Go(leo, "CAPÍTULO III", "DESCENSO EN FUNICULAR", nextScene, nextSpawn);
            }
        }

        private static bool PressedContinue()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            GameObject events = new GameObject("EventSystem del cierre", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        private static IEnumerator Blend(CanvasGroup group, float target, float duration)
        {
            float origin = group.alpha;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(origin, target, Mathf.SmoothStep(0, 1, t / duration));
                yield return null;
            }
            group.alpha = target;
        }

        // ---------- Interfaz de la tarjeta (construida por código) ----------
        private void BuildCard()
        {
            GameObject root = new GameObject("Tarjeta del capítulo II", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 31000;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;

            RectTransform black = Stretch(root.transform, "Fundido del cierre");
            black.gameObject.AddComponent<Image>().color = Color.black;
            blackout = black.gameObject.AddComponent<CanvasGroup>(); blackout.alpha = 0f;
            RectTransform cardRect = Stretch(black, "Capítulo II completado");
            card = cardRect.gameObject.AddComponent<CanvasGroup>(); card.alpha = 0f;

            Label(cardRect, "FRECUENCIA CERO", 27, new Vector2(0, 300), new Vector2(1240, 62), new Color(.75f, .81f, .83f), FontStyle.Normal);
            Label(cardRect, "LA CABAÑA DEL GUARDABOSQUES", 56, new Vector2(0, 190), new Vector2(1600, 110), new Color(.91f, .93f, .91f), FontStyle.Bold);
            Label(cardRect, "Capítulo II completado", 26, new Vector2(0, 110), new Vector2(1240, 55), new Color(.8f, .38f, .35f), FontStyle.Normal);
            Label(cardRect, "«Algunos se quedan esperando\na que alguien venga a buscarlos».", 30, new Vector2(0, -20), new Vector2(1300, 140), new Color(.8f, .84f, .84f), FontStyle.Italic);
            note = Label(cardRect, "", 22, new Vector2(0, -300), new Vector2(1500, 70), new Color(.85f, .6f, .45f), FontStyle.Normal);

            GameObject buttonObject = new GameObject("CONTINUAR", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(cardRect, false);
            RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
            buttonRect.anchorMin = buttonRect.anchorMax = buttonRect.pivot = new Vector2(.5f, .5f);
            buttonRect.anchoredPosition = new Vector2(0, -190); buttonRect.sizeDelta = new Vector2(380, 70);
            buttonObject.GetComponent<Image>().color = new Color(0, 0, 0, .58f);
            Button button = buttonObject.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => continueRequested = true);
            Label(buttonRect, "CONTINUAR  ▶", 27, Vector2.zero, new Vector2(360, 70), new Color(.85f, .84f, .8f), FontStyle.Normal);
            GameObject edge = new GameObject("Borde", typeof(RectTransform), typeof(Image));
            edge.transform.SetParent(buttonRect, false);
            RectTransform edgeRect = edge.GetComponent<RectTransform>();
            edgeRect.anchorMin = new Vector2(0, 0); edgeRect.anchorMax = new Vector2(0, 1);
            edgeRect.pivot = new Vector2(0, .5f); edgeRect.sizeDelta = new Vector2(3, 0);
            edge.GetComponent<Image>().color = new Color(.85f, .84f, .8f);
        }

        private static RectTransform Stretch(Transform parent, string name)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero; rect.pivot = new Vector2(.5f, .5f);
            return rect;
        }

        private static Text Label(Transform parent, string content, int size, Vector2 position, Vector2 box, Color color, FontStyle style)
        {
            GameObject obj = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position; rect.sizeDelta = box;
            Text text = obj.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.fontStyle = style; text.text = content;
            text.alignment = TextAnchor.MiddleCenter; text.color = color; text.raycastTarget = false;
            return text;
        }

        private void OnDestroy()
        {
            if (hud != null) { hud.Dispose(); hud = null; }
        }
    }
}
