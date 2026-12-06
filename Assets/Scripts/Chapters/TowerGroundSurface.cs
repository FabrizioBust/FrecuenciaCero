using UnityEngine;

namespace FrecuenciaCero
{
    // Audio-only adapter for the natural ground at the tower base. LeoFootstepAudio
    // owns all steps and ladder sounds; this component never creates parallel sources.
    [DisallowMultipleComponent]
    public sealed class TowerGroundSurface : MonoBehaviour
    {
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private LeoFootstepAudio footsteps;

        private void Awake()
        {
            if(climber!=null&&footsteps!=null)footsteps.ConfigureTower(climber,0);
        }
    }
}
