using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // Terminal del andén: al usarlo se pone en marcha el circuito y se habilita el vagón.
    public sealed class FunicularTerminal : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private DialogueSequence dialogue = null;
        [SerializeField] private float range = 1.5f;
        private bool busy;
        public override string Prompt { get { return FunicularState.Activated ? "Terminal del funicular — en marcha" : "[E] Terminal del funicular"; } }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !busy && leo != null && player.CanReach(InteractionPoint, range, Vector2.down, 1.1f);
        }
        public override void Interact(NarrativeDirector director)
        {
            if (busy || director == null || !leo.CanAct) return;
            if (FunicularState.Activated) { SurvivalPlayer.Notify("El circuito ya está en marcha. Sube al vagón."); return; }
            busy = true;
            bool opened = director.OpenDialogue(dialogue, () =>
            {
                FunicularState.Activated = true;
                busy = false;
                RetenMission.Session.Objectives.Set("funicular_board", "Subir al vagón del funicular");
                SurvivalPlayer.Notify("El circuito está en marcha. Sube al vagón.");
            });
            if (!opened) busy = false;
        }
    }

    // Objeto con un mensaje (por ejemplo, la puerta soldada de la cabina).
    public sealed class FunicularHint : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private string label = "Examinar", message = "";
        [SerializeField] private float range = 1.4f;
        public override string Prompt { get { return "E — " + label; } }
        public override bool IsAvailable(InteractionProbe player) { return leo != null && player.CanReach(InteractionPoint, range, Vector2.down, 1.1f); }
        public override void Interact(NarrativeDirector director) { SurvivalPlayer.Notify(message); }
    }

    // Diálogo de escena que se muestra una sola vez por sesión.
    public sealed class FunicularSceneIntro : MonoBehaviour
    {
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private DialogueSequence dialogue = null;
        [SerializeField] private string key = "", objective = "";
        private IEnumerator Start()
        {
            if (FunicularState.Seen(key)) yield break;
            while (RetenTravel.IsLoading) yield return null;
            yield return new WaitForSeconds(1.6f);
            FunicularState.MarkSeen(key);
            if (!string.IsNullOrEmpty(objective)) RetenMission.Session.Objectives.Set("funicular_" + key, objective);
            yield return LateChapterTravel.Speak(director, dialogue);
        }
    }

}
