using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Height staging only. Distant apparitions have no collider, pursuit or flashlight response.
    [DefaultExecutionOrder(75)]
    public sealed class TowerClimbAtmosphere : MonoBehaviour
    {
        [SerializeField] private bool intermediate;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Light2D ambient, electricalLamp;
        [SerializeField] private SpriteRenderer[] cloudLayers = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer distantHerald;
        [SerializeField] private bool managedHerald;
        [SerializeField] private AudioClip metalCreak, distantVoice;
        private Vector3[] cloudOrigins;
        private Vector3 cameraOrigin, cameraOffset;
        private AudioSource metal, voice, towerWind;
        private AudioClip towerWindClip;
        private float nextCreak, appearanceUntil;
        private int lastDeck=-1;
        private void Start()
        {
            LateChapters.Progress.Climb.Visit(intermediate);
            LateChapters.Progress.Preparation.AdvanceDawn(intermediate?.63f:.54f);
            cloudOrigins=new Vector3[cloudLayers.Length];for(int i=0;i<cloudLayers.Length;i++)cloudOrigins[i]=cloudLayers[i].transform.position;
            cameraOrigin=worldCamera.transform.position;
            metal=gameObject.AddComponent<AudioSource>();metal.playOnAwake=false;metal.loop=false;metal.spatialBlend=0;
            voice=gameObject.AddComponent<AudioSource>();voice.playOnAwake=false;voice.loop=false;voice.spatialBlend=0;
            towerWindClip=Resources.Load<AudioClip>("Audio/VientoTorre");
            if(towerWindClip!=null)
            {
                towerWind=gameObject.AddComponent<AudioSource>();towerWind.clip=towerWindClip;
                towerWind.playOnAwake=false;towerWind.loop=true;towerWind.spatialBlend=0;
                towerWind.volume=MenuPreferences.EffectsVolume*.16f;towerWind.Play();
            }
            nextCreak=Time.time+8;
            if(distantHerald!=null)distantHerald.enabled=false;
        }
        private void Update()
        {
            if(worldCamera!=null){worldCamera.transform.position-=cameraOffset;cameraOffset=Vector3.zero;}
            if(GameplayPause.IsPaused){if(towerWind!=null&&towerWind.isPlaying)towerWind.Pause();return;}
            if(towerWind!=null)
            {
                float height=climber!=null&&climber.DeckCount>1?Mathf.Clamp01(climber.CurrentDeck/(float)(climber.DeckCount-1)):.5f;
                towerWind.volume=MenuPreferences.EffectsVolume*Mathf.Lerp(intermediate?.18f:.12f,intermediate?.36f:.24f,height);
                if(!towerWind.isPlaying)towerWind.Play();
            }
            if(ambient!=null)
            {
                TowerDawnLighting.Advance(ambient,TowerDawnLighting.HeightPhase(climber,intermediate?.63f:.54f,intermediate?.72f:.60f));
            }
            bool acting=leo.CanAct;
            if(metal!=null)metal.volume=MenuPreferences.EffectsVolume*(intermediate?.055f:.04f);
            if(voice!=null)voice.volume=MenuPreferences.EffectsVolume*.07f;
            if(acting&&Time.time>=nextCreak)
            {if(metalCreak!=null&&!metal.isPlaying)metal.PlayOneShot(metalCreak);nextCreak=Time.time+Random.Range(13,22);}
            if(electricalLamp!=null)electricalLamp.intensity=LateChapters.Progress.Climb.CablesIsolated?.035f:.1f*(.8f+.2f*Mathf.Sin(Time.time*31));
            if(!acting){metal?.Stop();voice?.Stop();if(distantHerald!=null)distantHerald.enabled=false;return;}
            if(!managedHerald&&intermediate&&distantHerald!=null&&climber.CurrentDeck>0&&climber.CurrentDeck!=lastDeck&&!climber.IsClimbing)
            {
                lastDeck=climber.CurrentDeck;
                string key="n4_distant_herald_"+lastDeck;
                if(!FunicularState.Seen(key))
                {
                    FunicularState.MarkSeen(key);appearanceUntil=Time.time+2.8f;
                    distantHerald.transform.position=new Vector3(leo.transform.position.x>0?-4.8f:4.8f,leo.transform.position.y+1.2f,0);
                    if(distantVoice!=null&&!DialogueTextAudio.IsSpeechClip(distantVoice)&&!voice.isPlaying)voice.PlayOneShot(distantVoice);
                }
            }
            if(distantHerald!=null)
            {
                float remaining=appearanceUntil-Time.time;
                distantHerald.enabled=!managedHerald&&remaining>0;
                if(remaining>0)distantHerald.color=new Color(.32f,.28f,.37f,.5f*Mathf.Clamp01(remaining)*Mathf.Clamp01((2.8f-remaining)*2));
            }
        }
        private void LateUpdate()
        {
            if(GameplayPause.IsPaused||worldCamera==null||cloudOrigins==null)return;
            var shift=worldCamera.transform.position-cameraOrigin;
            for(int i=0;i<cloudLayers.Length;i++)if(cloudLayers[i]!=null)
                cloudLayers[i].transform.position=cloudOrigins[i]+new Vector3(shift.x*(.04f+i*.012f)+Mathf.Sin(Time.time*.035f+i)*.3f,shift.y*(.025f+i*.008f),0);
            if(!leo.CanAct)return;
            float gust=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*.43f)),6);
            cameraOffset=new Vector3(Mathf.Sin(Time.time*19)*.018f,Mathf.Cos(Time.time*23)*.008f,0)*gust*(intermediate?1:.5f);
            worldCamera.transform.position+=cameraOffset;
        }
        private void OnDisable()
        {
            metal?.Stop();voice?.Stop();towerWind?.Stop();
            if(distantHerald!=null)distantHerald.enabled=false;
            if(worldCamera!=null)worldCamera.transform.position-=cameraOffset;cameraOffset=Vector3.zero;
        }
    }
}
