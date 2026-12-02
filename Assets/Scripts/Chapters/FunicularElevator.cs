using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // El ascensor inicia el último tramo del capítulo III, antes de las cuevas.
    public sealed class FunicularElevator : WorldInteraction
    {
        public const string ReturnObjective = "Utiliza el ascensor para regresar";
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private DialogueSequence dialogue = null;
        [SerializeField] private string nextScene = "", nextSpawn = "torre_entrada";
        [SerializeField] private float range = 1.5f;
        private bool busy;
        private bool previousMovement;
        private System.IDisposable hud;
        public override string Prompt { get { return "[E] Utilizar el ascensor"; } }
        private void Start() => RetenMission.Session.Objectives.Set("funicular_arrival", ReturnObjective);
        public override bool IsAvailable(InteractionProbe player)
        {
            return !busy && leo != null && player.CanReach(InteractionPoint, range, Vector2.down, 1.1f);
        }
        public override void Interact(NarrativeDirector narrative)
        {
            if (busy || !leo.CanAct) return;
            busy = true;
            StartCoroutine(Ride());
        }
        private IEnumerator Ride()
        {
            if (UnityEngine.SceneManagement.SceneUtility.GetBuildIndexByScenePath(nextScene) < 0)
            {
                SurvivalPlayer.Notify("No se pudo iniciar el trayecto del ascensor.");
                busy = false;
                yield break;
            }
            var movement = leo.GetComponent<LeoMovement>();
            previousMovement = movement.enabled;
            leo.Cinematic = true; movement.enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hud = HudVisibility.HideForCinematic();
            yield return LateChapterTravel.Speak(director, dialogue);
            yield return FunicularTravel.Fade(leo, nextScene, nextSpawn);
            Release();
        }
        private void Release()
        {
            hud?.Dispose(); hud = null;
            if (leo != null && busy)
            {
                leo.Cinematic = false;
                var movement = leo.GetComponent<LeoMovement>();
                movement.enabled = previousMovement; movement.IsBlocked = false;
            }
            busy = false;
        }
        private void OnDisable() { if (busy) Release(); }
    }
}
