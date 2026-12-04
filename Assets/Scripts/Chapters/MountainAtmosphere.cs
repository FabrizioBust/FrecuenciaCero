using UnityEngine;

namespace FrecuenciaCero
{
    // Local mountain ambience only. No music, enemies, global sources, or inventory changes.
    [DisallowMultipleComponent]
    public sealed class MountainAtmosphere : MonoBehaviour
    {
        [SerializeField] private Transform leo, lookout;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private SpriteRenderer[] fog = new SpriteRenderer[0];
        [SerializeField] private AudioClip[] interference = new AudioClip[0];
        [SerializeField] private string objectiveKey="mountain_lookout",objectiveText="Seguir la ladera hasta el mirador";
        [SerializeField,Min(1)] private float signalRadius=10;
        [SerializeField,Range(0,1)] private float windLevel=.16f;
        private Vector3[] fogOrigins;
        private Vector3 cameraOrigin;
        private AudioSource wind, signal;
        private AudioClip windClip;
        private NarrativeDirector narrative;
        private SurvivalPlayer player;
        private float startedAt, nextWind, nextSignal, windGain;
        private int lastInterference, signalBand;
        private bool ending;
        private bool naturalOnly;

        private void Start()
        {
            startedAt = Time.time; nextWind = startedAt+3.5f; nextSignal = startedAt+5;
            player = leo != null ? leo.GetComponent<SurvivalPlayer>() : null;
            narrative = FindAnyObjectByType<NarrativeDirector>();
            cameraOrigin = worldCamera != null ? worldCamera.transform.position : Vector3.zero;
            fogOrigins = new Vector3[fog.Length];
            for(int i=0;i<fog.Length;i++) if(fog[i]!=null) fogOrigins[i]=fog[i].transform.position;
            wind = MakeSource("Viento de montaña"); signal = MakeSource("Interferencias del mirador");
            windClip = MakeWind(); wind.clip = windClip;
            RetenMission.Session.Objectives.Set(objectiveKey,objectiveText);
        }
        private AudioSource MakeSource(string label)
        {
            var obj = new GameObject(label,typeof(AudioSource)); obj.transform.SetParent(transform,false);
            var source = obj.GetComponent<AudioSource>(); source.playOnAwake=false;source.loop=false;source.spatialBlend=0; return source;
        }
        private void Update()
        {
            if (GameplayPause.IsPaused || wind == null) return;
            windGain = Mathf.MoveTowards(windGain,ending&&!naturalOnly?0:windLevel,Time.deltaTime*.18f);
            wind.volume = MenuPreferences.EffectsVolume*windGain;
            signal.volume = MenuPreferences.EffectsVolume;
            if(Time.time>=nextWind)
            {
                if(!ending||naturalOnly)wind.Play(); nextWind=Time.time+windClip.length+Random.Range(6,11);
            }
            if (ending) return;
            bool speaking = narrative != null && narrative.IsOpen || player != null && player.Cinematic;
            if(speaking) { signal.Stop(); return; }
            if(leo==null||lookout==null||interference.Length==0||Time.time<startedAt+4) return;
            float approach = Mathf.Clamp01(1-Vector2.Distance(leo.position,lookout.position)/signalRadius);
            int band=approach>.7f?2:approach>.2f?1:0;
            if(band>signalBand) { signalBand=band;nextSignal=Mathf.Min(nextSignal,Time.time); }
            if(approach<=0||Time.time<nextSignal||signal.isPlaying) return;
            var clip=interference[lastInterference++%interference.Length];
            if(clip!=null) signal.PlayOneShot(clip,Mathf.Lerp(.035f,.16f,approach*approach));
            nextSignal=Time.time+Mathf.Lerp(14,5,approach);
        }
        private void LateUpdate()
        {
            if (fogOrigins==null||GameplayPause.IsPaused) return;
            Vector3 cameraShift = worldCamera != null ? worldCamera.transform.position-cameraOrigin : Vector3.zero;
            for(int i=0;i<fog.Length;i++)
                if(fog[i]!=null) fog[i].transform.position=fogOrigins[i]+new Vector3(Mathf.Sin(Time.time*.07f+i)*.38f,Mathf.Sin(Time.time*.045f+i)*.04f,0)+cameraShift*(.06f+i*.03f);
        }
        // Same filtered-noise approach as ChapterAudio, shaped into long, quiet wind gusts.
        // No recording of wind exists in the project; do not mislabel river or vehicle recordings.
        private static AudioClip MakeWind()
        {
            const int rate=22050, seconds=12;
            var data=new float[rate*seconds]; var random=new System.Random(4172); float low=0, mid=0, peak=.001f;
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)rate, noise=(float)random.NextDouble()*2-1;
                low=Mathf.Lerp(low,noise,.018f);mid=Mathf.Lerp(mid,noise,.18f);
                float envelope=Mathf.SmoothStep(0,1,Mathf.Min(t,seconds-t)/1.2f)*(.55f+.2f*Mathf.Sin(t*.8f)+.15f*Mathf.Sin(t*1.7f));
                data[i]=(low*.65f+(mid-low)*.35f)*envelope; peak=Mathf.Max(peak,Mathf.Abs(data[i]));
            }
            for(int i=0;i<data.Length;i++) data[i]*=.62f/peak;
            var clip=AudioClip.Create("Viento filtrado de montaña",data.Length,1,rate,false);clip.SetData(data,0);return clip;
        }
        public void EndAmbience() { ending=true;signal?.Stop(); }
        public void RestoreNaturalAmbience(){ending=true;naturalOnly=true;windLevel=.055f;signal?.Stop();}
        private void OnDisable() { wind?.Stop();signal?.Stop(); }
        private void OnDestroy() { if(windClip!=null) Destroy(windClip); }
    }
}
