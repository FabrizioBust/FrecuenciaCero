using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// In-place visual authoring. No chapter reconstruction, collider edits or new gameplay.
public static class ChapterThreeIndustrialPolish
{
    const string Folder="Assets/Art/Nivel03/PulidoIndustrial/";
    const string Scenes="Assets/Scenes/Nivel03/";
    static void Set(UnityEngine.Object obj,Action<SerializedObject> edit) {var s=new SerializedObject(obj);edit(s);s.ApplyModifiedPropertiesWithoutUndo();}
    static T Asset<T>(string path) where T:UnityEngine.Object => AssetDatabase.LoadAssetAtPath<T>(path);
    static Material Material(string name,string shader)
    {
        string path=Folder+name+".mat";var material=Asset<Material>(path);
        if(material==null){material=new Material(Shader.Find(shader));AssetDatabase.CreateAsset(material,path);}
        return material;
    }
    static void Import(string name,float ppu,bool bottom)
    {
        string path=Folder+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=ppu;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=bottom?512:2048;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;
        settings.spriteAlignment=(int)(bottom?SpriteAlignment.BottomCenter:SpriteAlignment.Center);importer.SetTextureSettings(settings);importer.SaveAndReimport();
    }
    [MenuItem("Frecuencia Cero/Capítulo III/Aplicar frenos, movimiento y cierre industrial")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena antes de aplicar.");
        Directory.CreateDirectory("Temp/PulidoIndustrialIII");
        string original=SceneManager.GetActiveScene().path;
        try
        {
            Import("FrenoHidraulico",256,true);Import("CierreAscensor",128,false);
            Car("N3_VagonA",true);Car("N3_VagonB",false);Mountain();
            File.WriteAllText("Temp/PulidoIndustrialIII/Aplicado.txt","OK — vagones y mirador actualizados; colliders conservados.");
        }
        finally {if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static string ColliderSnapshot() => string.Join("\n",UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).OrderBy(c=>c.name).Select(c=>c.name+" "+c.transform.position+" "+c.transform.lossyScale+" "+c.offset+" "+(c is BoxCollider2D b?b.size.ToString():"")));
    static Vector2 Px(Sprite background,float x,float y) => new Vector2((x-background.rect.width*.5f)/background.pixelsPerUnit,(background.rect.height*.5f-y)/background.pixelsPerUnit);
    static InteractionOutline Outline(GameObject host,WorldInteraction target,SpriteRenderer sprite,MeshRenderer mesh,bool boundary=false)
    {
        var outline=host.GetComponent<InteractionOutline>();if(outline==null)outline=host.AddComponent<InteractionOutline>();
        Set(outline,s=>
        {
            s.FindProperty("artwork").objectReferenceValue=sprite;s.FindProperty("meshArtwork").objectReferenceValue=mesh;
            s.FindProperty("target").objectReferenceValue=target;s.FindProperty("leo").objectReferenceValue=UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;
            s.FindProperty("director").objectReferenceValue=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
            s.FindProperty("outlineMaterial").objectReferenceValue=Asset<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");
            s.FindProperty("outlineMeshBoundary").boolValue=boundary;s.FindProperty("yellowPickupOutline").boolValue=false;
        });return outline;
    }
    static void Car(string name,bool first)
    {
        var scene=EditorSceneManager.OpenScene(Scenes+name+".unity");string before=ColliderSnapshot();
        var background=GameObject.Find("Fondo").GetComponent<SpriteRenderer>();
        var mechanism=Asset<Sprite>(Folder+"FrenoHidraulico.png");
        foreach(var brake in UnityEngine.Object.FindObjectsByType<FunicularBrakeStation>(FindObjectsSortMode.None))
        {
            var so=new SerializedObject(brake);var previous=(SpriteRenderer)so.FindProperty("artwork").objectReferenceValue;
            if(previous!=null&&!previous.name.StartsWith("Freno hidráulico "))previous.enabled=false;
            var art=background.transform.Find("Freno hidráulico "+so.FindProperty("index").intValue);
            if(art==null){var obj=new GameObject("Freno hidráulico "+so.FindProperty("index").intValue,typeof(SpriteRenderer),typeof(YSort));art=obj.transform;art.SetParent(background.transform,false);}
            art.position=(Vector3)(brake.InteractionPoint+Vector2.down*.04f);art.localScale=Vector3.one*(.76f/mechanism.bounds.size.y);
            var renderer=art.GetComponent<SpriteRenderer>();renderer.enabled=true;renderer.sprite=mechanism;renderer.sharedMaterial=Asset<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");renderer.color=Color.white;
            Set(brake,s=>s.FindProperty("artwork").objectReferenceValue=renderer);Outline(art.gameObject,brake,renderer,null);
        }
        var orange=GameObject.Find("Luz del freno 1");if(orange!=null)orange.SetActive(false);
        var windowsMaterial=Material("VentanasFunicular","FrecuenciaCero/VentanasFunicular");
        windowsMaterial.SetTexture("_FarTex",Asset<Texture2D>("Assets/Art/Nivel03/Descenso/SalidaMontanaPanorama.png"));
        var atlas=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/Exterior/ExteriorReten_ProvisionalAtlas.png").OfType<Sprite>().ToArray();
        var tree=atlas.First(s=>s.name=="Pino_Alto");var rock=atlas.First(s=>s.name=="Roca_Musgo");
        windowsMaterial.SetTexture("_TreeTex",tree.texture);windowsMaterial.SetTexture("_RockTex",rock.texture);
        windowsMaterial.SetVector("_TreeRect",RectUV(tree));windowsMaterial.SetVector("_RockRect",RectUV(rock));EditorUtility.SetDirty(windowsMaterial);AssetDatabase.SaveAssetIfDirty(windowsMaterial);
        var windows=new System.Collections.Generic.List<MeshRenderer>();
        float[] left=first?new[]{211f,680f}:new[]{172f,540f};float[] right=first?new[]{363f,826f}:new[]{369f,733f};
        for(int i=0;i<2;i++)for(int pane=0;pane<2;pane++)
        {
            float top=pane==0?202:247,bottom=pane==0?232:(first?318:312);
            var rect=new Rect(left[i],top,right[i]-left[i],bottom-top);
            Vector2[] polygon=Rounded(rect,3);
            var renderer=Geometry(background,"Ventana móvil "+i+"_"+pane,polygon,name+"_Ventana"+i+pane,windowsMaterial,true);
            renderer.sortingOrder=-1990;windows.Add(renderer);
        }
        // Exact native polygon cutouts let a baked door retain its real silhouette; no rectangle UI.
        if(first)
        {
            var door=UnityEngine.Object.FindObjectsByType<FunicularConnector>(FindObjectsSortMode.None).OrderBy(d=>d.transform.position.x).First();
            var polygon=new[]{new Vector2(17,154),new Vector2(88,177),new Vector2(111,191),new Vector2(111,465),new Vector2(87,486),new Vector2(16,480),new Vector2(14,465),new Vector2(14,171)};
            DoorOutline(background,door,polygon,name+"_Puerta");
        }
        else
        {
            var door=UnityEngine.Object.FindObjectsByType<FunicularHint>(FindObjectsSortMode.None).FirstOrDefault();
            if(door!=null)DoorOutline(background,door,Rounded(new Rect(824,172,158,298),9),name+"_Puerta");
        }
        var host=GameObject.Find("Movimiento visual del funicular");if(host==null)host=new GameObject("Movimiento visual del funicular",typeof(FunicularMotion));
        Set(host.GetComponent<FunicularMotion>(),s=>
        {
            s.FindProperty("controller").objectReferenceValue=UnityEngine.Object.FindAnyObjectByType<FunicularController>();
            s.FindProperty("worldCamera").objectReferenceValue=Camera.main;s.FindProperty("cabinArtwork").objectReferenceValue=background.transform;
            var array=s.FindProperty("windows");array.arraySize=windows.Count;for(int i=0;i<windows.Count;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=windows[i];
            s.FindProperty("sparkMaterial").objectReferenceValue=Asset<Material>("Assets/Art/Intro/IntroPaisaje.mat");
            s.FindProperty("sparkPoint").vector2Value=Px(background.sprite,440,140);
            s.FindProperty("metalCreak").objectReferenceValue=Asset<AudioClip>("Assets/Audio/Procesados/Ascensor/FallaMetalica.wav");
        });
        if(before!=ColliderSnapshot())throw new InvalidOperationException("Cambió un collider; no se guarda "+name);
        EditorSceneManager.SaveScene(scene);
    }
    static Vector4 RectUV(Sprite s)=>new Vector4(s.textureRect.x/s.texture.width,s.textureRect.y/s.texture.height,s.textureRect.width/s.texture.width,s.textureRect.height/s.texture.height);
    static Vector2[] Rounded(Rect r,float c)=>new[]{new Vector2(r.xMin+c,r.yMin),new Vector2(r.xMax-c,r.yMin),new Vector2(r.xMax,r.yMin+c),new Vector2(r.xMax,r.yMax-c),new Vector2(r.xMax-c,r.yMax),new Vector2(r.xMin+c,r.yMax),new Vector2(r.xMin,r.yMax-c),new Vector2(r.xMin,r.yMin+c)};
    static MeshRenderer Geometry(SpriteRenderer background,string label,Vector2[] polygon,string id,Material material,bool window)
    {
        var child=background.transform.Find(label);if(child==null){var obj=new GameObject(label,typeof(MeshRenderer),typeof(MeshFilter));child=obj.transform;child.SetParent(background.transform,false);}
        string path=Folder+id+".asset";var mesh=Asset<Mesh>(path);if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();
        mesh.vertices=polygon.Select(p=>(Vector3)Px(background.sprite,p.x,p.y)).ToArray();
        mesh.uv=polygon.Select(p=>window?new Vector2(p.x/128f,Mathf.InverseLerp(318,202,p.y)):new Vector2(p.x/background.sprite.rect.width,1-p.y/background.sprite.rect.height)).ToArray();
        var triangles=new int[(polygon.Length-2)*3];for(int i=0;i<polygon.Length-2;i++){triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=i+2;}
        mesh.triangles=triangles;mesh.colors=Enumerable.Repeat(Color.white,polygon.Length).ToArray();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);AssetDatabase.SaveAssetIfDirty(mesh);
        child.GetComponent<MeshFilter>().sharedMesh=mesh;var renderer=child.GetComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;return renderer;
    }
    static void DoorOutline(SpriteRenderer background,WorldInteraction door,Vector2[] polygon,string id)
    {
        var material=Material(id,"Universal Render Pipeline/2D/Sprite-Unlit-Default");material.mainTexture=background.sprite.texture;EditorUtility.SetDirty(material);AssetDatabase.SaveAssetIfDirty(material);
        var art=Geometry(background,"Silueta de la puerta",polygon,id,material,false);art.sortingOrder=-1995;Outline(art.gameObject,door,null,art,true);
    }
    static void Mountain()
    {
        var scene=EditorSceneManager.OpenScene(Scenes+"N3_SalidaMontana.unity");string before=ColliderSnapshot();
        var core=GameObject.Find("Foco distante del mirador").GetComponent<SpriteRenderer>();core.transform.localScale=Vector3.one*.07f;core.sortingOrder=-1750;core.color=new Color(1,.005f,.008f,1);
        var halo=core.transform.Find("Resplandor rojo");if(halo==null){var obj=new GameObject("Resplandor rojo",typeof(SpriteRenderer));halo=obj.transform;halo.SetParent(core.transform,false);}
        halo.localScale=Vector3.one*5.5f;var glow=halo.GetComponent<SpriteRenderer>();glow.sprite=core.sprite;glow.sharedMaterial=Material("BalizaRoja","FrecuenciaCero/ResplandorBaliza");glow.sortingOrder=-1751;glow.color=new Color(1,.003f,.005f,.35f);
        var beacon=core.GetComponent<TransmissionBeacon>();if(beacon==null)beacon=core.gameObject.AddComponent<TransmissionBeacon>();
        Set(beacon,s=>{s.FindProperty("core").objectReferenceValue=core;s.FindProperty("halo").objectReferenceValue=glow;});
        Set(UnityEngine.Object.FindAnyObjectByType<MountainChapterEnding>(),s=>s.FindProperty("completionBackdrop").objectReferenceValue=Asset<Sprite>(Folder+"CierreAscensor.png"));
        if(before!=ColliderSnapshot())throw new InvalidOperationException("Cambió un collider del mirador.");EditorSceneManager.SaveScene(scene);
    }
}
