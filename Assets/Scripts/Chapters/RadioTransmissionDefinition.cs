using UnityEngine;

namespace FrecuenciaCero
{
    [CreateAssetMenu(menuName="Frecuencia Cero/Radio/Transmisión")]
    public sealed class RadioTransmissionDefinition : ScriptableObject
    {
        public float minimumMHz=88,maximumMHz=108,stepMHz=.1f;
        public float targetMHz=93.7f,toleranceMHz=.075f,stableSeconds=1.2f;
        public AudioClip interference;
        public float Strength(float mhz)=>Mathf.Exp(-Mathf.Pow((mhz-targetMHz)/.35f,2));
        public bool Matches(float mhz)=>Mathf.Abs(mhz-targetMHz)<=toleranceMHz;
    }
}
