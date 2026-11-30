using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Interruptor de zona de la torre. Exige el número que el guardabosques dejó en la cabaña
    // (cada pista lleva una marca de rayas de I a IV). Un error provoca una descarga.
    public sealed class TowerSwitch : WorldInteraction
    {
        [SerializeField, Range(0, 3)] private int index = 0;
        [SerializeField] private string answer = "0", mark = "|";
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private SpriteRenderer indicator = null;
        [SerializeField] private Light2D indicatorLight = null;
        [SerializeField] private float range = 1.25f;
        [SerializeField] private Vector2 approachDirection = Vector2.down;
        private bool open, shock;
        private static readonly string[] Roman = { "I", "II", "III", "IV" };
        private string Name { get { return Roman[Mathf.Clamp(index, 0, 3)]; } }
        public override string Prompt
        {
            get
            {
                return LateChapters.Progress.IsSwitchOn(index) ? "Interruptor de zona " + Name + " — activo" :
                    "[E] Interruptor de zona " + Name + "  (marca " + mark + ")";
            }
        }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !open && !CodeEntryPanel.IsOpen && leo != null && player.CanReach(InteractionPoint, range, approachDirection, range);
        }
        private void Start() { Refresh(); }
        public override void Interact(NarrativeDirector director)
        {
            if (open || CodeEntryPanel.IsOpen || leo == null || !leo.CanAct) return;
            if (LateChapters.Progress.IsSwitchOn(index)) { SurvivalPlayer.Notify("Este interruptor ya está activo."); return; }
            open = true; shock = false;
            leo.Cinematic = true;
            CodeEntryPanel panel = CodeEntryPanel.Open("INTERRUPTOR DE ZONA " + Name,
                "Introduce el número que corresponde a la marca  " + mark, answer, OnSuccess, OnFailure, OnClosed);
            if (panel == null) { open = false; leo.Cinematic = false; }
        }
        private void OnSuccess()
        {
            if (!LateChapters.Progress.ActivateSwitch(index)) return;
            SurvivalPlayer.Notify("Interruptor " + Name + " activo (" + LateChapters.Progress.SwitchesOn + "/" + LateChapterProgress.SwitchCount + ").");
            Refresh();
        }
        private void OnFailure() { shock = true; }
        private void OnClosed()
        {
            open = false;
            if (leo == null) return;
            leo.Cinematic = false;
            if (shock) { shock = false; leo.TakeDamage(1); SurvivalPlayer.Notify("Una descarga recorre tus manos. Clave incorrecta."); }
        }
        private void Refresh()
        {
            bool on = LateChapters.Progress.IsSwitchOn(index);
            if (indicator != null) indicator.color = on ? new Color(.25f, 1f, .45f) : new Color(.95f, .2f, .2f);
            if (indicatorLight != null)
            {
                indicatorLight.color = on ? new Color(.3f, 1f, .5f) : new Color(1f, .25f, .2f);
                indicatorLight.intensity = on ? .9f : .35f;
            }
        }
        private void OnDisable() { if (open && leo != null) { leo.Cinematic = false; open = false; } }
    }
}
