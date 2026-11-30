using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // Paso entre la estación y los vagones. Copia el comportamiento de las puertas de la cabaña.
    public sealed class FunicularConnector : WorldInteraction
    {
        public enum LockKind { None, NeedsTerminal }
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private string targetScene = "", targetSpawn = "", destination = "";
        [SerializeField] private LockKind lockKind = LockKind.None;
        [SerializeField] private float range = 1.5f, halfWidth = 1.1f;
        private bool busy, previousMovement;
        private System.IDisposable hud;
        private bool Open { get { return lockKind != LockKind.NeedsTerminal || FunicularState.Activated; } }
        public override string Prompt { get { return Open ? "E — " + destination : "E — " + destination + " (sin energía)"; } }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !busy && !RetenTravel.IsLoading && leo != null && player.Leo == leo.transform &&
                player.CanReach(InteractionPoint, range, Vector2.down, halfWidth);
        }
        public override void Interact(NarrativeDirector director)
        {
            if (busy || RetenTravel.IsLoading || director == null || director.IsOpen || !leo.CanAct || leo.Aiming) return;
            if (!Open) { SurvivalPlayer.Notify("El vagón no tiene energía. Activa el terminal del andén."); return; }
            busy = true;
            LeoMovement movement = leo.GetComponent<LeoMovement>();
            previousMovement = movement.enabled;
            leo.Cinematic = true; movement.enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hud = HudVisibility.HideForCinematic();
            StartCoroutine(Travel());
        }
        private IEnumerator Travel()
        {
            yield return FunicularTravel.Fade(leo, targetScene, targetSpawn);
            Release();
        }
        private void Release()
        {
            if (hud != null) { hud.Dispose(); hud = null; }
            if (leo != null)
            {
                LeoMovement movement = leo.GetComponent<LeoMovement>();
                leo.Cinematic = false; movement.enabled = previousMovement; movement.IsBlocked = false;
            }
            busy = false;
        }
        private void OnDisable() { if (busy) Release(); }
    }
}
