using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class MountainRelayEntrance : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private DialogueSequence inspection;
        [SerializeField] private string nextScene="",nextSpawn="retransmision_entrada";
        [SerializeField] private string travelLabel="Continuar hacia la cima";
        private bool busy;
        private bool previousMovement;
        private System.IDisposable hud;
        public override string Prompt=>string.IsNullOrEmpty(nextScene)?"[E] Examinar la estación de retransmisión":"[E] "+travelLabel;
        public override bool IsAvailable(InteractionProbe probe)=>!busy&&leo!=null&&probe.Leo==leo.transform&&probe.CanReach(InteractionPoint,1.25f,Vector2.down,1.25f);
        public override void Interact(NarrativeDirector director)
        {
            if(busy||director==null||director.IsOpen||!leo.CanAct||leo.Aiming)return;
            busy=true;StartCoroutine(Inspect(director));
        }
        private IEnumerator Inspect(NarrativeDirector director)
        {
            if(!string.IsNullOrEmpty(nextScene)&&Application.CanStreamedLevelBeLoaded(nextScene))
            {
                previousMovement=leo.GetComponent<LeoMovement>().enabled;leo.Cinematic=true;leo.GetComponent<LeoMovement>().enabled=false;
                leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
                yield return FunicularTravel.Fade(leo,nextScene,nextSpawn);
                Release();
            }
            else
            {
                yield return LateChapterTravel.Speak(director,inspection);
                FunicularState.MarkSeen("n4_relay_reached");
                RetenMission.Session.Objectives.Set("n4_relay","Investigar la estación de retransmisión");
            }
            busy=false;
        }
        private void Release()
        {
            hud?.Dispose();hud=null;
            if(leo!=null){leo.Cinematic=false;leo.GetComponent<LeoMovement>().enabled=previousMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}
        }
        private void OnDisable(){if(hud!=null)Release();}
    }
}
