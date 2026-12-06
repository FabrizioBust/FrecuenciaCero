using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class TowerClimbPassage : WorldInteraction
    {
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private int deck;
        [SerializeField] private string destination, scenePath, spawnId;
        [SerializeField] private bool requireDrive, requireIsolatedCables;
        [SerializeField] private bool requireDeepDefeat;
        [SerializeField] private DialogueSequence boundaryDialogue;
        [SerializeField, Range(-1,1)] private int ladderDirection;
        [SerializeField] private Transform ladderArtwork;
        private bool busy,oldMovement,oldCinematic;
        private bool oldClimberEnabled;
        private Vector2 departure;
        private System.IDisposable hud;
        public int LadderDirection => ladderDirection;
        public Transform LadderArtwork => ladderArtwork;
        public bool IsTraversingLadder { get; private set; }
        public override string Prompt => "[E] " + destination;
        public override bool IsAvailable(InteractionProbe player) => !busy && climber != null && !climber.IsClimbing && climber.CurrentDeck == deck && (ladderDirection==0||ladderArtwork!=null&&ladderArtwork.gameObject.activeInHierarchy) && player.WithinDistance(InteractionPoint,.8f);
        private IEnumerator Start()
        {
            yield return null;while(RetenTravel.IsLoading)yield return null;
            if(ladderDirection!=0&&leo!=null&&Vector2.Distance(leo.transform.position,InteractionPoint)<.5f)leo.GetComponent<LeoSpriteAnimator>().Face(ladderDirection<0?Vector2.up:Vector2.down);
        }
        public override void Interact(NarrativeDirector director)
        {
            if(busy||director==null||director.IsOpen||!leo.CanAct)return;
            if(ladderDirection!=0&&ladderArtwork==null)return;
            if(requireDrive&&!LateChapters.Progress.Climb.DriveRepaired||requireIsolatedCables&&!LateChapters.Progress.Climb.CablesIsolated)
            {SurvivalPlayer.Notify("Debo dejar el tramo en condiciones seguras antes de continuar.");return;}
            if(requireDeepDefeat&&!LateChapters.Progress.Finale.FinalRouteOpen)
            {SurvivalPlayer.Notify("El último acceso sigue bloqueado por Deep.");return;}
            if(string.IsNullOrEmpty(scenePath)){if(boundaryDialogue!=null)director.OpenDialogue(boundaryDialogue,null);return;}
            if(!Application.CanStreamedLevelBeLoaded(scenePath)){SurvivalPlayer.Notify("El siguiente tramo no está disponible. Puedo regresar por la escalera.");return;}
            busy=true;var movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;
            departure=leo.transform.position;oldClimberEnabled=climber!=null&&climber.enabled;
            leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
            StartCoroutine(Travel());
        }
        private IEnumerator Travel()
        {
            if(ladderDirection!=0&&ladderArtwork!=null)
            {
                // The same directional sprite animation follows real Rigidbody2D velocity.
                // Suspend only the floor clamp while Leo visibly enters the scene-connecting ladder.
                if(climber!=null)climber.enabled=false;
                IsTraversingLadder=true;
                var body=leo.GetComponent<Rigidbody2D>();
                for(float t=0;t<.65f;t+=Time.fixedDeltaTime)
                {body.linearVelocity=new Vector2((InteractionPoint.x-body.position.x)*8,ladderDirection*1.05f);yield return new WaitForFixedUpdate();}
                body.linearVelocity=Vector2.zero;
                IsTraversingLadder=false;
            }
            yield return FunicularTravel.Fade(leo,scenePath,spawnId);Release();
        }
        private void Release()
        {
            IsTraversingLadder=false;hud?.Dispose();hud=null;busy=false;
            if(leo!=null){if(ladderDirection!=0){leo.GetComponent<Rigidbody2D>().position=departure;if(climber!=null)climber.enabled=oldClimberEnabled;}leo.Cinematic=oldCinematic;leo.GetComponent<LeoMovement>().enabled=oldMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}
        }
        private void OnDisable(){if(busy)Release();}
    }
}
