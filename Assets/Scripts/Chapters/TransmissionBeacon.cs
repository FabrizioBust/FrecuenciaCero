using UnityEngine;

namespace FrecuenciaCero
{
    [DisallowMultipleComponent]
    public sealed class TransmissionBeacon : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer core, halo;
        [SerializeField,Min(1)] private float period=4.8f;
        private bool steady;
        public bool IsSteady=>steady;
        public void SetNormalSignal(){steady=true;}
        private void LateUpdate()
        {
            float pulse=steady?.7f:.5f+.5f*Mathf.Sin(Time.time*Mathf.PI*2/period);
            if(core!=null) core.color=new Color(1,.005f,.008f,.75f+.25f*pulse);
            if(halo!=null) halo.color=new Color(1,.003f,.005f,steady?.1f:.18f+.32f*pulse);
        }
    }
}
