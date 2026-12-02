using UnityEngine;

namespace FrecuenciaCero
{
    // Presentation only: never touches Leo, interaction points, Rigidbody2D or colliders.
    [DefaultExecutionOrder(90),DisallowMultipleComponent]
    public sealed class FunicularMotion : MonoBehaviour
    {
        [SerializeField] private FunicularController controller;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Transform cabinArtwork;
        [SerializeField] private MeshRenderer[] windows=new MeshRenderer[0];
        [SerializeField] private Material sparkMaterial;
        [SerializeField] private Vector2 sparkPoint;
        [SerializeField] private AudioClip metalCreak;
        private Material windowMaterial;
        private AudioSource rolling, accents;
        private AudioClip rollingClip;
        private LineRenderer spark;
        private NarrativeDirector narrative;
        private Vector3 cabinOrigin, cameraOffset;
        private float nextCreak,nextSpark,sparkUntil;
        public float TravelDistance {get;private set;}
        public float MotionStrength {get;private set;}

        private void Start()
        {
            if(controller==null||cabinArtwork==null) {enabled=false;return;}
            cabinOrigin=cabinArtwork.localPosition;
            narrative=FindAnyObjectByType<NarrativeDirector>();
            MotionStrength=Mathf.Clamp01(controller.CurrentSpeedKmh/65f);
            if(windows.Length>0 && windows[0]!=null)
            {
                windowMaterial=new Material(windows[0].sharedMaterial);
                foreach(var window in windows) if(window!=null) window.sharedMaterial=windowMaterial;
            }
            rolling=Source("Ruedas y raíles");accents=Source("Estructura del vagón");
            rollingClip=RollingSound();rolling.clip=rollingClip;rolling.loop=true;
            nextCreak=Time.time+4;nextSpark=Time.time+6;
            var obj=new GameObject("Contacto eléctrico",typeof(LineRenderer));obj.transform.SetParent(cabinArtwork,false);obj.transform.localPosition=sparkPoint;
            spark=obj.GetComponent<LineRenderer>();spark.useWorldSpace=false;spark.positionCount=4;spark.sharedMaterial=sparkMaterial;
            spark.startWidth=.012f;spark.endWidth=.003f;spark.startColor=new Color(.65f,.82f,1,.8f);spark.endColor=new Color(.65f,.82f,1,0);
            spark.sortingOrder=-1700;spark.enabled=false;
            spark.SetPositions(new[]{Vector3.zero,new Vector3(.045f,-.015f),new Vector3(.02f,-.055f),new Vector3(.07f,-.09f)});
        }
        private AudioSource Source(string label)
        {
            var obj=new GameObject(label,typeof(AudioSource));obj.transform.SetParent(transform,false);
            var source=obj.GetComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;return source;
        }
        private void Update()
        {
            // Remove last frame's visual offset before SmoothCameraFollow computes its next position.
            RemoveOffset();
            if(controller==null||rolling==null||GameplayPause.IsPaused) return;
            MotionStrength=Mathf.MoveTowards(MotionStrength,Mathf.Clamp01(controller.CurrentSpeedKmh/65f),Time.deltaTime*.8f);
            TravelDistance+=controller.CurrentSpeedKmh/3.6f*Time.deltaTime;
            if(windowMaterial!=null) windowMaterial.SetFloat("_Travel",TravelDistance);
            float duck=narrative!=null&&narrative.IsOpen ? .55f : 1f;
            rolling.volume=MenuPreferences.EffectsVolume*.28f*MotionStrength*duck;
            rolling.pitch=Mathf.Lerp(.6f,1.15f,MotionStrength);
            accents.volume=MenuPreferences.EffectsVolume*.16f*MotionStrength*duck;
            if(MotionStrength>.015f&&!rolling.isPlaying) rolling.Play();
            if(MotionStrength<=.015f&&rolling.isPlaying) rolling.Stop();
            if(MotionStrength>.15f&&Time.time>=nextCreak)
            {
                if(metalCreak!=null) {accents.pitch=Random.Range(.68f,.86f);accents.PlayOneShot(metalCreak,.45f);}
                nextCreak=Time.time+Random.Range(5,10)/Mathf.Max(.35f,MotionStrength);
            }
            if(MotionStrength>.3f&&Time.time>=nextSpark)
            {sparkUntil=Time.time+.07f;nextSpark=Time.time+Random.Range(7,13)/MotionStrength;}
            if(spark!=null) spark.enabled=MotionStrength>.1f&&Time.time<sparkUntil;
        }
        private void LateUpdate()
        {
            if(controller==null||cabinArtwork==null||GameplayPause.IsPaused) return;
            float t=Time.time;
            cabinArtwork.localPosition=cabinOrigin+new Vector3(Mathf.Sin(t*33)*.004f,Mathf.Sin(t*41)*.005f)*MotionStrength;
            if(worldCamera!=null)
            {
                cameraOffset=new Vector3(Mathf.Sin(t*29)*.008f,Mathf.Sin(t*37)*.014f)*MotionStrength;
                worldCamera.transform.position+=cameraOffset;
            }
        }
        private void RemoveOffset()
        {
            if(worldCamera!=null) worldCamera.transform.position-=cameraOffset;
            cameraOffset=Vector3.zero;
        }
        // Bounded, seamless wheel/rail clatter; effects volume and speed remain player-controlled.
        private static AudioClip RollingSound()
        {
            const int rate=22050,count=rate*2;
            var data=new float[count];var random=new System.Random(761);float low=0;
            for(int i=0;i<count;i++)
            {
                float t=i/(float)rate,noise=(float)random.NextDouble()*2-1;low=low*.88f+noise*.12f;
                float joint=t%.25f;
                float clack=Mathf.Exp(-joint*55)*(Mathf.Sin(t*Mathf.PI*2*173)*.2f+noise*.08f);
                float edge=Mathf.Clamp01(Mathf.Min(t,2-t)/.006f);
                data[i]=(low*.3f+Mathf.Sin(t*Mathf.PI*2*52)*.06f+clack)*edge;
            }
            var clip=AudioClip.Create("Rodadura metálica del funicular",count,1,rate,false);clip.SetData(data,0);return clip;
        }
        private void OnDisable()
        {
            RemoveOffset();if(cabinArtwork!=null)cabinArtwork.localPosition=cabinOrigin;
            rolling?.Stop();accents?.Stop();if(spark!=null)spark.enabled=false;
        }
        private void OnDestroy() {if(windowMaterial!=null)Destroy(windowMaterial);if(rollingClip!=null)Destroy(rollingClip);}
    }
}
