using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // Puerta entre habitaciones de la torre. Copia el comportamiento de CabinRoomDoor, con bloqueo por interruptores.
    public sealed class LateChapterDoor : WorldInteraction
    {
        public enum LockKind { None, AllSwitches }
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private string targetScene = "", targetSpawn = "", destination = "";
        [SerializeField] private Vector2 approachDirection = Vector2.down;
        [SerializeField] private LockKind lockKind = LockKind.None;
        private bool busy, previousMovement;
        private System.IDisposable hiddenHud;
        private bool CanEnter { get { return lockKind != LockKind.AllSwitches || LateChapters.Progress.SwitchesReady; } }
        public override string Prompt { get { return CanEnter ? "E — " + destination : "E — " + destination + " (sellada)"; } }
        public override bool IsAvailable(InteractionProbe player)
        {
            return !busy && !RetenTravel.IsLoading && leo != null && player.Leo == leo.transform &&
                player.CanReach(InteractionPoint, 1.3f, approachDirection, .9f);
        }
        public override void Interact(NarrativeDirector director)
        {
            if (busy || RetenTravel.IsLoading || director == null || director.IsOpen || !leo.CanAct || leo.Aiming) return;
            if (!CanEnter)
            {
                int missing = LateChapterProgress.SwitchCount - LateChapters.Progress.SwitchesOn;
                SurvivalPlayer.Notify("La puerta está sellada. Faltan " + missing + " interruptores de zona.");
                return;
            }
            busy = true;
            LeoMovement movement = leo.GetComponent<LeoMovement>();
            previousMovement = movement.enabled;
            leo.Cinematic = true;
            movement.enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hiddenHud = HudVisibility.HideForCinematic();
            StartCoroutine(Travel());
        }
        private IEnumerator Travel()
        {
            GeneratorGateFade fade = GeneratorGateFade.Create();
            yield return fade.Blend(0, 1, .45f);
            if (RetenTravel.Begin(targetScene, targetSpawn, leo.GetComponentInChildren<FlashlightBattery>(), leo.GetComponentInChildren<FlashlightController>()))
            { fade.FinishAfterTravel(); yield break; }
            yield return fade.Blend(1, 0, .35f);
            Destroy(fade.gameObject);
            Release();
        }
        private void Release()
        {
            if (hiddenHud != null) { hiddenHud.Dispose(); hiddenHud = null; }
            if (leo != null)
            {
                LeoMovement movement = leo.GetComponent<LeoMovement>();
                leo.Cinematic = false;
                movement.enabled = previousMovement;
                movement.IsBlocked = false;
            }
            busy = false;
        }
        private void OnDisable() { if (busy) Release(); }
    }
}
