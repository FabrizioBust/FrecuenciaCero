using UnityEngine;

namespace FrecuenciaCero
{
    // Referencias al arte de la compuerta de hierro. Lo rellena automáticamente el Editor
    // (CabinGateSpritesSetup) buscando Puerta_Acerradero_3 y Puerta_Acerradero_Abierta_4.
    public sealed class CabinGateSprites : ScriptableObject
    {
        public Sprite closed;
        public Sprite open;
    }
}
