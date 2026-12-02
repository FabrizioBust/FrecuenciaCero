using UnityEngine;

namespace FrecuenciaCero
{
    // Five rows of real sprite frames; alpha transitions complement, rather than replace, the poses.
    public sealed class HeraldVisual : MonoBehaviour
    {
        public enum Motion { Appear, Walk, Chase, Recoil, Dissolve, Observe }
        [SerializeField] private SpriteRenderer artwork;
        [SerializeField] private Sprite[] frames = new Sprite[20];
        private Motion motion;
        private float elapsed;
        private float opacity=1;
        public SpriteRenderer Artwork=>artwork;
        public void Pose(Motion state,float alpha=1)
        {
            if(state!=motion){motion=state;elapsed=0;}
            opacity=alpha;
        }
        public void Face(float direction){if(Mathf.Abs(direction)>.01f)artwork.flipX=direction>0;}
        private void LateUpdate()
        {
            if(artwork==null||frames.Length<20)return;
            if(!GameplayPause.IsPaused)elapsed+=Time.deltaTime;
            int row=motion==Motion.Observe?1:(int)motion;
            int frame=motion==Motion.Observe?0:motion==Motion.Walk||motion==Motion.Chase?Mathf.FloorToInt(elapsed*(motion==Motion.Chase?7:4))%4:Mathf.Min(3,Mathf.FloorToInt(elapsed*5));
            artwork.sprite=frames[row*4+frame];
            artwork.color=new Color(.8f,.85f,.92f,opacity);artwork.enabled=opacity>.005f;
        }
    }
}
