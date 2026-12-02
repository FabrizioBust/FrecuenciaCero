using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Ends III outside the cave. A future IV can be wired here without changing the cave route.
    public sealed class MountainChapterEnding : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private DialogueSequence dialogue;
        [SerializeField] private Sprite completionBackdrop;
        [SerializeField] private NarrativeDirector narrative;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Transform distantBeacon;
        [SerializeField] private Rect framingBounds;
        [SerializeField, Min(.1f)] private float zoomOutSeconds = 2.6f;
        [SerializeField, Range(1f,1.6f)] private float zoomScale = 1.3f;
        [SerializeField] private string futureChapterScene = "", futureSpawn = "montana_inicio";
        private bool busy, movingOn;
        private bool oldMovement;
        private CanvasGroup card;
        private System.IDisposable hud;
        private SmoothCameraFollow follow;
        private ForestCameraBounds cameraBounds;
        private PixelPerfectCamera pixelPerfect;
        private bool ownsCamera, oldFollow, oldBounds, oldPixelPerfect;
        private float oldSize;
        private Vector3 oldPosition;
        public bool CardReady { get; private set; }
        public override string Prompt => "[E] Observar el foco lejano";
        private void Start()
        {
            if (narrative == null) narrative = FindAnyObjectByType<NarrativeDirector>();
            if (worldCamera == null) worldCamera = Camera.main;
        }
        private void Update()
        {
            if (busy || leo == null || narrative == null || GameplayPause.InputsBlocked || RetenTravel.IsLoading || !leo.CanAct || leo.Aiming) return;
            if (Vector2.Distance(leo.transform.position, InteractionPoint) < .8f) Interact(narrative);
        }
        public override bool IsAvailable(InteractionProbe probe) => !busy && leo != null && probe.CanReach(InteractionPoint, 1.35f, Vector2.down, 1.2f);
        public override void Interact(NarrativeDirector director)
        {
            if (busy || director == null || director.IsOpen || !leo.CanAct) return;
            busy = true; StartCoroutine(End(director));
        }
        private IEnumerator End(NarrativeDirector director)
        {
            var movement = leo.GetComponent<LeoMovement>(); oldMovement = movement.enabled;
            leo.Cinematic = true; leo.Aiming = false; movement.enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hud = HudVisibility.HideForCinematic();
            yield return ZoomOut();
            yield return LateChapterTravel.Speak(director, dialogue);
            var atmosphere = FindAnyObjectByType<MountainAtmosphere>();
            if (atmosphere != null) atmosphere.EndAmbience();
            yield return FadeToBlack();
            FunicularState.MarkSeen("chapter_iii_complete");
            RetenMission.Session.Objectives.Set("chapter_iii_complete", "El Funicular — capítulo III completado");
            BuildCard();
            for (float t = 0; t < 1.1f; t += Time.deltaTime) { card.alpha = Mathf.SmoothStep(0, 1, t / 1.1f); yield return null; }
            card.alpha = 1; CardReady = true;
        }
        private void BuildCard()
        {
            var root = new GameObject("Cierre del capítulo III", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 31000;
            var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080); scaler.matchWidthOrHeight = .5f;
            card = root.GetComponent<CanvasGroup>(); card.alpha = 0;
            if(completionBackdrop!=null)
            {
                var background=new GameObject("Ascensor accidentado",typeof(RectTransform),typeof(Image),typeof(AspectRatioFitter));background.transform.SetParent(root.transform,false);
                var image=background.GetComponent<Image>();image.sprite=completionBackdrop;image.raycastTarget=false;
                var fit=background.GetComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=completionBackdrop.rect.width/completionBackdrop.rect.height;
            }
            // The vista has faded to black before the chapter card appears.
            var panel = new GameObject("Velo", typeof(RectTransform), typeof(Image)); panel.transform.SetParent(root.transform,false);
            var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(.015f,.025f,.035f,.58f);
            Label(root.transform,"FRECUENCIA CERO",28,220);
            Label(root.transform,"EL FUNICULAR",62,130);
            Label(root.transform,"Capítulo III completado",32,45);
            bool connected = !string.IsNullOrEmpty(futureChapterScene) && Application.CanStreamedLevelBeLoaded(futureChapterScene);
            GameObject firstButton=connected?Choice(root.transform,"CONTINUAR",-175,true):null;
            var menuButton=Choice(root.transform,"VOLVER AL MENÚ",connected?-255:-210,false);
            if(firstButton==null)firstButton=menuButton;
            if (EventSystem.current == null)
            {
                var events = new GameObject("EventSystem del cierre",typeof(EventSystem),typeof(InputSystemUIInputModule));
                events.transform.SetParent(root.transform,false); events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
        private GameObject Choice(Transform parent,string label,float y,bool chapter)
        {
            var obj=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(420,62);rect.anchoredPosition=new Vector2(0,y);
            obj.GetComponent<Image>().color=new Color(.14f,.18f,.19f,.95f);Label(obj.transform,label,26,0);
            obj.GetComponent<Button>().onClick.AddListener(()=>{if(CardReady&&!movingOn){movingOn=true;StartCoroutine(Continue(chapter));}});
            return obj;
        }
        private IEnumerator Continue(bool connected)
        {
            if (connected) yield return LateChapterTravel.Go(leo,"CAPÍTULO IV","FRECUENCIA CERO",futureChapterScene,futureSpawn);
            else yield return FunicularTravel.Fade(leo,"Assets/Scenes/MainMenu.unity","");
            movingOn = false;
        }
        private static void Label(Transform parent,string value,int size,float y)
        {
            var obj = new GameObject(value,typeof(RectTransform),typeof(Text)); obj.transform.SetParent(parent,false);
            var rect = obj.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(1500,80); rect.anchoredPosition = new Vector2(0,y);
            var text = obj.GetComponent<Text>(); text.text = value; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.alignment = TextAnchor.MiddleCenter; text.color = new Color(.8f,.84f,.82f); text.raycastTarget = false;
        }
        private IEnumerator ZoomOut()
        {
            if (worldCamera == null || distantBeacon == null || framingBounds.width <= 0) yield break;
            follow = worldCamera.GetComponent<SmoothCameraFollow>();
            cameraBounds = worldCamera.GetComponent<ForestCameraBounds>();
            pixelPerfect = worldCamera.GetComponent<PixelPerfectCamera>();
            oldFollow = follow != null && follow.enabled; oldBounds = cameraBounds != null && cameraBounds.enabled;
            oldPixelPerfect = pixelPerfect != null && pixelPerfect.enabled;
            oldSize = worldCamera.orthographicSize; oldPosition = worldCamera.transform.position; ownsCamera = true;
            if (follow != null) follow.enabled = false;
            if (cameraBounds != null) cameraBounds.enabled = false;
            // Pixel Perfect owns orthographicSize while active; release it for this short smooth shot.
            if (pixelPerfect != null) pixelPerfect.enabled = false;
            float size = Mathf.Min(oldSize * zoomScale, framingBounds.height*.5f-.125f);
            size = Mathf.Max(oldSize,size);
            Vector2 focus = Vector2.Lerp(leo.transform.position,distantBeacon.position,.55f);
            Vector3 destination = new Vector3(
                (float)ForestViewGeometry.ClampCenter(focus.x,framingBounds.xMin,framingBounds.xMax,size*worldCamera.aspect+.125f),
                (float)ForestViewGeometry.ClampCenter(focus.y,framingBounds.yMin,framingBounds.yMax,size+.125f),-10);
            for (float t=0;t<zoomOutSeconds;t+=Time.deltaTime)
            {
                float blend = Mathf.SmoothStep(0,1,t/zoomOutSeconds);
                worldCamera.orthographicSize = Mathf.Lerp(oldSize,size,blend);
                worldCamera.transform.position = Vector3.Lerp(oldPosition,destination,blend);
                yield return null;
            }
            worldCamera.orthographicSize = size; worldCamera.transform.position = destination;
        }
        private IEnumerator FadeToBlack()
        {
            var root = new GameObject("Fundido del mirador",typeof(Canvas),typeof(CanvasGroup)); root.transform.SetParent(transform,false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay; root.GetComponent<Canvas>().sortingOrder = 30950;
            var cover = new GameObject("Negro",typeof(RectTransform),typeof(Image)); cover.transform.SetParent(root.transform,false);
            var rect = cover.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            cover.GetComponent<Image>().color = Color.black;
            var group = root.GetComponent<CanvasGroup>(); group.alpha=0;
            for(float t=0;t<1.4f;t+=Time.deltaTime) { group.alpha=Mathf.SmoothStep(0,1,t/1.4f); yield return null; }
            group.alpha=1;
        }
        private void OnDisable()
        {
            hud?.Dispose(); hud = null;
            if (ownsCamera && worldCamera != null)
            {
                worldCamera.orthographicSize = oldSize; worldCamera.transform.position = oldPosition;
                if (pixelPerfect != null) pixelPerfect.enabled = oldPixelPerfect;
                if (follow != null) follow.enabled = oldFollow;
                if (cameraBounds != null) cameraBounds.enabled = oldBounds;
                ownsCamera = false;
            }
            if (busy && leo != null) { leo.Cinematic = false; var movement = leo.GetComponent<LeoMovement>(); movement.enabled = oldMovement; movement.IsBlocked = false; }
        }
    }
}
