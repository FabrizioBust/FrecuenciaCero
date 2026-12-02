using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    public sealed class TowerMaintenanceStation : WorldInteraction
    {
        public enum Task {AuxiliaryPower,Receiver,AccessConsole}
        [SerializeField] private Task task;
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private RadioTransmissionDefinition transmission;
        [SerializeField] private DialogueSequence missingPower,identified,unlocked,missingSignal;
        [SerializeField] private MeshRenderer artwork;
        [SerializeField] private Light2D statusLamp;
        private InteractionProbe probe;
        private PlayerInteraction controller;
        private MaterialPropertyBlock properties;
        private float hold;
        public Task Kind=>task;
        private TowerPreparationProgress Progress=>LateChapters.Progress.Preparation;
        public override string Prompt=>task==Task.AuxiliaryPower?"Mantén [E] — Restablecer alimentación auxiliar ("+Mathf.RoundToInt(hold/2.5f*100)+"%)":task==Task.Receiver?"[E] Sintonizar receptor":"[E] Habilitar acceso a la torre";
        private void Start()
        {
            probe=new InteractionProbe(leo.transform);controller=FindAnyObjectByType<PlayerInteraction>();properties=new MaterialPropertyBlock();
        }
        public override bool IsAvailable(InteractionProbe player)=>!ReceiverTuningPanel.IsOpen&&!(task==Task.AuxiliaryPower&&Progress.AuxiliaryPowerRestored)&&!(task==Task.AccessConsole&&Progress.AccessUnlocked)&&player.CanReach(InteractionPoint,1.15f,Vector2.down,1.15f);
        public override void Interact(NarrativeDirector director)
        {
            if(director==null||director.IsOpen||!leo.CanAct||leo.Aiming)return;
            if(task==Task.AuxiliaryPower){SurvivalPlayer.Notify("Mantén E para restablecer la alimentación auxiliar.");return;}
            if(!Progress.AuxiliaryPowerRestored){director.OpenDialogue(missingPower,null);return;}
            if(task==Task.Receiver)
            {
                ReceiverTuningPanel.Open(leo,transmission,()=>director.OpenDialogue(identified,null));return;
            }
            if(!Progress.FrequencyIdentified){director.OpenDialogue(missingSignal,null);return;}
            if(!LateChapters.Progress.Herald.ModuleInstalled){SurvivalPlayer.Notify("Antes de subir, debo instalar el M-80 que está sobre la mesa central.");return;}
            if(Progress.UnlockAccess())director.OpenDialogue(unlocked,null);
        }
        private void Update()
        {
            if(leo==null||probe==null)return;
            if(task==Task.AuxiliaryPower&&!Progress.AuxiliaryPowerRestored&&!GameplayPause.InputsBlocked)
            {
                bool operating=leo.CanAct&&!leo.Aiming&&Keyboard.current!=null&&Keyboard.current.eKey.isPressed&&IsAvailable(probe)&&(controller==null||controller.FocusTarget==this);
                hold=operating?Mathf.Min(2.5f,hold+Time.deltaTime):Mathf.Max(0,hold-Time.deltaTime);
                if(hold>=2.5f&&Progress.RestoreAuxiliaryPower())SurvivalPlayer.Notify("Alimentación auxiliar restablecida. El receptor ya responde.");
            }
            bool complete=task==Task.AuxiliaryPower?Progress.AuxiliaryPowerRestored:task==Task.Receiver?Progress.FrequencyIdentified:Progress.AccessUnlocked;
            if(statusLamp!=null)statusLamp.color=complete?new Color(.35f,.8f,.5f):new Color(.8f,.19f,.12f);
            if(artwork!=null&&properties!=null)
            {
                artwork.GetPropertyBlock(properties);float brightness=Progress.AuxiliaryPowerRestored?1:.26f;
                properties.SetColor("_Color",new Color(brightness,brightness,brightness,1));artwork.SetPropertyBlock(properties);
            }
        }
    }
}
