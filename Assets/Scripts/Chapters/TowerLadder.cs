using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class TowerLadder : WorldInteraction
    {
        public enum Requirement { None, Drive, CableIsolation }
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private int lowerDeck, upperDeck = 1;
        [SerializeField] private Requirement requirement;
        public int LowerDeck => lowerDeck;
        public int UpperDeck => upperDeck;
        public float X => transform.position.x;
        private bool Unlocked => requirement == Requirement.None || (requirement == Requirement.Drive ? LateChapters.Progress.Climb.DriveRepaired : LateChapters.Progress.Climb.CablesIsolated);
        public override string Prompt => !Unlocked ? requirement == Requirement.Drive ? "[E] Escalera bloqueada: revisar mecanismo" : "[E] Cables energizados: aislar alimentación" : "[E] Usar escalera · W/S para subir o bajar";
        public override Vector2 InteractionPoint => climber == null ? (Vector2)transform.position : new Vector2(X, climber.DeckY(climber.CurrentDeck == upperDeck ? upperDeck : lowerDeck) + .1f);
        public bool CanMount(TowerClimbController controller) => controller == climber && Unlocked && !controller.IsClimbing && (controller.CurrentDeck == lowerDeck || controller.CurrentDeck == upperDeck) && Vector2.Distance(controller.transform.position, InteractionPoint) < .8f;
        public override bool IsAvailable(InteractionProbe probe) => climber != null && climber.isActiveAndEnabled && !climber.IsClimbing && (climber.CurrentDeck == lowerDeck || climber.CurrentDeck == upperDeck) && Vector2.Distance(probe.Position, InteractionPoint) < .75f;
        public override void Interact(NarrativeDirector director)
        {
            if (!Unlocked) { SurvivalPlayer.Notify(requirement == Requirement.Drive ? "El mecanismo del segundo rellano está agarrotado. Debo repararlo." : "Primero debo desactivar los cables desde el seccionador."); return; }
            climber.Mount(this);
        }
    }
}
