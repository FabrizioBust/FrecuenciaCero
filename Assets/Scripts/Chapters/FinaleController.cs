using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace FrecuenciaCero
{
    public sealed class FinaleController : MonoBehaviour
    {
        public enum Step { Exploration,Restart,Radio,Cinematic,Epilogue,Title,Credits,Completed }
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private NarrativeDirector director;
        [SerializeField] private FinalePresentationData data;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Light2D daylight;
        [SerializeField] private TransmissionBeacon beacon;
        [SerializeField] private MountainAtmosphere atmosphere;
        [SerializeField] private RescueHelicopter helicopter;
        [SerializeField] private Vector2 lookoutPoint;
        [SerializeField] private Vector2 cinemaCameraPosition;
        [SerializeField] private float cinemaCameraSize=3.65f;
        private AudioSource music,signal;
        private CanvasGroup black,textGroup;
        private Text story;
        private GameObject menuButton;
        private GameObject skipCreditsButton;
        private CanvasGroup skipFade;
        private Coroutine conclusion;
        private TowerClimbController floorClamp;
        private bool oldFloorClamp;
        private IDisposable hud;
        private bool running,oldMovement,oldCinematic,leaving;
        private float musicGain;
        private Font elegant;
        private RectTransform upperBar,lowerBar,leftBar,rightBar;
        private RenderTexture cinemaTexture,previousCameraTarget;
        private GameObject cinemaScreen;
        private RawImage cinemaView;
        private PixelPerfectCamera cinemaPixelCamera;
        private bool previousPixelEnabled;
        private Rect previousCameraRect;
        private float previousCameraAspect;
        private int cinemaPixelScale;
        public Step CurrentStep { get; private set; }
        public int MusicStarts { get; private set; }
        public AudioSource EndingMusic=>music;
        public int EpilogueIndex { get; private set; }=-1;
        private void Awake()
        {
            var m=new GameObject("MusicaFinal — una reproducción",typeof(AudioSource));m.transform.SetParent(transform,false);music=m.GetComponent<AudioSource>();music.playOnAwake=false;music.loop=false;music.spatialBlend=0;music.clip=data.finalMusic;music.volume=0;
            signal=gameObject.AddComponent<AudioSource>();signal.playOnAwake=false;signal.loop=false;signal.spatialBlend=0;
        }
        private void Start(){TowerDawnLighting.Advance(daylight,.95f);RetenMission.Session.Objectives.Set("n4_final_repair","Repara el transmisor");}
        private void Update(){if(music!=null)music.volume=MenuPreferences.MusicVolume*musicGain;}
        public void BeginConclusion()
        {
            if(running||!LateChapters.Progress.Finale.TransmissionRestored)return;
            running=true;var movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
            floorClamp=leo.GetComponent<TowerClimbController>();oldFloorClamp=floorClamp!=null&&floorClamp.enabled;if(floorClamp!=null)floorClamp.enabled=false;
            conclusion=StartCoroutine(Conclusion());
        }
        private IEnumerator Conclusion()
        {
            CurrentStep=Step.Restart;
            if(data.frequency.interference!=null){signal.volume=MenuPreferences.EffectsVolume*.13f;signal.PlayOneShot(data.frequency.interference);}
            yield return new WaitForSeconds(.7f);signal.Stop();beacon.SetNormalSignal();atmosphere.RestoreNaturalAmbience();
            foreach(var manifestation in FindObjectsByType<HeraldEncounter>())manifestation.enabled=false;
            foreach(var manifestation in FindObjectsByType<TowerSignalSentinel>())manifestation.gameObject.SetActive(false);
            Color from=daylight.color;float intensity=daylight.intensity;
            for(float t=0;t<3;t+=Time.deltaTime){float k=Mathf.SmoothStep(0,1,t/3);daylight.color=Color.Lerp(from,new Color(1,.97f,.91f),k);daylight.intensity=Mathf.Lerp(intensity,1,k);yield return null;}
            TowerDawnLighting.Advance(daylight,1);
            // Move along the same real platform before the uninterrupted cinematic take.
            var walker=leo.GetComponent<CinematicWalk>();if(walker==null)walker=leo.gameObject.AddComponent<CinematicWalk>();
            Vector2 offset=lookoutPoint-(Vector2)leo.transform.position;
            if(offset.magnitude>.05f)yield return walker.Walk(offset.normalized,offset.magnitude/1.1f,1.1f);
            leo.GetComponent<LeoSpriteAnimator>().Face(Vector2.left);yield return new WaitForSeconds(2);
            CurrentStep=Step.Radio;yield return LateChapterTravel.Speak(director,data.finalRadio);yield return new WaitForSeconds(.35f);
            BuildOverlay();CurrentStep=Step.Cinematic;StartMusicOnce();
            var follow=worldCamera.GetComponent<SmoothCameraFollow>();if(follow!=null)follow.enabled=false;
            var bounds=worldCamera.GetComponent<ForestCameraBounds>();if(bounds!=null)bounds.enabled=false;
            Rect originalRect=worldCamera.rect;
            BeginPixelCinema();
            Vector3 cameraStart=worldCamera.transform.position;float size=worldCamera.orthographicSize;
            float aspect=Screen.width/(float)Screen.height;Rect viewport=aspect<=2?new Rect(0,(1-aspect/2)/2,1,aspect/2):new Rect((1-2/aspect)/2,0,2/aspect,1);
            Vector3 wide=new Vector3(cinemaCameraPosition.x,-.35f,-10);
            // One continuous pullback, then a held unified composition and a slow upward finish.
            for(float t=0;t<6;t+=Time.deltaTime)
            {
                float k=Mathf.SmoothStep(0,1,t/6);musicGain=Mathf.Clamp01(t/3)*.9f;
                worldCamera.transform.position=Vector3.Lerp(cameraStart,wide,k);worldCamera.orthographicSize=Mathf.Lerp(size,3.55f,k);
                CinemaRect(new Rect(Mathf.Lerp(originalRect.x,viewport.x,k),Mathf.Lerp(originalRect.y,viewport.y,k),Mathf.Lerp(originalRect.width,viewport.width,k),Mathf.Lerp(originalRect.height,viewport.height,k)));
                if(t>2&&!helicopter.IsFlying)helicopter.Begin();yield return null;
            }
            CinemaRect(viewport);worldCamera.transform.position=wide;worldCamera.orthographicSize=3.55f;
            yield return new WaitForSeconds(7);
            musicGain=.9f;
            for(float t=0;t<9;t+=Time.deltaTime)
            {
                float k=Mathf.SmoothStep(0,1,t/9);worldCamera.transform.position=Vector3.Lerp(wide,new Vector3(cinemaCameraPosition.x,cinemaCameraPosition.y,-10),k);worldCamera.orthographicSize=Mathf.Lerp(3.55f,cinemaCameraSize,k);
                black.alpha=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-1)/8));yield return null;
            }
            black.alpha=1;helicopter.Quiet();
            atmosphere.enabled=false;
            // The epilogue is music-only. No dialogue audio, rotor, wind, cue or typing source remains active.
            foreach(var source in FindObjectsByType<AudioSource>())if(source!=music)source.Stop();
            CurrentStep=Step.Epilogue;yield return new WaitForSeconds(1);
            float nominal=0;foreach(string page in data.epilogue)nominal+=Mathf.Max(5.5f,WordCount(page)/2.8f+.4f);
            // Budget from the actual imported recording. Reading remains at <=168 words/minute,
            // with page fades providing extra reading time and four seconds left for the final note.
            float extra=Mathf.Clamp((data.finalMusic.length-102.8f-nominal)/data.epilogue.Length,0,1);
            for(int i=0;i<data.epilogue.Length;i++)
            {
                EpilogueIndex=i;float hold=Mathf.Max(5.5f,WordCount(data.epilogue[i])/2.8f+.4f)+extra;yield return ShowPage(data.epilogue[i],hold,34);
            }
            yield return new WaitForSeconds(2);CurrentStep=Step.Title;yield return ShowPage("FRECUENCIA CERO",4,64);
            CurrentStep=Step.Credits;skipCreditsButton.SetActive(true);yield return ShowPage(data.credits,20,27);
            // Specific separate music credit page, preserving every original general credit above.
            yield return ShowPage(data.endingMusicCredits,15,30);
            RecordCompletion();skipCreditsButton.SetActive(false);
            CurrentStep=Step.Completed;story.text="FRECUENCIA CERO\n\nJUEGO COMPLETADO";story.fontSize=44;textGroup.alpha=1;
            // No restart, loop, stinger or automatic scene cut. The selected recording ends naturally.
            while(music.isPlaying)yield return null;
            menuButton.SetActive(true);
        }
        private static int WordCount(string value)=>value.Split(new[]{' ','\n','\r'},StringSplitOptions.RemoveEmptyEntries).Length;
        public void StartMusicOnce(){if(MusicStarts>0)return;MusicStarts++;music.Play();}
        private void BuildOverlay()
        {
            var root=new GameObject("Desenlace — negro, epílogo y créditos",typeof(RectTransform));root.transform.SetParent(transform,false);IndustrialUi.Canvas(root,60000);
            if(EventSystem.current==null){var events=new GameObject("Eventos de créditos",typeof(EventSystem),typeof(InputSystemUIInputModule));events.transform.SetParent(transform,false);events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();}
            var veil=IndustrialUi.Box(root.transform,"Negro",Vector2.zero,new Vector2(5000,5000),Color.black);black=veil.gameObject.AddComponent<CanvasGroup>();black.alpha=0;
            upperBar=IndustrialUi.Box(root.transform,"Margen superior",Vector2.zero,Vector2.zero,Color.black);lowerBar=IndustrialUi.Box(root.transform,"Margen inferior",Vector2.zero,Vector2.zero,Color.black);leftBar=IndustrialUi.Box(root.transform,"Margen izquierdo",Vector2.zero,Vector2.zero,Color.black);rightBar=IndustrialUi.Box(root.transform,"Margen derecho",Vector2.zero,Vector2.zero,Color.black);
            CinemaRect(worldCamera.rect);
            story=IndustrialUi.Label(root.transform,"",34,Vector2.zero,new Vector2(1370,840));story.color=Color.white;
            elegant=data.creditsFont!=null?data.creditsFont:Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman"},34);if(elegant!=null)story.font=elegant;
            story.lineSpacing=1.3f;textGroup=story.gameObject.AddComponent<CanvasGroup>();textGroup.alpha=0;
            var button=IndustrialUi.Button(root.transform,"VOLVER AL MENÚ",new Vector2(0,-385),new Vector2(380,62),ReturnToMenu);menuButton=button.gameObject;menuButton.SetActive(false);
            var skip=IndustrialUi.Button(root.transform,"Saltar créditos",Vector2.zero,new Vector2(240,48),SkipCredits);
            var rect=skip.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(1,0);rect.pivot=new Vector2(1,0);rect.anchoredPosition=new Vector2(-36,30);
            var label=skip.GetComponentInChildren<Text>();label.color=Color.white;label.fontSize=21;
            var colors=skip.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.72f,.8f,.8f);colors.selectedColor=colors.highlightedColor;colors.fadeDuration=.2f;skip.colors=colors;skip.GetComponent<Image>().color=new Color(.045f,.06f,.06f,.9f);
            skipCreditsButton=skip.gameObject;skipFade=skipCreditsButton.AddComponent<CanvasGroup>();skipCreditsButton.SetActive(false);
        }
        private void CinemaRect(Rect rect)
        {
            if(cinemaView==null)worldCamera.rect=rect;
            else UpdatePixelCinemaRect(rect);
            SetBar(upperBar,new Vector2(0,rect.yMax),Vector2.one);SetBar(lowerBar,Vector2.zero,new Vector2(1,rect.yMin));
            SetBar(leftBar,Vector2.zero,new Vector2(rect.xMin,1));SetBar(rightBar,new Vector2(rect.xMax,0),Vector2.one);
        }
        private void BeginPixelCinema()
        {
            previousCameraRect=worldCamera.rect;previousCameraTarget=worldCamera.targetTexture;previousCameraAspect=worldCamera.aspect;
            cinemaPixelCamera=worldCamera.GetComponent<PixelPerfectCamera>();
            previousPixelEnabled=cinemaPixelCamera!=null&&cinemaPixelCamera.enabled;
            // Keep the gameplay camera's actual integer upscale, not the display resolution.
            cinemaPixelScale=previousPixelEnabled?Mathf.Max(1,cinemaPixelCamera.pixelRatio):1;
            // Pixel Perfect rewrites orthographicSize before rendering; the continuous zoom
            // therefore needs its own equally low-resolution target, with the same Point upscale.
            if(cinemaPixelCamera!=null)cinemaPixelCamera.enabled=false;
            cinemaScreen=new GameObject("Desenlace - mundo pixel art",typeof(RectTransform),typeof(Canvas));
            cinemaScreen.transform.SetParent(transform,false);
            var canvas=cinemaScreen.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=short.MinValue;
            // URP needs a screen-target camera to present overlay UI when the world camera
            // renders offscreen. It draws no world geometry and has no AudioListener.
            var output=new GameObject("Presentacion del desenlace",typeof(Camera),typeof(UniversalAdditionalCameraData));output.transform.SetParent(cinemaScreen.transform,false);
            var presentation=output.GetComponent<Camera>();presentation.cullingMask=0;presentation.clearFlags=CameraClearFlags.SolidColor;presentation.backgroundColor=Color.black;
            presentation.depth=worldCamera.depth+1;presentation.targetDisplay=worldCamera.targetDisplay;presentation.allowHDR=false;presentation.allowMSAA=false;
            var image=new GameObject("Imagen del mundo",typeof(RectTransform),typeof(RawImage));image.transform.SetParent(cinemaScreen.transform,false);
            cinemaView=image.GetComponent<RawImage>();cinemaView.raycastTarget=false;
            UpdatePixelCinemaRect(previousCameraRect);
        }
        private void UpdatePixelCinemaRect(Rect rect)
        {
            // Letterboxing removes pixel rows rather than rendering additional detail.
            // Even dimensions mirror URP's UpscaleRenderTexture sizing during gameplay.
            int width=Mathf.Max(2,Mathf.FloorToInt(Screen.width*rect.width/cinemaPixelScale)/2*2);
            int height=Mathf.Max(2,Mathf.FloorToInt(Screen.height*rect.height/cinemaPixelScale)/2*2);
            if(cinemaTexture==null||cinemaTexture.width!=width||cinemaTexture.height!=height)
            {
                var old=cinemaTexture;
                cinemaTexture=new RenderTexture(width,height,24){name="Desenlace pixel art",filterMode=FilterMode.Point,antiAliasing=1,useMipMap=false,autoGenerateMips=false};
                cinemaTexture.Create();worldCamera.targetTexture=cinemaTexture;cinemaView.texture=cinemaTexture;
                if(old!=null){old.Release();Destroy(old);}
            }
            var view=cinemaView.rectTransform;view.anchorMin=rect.min;view.anchorMax=rect.max;view.offsetMin=view.offsetMax=Vector2.zero;
            worldCamera.rect=new Rect(0,0,1,1);
            // Preserve the original cinematic composition independently of rounded RT dimensions.
            worldCamera.aspect=Screen.width*rect.width/(Screen.height*rect.height);
        }
        private void ReleasePixelCinema()
        {
            if(cinemaScreen==null)return;
            if(worldCamera!=null){worldCamera.targetTexture=previousCameraTarget;worldCamera.rect=previousCameraRect;worldCamera.aspect=previousCameraAspect;}
            if(cinemaPixelCamera!=null)cinemaPixelCamera.enabled=previousPixelEnabled;
            Destroy(cinemaScreen);cinemaScreen=null;cinemaView=null;
            if(cinemaTexture!=null){cinemaTexture.Release();Destroy(cinemaTexture);cinemaTexture=null;}
        }
        private static void SetBar(RectTransform bar,Vector2 min,Vector2 max){bar.anchorMin=min;bar.anchorMax=max;bar.offsetMin=bar.offsetMax=Vector2.zero;}
        private IEnumerator ShowPage(string text,float hold,int fontSize)
        {
            story.text=text;story.fontSize=fontSize;textGroup.alpha=0;
            for(float t=0;t<1.2f;t+=Time.deltaTime){textGroup.alpha=Mathf.SmoothStep(0,1,t/1.2f);yield return null;}textGroup.alpha=1;
            yield return new WaitForSeconds(hold);
            for(float t=0;t<1.2f;t+=Time.deltaTime){textGroup.alpha=1-Mathf.SmoothStep(0,1,t/1.2f);yield return null;}textGroup.alpha=0;
            yield return new WaitForSeconds(.5f);
        }
        public void ReturnToMenu(){if(leaving||CurrentStep!=Step.Completed)return;leaving=true;StartCoroutine(Leave());}
        private static void RecordCompletion(){LateChapters.Progress.Finale.Complete();PlayerPrefs.SetInt("FrecuenciaCero.Progress.GameCompleted",1);PlayerPrefs.Save();}
        public void SkipCredits()
        {
            if(leaving||CurrentStep!=Step.Credits)return;
            leaving=true;skipCreditsButton.GetComponent<Button>().interactable=false;
            var click=skipCreditsButton.AddComponent<DialogueTextAudio>();click.ElectronicCue(true);
            if(conclusion!=null)StopCoroutine(conclusion);
            RecordCompletion();StartCoroutine(Leave());
        }
        private IEnumerator Leave()
        {
            float initial=musicGain;for(float t=0;t<.8f;t+=Time.unscaledDeltaTime){float k=Mathf.SmoothStep(0,1,t/.8f);musicGain=initial*(1-k);if(textGroup!=null)textGroup.alpha=1-k;if(skipFade!=null)skipFade.alpha=1-k;yield return null;}music.Stop();music.volume=0;
            Release();RetenMission.ResetSession();RetenTravel.Reset();HudVisibility.ResetSession();Time.timeScale=1;SceneManager.LoadScene("Assets/Scenes/MainMenu.unity");
        }
        private void Release(){ReleasePixelCinema();hud?.Dispose();hud=null;if(floorClamp!=null)floorClamp.enabled=oldFloorClamp;if(leo!=null){leo.Cinematic=oldCinematic;leo.GetComponent<LeoMovement>().enabled=oldMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}}
        private void OnDestroy(){if(music!=null)music.Stop();if(running)Release();if(data!=null&&data.creditsFont==null&&elegant!=null)Destroy(elegant);}
    }
}
