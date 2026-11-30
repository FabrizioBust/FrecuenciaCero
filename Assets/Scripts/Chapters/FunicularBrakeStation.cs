using UnityEngine;
using UnityEngine.InputSystem;

namespace FrecuenciaCero
{
    // Panel de freno del funicular. Se repara manteniendo E cerca de él; el progreso baja despacio si te alejas.
    public sealed class FunicularBrakeStation : WorldInteraction
    {
        [SerializeField, Range(0, 2)] private int index = 0;
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private SpriteRenderer artwork = null;
        [SerializeField, Min(1f)] private float holdSeconds = 5f;
        [SerializeField] private float range = 1.3f, decayPerSecond = .12f;
        private InteractionProbe probe;
        private Color pending = new Color(1f, .62f, .25f), repairedColor = new Color(.45f, 1f, .55f);
        public float Progress { get; private set; }
        public bool Repairing { get; private set; }
        public bool Repaired { get { return LateChapters.Progress.IsBrakeRepaired(index); } }
        public override string Prompt
        {
            get
            {
                if (Repaired) return "Freno " + (index + 1) + " reparado";
                return "Mantén [E] — Reparar freno " + (index + 1) + "  (" + Mathf.RoundToInt(Progress * 100f) + "%)";
            }
        }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !Repaired && leo != null && player.CanReach(InteractionPoint, range, Vector2.down, range);
        }
        public override void Interact(NarrativeDirector director)
        {
            if (!Repaired) SurvivalPlayer.Notify("Mantén E para reparar el freno.");
        }
        private void Start()
        {
            if (leo != null) probe = new InteractionProbe(leo.transform);
            if (Repaired) Progress = 1f;
            Paint();
        }
        private void Update()
        {
            Repairing = false;
            if (Repaired || leo == null || probe == null || GameplayPause.IsPaused) return;
            Keyboard keyboard = Keyboard.current;
            bool holding = keyboard != null && keyboard.eKey.isPressed;
            if (holding && leo.CanAct && !leo.Aiming && probe.CanReach(InteractionPoint, range, Vector2.down, range))
            {
                Repairing = true;
                Progress = Mathf.Min(1f, Progress + Time.deltaTime / holdSeconds);
                if (Progress >= 1f && LateChapters.Progress.RepairBrake(index))
                    SurvivalPlayer.Notify("Freno " + (index + 1) + " reparado (" + LateChapters.Progress.BrakesRepaired + "/" + LateChapterProgress.BrakeCount + ").");
            }
            else Progress = Mathf.Max(0f, Progress - decayPerSecond * Time.deltaTime);
            Paint();
        }
        private void Paint()
        {
            if (artwork != null) artwork.color = Repaired ? repairedColor : Color.Lerp(pending, repairedColor, Progress * .6f);
        }
    }
}
