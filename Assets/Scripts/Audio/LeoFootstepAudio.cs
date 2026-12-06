using UnityEngine;

namespace FrecuenciaCero
{
    // Listens to existing footstep noise; never emits noise or changes movement/AI.
    [DefaultExecutionOrder(30),DisallowMultipleComponent,RequireComponent(typeof(AudioSource),typeof(LeoMovement))]
    public sealed class LeoFootstepAudio : MonoBehaviour
    {
        [SerializeField] private GameSoundPalette sounds;
        [SerializeField] private FootstepSurfaceMap surfaceMap;
        [SerializeField,Range(0,1)] private float gain=.72f;
        [Header("Escaleras metálicas y torre")]
        [SerializeField, Min(.1f)] private float ladderStepDistance=.65f;
        [SerializeField, Range(0,1)] private float ladderGain=.65f;
        [SerializeField, Min(.1f)] private float referenceClimbSpeed=1.6f;
        [SerializeField, Tooltip("-1: todo metal; 0: tierra en el suelo inicial de N4_TorreBase.")] private int naturalGroundDeck=-1;
        private TowerClimbController climber;
        private TowerClimbPassage[] passages;
        private SurvivalPlayer player;
        private Vector2 previousLadderPosition;
        private float ladderDistance;
        private bool wasLadder;
        private AudioSource source;
        private LeoMovement movement;
        private Rigidbody2D body;
        private Collider2D feet;
        private CinematicWalk walker;
        private Vector2 previous;
        private float activeGain,nextCinematic;
        private readonly int[] last={-1,-1,-1,-1,-1,-1};
        private System.Random random;
        public int PlayedCount {get;private set;}
        public FootstepSurface LastSurface {get;private set;}
        public AudioClip LastClip {get;private set;}
        public AudioSource StepSource => source;
        public void ConfigureTower(TowerClimbController controller, int groundDeck) { climber=controller;naturalGroundDeck=groundDeck; }
        private void Awake()
        {
            source=GetComponent<AudioSource>();movement=GetComponent<LeoMovement>();body=GetComponent<Rigidbody2D>();feet=GetComponent<Collider2D>();walker=GetComponent<CinematicWalk>();
            source.playOnAwake=false;source.loop=false;source.spatialBlend=0;previous=body.position;random=new System.Random(GetEntityId().GetHashCode());
            player=GetComponent<SurvivalPlayer>();climber=GetComponent<TowerClimbController>();previousLadderPosition=body.position;
        }
        private void Start(){passages=FindObjectsByType<TowerClimbPassage>();}
        private void OnEnable(){NoiseEvents.Emitted+=OnNoise;}
        private void OnDisable(){NoiseEvents.Emitted-=OnNoise;source?.Stop();activeGain=0;wasLadder=false;ladderDistance=0;}
        private bool IsLadderMotion
        {
            get
            {
                if(climber!=null&&climber.IsClimbing)return true;
                if(passages!=null)foreach(var passage in passages)if(passage!=null&&passage.IsTraversingLadder)return true;
                return false;
            }
        }
        private void OnNoise(NoiseEvent noise)
        {
            if(GameplayPause.InputsBlocked||RetenTravel.IsLoading||player!=null&&(player.Dead||player.Cinematic)||IsLadderMotion)return;
            if((noise.Kind!=NoiseKind.Walk&&noise.Kind!=NoiseKind.Run&&noise.Kind!=NoiseKind.Sneak)||!movement.enabled||movement.IsBlocked||Vector2.Distance(noise.Position,feet.bounds.center)>.3f)return;
            Play(noise.Kind==NoiseKind.Run, noise.Kind==NoiseKind.Sneak);
        }
        private void Play(bool running, bool sneaking=false, bool ladder=false)
        {
            if(sounds==null)return;
            LastSurface=ladder?FootstepSurface.MetalLadder:climber!=null?
                naturalGroundDeck>=0&&climber.CurrentDeck==naturalGroundDeck?FootstepSurface.Dirt:FootstepSurface.Metal:
                surfaceMap!=null?surfaceMap.At(feet.bounds.center):FootstepSurface.Dirt;
            var clips=sounds.Steps(LastSurface);
            if(clips==null||clips.Length==0)return;
            int bank=(int)LastSurface,index=random.Next(clips.Length);if(clips.Length>1&&index==last[bank])index=(index+1+random.Next(clips.Length-1))%clips.Length;last[bank]=index;
            if(clips[index]==null)return;source.Stop();source.clip=LastClip=clips[index];source.pitch=(float)(.985+random.NextDouble()*.03)*(running?1.025f:sneaking?.94f:1);
            activeGain=gain*(running?1.06f:sneaking?.42f:1);source.volume=activeGain*MenuPreferences.EffectsVolume;source.Play();PlayedCount++;
            if(ladder){activeGain*=ladderGain;source.volume=activeGain*MenuPreferences.EffectsVolume;source.pitch*=Mathf.Clamp(.96f+.04f*Mathf.Abs(body.linearVelocity.y)/referenceClimbSpeed,.94f,1.08f);}
        }
        private void FixedUpdate()
        {
            float moved=Vector2.Distance(body.position,previous);previous=body.position;
            // CinematicWalk moves the body with LeoMovement disabled; sound remains separate from AI noise.
            if(!GameplayPause.IsPaused&&!RetenTravel.IsLoading&&(player==null||!player.Dead)&&!IsLadderMotion&&!movement.enabled&&walker!=null&&walker.IsWalking&&moved>.001f&&moved<.5f&&Time.time>=nextCinematic){Play(false);nextCinematic=Time.time+.48f;}
        }
        private void Update()
        {
            Vector2 position=body.position;float verticalDistance=Mathf.Abs(position.y-previousLadderPosition.y);previousLadderPosition=position;
            if(GameplayPause.IsPaused||RetenTravel.IsLoading||player!=null&&player.Dead)
            {source.Stop();activeGain=0;ladderDistance=0;wasLadder=false;return;}
            bool ladder=IsLadderMotion;
            if(ladder)
            {
                bool moving=Mathf.Abs(body.linearVelocity.y)>.05f;
                if(!moving){source.Stop();activeGain=0;ladderDistance=0;}
                else
                {
                    ladderDistance+=verticalDistance<.5f?verticalDistance:0;
                    if(!wasLadder||ladderDistance>=ladderStepDistance){Play(false,false,true);ladderDistance=0;}
                }
                wasLadder=moving;source.volume=activeGain*MenuPreferences.EffectsVolume;return;
            }
            if(wasLadder){source.Stop();activeGain=0;wasLadder=false;ladderDistance=0;}
            bool walking=(movement.enabled&&!movement.IsBlocked||walker!=null&&walker.IsWalking)&&body.linearVelocity.sqrMagnitude>.04f;
            if(!GameplayPause.IsPaused&&!walking)activeGain=Mathf.MoveTowards(activeGain,0,Time.unscaledDeltaTime*22);
            source.volume=activeGain*MenuPreferences.EffectsVolume;if(activeGain<=0&&source.isPlaying)source.Stop();
        }
    }
}
