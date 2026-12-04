using UnityEngine;

namespace FrecuenciaCero
{
    public sealed class FinalePresentationData : ScriptableObject
    {
        public AudioClip finalMusic;
        public RadioTransmissionDefinition frequency;
        public Sprite cabinet;
        public DialogueSequence finalRadio;
        [TextArea(4,12)] public string[] epilogue;
        [TextArea(12,30)] public string credits;
        [TextArea(8,16)] public string endingMusicCredits;
        public Font creditsFont;
        public float importedMusicSeconds;
    }
}
