using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class RescueHelicopter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer artwork;
        [SerializeField] private Sprite[] rotorFrames=new Sprite[0];
        [SerializeField] private Vector2 start,end;
        private bool flying;
        private float elapsed;
        private AudioSource rotor;
        private AudioClip rotorClip;
        public bool IsFlying=>flying;
        private void Awake()
        {
            artwork.enabled=false;
            rotor=gameObject.AddComponent<AudioSource>();rotor.playOnAwake=false;rotor.loop=true;rotor.spatialBlend=0;
            const int rate=22050;var samples=new float[rate*2];
            for(int i=0;i<samples.Length;i++){float t=i/(float)rate;float blade=Mathf.Pow(.5f+.5f*Mathf.Sin(t*2*Mathf.PI*18),5);samples[i]=(Mathf.Sin(t*2*Mathf.PI*72)*.05f+Mathf.Sin(t*2*Mathf.PI*144)*.02f)*blade;}
            rotorClip=AudioClip.Create("Rotor de rescate distante",samples.Length,1,rate,false);rotorClip.SetData(samples,0);rotor.clip=rotorClip;
        }
        public void Begin(){if(flying)return;flying=true;elapsed=0;artwork.enabled=true;rotor.Play();}
        private void Update()
        {
            if(!flying||GameplayPause.IsPaused)return;elapsed+=Time.deltaTime;
            transform.position=Vector2.Lerp(start,end,Mathf.SmoothStep(0,1,elapsed/50));
            if(rotorFrames.Length>0)artwork.sprite=rotorFrames[Mathf.FloorToInt(elapsed*12)%rotorFrames.Length];
            rotor.volume=MenuPreferences.EffectsVolume*.09f*Mathf.Clamp01(elapsed/3);
        }
        public void Quiet(){rotor.Stop();}
        private void OnDisable(){rotor?.Stop();}
        private void OnDestroy(){if(rotorClip!=null)Destroy(rotorClip);}
    }
}
