using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Builds only N4_Ascenso; the existing tower/Heraldo builders are never invoked.
public static partial class LateChaptersBuilder
{
    const string AscentScene="Assets/Scenes/Nivel04/N4_Ascenso.unity";
    const string AscentArt="Assets/Art/Nivel04/Ascenso/";
    static readonly Vector2[] AscentPathPixels={new Vector2(60,680),new Vector2(350,650),new Vector2(620,610),new Vector2(850,585),new Vector2(1080,535),new Vector2(1320,490),new Vector2(1570,455),new Vector2(1810,405),new Vector2(1980,398),new Vector2(2110,400)};
    static Vector2 AscentPoint(Sprite sprite,Vector2 px)=>new Vector2((px.x-sprite.rect.width*.5f)/sprite.pixelsPerUnit,(sprite.rect.height*.5f-px.y)/sprite.pixelsPerUnit);

    [MenuItem("Frecuencia Cero/Capítulo IV/Crear solo N4 Ascenso y conectar cierre III")]
    public static void BuildAscentOnly()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena antes de continuar.");
        if(File.Exists(AscentScene))throw new InvalidOperationException("N4_Ascenso ya existe. Se conserva sin sobrescribir.");
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/InicioIV");
        try
        {
            Prepare(new[]{AscentScene});Directory.CreateDirectory(Story4+"Ascenso");AssetDatabase.Refresh();story=Story4+"Ascenso/";
            string texturePath=AscentArt+"SenderoAscendente.png";
            AssetDatabase.ImportAsset(texturePath,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(texturePath);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=64;
            importer.filterMode=FilterMode.Point;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            var terrain=AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
            var route=AscentPathPixels.Select(p=>AscentPoint(terrain,p)).ToArray();Vector2 start=route[0]+Vector2.right*.45f;
            var scene=Systems(terrain.bounds.size.x,terrain.bounds.size.y,start,.3f,new Color(.63f,.72f,.85f));
            var ground=new GameObject("Ladera ascendente",typeof(SpriteRenderer));ground.transform.SetParent(decor,false);
            var artwork=ground.GetComponent<SpriteRenderer>();artwork.sprite=terrain;artwork.sharedMaterial=lit;artwork.sortingOrder=-2000;
            Rect framing=new Rect(terrain.bounds.min.x,terrain.bounds.min.y,terrain.bounds.size.x,terrain.bounds.size.y);
            Set(camera.GetComponent<ForestCameraBounds>(),s=>s.FindProperty("decoratedBounds").rectValue=framing);
            var pixel=camera.GetComponent<PixelPerfectCamera>();pixel.refResolutionX=320;pixel.refResolutionY=180;pixel.cropFrame=0;
            CaveCorridor(route,.5f);ConfigureCaveSteps(route);Arrival("montana_inicio",start);
            var source=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel03/Descenso/SalidaMontanaPanorama.png");
            Rect crop=new Rect(source.rect.width*.25f,source.rect.height*.25f,source.rect.width*.75f,source.rect.height*.75f);
            var skyline=Sprite.Create(source.texture,crop,new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            skyline.name="Montañas distantes del ascenso";AssetDatabase.CreateAsset(skyline,AscentArt+"MontanasDistantes.asset");
            var far=new GameObject("Montañas y torre distantes",typeof(SpriteRenderer));far.transform.SetParent(decor,false);
            var farRenderer=far.GetComponent<SpriteRenderer>();farRenderer.sprite=skyline;farRenderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");farRenderer.sortingOrder=-2100;
            var white=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel03/Blanco.png");
            var beacon=new GameObject("Baliza roja del ascenso",typeof(SpriteRenderer),typeof(TransmissionBeacon));beacon.transform.SetParent(far.transform,false);
            var core=beacon.GetComponent<SpriteRenderer>();core.sprite=white;core.sharedMaterial=farRenderer.sharedMaterial;core.sortingOrder=-2001;core.color=Color.red;beacon.transform.localScale=Vector3.one*.055f;
            var halo=new GameObject("Halo de la baliza",typeof(SpriteRenderer));halo.transform.SetParent(beacon.transform,false);halo.transform.localScale=Vector3.one*5.5f;
            var glow=halo.GetComponent<SpriteRenderer>();glow.sprite=white;glow.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel03/PulidoIndustrial/BalizaRoja.mat");glow.sortingOrder=-2002;
            Set(beacon.GetComponent<TransmissionBeacon>(),s=>{s.FindProperty("core").objectReferenceValue=core;s.FindProperty("halo").objectReferenceValue=glow;});
            Vector2 beaconLocal=new Vector2((source.rect.width*.916f-crop.center.x)/source.pixelsPerUnit,(source.rect.height*.76f-crop.center.y)/source.pixelsPerUnit);
            var relay=Place<MountainRelayEntrance>("Entrada a la estación de retransmisión",AscentPoint(terrain,new Vector2(1952,398)));
            var examination=Dialogue("EstacionExterior","LEO|La estación todavía está conectada a los cables del sendero.","LEO|Quizá pueda seguir la transmisión desde aquí.");
            Set(relay,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("inspection").objectReferenceValue=examination;});Register(relay);
            RelayDoorOutline(artwork,relay);
            DescentSupply("n4_ascenso_bateria_01",SupplyKind.Battery,AscentPoint(terrain,new Vector2(400,645)));
            DescentSupply("n4_ascenso_botiquin_01",SupplyKind.Medkit,AscentPoint(terrain,new Vector2(1340,485)));
            var fog=MountainFog();
            var host=new GameObject("Ascenso y ambiente",typeof(MountainAscent),typeof(MountainAtmosphere));host.transform.SetParent(decor,false);
            Set(host.GetComponent<MountainAscent>(),s=>
            {
                s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("worldCamera").objectReferenceValue=camera;
                s.FindProperty("distantLandscape").objectReferenceValue=farRenderer;s.FindProperty("beacon").objectReferenceValue=beacon.transform;s.FindProperty("beaconLocal").vector2Value=beaconLocal;
                s.FindProperty("startX").floatValue=start.x;s.FindProperty("endX").floatValue=relay.transform.position.x;
                var voices=s.FindProperty("voices");voices.arraySize=2;for(int i=0;i<2;i++)voices.GetArrayElementAtIndex(i).objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Nivel04/VozDistorsionada_0"+(i+1)+".wav");
            });
            Set(host.GetComponent<MountainAtmosphere>(),s=>
            {
                s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("lookout").objectReferenceValue=relay.transform;s.FindProperty("worldCamera").objectReferenceValue=camera;
                s.FindProperty("objectiveKey").stringValue="n4_signal";s.FindProperty("objectiveText").stringValue=MountainAscent.Objective;s.FindProperty("signalRadius").floatValue=32;
                var mist=s.FindProperty("fog");mist.arraySize=fog.Length;for(int i=0;i<fog.Length;i++)mist.GetArrayElementAtIndex(i).objectReferenceValue=fog[i];
                var radio=s.FindProperty("interference");radio.arraySize=2;for(int i=0;i<2;i++)radio.GetArrayElementAtIndex(i).objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_0"+(i+1)+".wav");
            });
            EditorSceneManager.SaveScene(scene,AscentScene);Register(new[]{AscentScene});CorrectChapterThree();
            File.WriteAllText("Temp/InicioIV/Construido.txt","OK — solo N4_Ascenso creado; cierre III conectado; vagones y ascensor corregidos.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static SpriteRenderer[] MountainFog()
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel01/VisualPolish/BrumaBosque.png");var layers=new SpriteRenderer[3];
        for(int i=0;i<3;i++)
        {
            var obj=new GameObject("Niebla de ascenso "+i,typeof(SpriteRenderer));obj.transform.SetParent(decor,false);obj.transform.position=new Vector3(-9+i*10,-.2f+i*.6f);
            obj.transform.localScale=Vector3.one*(12/sprite.bounds.size.x);layers[i]=obj.GetComponent<SpriteRenderer>();layers[i].sprite=sprite;layers[i].sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");layers[i].color=new Color(.6f,.72f,.83f,.055f);layers[i].sortingOrder=-1850+i;
        }return layers;
    }
    static void RelayDoorOutline(SpriteRenderer background,MountainRelayEntrance target)
    {
        var rect=new Rect(1912,274,82,108);var pixels=new[]{new Vector2(rect.xMin+4,rect.yMin),new Vector2(rect.xMax-4,rect.yMin),new Vector2(rect.xMax,rect.yMin+4),new Vector2(rect.xMax,rect.yMax-4),new Vector2(rect.xMax-4,rect.yMax),new Vector2(rect.xMin+4,rect.yMax),new Vector2(rect.xMin,rect.yMax-4),new Vector2(rect.xMin,rect.yMin+4)};
        var mesh=new Mesh{name="Puerta de retransmisión"};mesh.vertices=pixels.Select(p=>(Vector3)AscentPoint(background.sprite,p)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/background.sprite.rect.width,1-p.y/background.sprite.rect.height)).ToArray();
        var tris=new int[18];for(int i=0;i<6;i++){tris[i*3]=0;tris[i*3+1]=i+1;tris[i*3+2]=i+2;}mesh.triangles=tris;mesh.colors=Enumerable.Repeat(Color.white,8).ToArray();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AscentArt+"PuertaRetransmision.asset");
        var obj=new GameObject("Silueta de la puerta de retransmisión",typeof(MeshFilter),typeof(MeshRenderer),typeof(InteractionOutline));obj.transform.SetParent(decor,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(lit);material.mainTexture=background.sprite.texture;AssetDatabase.CreateAsset(material,AscentArt+"PuertaRetransmision.mat");
        var render=obj.GetComponent<MeshRenderer>();render.sharedMaterial=material;render.sortingOrder=-1995;
        Set(obj.GetComponent<InteractionOutline>(),s=>{s.FindProperty("meshArtwork").objectReferenceValue=render;s.FindProperty("target").objectReferenceValue=target;s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("director").objectReferenceValue=director;s.FindProperty("outlineMaterial").objectReferenceValue=outline;s.FindProperty("outlineMeshBoundary").boolValue=true;});
    }
    static void CorrectChapterThree()
    {
        var window=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel03/PulidoIndustrial/VentanasFunicular.mat");
        window.SetTexture("_FarTex",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Nivel03/Fondos/Fondo_Tunel.png"));
        window.SetTexture("_TreeTex",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Nivel03/Descenso/Cuevas.png"));window.SetVector("_TreeRect",new Vector4(0,.25f,1,.7f));EditorUtility.SetDirty(window);AssetDatabase.SaveAssetIfDirty(window);
        foreach(string car in new[]{"N3_VagonA","N3_VagonB"})
        {
            var scene=EditorSceneManager.OpenScene(Scenes3+car+".unity");var global=GlobalLight();global.intensity=.14f;
            GameObject.Find("Fondo").GetComponent<SpriteRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");
            var door=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel03/PulidoIndustrial/"+car+"_Puerta.mat");
            if(door!=null){door.shader=Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");EditorUtility.SetDirty(door);AssetDatabase.SaveAssetIfDirty(door);}
            foreach(var light in UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            {
                if(light==global||light.GetComponent<FlashlightController>()!=null)continue;
                light.intensity=Mathf.Min(light.intensity,.09f);light.pointLightOuterRadius=Mathf.Min(light.pointLightOuterRadius,2.4f);
            }
            Set(UnityEngine.Object.FindAnyObjectByType<FunicularController>(),s=>s.FindProperty("alarmIntensityScale").floatValue=.18f);
            EditorSceneManager.SaveScene(scene);
        }
        var elevator=EditorSceneManager.OpenScene(Scenes3+"N3_Ascensor.unity");var cam=Camera.main;cam.rect=new Rect(0,0,1,1);cam.orthographicSize=2.45f;
        var pp=cam.GetComponent<PixelPerfectCamera>();pp.cropFrame=0;pp.refResolutionX=272;pp.refResolutionY=153;
        Set(UnityEngine.Object.FindAnyObjectByType<MountainElevatorRide>(),s=>{s.FindProperty("framingSize").floatValue=2.45f;s.FindProperty("framingCenter").vector2Value=new Vector2(0,-.8f);});EditorSceneManager.SaveScene(elevator);
        var ending=EditorSceneManager.OpenScene(Scenes3+"N3_SalidaMontana.unity");
        Set(UnityEngine.Object.FindAnyObjectByType<MountainChapterEnding>(),s=>{s.FindProperty("futureChapterScene").stringValue=AscentScene;s.FindProperty("futureSpawn").stringValue="montana_inicio";});EditorSceneManager.SaveScene(ending);
    }
}
