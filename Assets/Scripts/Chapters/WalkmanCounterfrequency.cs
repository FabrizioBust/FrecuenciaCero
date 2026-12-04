using UnityEngine;
using UnityEngine.InputSystem;

namespace FrecuenciaCero
{
    [DisallowMultipleComponent, RequireComponent(typeof(SurvivalPlayer))]
    public sealed class WalkmanCounterfrequency : MonoBehaviour
    {
        [SerializeField, Min(.1f)] private float chargeSeconds = .65f;
        [SerializeField, Min(1)] private float radius = 4.7f;
        [SerializeField] private Sprite hudIcon;
        private SurvivalPlayer player;
        private InputAction emission;
        private AudioSource source;
        private AudioClip pulse;
        private float charge;
        public bool IsEmitting { get; private set; }
        public float CooldownRemaining => Mathf.Max(0,LateChapters.Progress.Herald.PulseReadyAt-Time.time);
        public float CooldownDuration => HeraldProgress.PulseCooldownSeconds;
        public int PulsesEmitted { get; private set; }
        private void Awake()
        {
            player=GetComponent<SurvivalPlayer>();emission=new InputAction("WalkmanM80",InputActionType.Button,"<Keyboard>/c");
            var hud=GetComponent<M80Hud>();if(hud==null)hud=gameObject.AddComponent<M80Hud>();hud.Bind(this,hudIcon);
            var audio=new GameObject("Emisor M-80",typeof(AudioSource));audio.transform.SetParent(transform,false);
            source=audio.GetComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;
            const int rate=22050;var samples=new float[(int)(rate*.55f)];
            for(int i=0;i<samples.Length;i++)
            {float t=i/(float)rate;float envelope=Mathf.Sin(Mathf.PI*i/(samples.Length-1));samples[i]=(Mathf.Sin(t*440*2*Mathf.PI)+.25f*Mathf.Sin(t*447*2*Mathf.PI))*envelope*.12f;}
            pulse=AudioClip.Create("Pulso de contrafrecuencia M-80",samples.Length,1,rate,false);pulse.SetData(samples,0);
        }
        private void OnEnable(){emission?.Enable();}
        private void Update()
        {
            source.volume=MenuPreferences.EffectsVolume*.35f;
            if(GameplayPause.InputsBlocked){return;}
            if(!player.CanAct||player.Aiming){charge=0;IsEmitting=false;return;}
            if(emission.WasPressedThisFrame()&&!IsEmitting)
            {
                if(!LateChapters.Progress.Herald.ModuleInstalled)return;
                if(CooldownRemaining>0){SurvivalPlayer.Notify("M-80 recargando: "+Mathf.CeilToInt(CooldownRemaining)+" s");return;}
                IsEmitting=true;charge=0;SurvivalPlayer.Notify("Emitiendo contrafrecuencia...");
            }
            if(!IsEmitting)return;
            charge+=Time.deltaTime;
            if(charge<chargeSeconds)return;
            IsEmitting=false;charge=0;
            if(!LateChapters.Progress.Herald.TryPulse(Time.time))return;
            PulsesEmitted++;source.PlayOneShot(pulse);
            var boss=FindAnyObjectByType<TowerFinalBoss>();
            // A Deep encounter is an exclusive target domain. A Herald pulse never broadcasts boss damage.
            if(boss!=null&&boss.EncounterActive)boss.ReceiveCounterfrequency(transform.position,radius);
            else
            {
                foreach(var encounter in FindObjectsByType<HeraldEncounter>())encounter.ReceiveCounterfrequency(transform.position,radius);
                foreach(var sentinel in FindObjectsByType<TowerSignalSentinel>())sentinel.ReceiveCounterfrequency(transform.position,radius);
            }
            SurvivalPlayer.Notify("Pulso M-80 emitido · recarga: 6 s");
        }
        private void OnDisable(){emission?.Disable();IsEmitting=false;charge=0;source?.Stop();}
        private void OnDestroy(){emission?.Dispose();if(pulse!=null)Destroy(pulse);}
    }
}
