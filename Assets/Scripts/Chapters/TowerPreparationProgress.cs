namespace FrecuenciaCero
{
    // Owned by LateChapterProgress, so New Game resets it and scene travel preserves it.
    public sealed class TowerPreparationProgress
    {
        private readonly ObjectiveState objectives;
        public bool SummitReached {get;private set;}
        public bool CabinVisited {get;private set;}
        public bool AuxiliaryPowerRestored {get;private set;}
        public bool FrequencyIdentified {get;private set;}
        public bool AccessUnlocked {get;private set;}
        public float TunedMHz {get;private set;}=88;
        public float DawnPhase {get;private set;}
        public TowerPreparationProgress(ObjectiveState objectives){this.objectives=objectives;}
        public void VisitSummit(){SummitReached=true;AdvanceDawn(.12f);RefreshObjective();}
        public void VisitCabin(){SummitReached=true;CabinVisited=true;AdvanceDawn(.24f);RefreshObjective();}
        public void AdvanceDawn(float phase){DawnPhase=System.Math.Max(DawnPhase,System.Math.Min(1,System.Math.Max(0,phase)));}
        public void Tune(float mhz){TunedMHz=mhz;}
        public bool RestoreAuxiliaryPower()
        {
            if(AuxiliaryPowerRestored)return false;
            AuxiliaryPowerRestored=true;AdvanceDawn(.30f);RefreshObjective();return true;
        }
        public bool IdentifyFrequency()
        {
            if(!AuxiliaryPowerRestored||FrequencyIdentified)return false;
            FrequencyIdentified=true;AdvanceDawn(.40f);RefreshObjective();return true;
        }
        public bool UnlockAccess()
        {
            if(!AuxiliaryPowerRestored||!FrequencyIdentified||AccessUnlocked)return false;
            AccessUnlocked=true;AdvanceDawn(.48f);RefreshObjective();return true;
        }
        public void RefreshObjective()
        {
            if(!SummitReached)objectives.Set("n4_signal",MountainAscent.Objective);
            else if(!CabinVisited)objectives.Set("n4_caseta","Entrar en la caseta de mantenimiento");
            else if(!AuxiliaryPowerRestored)objectives.Set("n4_auxiliary","Restablecer la electricidad auxiliar");
            else if(!FrequencyIdentified)objectives.Set("n4_frequency","Sintonizar e identificar la frecuencia anómala");
            else if(!LateChapters.Progress.Herald.ModuleInstalled)objectives.Set("n4_m80","Instalar el módulo M-80 en el Walkman");
            else if(!AccessUnlocked)objectives.Set("n4_access","Desbloquear el acceso a la torre");
            else objectives.Set("n4_transmitter","Reparar el transmisor en la parte superior de la torre");
        }
    }
}
