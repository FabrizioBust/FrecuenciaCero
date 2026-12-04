using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    public sealed class FinalRepairPanel : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        private SurvivalPlayer leo;
        private LeoMovement movement;
        private FinalePresentationData data;
        private Action completed;
        private IDisposable hud;
        private bool closed,ownsControl,oldMovement,oldCinematic;
        private GameObject ownEvents,previousSelection;
        private readonly RectTransform[] ports=new RectTransform[3],handles=new RectTransform[3];
        private readonly CableGraphic[] cables=new CableGraphic[3];
        private readonly int[] connections={-1,-1,-1};
        private readonly Vector2[] starts={new Vector2(-350,120),new Vector2(-350,20),new Vector2(-350,-80)};
        private readonly Color[] colors={new Color(.85f,.28f,.2f),new Color(.3f,.64f,.88f),new Color(.86f,.76f,.34f)};
        private Slider dial;
        private Text status,frequency;
        private Image signal,spark;
        private Button stabilize,restart;
        private DialogueTextAudio sound;
        private float stable,sparkUntil;
        public RectTransform WorkArea { get; private set; }
        public float CurrentMHz=>data.frequency.minimumMHz+dial.value*data.frequency.stepMHz;
        private FinaleProgress Progress=>LateChapters.Progress.Finale;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]private static void Reset(){IsOpen=false;}
        public static FinalRepairPanel Open(SurvivalPlayer player,FinalePresentationData config,Action done)
        {
            if(IsOpen||player==null||config==null||!player.CanAct||LateChapters.Progress.Finale.TransmissionRestored)return null;
            var obj=new GameObject("Caja de conexiones — reparación final",typeof(RectTransform),typeof(FinalRepairPanel));
            var panel=obj.GetComponent<FinalRepairPanel>();panel.leo=player;panel.data=config;panel.completed=done;panel.Build();IsOpen=true;return panel;
        }
        private void Build()
        {
            movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;ownsControl=true;
            leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
            IndustrialUi.Canvas(gameObject,32000);IndustrialUi.Box(transform,"Velo",Vector2.zero,Vector2.one*4000,new Color(0,0,0,.72f));
            var body=IndustrialUi.Box(transform,"Caja industrial",Vector2.zero,new Vector2(1260,890),Color.white);var image=body.GetComponent<Image>();image.sprite=data.cabinet;image.color=Color.white;
            IndustrialUi.Box(body,"Contraste",Vector2.zero,new Vector2(1190,830),new Color(.015f,.025f,.03f,.68f));
            IndustrialUi.Label(body,"TRANSMISOR PRINCIPAL · RECONEXIÓN",30,new Vector2(0,365),new Vector2(1140,55));
            IndustrialUi.Label(body,"Arrastra A → A, B → B y C → C. Puedes volver a mover cualquier extremo.",23,new Vector2(0,312),new Vector2(1130,55));
            WorkArea=IndustrialUi.Box(body,"Cableado",new Vector2(0,82),new Vector2(1050,400),new Color(.025f,.038f,.04f,.7f));
            float[] portY={20,-80,120};string[] labels={"ALIMENTACIÓN A","PORTADORA B","TIERRA C"};
            for(int i=0;i<3;i++)
            {
                var source=IndustrialUi.Box(WorkArea,"Origen "+i,starts[i],new Vector2(44,44),colors[i]*.7f);IndustrialUi.Label(source,((char)('A'+i)).ToString(),23,Vector2.zero,new Vector2(42,42));
                ports[i]=IndustrialUi.Box(WorkArea,"Terminal "+i,new Vector2(350,portY[i]),new Vector2(60,48),colors[i]*.62f);
                IndustrialUi.Label(WorkArea,labels[i],16,new Vector2(440,portY[i]),new Vector2(164,44));
                var wire=new GameObject("Cable "+i,typeof(RectTransform),typeof(CableGraphic));wire.transform.SetParent(WorkArea,false);var r=wire.GetComponent<RectTransform>();r.sizeDelta=WorkArea.sizeDelta;cables[i]=wire.GetComponent<CableGraphic>();cables[i].raycastTarget=false;
                Vector2 end=Progress.Circuit(i)?ports[i].anchoredPosition:starts[i]+new Vector2(150,-25);
                connections[i]=Progress.Circuit(i)?i:-1;
                handles[i]=IndustrialUi.Box(WorkArea,"Extremo "+i,end,new Vector2(38,38),colors[i]);IndustrialUi.Label(handles[i],((char)('A'+i)).ToString(),22,Vector2.zero,new Vector2(36,36));
                var handle=handles[i].gameObject.AddComponent<WireDragHandle>();handle.Panel=this;handle.Index=i;UpdateCable(i);
            }
            status=IndustrialUi.Label(body,"Reconecta los tres circuitos.",23,new Vector2(0,-143),new Vector2(1130,45));
            frequency=IndustrialUi.Label(body,"",26,new Vector2(-250,-210),new Vector2(540,45));
            var track=IndustrialUi.Box(body,"Dial de frecuencia",new Vector2(-220,-262),new Vector2(510,22),new Color(.14f,.2f,.2f));dial=track.gameObject.AddComponent<Slider>();dial.minValue=0;dial.maxValue=Mathf.RoundToInt((data.frequency.maximumMHz-data.frequency.minimumMHz)/data.frequency.stepMHz);dial.wholeNumbers=true;
            var knob=IndustrialUi.Box(track,"Ajuste",Vector2.zero,new Vector2(18,40),new Color(.85f,.85f,.75f));dial.handleRect=knob;dial.targetGraphic=knob.GetComponent<Image>();dial.value=Mathf.RoundToInt((Progress.TunedMHz-data.frequency.minimumMHz)/data.frequency.stepMHz);
            dial.onValueChanged.AddListener(_=>{stable=0;Progress.Tune(CurrentMHz);});
            IndustrialUi.Label(body,"Referencia del receptor: "+data.frequency.targetMHz.ToString("F1")+" MHz",19,new Vector2(-240,-308),new Vector2(570,34));
            var meter=IndustrialUi.Box(body,"Medidor analógico",new Vector2(335,-212),new Vector2(270,12),new Color(.13f,.18f,.18f));
            signal=IndustrialUi.Box(meter,"Señal",Vector2.zero,new Vector2(270,12),new Color(.5f,.8f,.56f)).GetComponent<Image>();signal.rectTransform.pivot=new Vector2(0,.5f);signal.rectTransform.anchorMin=signal.rectTransform.anchorMax=new Vector2(0,.5f);signal.rectTransform.anchoredPosition=Vector2.zero;
            stabilize=IndustrialUi.Button(body,"ESTABILIZAR",new Vector2(330,-277),new Vector2(300,55),Stabilize);
            restart=IndustrialUi.Button(body,"REINICIAR TRANSMISOR",new Vector2(-190,-375),new Vector2(490,58),Restart);
            IndustrialUi.Button(body,"VOLVER · ESC",new Vector2(355,-375),new Vector2(280,58),()=>Close(false));
            spark=IndustrialUi.Box(WorkArea,"Chispazo",Vector2.zero,new Vector2(8,26),new Color(1,.79f,.35f)).GetComponent<Image>();spark.raycastTarget=false;spark.enabled=false;
            sound=gameObject.AddComponent<DialogueTextAudio>();
            if(EventSystem.current==null){ownEvents=new GameObject("EventSystem de reparación",typeof(EventSystem),typeof(InputSystemUIInputModule));ownEvents.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();}
            previousSelection=EventSystem.current.currentSelectedGameObject;EventSystem.current.SetSelectedGameObject(dial.gameObject);
        }
        public void BeginWireDrag(int index){connections[index]=-1;Progress.SetCircuit(index,false);stable=0;}
        public void DragWire(int index,Vector2 point){handles[index].anchoredPosition=point;UpdateCable(index);}
        public void EndWireDrag(int index,Vector2 screen,Camera camera)
        {
            int terminal=-1;for(int i=0;i<3;i++)if(RectTransformUtility.RectangleContainsScreenPoint(ports[i],screen,camera)){terminal=i;break;}
            PlaceWire(index,terminal);
        }
        public void PlaceWire(int index,int terminal)
        {
            if(terminal>=0)for(int other=0;other<3;other++)if(other!=index&&connections[other]==terminal)
            {connections[other]=-1;Progress.SetCircuit(other,false);handles[other].anchoredPosition=starts[other]+new Vector2(150,-25);UpdateCable(other);}
            connections[index]=terminal;if(terminal>=0)handles[index].anchoredPosition=ports[terminal].anchoredPosition;
            bool correct=terminal==index;Progress.SetCircuit(index,correct);UpdateCable(index);sound.ElectronicCue(correct);
            status.text=terminal<0?"Cable suelto. Arrastra el extremo hasta su terminal.":correct?Progress.AllCircuits?"Tres circuitos restaurados. Estabiliza la frecuencia.":"Circuito conectado. Continúa con los restantes.":"Terminal incorrecto. Vuelve a arrastrar este extremo; no hay penalización.";
            if(terminal>=0){spark.rectTransform.anchoredPosition=handles[index].anchoredPosition;sparkUntil=Time.time+.18f;}
        }
        private void UpdateCable(int index){cables[index].SetEndpoints(starts[index],handles[index].anchoredPosition,connections[index]>=0&&connections[index]!=index?new Color(1,.45f,.18f):colors[index]);}
        private void Update()
        {
            if(closed||dial==null||GameplayPause.InputsBlocked)return;
            dial.interactable=Progress.AllCircuits;
            stable=Progress.AllCircuits&&data.frequency.Matches(CurrentMHz)?Mathf.Min(data.frequency.stableSeconds,stable+Time.deltaTime):0;
            frequency.text=CurrentMHz.ToString("F1")+" MHz · "+(Progress.FrequencyStable?"ESTABLE":"AJUSTAR");
            signal.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,270*data.frequency.Strength(CurrentMHz));
            stabilize.interactable=Progress.AllCircuits&&stable>=data.frequency.stableSeconds&&!Progress.FrequencyStable;restart.interactable=Progress.AllCircuits&&Progress.FrequencyStable;
            spark.enabled=Time.time<sparkUntil;
            if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)Close(false);
        }
        private void Stabilize(){if(!Progress.AllCircuits||stable<data.frequency.stableSeconds||!data.frequency.Matches(CurrentMHz))return;Progress.Stabilize();sound.ElectronicCue(true);status.text="Frecuencia estabilizada. Acciona el reinicio final.";}
        private void Restart(){if(Progress.Restart())Close(true);}
        public void Close(bool repaired)
        {if(closed)return;closed=true;Release();Destroy(gameObject);if(repaired)completed?.Invoke();}
        private void Release()
        {
            if(!ownsControl)return;ownsControl=false;IsOpen=false;hud?.Dispose();hud=null;
            if(leo!=null){leo.Cinematic=oldCinematic;movement.enabled=oldMovement;movement.IsBlocked=false;}
            if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(previousSelection);if(ownEvents!=null)Destroy(ownEvents);
        }
        private void OnDisable(){Release();}
        private void OnDestroy(){Release();}
    }
}
