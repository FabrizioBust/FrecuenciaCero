using System;
using UnityEngine;

namespace FrecuenciaCero
{
    // One scene-owned manifestation. Prologue modes can never enter the damage branch.
    public sealed class HeraldEncounter : MonoBehaviour
    {
        public enum Stage { Approach, Summit, Training, Pursuit }
        public enum Phase { Dormant, Appearing, Watching, Hunting, Recoiling, Dissolving }
        [Serializable] public struct Sighting { public Vector2 position; public float triggerX; public float vanishDistance; }
        [Serializable] public struct SafePocket { public int deck; public Vector2 horizontalRange; }
        [SerializeField] private Stage stage;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private HeraldVisual visual;
        [SerializeField] private Sighting[] sightings = Array.Empty<Sighting>();
        [SerializeField] private SafePocket[] safePockets = Array.Empty<SafePocket>();
        [SerializeField] private Transform cabinDoor;
        [SerializeField] private AudioClip interference, distortedVoice;
        [SerializeField, Min(.1f)] private float lightExposureSeconds = 2.6f;
        [SerializeField, Min(1f)] private float lightRespawnSeconds = 11f;
        private FlashlightController flashlight;
        private TowerLadder[] ladders;
        private AudioSource radio, voice;
        private float elapsed, nextSpawn, nextRadio, contact, nextAttack, retreatDirection, lightExposure;
        private int sighting=-1, heraldDeck, destinationDeck;
        private bool changingDeck;
        public Phase State { get; private set; }
        public bool IsPresent => State != Phase.Dormant;
        public bool Hostile => stage==Stage.Training||stage==Stage.Pursuit;
        public int DamageCount { get; private set; }
        public int RepelledCount { get; private set; }
        public bool PlayerInSafeZone
        {
            get
            {
                if(!Hostile)return true;
                if(climber==null||climber.CurrentDeck<0)return true;
                int deck=climber.CurrentDeck;
                if(stage==Stage.Training)return deck!=1;
                if(deck==0||deck==climber.DeckCount-1)return true;
                foreach(var pocket in safePockets)if(deck==pocket.deck&&leo.transform.position.x>=pocket.horizontalRange.x&&leo.transform.position.x<=pocket.horizontalRange.y)return true;
                return false;
            }
        }
        private void Start()
        {
            ladders=Hostile?FindObjectsByType<TowerLadder>():Array.Empty<TowerLadder>();
            flashlight=leo!=null?leo.GetComponentInChildren<FlashlightController>():null;
            radio=MakeSource("Estática del Walkman");voice=MakeSource("Señal distorsionada exterior");nextSpawn=Time.time+5;
            visual.Pose(HeraldVisual.Motion.Observe,0);
            if(stage==Stage.Pursuit&&leo!=null&&climber!=null&&climber.DeckCount>=2)
            {
                var leoRenderer=leo.GetComponent<SpriteRenderer>();
                Material sharedMat=leoRenderer!=null?leoRenderer.sharedMaterial:null;
                if(FindAnyObjectByType<TowerSignalSentinel>()==null)
                {
                    var sentinelObj=new GameObject("Eco de la Torre",typeof(SpriteRenderer),typeof(TowerSignalSentinel));
                    sentinelObj.GetComponent<TowerSignalSentinel>().Configure(leo,climber,leoRenderer!=null?leoRenderer.sprite:null,sharedMat);
                }
                if(FindAnyObjectByType<TowerFinalBoss>()==null)
                {
                    var bossObj=new GameObject("Centinela de la Torre",typeof(SpriteRenderer),typeof(TowerFinalBoss));
                    bossObj.GetComponent<TowerFinalBoss>().Configure(leo,climber,sharedMat);
                }
            }
        }
        private AudioSource MakeSource(string label)
        {
            var obj=new GameObject(label,typeof(AudioSource));obj.transform.SetParent(transform,false);
            var source=obj.GetComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;return source;
        }
        private void Change(Phase phase){State=phase;elapsed=0;contact=0;lightExposure=0;if(visual!=null)visual.SetLightReaction(0);}
        private void Update()
        {
            if(GameplayPause.InputsBlocked)return;
            if(leo==null||visual==null)return;
            if(leo.Dead)
            {Change(Phase.Dormant);visual.Pose(HeraldVisual.Motion.Observe,0);radio.Stop();voice.Stop();nextSpawn=Time.time+8;return;}
            if(!leo.CanAct)
            {
                radio.Stop();voice.Stop();
                // The exterior observer is gone before the doorway transition, not after loading.
                if(stage==Stage.Summit){Change(Phase.Dormant);visual.Pose(HeraldVisual.Motion.Observe,0);}
                return;
            }
            if(State==Phase.Dormant)
            {
                visual.Pose(HeraldVisual.Motion.Observe,0);
                if(Hostile)TryHostileSpawn();else TrySighting();
                return;
            }
            if((State==Phase.Hunting||State==Phase.Watching)&&HandleFlashlightExposure())return;
            elapsed+=Time.deltaTime;
            if(Hostile&&PlayerInSafeZone&&State!=Phase.Dissolving)
            {Change(Phase.Dissolving);nextSpawn=Time.time+10;}
            Vector2 position=visual.transform.position;
            float distance=Vector2.Distance(position,leo.transform.position);
            if(!Hostile&&State!=Phase.Dissolving)
            {
                bool nearDoor=stage==Stage.Summit&&cabinDoor!=null&&Vector2.Distance(leo.transform.position,cabinDoor.position)<1.65f;
                if(distance<sightings[sighting].vanishDistance||nearDoor||elapsed>(stage==Stage.Summit?6.5f:5.5f))Change(Phase.Dissolving);
            }
            float gain=stage==Stage.Approach?.035f:stage==Stage.Summit?.12f:stage==Stage.Training?.1f:.16f;
            radio.volume=MenuPreferences.EffectsVolume*gain;voice.volume=MenuPreferences.EffectsVolume*gain*.65f;
            if(State!=Phase.Recoiling&&State!=Phase.Dissolving&&Time.time>=nextRadio&&interference!=null)
            {
                if(!radio.isPlaying)radio.PlayOneShot(interference);
                nextRadio=Time.time+(stage==Stage.Approach?5:stage==Stage.Summit?4:3.8f);
            }
            switch(State)
            {
                case Phase.Appearing:
                    visual.Pose(HeraldVisual.Motion.Appear,Mathf.Clamp01(elapsed/.8f)*.9f);visual.Face(leo.transform.position.x-position.x);
                    if(elapsed>=.9f)Change(Hostile?Phase.Hunting:Phase.Watching);
                    break;
                case Phase.Watching:
                    visual.Pose(HeraldVisual.Motion.Observe,.76f);visual.Face(leo.transform.position.x-position.x);break;
                case Phase.Hunting:
                    float speed=stage==Stage.Training?.72f:1.65f;
                    MoveAlongTower(speed);visual.Face(leo.transform.position.x-visual.transform.position.x);
                    visual.Pose(stage==Stage.Training?HeraldVisual.Motion.Walk:HeraldVisual.Motion.Chase,.95f);
                    if(!climber.IsClimbing&&!changingDeck&&distance<.72f&&Time.time>=nextAttack)
                    {
                        contact+=Time.deltaTime;
                        if(contact>=(stage==Stage.Training?1.8f:.9f))
                        {
                            contact=0;nextAttack=Time.time+2.2f;
                            if(leo.TakeDamage())
                            {
                                DamageCount++;
                                foreach(var mechanism in FindObjectsByType<TowerClimbMechanism>())mechanism.InterruptRepair();
                                SurvivalPlayer.Notify("La señal interrumpe la reparación. Usa C o busca un rellano protegido.");
                            }
                        }
                    }
                    else contact=0;
                    break;
                case Phase.Recoiling:
                    visual.Pose(HeraldVisual.Motion.Recoil,1);
                    var bounds=climber.GetDeck(heraldDeck);
                    visual.transform.position=new Vector3(Mathf.Clamp(position.x+retreatDirection*Time.deltaTime*1.8f,bounds.minX,bounds.maxX),position.y,0);
                    if(elapsed>=.8f)Change(Phase.Dissolving);
                    break;
                case Phase.Dissolving:
                    visual.Pose(HeraldVisual.Motion.Dissolve,Mathf.Clamp01(1-elapsed/.85f));
                    radio.volume*=Mathf.Clamp01(1-elapsed/.85f);
                    if(elapsed>=.85f){Change(Phase.Dormant);visual.Pose(HeraldVisual.Motion.Observe,0);radio.Stop();voice.Stop();}
                    break;
            }
        }
        private void TrySighting()
        {
            if(stage==Stage.Summit&&Time.time<nextSpawn)return;
            for(int i=0;i<sightings.Length;i++)
            {
                string key="herald_"+stage+"_"+i;
                if(FunicularState.Seen(key)||leo.transform.position.x<sightings[i].triggerX)continue;
                if(leo.transform.position.x>sightings[i].position.x+2){FunicularState.MarkSeen(key);continue;}
                sighting=i;FunicularState.MarkSeen(key);visual.transform.position=sightings[i].position;Change(Phase.Appearing);nextRadio=Time.time;
                if(stage==Stage.Summit&&distortedVoice!=null)voice.PlayOneShot(distortedVoice);
                return;
            }
        }
        private void TryHostileSpawn()
        {
            if(Time.time<nextSpawn||PlayerInSafeZone||climber.IsClimbing||!LateChapters.Progress.Herald.ModuleInstalled)return;
            if(stage==Stage.Training&&LateChapters.Progress.Herald.BaseRepelled)return;
            heraldDeck=climber.CurrentDeck;changingDeck=false;
            var bounds=climber.GetDeck(heraldDeck);
            float left=bounds.minX+.6f,right=bounds.maxX-.6f;
            float x=Mathf.Abs(leo.transform.position.x-left)>Mathf.Abs(leo.transform.position.x-right)?left:right;
            if(Mathf.Abs(x-leo.transform.position.x)<3.8f)return;
            visual.transform.position=new Vector2(x,bounds.y);Change(Phase.Appearing);nextAttack=Time.time+3;nextRadio=Time.time;
            if(distortedVoice!=null)voice.PlayOneShot(distortedVoice);
            if(stage==Stage.Training&&!FunicularState.Seen("herald_defense_tutorial"))
            {FunicularState.MarkSeen("herald_defense_tutorial");SurvivalPlayer.Notify("C — emite la contrafrecuencia del M-80. Acércate a menos de 5 m; después espera su recarga.");}
        }
        private void MoveAlongTower(float speed)
        {
            Vector2 current=visual.transform.position;
            if(changingDeck)
            {
                Vector2 next=Vector2.MoveTowards(current,new Vector2(current.x,climber.DeckY(destinationDeck)),speed*Time.deltaTime);
                visual.transform.position=next;
                if(Mathf.Abs(next.y-climber.DeckY(destinationDeck))<.01f){heraldDeck=destinationDeck;changingDeck=false;}
                return;
            }
            if(heraldDeck==climber.CurrentDeck)
            {
                var bounds=climber.GetDeck(heraldDeck);
                float target=Mathf.Clamp(leo.transform.position.x,bounds.minX,bounds.maxX);
                visual.transform.position=new Vector2(Mathf.MoveTowards(current.x,target,speed*Time.deltaTime),bounds.y);return;
            }
            int step=climber.CurrentDeck>heraldDeck?1:-1;
            foreach(var ladder in ladders)
            {
                if(step>0?ladder.LowerDeck!=heraldDeck:ladder.UpperDeck!=heraldDeck)continue;
                visual.transform.position=new Vector2(Mathf.MoveTowards(current.x,ladder.X,speed*Time.deltaTime),current.y);
                if(Mathf.Abs(visual.transform.position.x-ladder.X)<.02f){destinationDeck=heraldDeck+step;changingDeck=true;}
                break;
            }
        }
        public bool ReceiveCounterfrequency(Vector2 origin,float radius)
        {
            if(!Hostile||!IsPresent||State==Phase.Recoiling||State==Phase.Dissolving||PlayerInSafeZone||Vector2.Distance(origin,visual.transform.position)>radius)return false;
            retreatDirection=Mathf.Sign(visual.transform.position.x-origin.x);if(retreatDirection==0)retreatDirection=1;
            changingDeck=false;RepelledCount++;nextSpawn=Time.time+14;Change(Phase.Recoiling);radio.Stop();voice.Stop();
            if(stage==Stage.Training)LateChapters.Progress.Herald.MarkBaseRepelled();
            return true;
        }
        private bool HandleFlashlightExposure()
        {
            if(flashlight==null&&leo!=null)flashlight=leo.GetComponentInChildren<FlashlightController>();
            bool lit=flashlight!=null&&!leo.Dead&&!leo.Cinematic&&
                flashlight.IsIlluminating(visual.transform.position+new Vector3(0,.55f,0),leo.transform,visual.transform,15f,true);
            lightExposure=lit?lightExposure+Time.deltaTime:Mathf.Max(0,lightExposure-Time.deltaTime*.6f);
            visual.SetLightReaction(lightExposure/lightExposureSeconds);
            if(lightExposure<lightExposureSeconds)return false;

            lightExposure=0;visual.SetLightReaction(0);
            radio.Stop();voice.Stop();
            if(Hostile)
            {
                retreatDirection=Mathf.Sign(visual.transform.position.x-leo.transform.position.x);
                if(retreatDirection==0)retreatDirection=1;
                changingDeck=false;RepelledCount++;nextSpawn=Time.time+lightRespawnSeconds;
                Change(Phase.Recoiling);
            }
            else
            {
                nextSpawn=Time.time+lightRespawnSeconds;
                Change(Phase.Dissolving);
            }
            return true;
        }
        private void OnDisable(){radio?.Stop();voice?.Stop();lightExposure=0;if(visual!=null){visual.SetLightReaction(0);visual.Pose(HeraldVisual.Motion.Observe,0);}}
    }
}
