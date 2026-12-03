namespace FrecuenciaCero
{
    // Session-owned flags; New Game resets them with LateChapterProgress.
    public sealed class TowerClimbProgress
    {
        private readonly ObjectiveState objectives;
        public bool BaseVisited { get; private set; }
        public bool IntermediateVisited { get; private set; }
        public bool DriveRepaired { get; private set; }
        public bool CablesIsolated { get; private set; }
        public TowerClimbProgress(ObjectiveState objectives) { this.objectives = objectives; }
        public void Visit(bool intermediate)
        {
            BaseVisited = true;
            if (intermediate) IntermediateVisited = true;
            RefreshObjective();
        }
        public bool RepairDrive()
        {
            if (DriveRepaired) return false;
            DriveRepaired = true; RefreshObjective(); return true;
        }
        public bool IsolateCables()
        {
            if (CablesIsolated) return false;
            CablesIsolated = true; RefreshObjective(); return true;
        }
        public void RefreshObjective()
        {
            if (!DriveRepaired) objectives.Set("n4_tower_drive", "Reparar el mecanismo de acceso del segundo rellano");
            else if (!IntermediateVisited) objectives.Set("n4_tower_intermediate", "Ascender por la estructura de la torre");
            else if (!CablesIsolated) objectives.Set("n4_tower_cables", "Desactivar la alimentación de los cables averiados");
            else objectives.Set("n4_tower_upper", "Continuar hacia el tramo superior de la torre");
        }
    }
}
