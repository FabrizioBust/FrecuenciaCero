using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class CabinClueDocument : WorldInteraction
    {
        [SerializeField] private DocumentDefinition document;
        [SerializeField] private string clueId;
        [SerializeField] private bool awakenInquilinoOnClose;
        [SerializeField] private bool unlockFunicularRouteOnClose;
        [SerializeField] private float range = 1.2f;
        [SerializeField] private Vector2 interactionOffset;

        public override Vector2 InteractionPoint => (Vector2)transform.position + interactionOffset;
        public override string Prompt => "[E] " + (document != null ? document.title : "Examinar");
        public override bool IsAvailable(InteractionProbe player) => player.CanReach(InteractionPoint, range, Vector2.down, range);

        public override void Interact(NarrativeDirector director)
        {
            if (director == null || document == null) return;
            director.OpenDocument(document, OnClosed);
        }

        private void OnClosed()
        {
            var session = RetenMission.Session;
            if (!string.IsNullOrEmpty(clueId))
                session.DiscoverCabinClue(clueId);

            if (unlockFunicularRouteOnClose)
                session.DiscoverFunicularRoute();

            if (!session.Chapters.InquilinoAwakened &&
                (awakenInquilinoOnClose || session.Chapters.ClueCount >= 2))
            {
                var encounter = FindAnyObjectByType<InquilinoEncounter>();
                if (encounter != null) encounter.TriggerAwakening();
                else session.AwakenInquilino();
            }
        }
    }
}
