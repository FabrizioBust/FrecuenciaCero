namespace FrecuenciaCero
{
    // Mission session state: survives room changes and retries, resets with New Game.
    public sealed class HeraldProgress
    {
        public const float PulseCooldownSeconds = 6f;
        public bool ModuleInstalled { get; private set; }
        public bool BaseRepelled { get; private set; }
        public float PulseReadyAt { get; private set; }
        public bool InstallModule()
        {
            if (ModuleInstalled) return false;
            ModuleInstalled = true; return true;
        }
        public bool TryPulse(float now)
        {
            if (!ModuleInstalled || now < PulseReadyAt) return false;
            PulseReadyAt = now + PulseCooldownSeconds; return true;
        }
        public void MarkBaseRepelled() { BaseRepelled = true; }
    }
}
