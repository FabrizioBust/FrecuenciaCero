using UnityEngine;

namespace FrecuenciaCero
{
    // Scene-owned like BatteryUI. All recharge values come from the existing emitter.
    [DisallowMultipleComponent, RequireComponent(typeof(SurvivalPlayer))]
    public sealed class M80Hud : MonoBehaviour
    {
        public enum Readout { Ready, Emitting, Recharging }
        private WalkmanCounterfrequency controller;
        private SurvivalPlayer player;
        private NarrativeDirector director;
        private Sprite icon;
        private GUIStyle nameStyle,statusStyle,rightStyle,keyStyle;
        private AudioSource confirmation;
        private AudioClip readyTone;
        private bool sampled;
        private float previousRemaining,readyFlashUntil;
        public int ReadySignals { get; private set; }
        public Readout State => controller!=null&&controller.IsEmitting?Readout.Emitting:controller!=null&&controller.CooldownRemaining>0?Readout.Recharging:Readout.Ready;
        public float FillAmount => controller==null?1:Mathf.Clamp01(1-controller.CooldownRemaining/controller.CooldownDuration);
        public float SecondsRemaining => controller!=null?controller.CooldownRemaining:0;
        public bool IsDisplayed => controller!=null&&LateChapters.Progress.Herald.ModuleInstalled&&HudVisibility.IsVisible&&!GameplayPause.IsPaused&&player!=null&&!player.Dead&&!player.Cinematic&&(director==null||!director.IsOpen);
        public void Bind(WalkmanCounterfrequency emitter,Sprite artwork){controller=emitter;icon=artwork;sampled=false;}
        private void Awake()
        {
            player=GetComponent<SurvivalPlayer>();director=FindAnyObjectByType<NarrativeDirector>();
            var child=new GameObject("M-80 — confirmación de carga",typeof(AudioSource));child.transform.SetParent(transform,false);
            confirmation=child.GetComponent<AudioSource>();confirmation.playOnAwake=false;confirmation.loop=false;confirmation.spatialBlend=0;
            const int rate=22050;var samples=new float[(int)(rate*.16f)];
            for(int i=0;i<samples.Length;i++){float t=i/(float)rate;float envelope=Mathf.Sin(Mathf.PI*i/(samples.Length-1));samples[i]=Mathf.Sin(t*(t<.08f?880:1100)*2*Mathf.PI)*envelope*.085f;}
            readyTone=AudioClip.Create("Confirmación electrónica M-80",samples.Length,1,rate,false);readyTone.SetData(samples,0);
        }
        private void Update()
        {
            if(controller==null)return;
            confirmation.volume=MenuPreferences.EffectsVolume*.28f;
            float remaining=controller.CooldownRemaining;
            if(sampled&&previousRemaining>0&&remaining<=0&&LateChapters.Progress.Herald.ModuleInstalled)
            {
                readyFlashUntil=Time.time+.45f;
                if(!player.Dead&&!player.Cinematic&&!GameplayPause.InputsBlocked)
                {confirmation.PlayOneShot(readyTone);ReadySignals++;}
            }
            previousRemaining=remaining;sampled=true;
        }
        private void OnGUI()
        {
            if(!IsDisplayed)return;
            if(nameStyle==null)
            {
                nameStyle=new GUIStyle(GUI.skin.label){fontSize=13,padding=new RectOffset(0,0,0,0)};nameStyle.normal.textColor=new Color(.86f,.89f,.83f);
                statusStyle=new GUIStyle(nameStyle){fontSize=11};rightStyle=new GUIStyle(statusStyle){alignment=TextAnchor.MiddleRight};keyStyle=new GUIStyle(statusStyle){alignment=TextAnchor.MiddleCenter};
            }
            var oldMatrix=GUI.matrix;var oldColor=GUI.color;int oldDepth=GUI.depth;
            float scale=HudLayout.Scale;GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);GUI.depth=-25;
            try
            {
                float x=HudLayout.Margin,y=Screen.height/scale-HudLayout.Margin-62;
                var state=State;Color tint=state==Readout.Recharging?new Color(.78f,.67f,.35f):new Color(.47f,.73f,.5f);
                float glow=state==Readout.Emitting?.35f+.2f*Mathf.Sin(Time.unscaledTime*18):Mathf.Clamp01((readyFlashUntil-Time.time)/.45f)*.35f;
                Draw(new Rect(x,y,208,62),new Color(.025f,.043f,.045f,.94f));
                Draw(new Rect(x,y,208,1),Color.Lerp(new Color(.28f,.37f,.33f),tint,glow));
                Draw(new Rect(x,y,2,62),Color.Lerp(tint,new Color(.85f,1,.88f),glow));
                if(icon!=null){GUI.color=Color.white;GUI.DrawTexture(new Rect(x+9,y+11,33,39),icon.texture,ScaleMode.ScaleToFit,true);}
                GUI.color=Color.white;GUI.Label(new Rect(x+49,y+7,100,19),"M-80",nameStyle);
                Draw(new Rect(x+178,y+7,18,16),new Color(.15f,.21f,.18f));GUI.color=Color.white;GUI.Label(new Rect(x+178,y+7,18,16),"C",keyStyle);
                Draw(new Rect(x+49,y+31,5,5),Color.Lerp(tint,Color.white,glow));
                GUI.color=tint;GUI.Label(new Rect(x+60,y+26,104,18),state==Readout.Ready?"LISTO":state==Readout.Emitting?"EMITIENDO":"RECARGANDO",statusStyle);
                GUI.Label(new Rect(x+156,y+26,40,18),Mathf.CeilToInt(SecondsRemaining)+" s",rightStyle);
                Draw(new Rect(x+49,y+48,147,5),new Color(.15f,.2f,.19f));
                Draw(new Rect(x+49,y+48,147*FillAmount,5),Color.Lerp(tint,Color.white,glow));
            }
            finally{GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.depth=oldDepth;}
        }
        private static void Draw(Rect area,Color color){GUI.color=color;GUI.DrawTexture(area,Texture2D.whiteTexture);}
        private void OnDisable(){confirmation?.Stop();}
        private void OnDestroy(){if(readyTone!=null)Destroy(readyTone);}
    }
}
