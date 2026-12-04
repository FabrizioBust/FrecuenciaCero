using UnityEngine;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CableGraphic : MaskableGraphic
    {
        private Vector2 start,end;
        public void SetEndpoints(Vector2 a,Vector2 b,Color tint){start=a;end=b;color=tint;SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Strip(vh,8,new Color(.018f,.022f,.025f));Strip(vh,4,color);
        }
        private void Strip(VertexHelper vh,float width,Color tint)
        {
            const int samples=28;int first=vh.currentVertCount;
            Vector2 a=start+new Vector2(150,-40),b=end+new Vector2(-120,-70);
            for(int i=0;i<=samples;i++)
            {
                float t=i/(float)samples,u=1-t;Vector2 p=u*u*u*start+3*u*u*t*a+3*u*t*t*b+t*t*t*end;
                Vector2 tangent=3*u*u*(a-start)+6*u*t*(b-a)+3*t*t*(end-b);Vector2 normal=new Vector2(-tangent.y,tangent.x).normalized*width*.5f;
                var v=UIVertex.simpleVert;v.color=tint;v.position=p+normal;vh.AddVert(v);v.position=p-normal;vh.AddVert(v);
                if(i>0){int n=first+i*2;vh.AddTriangle(n-2,n-1,n);vh.AddTriangle(n,n-1,n+1);}
            }
        }
    }
}
