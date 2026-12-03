using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class TowerClimbPassage : WorldInteraction
    {
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private int deck;
        [SerializeField] private string destination, scenePath, spawnId;
        [SerializeField] private bool requireDrive, requireIsolatedCables;
        [SerializeField] private DialogueSequence boundaryDialogue;
        private bool busy,oldMovement,oldCinematic;
        private System.IDisposable hud;
        public override string Prompt => "[E] " + destination;
        public override bool IsAvailable(InteractionProbe player) => !busy && climber != null && !climber.IsClimbing && climber.CurrentDeck == deck && Vector2.Distance(player.Position,InteractionPoint)<.8f;
        public override void Interact(NarrativeDirector director)
        {
            if(busy||director==null||director.IsOpen||!leo.CanAct)return;
            if(requireDrive&&!LateChapters.Progress.Climb.DriveRepaired||requireIsolatedCables&&!LateChapters.Progress.Climb.CablesIsolated)
            {SurvivalPlayer.Notify("Debo dejar el tramo en condiciones seguras antes de continuar.");return;}
            var boss=FindAnyObjectByType<TowerFinalBoss>();
            if(boss!=null&&!boss.Defeated)
            {SurvivalPlayer.Notify("Debes derrotar al Centinela de la Torre con el M-80 (C) antes de continuar.");return;}
            if(string.IsNullOrEmpty(scenePath)){if(boundaryDialogue!=null)director.OpenDialogue(boundaryDialogue,null);return;}
            if(!Application.CanStreamedLevelBeLoaded(scenePath)){SurvivalPlayer.Notify("El siguiente tramo no está disponible. Puedo regresar por la escalera.");return;}
            busy=true;var movement=leo.GetComponent<LeoMovement>();oldMovement=movement.enabled;oldCinematic=leo.Cinematic;
            leo.Cinematic=true;movement.enabled=false;leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();
            StartCoroutine(Travel());
        }
        private IEnumerator Travel(){yield return FunicularTravel.Fade(leo,scenePath,spawnId);Release();}
        private void Release()
        {
            hud?.Dispose();hud=null;busy=false;
            if(leo!=null){leo.Cinematic=oldCinematic;leo.GetComponent<LeoMovement>().enabled=oldMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}
        }
        private void OnDisable(){if(busy)Release();}
    }
}
