namespace FrecuenciaCero
{
    // Owned by the current mission, never shared with Herald health or the M-80 recharge.
    public sealed class FinaleProgress
    {
        public bool DeepDefeated { get; private set; }
        public bool FinalRouteOpen { get; private set; }
        public bool FrequencyStable { get; private set; }
        public bool TransmissionRestored { get; private set; }
        public bool GameCompleted { get; private set; }
        private readonly bool[] circuits = new bool[3];
        public float TunedMHz { get; private set; } = 88;
        public bool AllCircuits => circuits[0]&&circuits[1]&&circuits[2];
        public bool Circuit(int index) => index>=0&&index<3&&circuits[index];
        public void MarkDeepDefeated(){DeepDefeated=true;}
        public void OpenFinalRoute(){if(DeepDefeated)FinalRouteOpen=true;}
        public void SetCircuit(int index,bool connected)
        {if(index<0||index>=3||TransmissionRestored)return;circuits[index]=connected;if(!AllCircuits)FrequencyStable=false;}
        public void Tune(float value){TunedMHz=value;if(!TransmissionRestored)FrequencyStable=false;}
        public bool Stabilize(){if(!AllCircuits)return false;FrequencyStable=true;return true;}
        public bool Restart(){if(!AllCircuits||!FrequencyStable||TransmissionRestored)return false;TransmissionRestored=true;return true;}
        public void Complete(){if(TransmissionRestored)GameCompleted=true;}
    }
}
