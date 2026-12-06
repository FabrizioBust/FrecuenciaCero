using UnityEngine;

namespace FrecuenciaCero
{
    public enum FootstepSurface { Dirt, Grass, RetenWood, CabinWood, Metal, MetalLadder }
    [CreateAssetMenu(menuName="Frecuencia Cero/Audio/Paleta de sonidos")]
    public sealed class GameSoundPalette : ScriptableObject
    {
        public AudioClip[] dirt, grass, retenWood, cabinWood;
        public AudioClip[] metal, metalLadder;
        public AudioClip motorRunning, motorStopping, truckDoor, river;
        public AudioClip[] radioStatic;
        public AudioClip radioCut;
        public AudioClip[] Steps(FootstepSurface surface)
        {
            switch(surface){case FootstepSurface.Grass:return grass;case FootstepSurface.RetenWood:return retenWood;case FootstepSurface.CabinWood:return cabinWood;case FootstepSurface.Metal:return metal;case FootstepSurface.MetalLadder:return metalLadder;default:return dirt;}
        }
    }
}
