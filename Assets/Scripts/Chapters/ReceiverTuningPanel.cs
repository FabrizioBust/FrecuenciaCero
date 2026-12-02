using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Stationary first receiver: a real dial, signal meter and timed stable identification.
    // No portable receiver, location puzzle or Heraldo behavior is introduced here.
    public sealed class ReceiverTuningPanel : MonoBehaviour
    {
        public static bool IsOpen {get;private set;}
        private SurvivalPlayer leo;
        private LeoMovement movement;
        private RadioTransmissionDefinition definition;
        private Slider dial;
        private Image signalMeter,stabilityMeter;
        private Text frequency,status;
        private Button identify;
        private AudioSource noise;
        private Action onIdentified;
        private IDisposable hud;
        private GameObject previousSelection,ownEvents;
        private bool ownsControl,oldMovement,oldCinematic,closed;
        private float stable;
        private int openedFrame;
        public float FrequencyMHz=>definition!=null&&dial!=null?definition.minimumMHz+dial.value*definition.stepMHz:0;
        public bool CanIdentify=>definition!=null&&definition.Matches(FrequencyMHz)&&stable>=definition.stableSeconds&&!LateChapters.Progress.Preparation.FrequencyIdentified;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOpen(){IsOpen=false;}
        public static ReceiverTuningPanel Open(SurvivalPlayer player,RadioTransmissionDefinition transmission,Action completed)
        {
            if(IsOpen||player==null||transmission==null||!player.CanAct)return null;
            var root=new GameObject("Receptor de la caseta",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(ReceiverTuningPanel));
            var panel=root.GetComponent<ReceiverTuningPanel>();panel.leo=player;panel.definition=transmission;panel.onIdentified=completed;
            panel.Build();IsOpen=true;return panel;
        }
        private void Build()
        {
            movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;ownsControl=true;
            leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;
            hud=HudVisibility.HideForCinematic();openedFrame=Time.frameCount;
            var canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32000;
            var scaler=GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            RectTransform veil=Box(transform,"Velo",Vector2.zero,new Vector2(4000,4000),new Color(0,0,0,.68f));
            veil.GetComponent<Image>().raycastTarget=true;
            var body=Box(transform,"Receptor analógico",Vector2.zero,new Vector2(1060,620),new Color(.035f,.05f,.055f,.98f));
            Label(body,"RECEPTOR — IDENTIFICACIÓN DE PORTADOR",30,new Vector2(0,248),new Vector2(990,55));
            Label(body,"Ajusta la frecuencia. Mantén una señal estable y confirma la identificación.",23,new Vector2(0,192),new Vector2(970,55));
            frequency=Label(body,"",52,new Vector2(0,116),new Vector2(900,70));
            Label(body,"88 MHz",20,new Vector2(-414,42),new Vector2(130,30));Label(body,"108 MHz",20,new Vector2(414,42),new Vector2(130,30));
            var track=Box(body,"Escala de frecuencia",new Vector2(0,0),new Vector2(850,24),new Color(.14f,.2f,.2f));
            dial=track.gameObject.AddComponent<Slider>();dial.direction=Slider.Direction.LeftToRight;dial.minValue=0;
            dial.maxValue=Mathf.RoundToInt((definition.maximumMHz-definition.minimumMHz)/definition.stepMHz);dial.wholeNumbers=true;
            var handle=Box(track,"Dial",Vector2.zero,new Vector2(18,44),new Color(.82f,.84f,.78f));dial.handleRect=handle;dial.targetGraphic=handle.GetComponent<Image>();
            var p=LateChapters.Progress.Preparation;
            dial.value=Mathf.RoundToInt(((p.FrequencyIdentified?definition.targetMHz:p.TunedMHz)-definition.minimumMHz)/definition.stepMHz);
            dial.interactable=!p.FrequencyIdentified;
            dial.onValueChanged.AddListener(_=>{stable=0;LateChapters.Progress.Preparation.Tune(FrequencyMHz);});
            Label(body,"INTENSIDAD",19,new Vector2(-360,-68),new Vector2(180,32));
            signalMeter=Meter(body,"Intensidad",new Vector2(105,-68));
            Label(body,"ESTABILIDAD",19,new Vector2(-360,-118),new Vector2(180,32));
            stabilityMeter=Meter(body,"Estabilidad",new Vector2(105,-118));
            status=Label(body,"",22,new Vector2(0,-172),new Vector2(950,42));
            identify=Button(body,"IDENTIFICAR SEÑAL",new Vector2(-220,-246),TryIdentify);
            Button(body,"VOLVER",new Vector2(285,-246),()=>Close(false));
            Label(transform,"Ratón o flechas: ajustar  ·  E / botón: identificar  ·  Esc: volver",22,new Vector2(0,-360),new Vector2(1400,45));
            if(EventSystem.current==null)
            {ownEvents=new GameObject("EventSystem del receptor",typeof(EventSystem),typeof(InputSystemUIInputModule));ownEvents.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();}
            previousSelection=EventSystem.current.currentSelectedGameObject;EventSystem.current.SetSelectedGameObject(dial.gameObject);
            noise=gameObject.AddComponent<AudioSource>();noise.playOnAwake=false;noise.spatialBlend=0;noise.loop=true;noise.clip=definition.interference;
            if(noise.clip!=null&&!p.FrequencyIdentified)noise.Play();
        }
        private static RectTransform Box(Transform parent,string label,Vector2 position,Vector2 size,Color color)
        {
            var obj=new GameObject(label,typeof(RectTransform),typeof(Image));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;
            obj.GetComponent<Image>().color=color;return rect;
        }
        private static Text Label(Transform parent,string content,int size,Vector2 position,Vector2 bounds)
        {
            var obj=new GameObject(content,typeof(RectTransform),typeof(Text));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.sizeDelta=bounds;rect.anchoredPosition=position;
            var text=obj.GetComponent<Text>();text.text=content;text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=size;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.83f,.86f,.8f);text.raycastTarget=false;return text;
        }
        private static Image Meter(Transform parent,string label,Vector2 position)
        {
            var frame=Box(parent,label,position,new Vector2(600,18),new Color(.12f,.16f,.16f));
            var fill=Box(frame,"Nivel",Vector2.zero,new Vector2(600,18),new Color(.45f,.76f,.59f));fill.pivot=new Vector2(0,.5f);fill.anchorMin=fill.anchorMax=new Vector2(0,.5f);fill.anchoredPosition=Vector2.zero;
            return fill.GetComponent<Image>();
        }
        private static Button Button(Transform parent,string label,Vector2 position,UnityEngine.Events.UnityAction action)
        {
            var rect=Box(parent,label,position,new Vector2(400,55),new Color(.16f,.22f,.21f));var button=rect.gameObject.AddComponent<Button>();
            Label(rect,label,24,Vector2.zero,new Vector2(390,50));button.onClick.AddListener(action);return button;
        }
        private void Update()
        {
            if(closed||definition==null||dial==null||GameplayPause.InputsBlocked)return;
            var p=LateChapters.Progress.Preparation;
            stable=definition.Matches(FrequencyMHz)?Mathf.Min(definition.stableSeconds,stable+Time.deltaTime):0;
            float strength=definition.Strength(FrequencyMHz);
            frequency.text=FrequencyMHz.ToString("F1",CultureInfo.GetCultureInfo("es-PE"))+" MHz";
            signalMeter.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,600*strength);
            stabilityMeter.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,600*Mathf.Clamp01(stable/definition.stableSeconds));
            status.text=p.FrequencyIdentified?"PORTADOR ANÓMALO IDENTIFICADO":CanIdentify?"Señal estable. Puedes identificar el portador.":definition.Matches(FrequencyMHz)?"Mantén la sintonía...":"Busca el máximo de señal. Consulta el informe técnico de 1980.";
            identify.interactable=CanIdentify;
            if(noise!=null)noise.volume=MenuPreferences.EffectsVolume*Mathf.Lerp(.13f,.025f,strength);
            if(Time.frameCount<=openedFrame+1)return;
            var keyboard=Keyboard.current;if(keyboard==null)return;
            if(keyboard.escapeKey.wasPressedThisFrame){Close(false);return;}
            if(keyboard.eKey.wasPressedThisFrame)TryIdentify();
        }
        private void TryIdentify()
        {
            if(!CanIdentify)return;
            var p=LateChapters.Progress.Preparation;p.Tune(FrequencyMHz);
            if(p.IdentifyFrequency())Close(true);
        }
        public void Close(bool identified=false)
        {
            if(closed)return;closed=true;Release();Destroy(gameObject);if(identified)onIdentified?.Invoke();
        }
        private void Release()
        {
            if(!ownsControl)return;ownsControl=false;IsOpen=false;noise?.Stop();hud?.Dispose();hud=null;
            if(leo!=null){leo.Cinematic=oldCinematic;movement.enabled=oldMovement;movement.IsBlocked=false;}
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(previousSelection);
            if(ownEvents!=null)Destroy(ownEvents);
        }
        private void OnDisable(){Release();}
        private void OnDestroy(){Release();}
    }
}
