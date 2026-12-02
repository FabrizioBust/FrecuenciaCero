using UnityEngine;

namespace FrecuenciaCero
{
    // Only the new dirt approach has recorded footsteps; upper steel decks retain their ambience.
    [DisallowMultipleComponent]
    public sealed class TowerGroundSurface : MonoBehaviour
    {
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private LeoFootstepAudio footsteps;
        private void Update()
        {
            if(footsteps!=null&&climber!=null)footsteps.enabled=climber.CurrentDeck==0&&!climber.IsClimbing;
        }
        private void OnDisable(){if(footsteps!=null)footsteps.enabled=false;}
    }
}
