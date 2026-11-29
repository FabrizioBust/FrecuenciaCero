using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class FunicularExitDoor : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private ChapterTwoEnding ending;
        [SerializeField] private Vector2 approachDirection = Vector2.down;

        public override string Prompt => RetenMission.Session.Chapters.FunicularRouteFound
            ? "[E] Continuar hacia el funicular"
            : "[E] Examinar la puerta trasera";

        public override bool IsAvailable(InteractionProbe player) =>
            ending != null && !ending.IsPlaying && !ending.CardReady && !RetenTravel.IsLoading &&
            player.Leo == leo.transform && player.CanReach(InteractionPoint, 1.35f, approachDirection, 1f);

        public override void Interact(NarrativeDirector director)
        {
            if (ending == null || ending.IsPlaying || ending.CardReady || director == null || director.IsOpen || !leo.CanAct || leo.Aiming)
                return;

            if (!RetenMission.Session.Chapters.FunicularRouteFound)
            {
                SurvivalPlayer.Notify("Revisa primero el registro del estante para ubicar la ruta al funicular.");
                return;
            }

            ending.Begin();
        }
    }
}
