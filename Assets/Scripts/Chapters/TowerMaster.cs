using UnityEngine;

namespace FrecuenciaCero
{
    // Interruptor maestro: solo responde cuando los cuatro interruptores de zona están activos.
    public sealed class TowerMaster : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private HeraldoSequence sequence = null;
        [SerializeField] private float range = 1.4f;
        [SerializeField] private Vector2 approachDirection = Vector2.down;
        public override string Prompt
        {
            get
            {
                LateChapterProgress progress = LateChapters.Progress;
                return progress.SwitchesReady ? "[E] Interruptor maestro" :
                    "Interruptor maestro (" + progress.SwitchesOn + "/" + LateChapterProgress.SwitchCount + " zonas activas)";
            }
        }
        public override bool IsAvailable(InteractionProbe player)
        {
            return leo != null && sequence != null && !sequence.Started && player.CanReach(InteractionPoint, range, approachDirection, range);
        }
        public override void Interact(NarrativeDirector director)
        {
            if (!leo.CanAct) return;
            LateChapterProgress progress = LateChapters.Progress;
            if (!progress.SwitchesReady)
            {
                SurvivalPlayer.Notify("El maestro no responde. Faltan " + (LateChapterProgress.SwitchCount - progress.SwitchesOn) + " interruptores de zona.");
                return;
            }
            sequence.Begin();
        }
    }
}
