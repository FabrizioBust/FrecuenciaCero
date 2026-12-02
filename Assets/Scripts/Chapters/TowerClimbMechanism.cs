using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    public sealed class TowerClimbMechanism : WorldInteraction
    {
        [SerializeField] private bool cableIsolation;
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private int deck;
        [SerializeField] private Light2D indicator;
        private PlayerInteraction interaction;
        private InteractionProbe probe;
        private float hold;
        public float RepairProgress => hold / 2.4f;
        public void InterruptRepair() { hold=0; }
        public bool Complete => cableIsolation ? LateChapters.Progress.Climb.CablesIsolated : LateChapters.Progress.Climb.DriveRepaired;
        public override string Prompt => "Mantén [E] — " + (cableIsolation ? "Aislar cables averiados" : "Rearmar mecanismo") + " (" + Mathf.RoundToInt(hold / 2.4f * 100) + "%)";
        private void Start() { probe = new InteractionProbe(leo.transform); interaction = FindAnyObjectByType<PlayerInteraction>(); }
        public override bool IsAvailable(InteractionProbe player) => !Complete && climber != null && !climber.IsClimbing && climber.CurrentDeck == deck && player.CanReach(InteractionPoint, .95f, Vector2.down, 1);
        public override void Interact(NarrativeDirector director) { if (!Complete) SurvivalPlayer.Notify(cableIsolation ? "Mantén E para abrir el seccionador y dejar los cables sin tensión." : "Mantén E para liberar y rearmar el mecanismo de acceso."); }
        private void Update()
        {
            if (indicator != null) indicator.color = Complete ? new Color(.35f, .8f, .55f) : new Color(1, .24f, .07f);
            if (Complete || probe == null || GameplayPause.InputsBlocked) return;
            var walkman=leo.GetComponent<WalkmanCounterfrequency>();
            bool working = leo.CanAct && !leo.Aiming && (walkman==null||!walkman.IsEmitting) && IsAvailable(probe) && interaction.FocusTarget == this && Keyboard.current != null && Keyboard.current.eKey.isPressed;
            hold = Mathf.MoveTowards(hold, working ? 2.4f : 0, Time.deltaTime);
            if (hold < 2.4f) return;
            if (cableIsolation) LateChapters.Progress.Climb.IsolateCables(); else LateChapters.Progress.Climb.RepairDrive();
            SurvivalPlayer.Notify(cableIsolation ? "Alimentación aislada. Ya puedo continuar." : "Mecanismo rearmado. La escalera está libre.");
        }
    }
}
