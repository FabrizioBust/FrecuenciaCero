using System.Collections.Generic;

namespace FrecuenciaCero
{
    // Chapter continuity belongs to the same mission session as health, inventory and collected IDs.
    public sealed class ChapterProgress
    {
        private readonly HashSet<string> clues = new HashSet<string>();
        public bool ClosingStarted { get; private set; }
        public bool TwoStarted { get; private set; }
        public bool ArrivalFinished { get; private set; }
        public bool RadioCompleted { get; private set; }
        public bool WindowExtinguished { get; private set; }
        public bool DoorConversationCompleted { get; private set; }
        public bool CabinEntered { get; private set; }
        public bool StorageUnlocked { get; private set; }
        public bool InquilinoAwakened { get; private set; }
        public bool StorageCodeSolved { get; private set; }
        public bool FunicularRouteFound { get; private set; }
        public bool LevelTwoCompleted { get; private set; }
        public int ClueCount => clues.Count;
        public bool HasClue(string id) => !string.IsNullOrEmpty(id) && clues.Contains(id);
        public bool RecordClue(string id) => !string.IsNullOrEmpty(id) && clues.Add(id);
        public bool BeginClosing() { if (ClosingStarted) return false; ClosingStarted = true; return true; }
        public bool StartTwo() { if (TwoStarted) return false; TwoStarted = true; return true; }
        public void FinishArrival() => ArrivalFinished = true;
        public void FinishRadio() => RadioCompleted = true;
        public void ExtinguishWindow() => WindowExtinguished = true;
        public void FinishDoorConversation() => DoorConversationCompleted = true;
        public void EnterCabin() => CabinEntered = true;
        // A future chapter event may unlock storage; room travel never resets this session flag.
        public void UnlockStorage() => StorageUnlocked = true;
        public void AwakenInquilino() => InquilinoAwakened = true;
        public void SolveStorageCode() { StorageCodeSolved = true; UnlockStorage(); }
        public void FindFunicularRoute() => FunicularRouteFound = true;
        public void CompleteLevelTwo() => LevelTwoCompleted = true;
    }
}
