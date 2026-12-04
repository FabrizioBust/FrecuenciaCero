using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class FinalTransmitter : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private FinalePresentationData data;
        [SerializeField] private FinaleController finale;
        [SerializeField] private Vector2 approachDirection=Vector2.down;
        public override string Prompt=>"[E] Abrir caja de conexiones del transmisor";
        public override bool IsAvailable(InteractionProbe player)=>!FinalRepairPanel.IsOpen&&!LateChapters.Progress.Finale.TransmissionRestored&&player.CanReach(InteractionPoint,.75f,approachDirection,.8f);
        public override void Interact(NarrativeDirector director)
        {if(leo.CanAct&&!leo.Aiming&&director!=null&&!director.IsOpen)FinalRepairPanel.Open(leo,data,BeginConclusion);}
        private void BeginConclusion()
        {
            // The repair hands control to the cinematic. Release this obstacle only now,
            // so its contact does not trap the scripted walk's conservative circle cast.
            var equipment=GetComponent<Collider2D>();if(equipment!=null)equipment.enabled=false;
            finale.BeginConclusion();
        }
    }
}
