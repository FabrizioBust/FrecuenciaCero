using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class MountainRelayEntrance : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private DialogueSequence inspection;
        [SerializeField] private string nextScene="",nextSpawn="retransmision_entrada";
        private bool busy;
        public override string Prompt=>"[E] Examinar la estación de retransmisión";
        public override bool IsAvailable(InteractionProbe probe)=>!busy&&leo!=null&&probe.Leo==leo.transform&&probe.CanReach(InteractionPoint,1.25f,Vector2.down,1.25f);
        public override void Interact(NarrativeDirector director)
        {
            if(busy||director==null||director.IsOpen||!leo.CanAct||leo.Aiming)return;
            busy=true;StartCoroutine(Inspect(director));
        }
        private IEnumerator Inspect(NarrativeDirector director)
        {
            if(!string.IsNullOrEmpty(nextScene)&&Application.CanStreamedLevelBeLoaded(nextScene))
                yield return FunicularTravel.Fade(leo,nextScene,nextSpawn);
            else
            {
                yield return LateChapterTravel.Speak(director,inspection);
                FunicularState.MarkSeen("n4_relay_reached");
                RetenMission.Session.Objectives.Set("n4_relay","Investigar la estación de retransmisión");
            }
            busy=false;
        }
    }
}
