using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adds the progressive encounter to existing scenes; never rebuilds their terrain, cameras or routes.
public static partial class LateChaptersBuilder
{
    const string HeraldArt="Assets/Art/Nivel04/Heraldo/",HeraldStory="Assets/Narrative/Nivel04/Heraldo/";
    static Sprite[] heraldFrames;
    [MenuItem("Frecuencia Cero/Capítulo IV/Integrar Heraldo progresivo y módulo M-80")]
    public static void IntegrateProgressiveHerald()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena antes de integrar.");
        if(File.Exists(HeraldStory+"InstalarM80.asset"))throw new InvalidOperationException("La integración ya existe. No se duplica ni reconstruye.");
        var paths=new[]{AscentScene,SummitPath,HutPath,BaseTowerPath,IntermediateTowerPath};
        foreach(string path in paths)if(!File.Exists(path))throw new FileNotFoundException("Falta una escena existente",path);
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/HeraldoIV");
        try
        {
            Directory.CreateDirectory(HeraldStory);AssetDatabase.Refresh();LoadAssets();story=HeraldStory;ImportHeraldArt();
            for(int i=0;i<paths.Length;i++)
            {
                var scene=EditorSceneManager.OpenScene(paths[i]);
                leo=UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;player=leo.GetComponent<SurvivalPlayer>();director=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();camera=Camera.main;decor=GameObject.Find("Contenido del capítulo").transform;
                if(leo.GetComponent<WalkmanCounterfrequency>()==null)leo.gameObject.AddComponent<WalkmanCounterfrequency>();
                foreach(var old in UnityEngine.Object.FindObjectsByType<MountainAtmosphere>())Set(old,s=>s.FindProperty("interference").arraySize=0);
                var climbAtmosphere=UnityEngine.Object.FindAnyObjectByType<TowerClimbAtmosphere>();
                if(climbAtmosphere!=null)
                {
                    Set(climbAtmosphere,s=>s.FindProperty("managedHerald").boolValue=true);
                    var legacy=new SerializedObject(climbAtmosphere).FindProperty("distantHerald").objectReferenceValue as SpriteRenderer;
                    if(legacy!=null)legacy.gameObject.SetActive(false);
                }
                if(i==2)InstallCabinM80();else InstallHeraldEncounter(i==0?HeraldEncounter.Stage.Approach:i==1?HeraldEncounter.Stage.Summit:i==3?HeraldEncounter.Stage.Training:HeraldEncounter.Stage.Pursuit);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();File.WriteAllText("Temp/HeraldoIV/Construido.txt","OK: cinco escenas actualizadas sin reconstruir. Caseta segura, M-80 persistente y Heraldo progresivo conectados.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void ImportHeraldArt()
    {
        foreach(string name in new[]{"HeraldoAnimaciones","ModuloM80"})
        {
            string path=HeraldArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=128;i.isReadable=name=="HeraldoAnimaciones";i.alphaIsTransparency=true;i.filterMode=FilterMode.Point;i.mipmapEnabled=false;i.textureCompression=TextureImporterCompression.Uncompressed;i.maxTextureSize=4096;i.SaveAndReimport();
        }
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(HeraldArt+"HeraldoAnimaciones.png");heraldFrames=new Sprite[20];
        for(int row=0;row<5;row++)for(int column=0;column<4;column++)
        {
            int x=Mathf.RoundToInt(column*texture.width/4f),right=Mathf.RoundToInt((column+1)*texture.width/4f);
            int y=Mathf.RoundToInt((4-row)*texture.height/5f),top=Mathf.RoundToInt((5-row)*texture.height/5f);
            // Anchor every pose to the visible feet instead of moving the whole character between cells.
            int bottom=top;float feetSum=0;int count=0;
            for(int py=y;py<top&&bottom==top;py++)for(int px=x;px<right;px++)if(texture.GetPixel(px,py).a>.5f){bottom=py;break;}
            for(int py=bottom;py<Mathf.Min(top,bottom+7);py++)for(int px=x;px<right;px++)if(texture.GetPixel(px,py).a>.5f){feetSum+=px;count++;}
            var pivot=new Vector2(count>0?(feetSum/count-x)/(right-x):.5f,Mathf.Clamp01((bottom-y)/(float)(top-y)));
            int index=row*4+column;var sprite=Sprite.Create(texture,new Rect(x,y,right-x,top-y),pivot,128,0,SpriteMeshType.FullRect);sprite.name="Heraldo_"+index.ToString("00");
            AssetDatabase.CreateAsset(sprite,HeraldArt+sprite.name+".asset");heraldFrames[index]=sprite;
        }
    }
    static void InstallHeraldEncounter(HeraldEncounter.Stage stage)
    {
        var host=new GameObject("Heraldo — introducción progresiva",typeof(HeraldEncounter));host.transform.SetParent(decor,false);
        var figure=new GameObject("Manifestación animada",typeof(SpriteRenderer),typeof(HeraldVisual));figure.transform.SetParent(host.transform,false);
        var renderer=figure.GetComponent<SpriteRenderer>();renderer.sprite=heraldFrames[3];renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");renderer.sortingOrder=-1900;
        figure.transform.localScale=Vector3.one*((stage==HeraldEncounter.Stage.Approach?1.45f:1.8f)/heraldFrames[3].bounds.size.y);
        if(stage==HeraldEncounter.Stage.Training||stage==HeraldEncounter.Stage.Pursuit)figure.AddComponent<YSort>();
        Set(figure.GetComponent<HeraldVisual>(),s=>{s.FindProperty("artwork").objectReferenceValue=renderer;var a=s.FindProperty("frames");a.arraySize=20;for(int k=0;k<20;k++)a.GetArrayElementAtIndex(k).objectReferenceValue=heraldFrames[k];});
        var climber=leo.GetComponent<TowerClimbController>();
        Set(host.GetComponent<HeraldEncounter>(),s=>
        {
            s.FindProperty("stage").intValue=(int)stage;s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("visual").objectReferenceValue=figure.GetComponent<HeraldVisual>();
            s.FindProperty("interference").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_02.wav");
            s.FindProperty("distortedVoice").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Nivel04/VozDistorsionada_02.wav");
            if(stage==HeraldEncounter.Stage.Summit)s.FindProperty("cabinDoor").objectReferenceValue=UnityEngine.Object.FindObjectsByType<CabinRoomDoor>().Single(d=>d.TargetScene==HutPath).transform;
            if(stage==HeraldEncounter.Stage.Pursuit)
            {
                var pockets=s.FindProperty("safePockets");pockets.arraySize=2;
                for(int k=0;k<2;k++)
                {var pocket=pockets.GetArrayElementAtIndex(k);pocket.FindPropertyRelative("deck").intValue=k==0?1:3;pocket.FindPropertyRelative("horizontalRange").vector2Value=k==0?new Vector2(-6.15f,-4.8f):new Vector2(4.8f,6.3f);}
            }
        });
        if(stage==HeraldEncounter.Stage.Approach)
        {
            var ascent=UnityEngine.Object.FindAnyObjectByType<MountainAscent>();Set(ascent,s=>s.FindProperty("voices").arraySize=0);
            var background=GameObject.Find("Ladera ascendente").GetComponent<SpriteRenderer>();
            SetSightings(host.GetComponent<HeraldEncounter>(),background.sprite,new[]{new Vector2(520,585),new Vector2(1290,477),new Vector2(1748,390)},new[]{240f,1000f,1460f},1.95f);
            HeraldOccluder(background,"Roca del primer avistamiento",new Rect(480,554,94,60));
            HeraldOccluder(background,"Roca del segundo avistamiento",new Rect(1240,452,105,60));
            HeraldOccluder(background,"Árbol del tercer avistamiento",new Rect(1660,255,99,155));
        }
        else if(stage==HeraldEncounter.Stage.Summit)
        {
            var background=GameObject.Find("LlegadaTorre").GetComponent<SpriteRenderer>();
            SetSightings(host.GetComponent<HeraldEncounter>(),background.sprite,new[]{new Vector2(346,551)},new[]{130f},1.35f);
            HeraldOccluder(background,"Esquina de la caseta",new Rect(338,402,55,165));
        }
        else if(stage==HeraldEncounter.Stage.Pursuit)
        {
            Lamp("Refugio del rellano bajo",new Vector2(-5.5f,(768-1048)/64f+.7f),.12f,1.25f,new Color(.68f,.79f,.86f));
            Lamp("Refugio del rellano alto",new Vector2(5.5f,(768-478)/64f+.7f),.12f,1.25f,new Color(.68f,.79f,.86f));
        }
    }
    static void SetSightings(HeraldEncounter encounter,Sprite sprite,Vector2[] pixels,float[] triggers,float distance)
    {
        Set(encounter,s=>
        {var a=s.FindProperty("sightings");a.arraySize=pixels.Length;for(int k=0;k<pixels.Length;k++){var cue=a.GetArrayElementAtIndex(k);cue.FindPropertyRelative("position").vector2Value=PrepPx(sprite,pixels[k].x,pixels[k].y);cue.FindPropertyRelative("triggerX").floatValue=PrepPx(sprite,triggers[k],0).x;cue.FindPropertyRelative("vanishDistance").floatValue=distance;}});
    }
    static void HeraldOccluder(SpriteRenderer background,string name,Rect rect)
    {
        var pixels=new[]{new Vector2(rect.xMin,rect.yMin),new Vector2(rect.xMax,rect.yMin),new Vector2(rect.xMax,rect.yMax),new Vector2(rect.xMin,rect.yMax)};
        var mesh=new Mesh{name=name};mesh.vertices=pixels.Select(p=>(Vector3)PrepPx(background.sprite,p.x,p.y)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/background.sprite.rect.width,1-p.y/background.sprite.rect.height)).ToArray();mesh.triangles=new[]{0,1,2,0,2,3};mesh.colors=Enumerable.Repeat(Color.white,4).ToArray();mesh.RecalculateBounds();
        string id="Occlusion_"+AssetDatabase.FindAssets("t:Mesh",new[]{HeraldArt}).Length;AssetDatabase.CreateAsset(mesh,HeraldArt+id+".asset");
        var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));obj.transform.SetParent(decor,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=background.sharedMaterial;renderer.sortingOrder=-1800;
        var material=new Material(background.sharedMaterial);material.mainTexture=background.sprite.texture;AssetDatabase.CreateAsset(material,HeraldArt+id+".mat");renderer.sharedMaterial=material;
    }
    static void InstallCabinM80()
    {
        var background=GameObject.Find("Caseta").GetComponent<SpriteRenderer>();
        var target=Place<M80Installation>("Módulo M-80 para el Walkman",PrepPx(background.sprite,940,614));
        var obj=new GameObject("Accesorio M-80 sobre la mesa",typeof(SpriteRenderer));obj.transform.SetParent(decor,false);obj.transform.position=PrepPx(background.sprite,940,413);
        var art=obj.GetComponent<SpriteRenderer>();art.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(HeraldArt+"ModuloM80.png");art.sharedMaterial=lit;art.sortingOrder=-1950;obj.transform.localScale=Vector3.one*(.44f/art.sprite.bounds.size.x);
        var before=Dialogue("InstalarM80","LEO|Módulo de contrafrecuencia M-80. La conexión es compatible con mi Walkman.","LEO|Según el informe, puede desestabilizar los patrones de la señal. Voy a instalarlo.");
        var after=Dialogue("M80Instalado","LEO|Ya está conectado. Necesita unos segundos entre emisiones para recuperar la carga.");
        Set(target,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("artwork").objectReferenceValue=art;s.FindProperty("inspect").objectReferenceValue=before;s.FindProperty("installed").objectReferenceValue=after;s.FindProperty("exteriorSound").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Nivel04/VozDistorsionada_02.wav");});Target(target,art);
        var paper=new GameObject("Informe del módulo M-80",typeof(SpriteRenderer));paper.transform.SetParent(decor,false);paper.transform.position=PrepPx(background.sprite,1100,417);
        var paperArt=paper.GetComponent<SpriteRenderer>();paperArt.sprite=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/GeneratorPolish/SiluetaBitacora.png").OfType<Sprite>().First();paperArt.sharedMaterial=lit;paperArt.sortingOrder=-1950;paper.transform.localScale=Vector3.one*(.3f/paperArt.sprite.bounds.size.x);
        Document("InformeContrafrecuencia","Informe de investigadores — módulo M-80","ENSAYO DE 1980 · CONTRAFASE\n\nLos patrones de conciencia retenidos en el portador pueden manifestarse fuera del receptor. Una emisión de fase opuesta desestabiliza temporalmente esas manifestaciones; no las elimina de forma definitiva.\n\nEl módulo M-80 permite emitir ese pulso desde un Walkman adaptado. El alcance útil es inferior a cinco metros. El condensador necesita seis segundos de recuperación entre pulsos.\n\nLa luz ordinaria no altera el patrón. Una emisión debe dar tiempo al técnico para retirarse o atender una avería.\n\nLas zonas de mantenimiento protegidas y los rellanos aislados permiten observar el entorno sin exposición directa.",paperArt,PrepPx(background.sprite,1120,614));
        Set(paper.GetComponent<InteractionOutline>(),s=>s.FindProperty("narrativeClue").boolValue=true);
    }
}
