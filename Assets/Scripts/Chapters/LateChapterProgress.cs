using UnityEngine;

namespace FrecuenciaCero
{
    // Estado de los capítulos III y IV. Se asocia a la sesión de misión actual: cuando
    // RetenMission.ResetSession crea una sesión nueva (Nueva partida), este estado se reinicia solo.
    public static class LateChapters
    {
        private static MissionProgress owner;
        private static LateChapterProgress current;
        public static LateChapterProgress Progress
        {
            get
            {
                MissionProgress session = RetenMission.Session;
                if (current == null || owner != session)
                {
                    owner = session;
                    current = new LateChapterProgress(session.Objectives);
                }
                return current;
            }
        }
    }

    public sealed class LateChapterProgress
    {
        public const int BrakeCount = 3, SwitchCount = 4;
        private readonly ObjectiveState objectives;
        private readonly bool[] brakes = new bool[BrakeCount];
        private readonly bool[] switches = new bool[SwitchCount];
        public TowerPreparationProgress Preparation { get; }
        public TowerClimbProgress Climb { get; }
        public HeraldProgress Herald { get; }
        public FinaleProgress Finale { get; }
        public LateChapterProgress(ObjectiveState objectives) { this.objectives = objectives; Preparation=new TowerPreparationProgress(objectives); Climb=new TowerClimbProgress(objectives); Herald=new HeraldProgress(); Finale=new FinaleProgress(); }

        public bool FunicularStarted { get; private set; }
        public bool FunicularIntroSeen { get; private set; }
        public bool FunicularCompleted { get; private set; }
        public int BrakesRepaired { get; private set; }
        public bool TowerStarted { get; private set; }
        public bool AscentStarted { get; private set; }
        public int SwitchesOn { get; private set; }
        public bool SwitchesReady { get { return SwitchesOn >= SwitchCount; } }
        public bool EndingStarted { get; private set; }
        public bool MasterActivated { get; private set; }
        public bool ImitationSeen { get; private set; }

        public void StartFunicular()
        {
            if (FunicularStarted || FunicularCompleted) return;
            FunicularStarted = true;
            objectives.Set("funicular_brakes", "Reparar los frenos del funicular (" + BrakesRepaired + "/" + BrakeCount + ")");
        }
        public void MarkFunicularIntro() { FunicularIntroSeen = true; }
        public bool IsBrakeRepaired(int index) { return index >= 0 && index < BrakeCount && brakes[index]; }
        public bool RepairBrake(int index)
        {
            if (index < 0 || index >= BrakeCount || brakes[index]) return false;
            brakes[index] = true;
            BrakesRepaired++;
            if (BrakesRepaired >= BrakeCount)
            {
                FunicularCompleted = true;
                objectives.Set("funicular_arrival", FunicularElevator.ReturnObjective);
            }
            else objectives.Set("funicular_brakes", "Reparar los frenos del funicular (" + BrakesRepaired + "/" + BrakeCount + ")");
            return true;
        }

        public void StartAscent()
        {
            AscentStarted=true;
            objectives.Set("n4_signal",MountainAscent.Objective);
        }
        public void StartTower()
        {
            if (TowerStarted) return;
            TowerStarted = true;
            RefreshTowerObjective();
        }
        public bool IsSwitchOn(int index) { return index >= 0 && index < SwitchCount && switches[index]; }
        public bool ActivateSwitch(int index)
        {
            if (index < 0 || index >= SwitchCount || switches[index]) return false;
            switches[index] = true;
            SwitchesOn++;
            RefreshTowerObjective();
            return true;
        }
        private void RefreshTowerObjective()
        {
            if (EndingStarted || MasterActivated) return;
            if (SwitchesReady) objectives.Set("tower_master", "Activar el interruptor maestro en la sala de control");
            else objectives.Set("tower_switches", "Activar los interruptores de zona (" + SwitchesOn + "/" + SwitchCount + ")");
        }
        public bool BeginEnding()
        {
            if (EndingStarted || !SwitchesReady) return false;
            EndingStarted = true;
            objectives.Set("tower_shutdown", "Desconectar la frecuencia");
            return true;
        }
        public bool ActivateMaster()
        {
            if (MasterActivated || !EndingStarted) return false;
            MasterActivated = true;
            objectives.Set("descent", "Descender de la montaña");
            return true;
        }
        public void SeeImitation() { ImitationSeen = true; }
    }

    // Para entrar directamente a una escena de la torre desde el Editor.
    public sealed class TowerContext : MonoBehaviour
    {
        private void Start() { LateChapters.Progress.StartTower(); }
    }
}
