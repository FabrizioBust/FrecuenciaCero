using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Maintenance prerequisites remain authoritative for entering the tower.
    public sealed class TowerPreparationGate : WorldInteraction
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private DialogueSequence locked,ready;
        [SerializeField] private Light2D lockLamp;
        [SerializeField] private string futureScene="",futureSpawn="torre_base";
        private bool busy,previousMovement;
        private System.IDisposable hud;
        public override string Prompt=>LateChapters.Progress.Preparation.AccessUnlocked?string.IsNullOrEmpty(futureScene)?"[E] Examinar acceso habilitado":"[E] Entrar en la estructura de la torre":"[E] Examinar acceso a la torre";
        public override bool IsAvailable(InteractionProbe probe)=>!busy&&probe.CanReach(InteractionPoint,1.3f,Vector2.down,1.3f);
        public override void Interact(NarrativeDirector director)
        {
            if(busy||director==null||director.IsOpen||!leo.CanAct)return;
            if(!LateChapters.Progress.Preparation.AccessUnlocked){director.OpenDialogue(locked,null);return;}
            if(!LateChapters.Progress.Herald.ModuleInstalled){SurvivalPlayer.Notify("Me falta instalar el módulo M-80 de la caseta antes de subir.");return;}
            if(string.IsNullOrEmpty(futureScene)||!Application.CanStreamedLevelBeLoaded(futureScene)){director.OpenDialogue(ready,null);return;}
            busy=true;previousMovement=leo.GetComponent<LeoMovement>().enabled;leo.Cinematic=true;leo.GetComponent<LeoMovement>().enabled=false;
            leo.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;hud=HudVisibility.HideForCinematic();StartCoroutine(Travel());
        }
        private IEnumerator Travel(){yield return FunicularTravel.Fade(leo,futureScene,futureSpawn);Release();}
        private void Update(){if(lockLamp!=null)lockLamp.color=LateChapters.Progress.Preparation.AccessUnlocked?new Color(.3f,.85f,.45f):new Color(.85f,.12f,.08f);}
        private void Release(){hud?.Dispose();hud=null;if(leo!=null){leo.Cinematic=false;leo.GetComponent<LeoMovement>().enabled=previousMovement;leo.GetComponent<LeoMovement>().IsBlocked=false;}busy=false;}
        private void OnDisable(){if(hud!=null)Release();}
    }
}
