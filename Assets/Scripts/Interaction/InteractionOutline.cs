using UnityEngine;
using UnityEngine.Rendering;

namespace FrecuenciaCero
{
    // Visual discovery queries target state separately from the unchanged E interaction range.
    [DefaultExecutionOrder(300), DisallowMultipleComponent]
    public sealed class InteractionOutline : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer artwork;
        [SerializeField] private MeshRenderer meshArtwork;
        [SerializeField] private WorldInteraction target;
        [SerializeField] private Transform leo;
        [SerializeField] private NarrativeDirector director;
        [SerializeField] private Material outlineMaterial;
        [SerializeField] private float widthWorld = .025f;
        [SerializeField, HideInInspector] private bool yellowPickupOutline;
        [SerializeField] private bool outlineMeshBoundary;
        [SerializeField] private bool narrativeClue;
        [Header("Detección visual — no amplía el alcance de E")]
        [SerializeField, Range(.6f, .9f)] private float closeDiscoveryDistance = .8f;
        [SerializeField, Min(.9f)] private float daylightDiscoveryDistance = 2.5f;
        [SerializeField, Min(.02f)] private float visibilityInterval = .08f;
        [SerializeField, Min(.05f)] private float fadeSeconds = .18f;
        private FlashlightController flashlight;
        private LeoMovement movement;
        private float nextVisibilityCheck, visibilityAmount;
        private bool wantsVisible, clearSight;
        private InteractionProbe probe;
        private MeshRenderer outline;
        private Mesh mesh;
        private Sprite lastSprite;
        private MaterialPropertyBlock properties;
        private int clueIndex = -1;
        private float previousClueWidth;
        private Canvas clueCanvas;
        private CanvasRenderer clueRenderer;
        private Mesh clueMesh;
        private Material clueMaterial;
        private bool clueVisible;
        private bool lastFlipX, lastFlipY;
        private Vector4[] boundary = new Vector4[8];
        private int boundaryCount;
        public WorldInteraction Target => target;
        public bool IsHighlighted => clueVisible;
        public void ShowUncollectedClue(int index) { clueIndex = index; }
        private void Start()
        {
            // Legacy pickups used yellow; only explicitly registered narrative clues keep it.
            if(yellowPickupOutline) yellowPickupOutline = false;
            if (leo == null || outlineMaterial == null || (artwork == null && meshArtwork == null)) { enabled = false; return; }
            probe = new InteractionProbe(leo, true);
            flashlight = leo.GetComponentInChildren<FlashlightController>();
            movement = leo.GetComponent<LeoMovement>();
            var obj = new GameObject("Contorno de silueta",typeof(MeshFilter),typeof(MeshRenderer));
            obj.transform.SetParent(artwork != null ? artwork.transform : meshArtwork.transform,false);
            outline = obj.GetComponent<MeshRenderer>();outline.sharedMaterial = outlineMaterial;
            outline.shadowCastingMode = ShadowCastingMode.Off;outline.receiveShadows = false;
            mesh = new Mesh { name = "Contorno temporal" };obj.GetComponent<MeshFilter>().sharedMesh = mesh;
            properties = new MaterialPropertyBlock();Rebuild();outline.enabled = false;
        }
        private void LateUpdate()
        {
            if(outline == null)return;
            if(artwork != null && (artwork.sprite != lastSprite || artwork.flipX != lastFlipX || artwork.flipY != lastFlipY))Rebuild();
            Renderer source = artwork != null ? (Renderer)artwork : meshArtwork;
            outline.sortingLayerID = source.sortingLayerID;outline.sortingOrder = source.sortingOrder+1;
            var camera = Camera.main;
            float pixel = camera != null ? camera.orthographicSize * 2f / Mathf.Max(1, camera.pixelHeight) : .01f;
            widthWorld = pixel * 2f; // Geometry margin; shader draws a one-pixel edge.
            if (!Mathf.Approximately(previousClueWidth, widthWorld)) { Rebuild(); previousClueWidth = widthWorld; }
            bool available = source.enabled && source.gameObject.activeInHierarchy && target != null && target.isActiveAndEnabled &&
                (clueIndex < 0 || !CabinClues.Found(clueIndex)) && !RetenTravel.IsLoading && !GameplayPause.InputsBlocked &&
                director != null && !director.IsOpen && movement != null && movement.enabled && !movement.IsBlocked;
            if (available && Time.unscaledTime >= nextVisibilityCheck)
            {
                nextVisibilityCheck = Time.unscaledTime + visibilityInterval;
                float distance = Vector2.Distance(probe.Position, target.InteractionPoint);
                bool near = distance <= closeDiscoveryDistance;
                bool daylight = distance <= daylightDiscoveryDistance && DarknessController.LightLevelAt(target.InteractionPoint) >= .35f;
                bool lit = flashlight != null && (flashlight.CoversInteraction(source.bounds.center) ||
                    flashlight.CoversInteraction((Vector3)target.InteractionPoint + Vector3.up * .35f));
                wantsVisible = (near || daylight || lit) && target.IsAvailable(probe);
                clearSight = (wantsVisible || visibilityAmount > .005f) && probe.HasLineOfSight(target.InteractionPoint, target.transform, source.transform);
            }
            // Walls, collection, modal screens and scene changes hide immediately; aim changes fade.
            if (!available || !clearSight) visibilityAmount = 0;
            else visibilityAmount = Mathf.MoveTowards(visibilityAmount, wantsVisible ? 1 : 0, Time.unscaledDeltaTime / fadeSeconds);
            var tint = clueIndex >= 0 || narrativeClue ? new Color(.92f,.77f,.24f,.9f) : new Color(.94f,.96f,.97f,.92f);
            tint.a *= visibilityAmount;
            properties.SetColor("_OutlineColor", tint);
            properties.SetFloat("_ScreenPixelOutline", 1f);
            clueVisible = visibilityAmount > .005f;
            outline.enabled = false;
            DrawClueAfterPixelUpscale(camera);
        }
        private void Rebuild()
        {
            if(artwork == null) { RebuildMesh(); return; }
            lastSprite = artwork.sprite;if(lastSprite == null)return;
            lastFlipX=artwork.flipX;lastFlipY=artwork.flipY;boundaryCount=0;
            float ppu=lastSprite.pixelsPerUnit;
            float pad=widthWorld/Mathf.Max(.001f,Mathf.Abs(artwork.transform.lossyScale.x));
            Vector2 min=-lastSprite.pivot/ppu-Vector2.one*pad,max=(lastSprite.rect.size-lastSprite.pivot)/ppu+Vector2.one*pad;
            Rect rect=lastSprite.textureRect;var tex=lastSprite.texture;
            Vector2 uvMin=new Vector2((rect.x-pad*ppu)/tex.width,(rect.y-pad*ppu)/tex.height);
            Vector2 uvMax=new Vector2((rect.xMax+pad*ppu)/tex.width,(rect.yMax+pad*ppu)/tex.height);
            mesh.Clear();mesh.vertices=new[]{new Vector3(min.x,min.y),new Vector3(min.x,max.y),new Vector3(max.x,max.y),new Vector3(max.x,min.y)};
            var flipped=mesh.vertices;
            for(int i=0;i<flipped.Length;i++) { if(lastFlipX)flipped[i].x=-flipped[i].x;if(lastFlipY)flipped[i].y=-flipped[i].y; }
            mesh.vertices=flipped;
            mesh.uv=new[]{uvMin,new Vector2(uvMin.x,uvMax.y),uvMax,new Vector2(uvMax.x,uvMin.y)};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();
            properties.SetTexture("_MainTex",tex);
            properties.SetVector("_UVRect",new Vector4(rect.x/tex.width,rect.y/tex.height,rect.xMax/tex.width,rect.yMax/tex.height));
            properties.SetVector("_OutlineStep",new Vector4(pad*ppu/tex.width,pad*ppu/tex.height,0,0));
            outline.SetPropertyBlock(properties);
        }
        private void RebuildMesh()
        {
            var original = meshArtwork.GetComponent<MeshFilter>().sharedMesh;
            mesh.Clear();mesh.vertices = original.vertices;mesh.triangles = original.triangles;mesh.uv = original.uv;
            var tex = meshArtwork.sharedMaterial.mainTexture;
            var uv = mesh.uv;Vector2 min=Vector2.one*float.PositiveInfinity,max=Vector2.one*float.NegativeInfinity;
            boundaryCount=outlineMeshBoundary && uv.Length<=8 ? uv.Length : 0;
            for(int i=0;i<boundaryCount;i++) boundary[i]=new Vector4(uv[i].x,uv[i].y,0,0);
            foreach(var p in uv){min=Vector2.Min(min,p);max=Vector2.Max(max,p);}
            var vertices=mesh.vertices;var bounds=original.bounds;
            float pad=widthWorld/Mathf.Max(.001f,Mathf.Abs(meshArtwork.transform.lossyScale.x));
            for(int i=0;i<vertices.Length;i++)
            {
                Vector3 sign=vertices[i]-bounds.center;
                vertices[i]+=new Vector3(Mathf.Sign(sign.x)*pad,Mathf.Sign(sign.y)*pad,0);
                uv[i]+=new Vector2(Mathf.Sign(sign.x)*pad/Mathf.Max(.01f,bounds.size.x)*(max.x-min.x),Mathf.Sign(sign.y)*pad/Mathf.Max(.01f,bounds.size.y)*(max.y-min.y));
            }
            mesh.vertices=vertices;mesh.uv=uv;mesh.RecalculateBounds();
            properties.SetTexture("_MainTex",tex);properties.SetVector("_UVRect",new Vector4(min.x,min.y,max.x,max.y));
            properties.SetVector("_OutlineStep",new Vector4(pad/bounds.size.x*(max.x-min.x),pad/bounds.size.y*(max.y-min.y),0,0));
            outline.SetPropertyBlock(properties);
        }
        private void DrawClueAfterPixelUpscale(Camera camera)
        {
            if(!clueVisible && clueCanvas==null) return;
            // Pixel Perfect scales world outlines into thick blocks. Draw the SAME alpha mesh
            // after that upscale so its derivative is one actual output pixel, not one enlarged texel.
            if (clueCanvas == null)
            {
                var obj = new GameObject("Contorno de interacción en pantalla", typeof(RectTransform), typeof(Canvas));
                obj.transform.SetParent(transform, false);
                clueCanvas = obj.GetComponent<Canvas>(); clueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                clueCanvas.sortingOrder = 1;
                var graphic = new GameObject("Contorno", typeof(RectTransform), typeof(CanvasRenderer));
                graphic.transform.SetParent(obj.transform, false);
                clueRenderer = graphic.GetComponent<CanvasRenderer>();
                clueRenderer.materialCount = 1;
                clueMaterial = new Material(outlineMaterial); clueMesh = new Mesh { name = "Silueta de pista en pantalla" };
            }
            clueCanvas.enabled = clueVisible && camera != null;
            if (!clueCanvas.enabled) return;
            var canvasRect = (RectTransform)clueCanvas.transform;
            var points = mesh.vertices;
            for (int i = 0; i < points.Length; i++)
            {
                var world = outline.transform.TransformPoint(points[i]);
                var screen = camera.WorldToScreenPoint(world);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local);
                points[i] = local;
            }
            clueMesh.Clear(); clueMesh.vertices = points; clueMesh.uv = mesh.uv; clueMesh.triangles = mesh.triangles;
            var colors = new Color32[points.Length]; for (int i=0;i<colors.Length;i++) colors[i]=new Color32(255,255,255,255);
            clueMesh.colors32 = colors; clueMesh.RecalculateBounds();
            clueMaterial.SetTexture("_MainTex", artwork != null ? artwork.sprite.texture : meshArtwork.sharedMaterial.mainTexture);
            clueRenderer.SetTexture(clueMaterial.mainTexture);
            clueMaterial.SetVector("_UVRect", properties.GetVector("_UVRect"));
            clueMaterial.SetColor("_OutlineColor", properties.GetColor("_OutlineColor"));
            clueMaterial.SetFloat("_ClipVertexCount",boundaryCount);
            if(boundaryCount>0) clueMaterial.SetVectorArray("_ClipVertices",boundary);
            clueMaterial.SetFloat("_ScreenPixelOutline", 1);
            clueRenderer.SetMaterial(clueMaterial, 0); clueRenderer.SetMesh(clueMesh);
        }
        private void OnDisable(){if(outline != null)outline.enabled=false;if(clueCanvas!=null)clueCanvas.enabled=false;clueVisible=false;visibilityAmount=0;wantsVisible=false;clearSight=false;}
        private void OnDestroy(){if(mesh != null)Destroy(mesh);if(clueMesh!=null)Destroy(clueMesh);if(clueMaterial!=null)Destroy(clueMaterial);}
    }
}
