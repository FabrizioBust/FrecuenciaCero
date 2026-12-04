using UnityEngine;

namespace FrecuenciaCero
{
    // Only the approach scene. No receiver puzzle, tower interiors or Heraldo activation.
    [DefaultExecutionOrder(60),DisallowMultipleComponent]
    public sealed class MountainAscent : MonoBehaviour
    {
        public const string Objective="Llega al origen de la señal";
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private SpriteRenderer distantLandscape;
        [SerializeField] private Transform beacon;
        [SerializeField] private Vector2 beaconLocal;
        [SerializeField] private float startX,endX;
        [SerializeField] private AudioClip[] voices=new AudioClip[0];
        private NarrativeDirector narrative;
        private AudioSource radioVoice;
        private float nextVoice;
        public float Progress => leo!=null?Mathf.InverseLerp(startX,endX,leo.transform.position.x):0;
        private void Start()
        {
            LateChapters.Progress.StartAscent();narrative=FindAnyObjectByType<NarrativeDirector>();
            var obj=new GameObject("Fragmentos de radio",typeof(AudioSource));obj.transform.SetParent(transform,false);
            radioVoice=obj.GetComponent<AudioSource>();radioVoice.playOnAwake=false;radioVoice.loop=false;radioVoice.spatialBlend=0;
            nextVoice=Time.time+5;
        }
        private void Update()
        {
            if(radioVoice==null||GameplayPause.IsPaused)return;
            radioVoice.volume=MenuPreferences.EffectsVolume*.22f;
            if(leo==null||leo.Dead||leo.Cinematic||narrative!=null&&narrative.IsOpen){radioVoice.Stop();return;}
            if(Time.time<nextVoice||radioVoice.isPlaying)return;
            for(int i=0;i<voices.Length;i++)
            {
                string key="n4_ambient_voice_"+i;
                if(Progress<(i==0 ? .32f : .78f)||FunicularState.Seen(key)||voices[i]==null||DialogueTextAudio.IsSpeechClip(voices[i]))continue;
                FunicularState.MarkSeen(key);radioVoice.PlayOneShot(voices[i]);nextVoice=Time.time+18;break;
            }
        }
        private void LateUpdate()
        {
            if(worldCamera==null||distantLandscape==null||beacon==null)return;
            float halfY=worldCamera.orthographicSize,halfX=halfY*worldCamera.aspect;
            Vector2 wanted=new Vector2(Mathf.Lerp(.62f,.5f,Progress)*halfX,halfY*.72f);
            var bounds=distantLandscape.sprite.bounds;
            float coverX=(halfX-wanted.x+.2f)/Mathf.Max(.1f,bounds.max.x-beaconLocal.x);
            float coverY=(halfY+wanted.y+.2f)/Mathf.Max(.1f,beaconLocal.y-bounds.min.y);
            float scale=Mathf.Max(Mathf.Lerp(1.15f,1.55f,Progress),coverX,coverY);
            distantLandscape.transform.localScale=Vector3.one*scale;
            distantLandscape.transform.position=worldCamera.transform.position+new Vector3(wanted.x-beaconLocal.x*scale,wanted.y-beaconLocal.y*scale,10);
            beacon.localPosition=beaconLocal;
        }
        private void OnDisable(){radioVoice?.Stop();}
    }
}
