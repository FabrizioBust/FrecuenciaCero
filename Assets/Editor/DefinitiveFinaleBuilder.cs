using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static partial class LateChaptersBuilder
{
    const string FinaleArt="Assets/Art/Nivel04/Finale/",FinaleStory="Assets/Narrative/Nivel04/Finale/";
    const string DeepScene="Assets/Scenes/Nivel04/N4_TorreSuperior.unity",LastAscentScene="Assets/Scenes/Nivel04/N4_AscensoFinal.unity",RepairScene="Assets/Scenes/Nivel04/N4_ReparacionFinal.unity";
    static FinalePresentationData finaleData;
    [MenuItem("Frecuencia Cero/Capítulo IV/Construir desenlace definitivo y conectar Deep")]
    public static void BuildDefinitiveFinale()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena actual.");
        var paths=new[]{DeepScene,LastAscentScene,RepairScene};if(paths.Any(File.Exists))throw new InvalidOperationException("Las escenas finales ya existen; se conservan sin sobrescribir.");
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/FinaleIV");
        try
        {
            Prepare(paths);Directory.CreateDirectory(FinaleStory);AssetDatabase.Refresh();story=FinaleStory;
            foreach(string name in new[]{"TorreSuperior","PanoramaCima","CajaConexiones","HelicopteroRescate"})
            {
                string path=FinaleArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var i=(TextureImporter)AssetImporter.GetAtPath(path);
                i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=name=="PanoramaCima"?112:64;i.alphaIsTransparency=true;i.filterMode=FilterMode.Point;i.mipmapEnabled=false;i.textureCompression=TextureImporterCompression.Uncompressed;i.maxTextureSize=4096;i.SaveAndReimport();
            }
            BuildFinaleData();BuildLastTower(false);BuildLastTower(true);BuildSummitFinale();Register(paths);ConnectFinaleRoute();
            File.WriteAllText("Temp/FinaleIV/Construido.txt","OK: Deep independiente, ascenso final y cima conectados. MusicaFinal: "+finaleData.importedMusicSeconds.ToString("F3")+" segundos.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void BuildFinaleData()
    {
        string team="",originalAttribution="";EditorSceneManager.OpenScene(MainMenu);
        foreach(var text in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include))
        {
            if(text.text.Contains("Bustios Rodriguez"))team=text.text;
            if(text.text.Contains("SCP-x5x"))originalAttribution=text.text;
        }
        if(string.IsNullOrEmpty(team)||string.IsNullOrEmpty(originalAttribution))throw new InvalidOperationException("No se encontraron los créditos originales. No se inventan nombres ni atribuciones.");
        string musicPath="Assets/Audio/Music/MusicaFinal.mp3";AssetDatabase.ImportAsset(musicPath,ImportAssetOptions.ForceSynchronousImport);
        var audio=(AudioImporter)AssetImporter.GetAtPath(musicPath);var settings=audio.defaultSampleSettings;settings.loadType=AudioClipLoadType.Streaming;audio.defaultSampleSettings=settings;audio.SaveAndReimport();
        finaleData=ScriptableObject.CreateInstance<FinalePresentationData>();finaleData.finalMusic=AssetDatabase.LoadAssetAtPath<AudioClip>(musicPath);
        if(finaleData.finalMusic==null)throw new InvalidOperationException("Unity no ha importado MusicaFinal.mp3.");
        finaleData.importedMusicSeconds=finaleData.finalMusic.length;finaleData.frequency=AssetDatabase.LoadAssetAtPath<RadioTransmissionDefinition>(PrepStory+"PortadorAnomalo.asset");finaleData.cabinet=AssetDatabase.LoadAssetAtPath<Sprite>(FinaleArt+"CajaConexiones.png");
        finaleData.finalRadio=Dialogue("ComunicacionLimpia",
            "SUPERVISOR|¿Leo? ¿Me recibes?","LEO|Sí... Estoy aquí.",
            "SUPERVISOR|Llevamos horas intentando localizarte. Perdimos toda comunicación contigo.",
            "LEO|Había algo en esta montaña... Algo que no debía estar aquí.","SUPERVISOR|¿De qué estás hablando?",
            "LEO|Es una larga historia. Pero he conseguido reparar la señal.","SUPERVISOR|Estamos recibiendo tu señal con normalidad. Hemos conseguido localizarte.",
            "LEO|¿Saben dónde estoy?","SUPERVISOR|Sí. Hay un equipo de rescate en camino.","LEO|Entendido.","SUPERVISOR|Quédate donde estás, Leo. Ya vamos por ti.");
        finaleData.epilogue=new[]{
            "Leo fue rescatado aquella misma mañana.\n\nLos documentos recuperados durante su recorrido permitieron descubrir la verdadera historia de Cima del Águila.",
            "Durante la Guerra Fría, la montaña había albergado una instalación clandestina de origen soviético, oculta bajo la apariencia de una infraestructura de telecomunicaciones.",
            "En 1980, un grupo de investigadores comenzó a experimentar con sujetos humanos, frecuencias electromagnéticas y antiguos rituales.\n\nBuscaban demostrar que la conciencia podía existir más allá del cuerpo.",
            "Los experimentos tuvieron consecuencias que nadie pudo prever.\n\nLas conciencias de los sujetos quedaron atrapadas en una frecuencia desconocida, incapaces de abandonar las instalaciones.",
            "Los investigadores abandonaron la montaña, pero la torre continuó transmitiendo.\n\nDurante décadas, aquella señal mantuvo con vida algo que jamás debió existir.",
            "Las voces, las criaturas y las apariciones que Leo encontró no eran simples alucinaciones.\n\nEran las consecuencias de un experimento que nunca había terminado.",
            "La reparación del transmisor interrumpió definitivamente la frecuencia anómala.\n\nLas manifestaciones cesaron y las conciencias dejaron de estar atrapadas en la señal.",
            "Las instalaciones fueron clausuradas y el acceso a Cima del Águila quedó restringido.\n\nLos documentos recuperados permitieron esclarecer parte de lo sucedido, aunque muchos de los secretos de la instalación permanecieron sin respuesta.",
            "Leo nunca regresó a aquella montaña."};
        finaleData.credits="EQUIPO DE DESARROLLO\n\n"+team+"\n\nMÚSICA DEL MENÚ\n\n"+originalAttribution+"\n\nMOTOR DE DESARROLLO\nUnity";
        finaleData.endingMusicCredits="Ave Maria\n\nJohann Sebastian Bach & Charles Gounod\n\nInterpretación al piano\nKassia\n\n℗ 2020 Kassia";
        AssetDatabase.CreateAsset(finaleData,FinaleStory+"PresentacionFinal.asset");AssetDatabase.SaveAssets();
    }
    static void BuildLastTower(bool afterDeep)
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(afterDeep?ClimbArt+"TorreIntermedia.png":FinaleArt+"TorreSuperior.png");
        float[] floors=afterDeep?new float[]{1340,1048,774,478,222}:new float[]{1184,728,266};
        float[] xs=afterDeep?new float[]{314,754,495,263}:new float[]{780,290};
        Vector2 start=PrepPx(sprite,afterDeep?440:220,floors[0]);
        var scene=Systems(sprite.bounds.size.x,sprite.bounds.size.y,start,afterDeep?.65f:.48f,new Color(.94f,.8f,.8f));
        var bg=new GameObject(afterDeep?"Último ascenso exterior":"Estructura de Deep",typeof(SpriteRenderer));bg.transform.SetParent(decor,false);var artwork=bg.GetComponent<SpriteRenderer>();artwork.sprite=sprite;artwork.sharedMaterial=lit;artwork.sortingOrder=-2000;
        Set(camera.GetComponent<ForestCameraBounds>(),s=>{s.FindProperty("decoratedBounds").rectValue=new Rect(sprite.bounds.min.x,sprite.bounds.min.y,sprite.bounds.size.x,sprite.bounds.size.y);s.FindProperty("edgePadding").floatValue=.03f;});
        var pp=camera.GetComponent<PixelPerfectCamera>();pp.refResolutionX=256;pp.refResolutionY=144;pp.cropFrame=0;
        var climber=leo.gameObject.AddComponent<TowerClimbController>();
        Set(climber,s=>{var a=s.FindProperty("decks");a.arraySize=floors.Length;for(int k=0;k<floors.Length;k++){var d=a.GetArrayElementAtIndex(k);d.FindPropertyRelative("y").floatValue=PrepPx(sprite,0,floors[k]).y;d.FindPropertyRelative("minX").floatValue=PrepPx(sprite,afterDeep?134:120,0).x;d.FindPropertyRelative("maxX").floatValue=PrepPx(sprite,afterDeep?908:986,0).x;}});
        var steps=leo.GetComponent<LeoFootstepAudio>();if(steps!=null)steps.enabled=false;
        BindFinalWalkman();Arrival(afterDeep?"ascenso_final":"deep_entrada",start);Arrival(afterDeep?"ascenso_final_regreso":"deep_regreso",PrepPx(sprite,afterDeep?650:480,floors[floors.Length-1]));
        for(int k=0;k<xs.Length;k++)
        {
            var ladder=Place<TowerLadder>("Escalera final "+(k+1),PrepPx(sprite,xs[k],floors[k]));Set(ladder,s=>{s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("lowerDeck").intValue=k;s.FindProperty("upperDeck").intValue=k+1;});Register(ladder);
            float x=xs[k],top=floors[k+1]+3,bottom=floors[k]-3;
            TowerCutout(artwork,ladder,(afterDeep?"Final":"Deep")+"_Escalera_"+k,new[]{new Vector2(x-20,top),new Vector2(x+20,top),new Vector2(x+24,top+5),new Vector2(x+24,bottom-5),new Vector2(x+20,bottom),new Vector2(x-20,bottom),new Vector2(x-24,bottom-5),new Vector2(x-24,top+5)});
        }
        TowerPassage(climber,0,PrepPx(sprite,200,floors[0]),afterDeep?"Regresar al tramo de Deep":"Descender al tramo intermedio",afterDeep?DeepScene:IntermediateTowerPath,afterDeep?"deep_regreso":"intermedia_regreso",false,false,null);
        TowerPassage(climber,floors.Length-1,PrepPx(sprite,afterDeep?800:475,floors[floors.Length-1]),afterDeep?"Alcanzar la plataforma de la antena":"Continuar al último ascenso",afterDeep?RepairScene:LastAscentScene,afterDeep?"cima_entrada":"ascenso_final",false,false,null);
        if(!afterDeep){var exit=UnityEngine.Object.FindObjectsByType<TowerClimbPassage>().Single(p=>p.name=="Continuar al último ascenso");Set(exit,s=>s.FindProperty("requireDeepDefeat").boolValue=true);}
        var host=new GameObject("Tramo final — progresión y ambiente",typeof(FinalTowerStage),typeof(MountainAtmosphere));host.transform.SetParent(decor,false);
        Set(host.GetComponent<FinalTowerStage>(),s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("deepArena").boolValue=!afterDeep;s.FindProperty("enemyMaterial").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");});
        var beacon=MakeFinalBeacon(PrepPx(sprite,afterDeep?976:1000,afterDeep?75:85),afterDeep?.045f:.035f);
        ConfigureLastWind(host.GetComponent<MountainAtmosphere>(),beacon.transform,afterDeep?"n4_final_ascent":"n4_deep",afterDeep?"Alcanza el origen de la señal":"Supera a Deep y libera el acceso superior",.17f,afterDeep?35:18);
        if(afterDeep)
        {
            var docArt=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/GeneratorPolish/SiluetaBitacora.png").OfType<Sprite>().First();
            var d=new GameObject("Registro de mantenimiento de 1980",typeof(SpriteRenderer));d.transform.SetParent(decor,false);d.transform.position=PrepPx(sprite,390,floors[2]-25);var render=d.GetComponent<SpriteRenderer>();render.sprite=docArt;render.sharedMaterial=lit;render.sortingOrder=-1000;d.transform.localScale=Vector3.one*(.3f/docArt.bounds.size.x);
            Document("RegistroUltimoTramo","Registro técnico de 1980","La revisión del transmisor superior es el único procedimiento capaz de interrumpir el portador principal.\n\nLos protocolos de ensayo contienen diagramas de circuitos junto a símbolos y secuencias de gestos que no corresponden a ningún manual de telecomunicaciones. El responsable insiste en que ambas partes del procedimiento deben mantenerse juntas.\n\nLa caja principal requiere alimentación, continuidad de portadora y tierra. Tras reconectar, debe estabilizarse la frecuencia de referencia y reiniciarse el transmisor.",render,PrepPx(sprite,390,floors[2]));
            Set(d.GetComponent<InteractionOutline>(),s=>s.FindProperty("narrativeClue").boolValue=true);
        }
        EditorSceneManager.SaveScene(scene,afterDeep?LastAscentScene:DeepScene);
    }
    static void BindFinalWalkman()
    {
        var emitter=leo.GetComponent<WalkmanCounterfrequency>();if(emitter==null)emitter=leo.gameObject.AddComponent<WalkmanCounterfrequency>();
        Set(emitter,s=>s.FindProperty("hudIcon").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Sprite>(HeraldArt+"ModuloM80.png"));
    }
    static TransmissionBeacon MakeFinalBeacon(Vector2 point,float width)
    {
        var obj=new GameObject("Baliza roja de la antena",typeof(SpriteRenderer),typeof(TransmissionBeacon));obj.transform.SetParent(decor,false);obj.transform.position=point;obj.transform.localScale=Vector3.one*width;
        var core=obj.GetComponent<SpriteRenderer>();core.sprite=white;core.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");core.sortingOrder=-1800;
        var halo=new GameObject("Resplandor localizado",typeof(SpriteRenderer));halo.transform.SetParent(obj.transform,false);halo.transform.localScale=Vector3.one*5;var glow=halo.GetComponent<SpriteRenderer>();glow.sprite=white;glow.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel03/PulidoIndustrial/BalizaRoja.mat");glow.sortingOrder=-1801;
        Set(obj.GetComponent<TransmissionBeacon>(),s=>{s.FindProperty("core").objectReferenceValue=core;s.FindProperty("halo").objectReferenceValue=glow;});return obj.GetComponent<TransmissionBeacon>();
    }
    static void ConfigureLastWind(MountainAtmosphere ambience,Transform signalTarget,string key,string objective,float wind,float radius)
    {
        Set(ambience,s=>
        {s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("lookout").objectReferenceValue=signalTarget;s.FindProperty("worldCamera").objectReferenceValue=camera;s.FindProperty("objectiveKey").stringValue=key;s.FindProperty("objectiveText").stringValue=objective;s.FindProperty("windLevel").floatValue=wind;s.FindProperty("signalRadius").floatValue=radius;
         var a=s.FindProperty("interference");a.arraySize=1;a.GetArrayElementAtIndex(0).objectReferenceValue=finaleData.frequency.interference;});
    }
    static void BuildSummitFinale()
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(FinaleArt+"PanoramaCima.png");Vector2 spawn=PrepPx(sprite,1570,792);
        var scene=Systems(sprite.bounds.size.x,sprite.bounds.size.y,spawn,.65f,new Color(.78f,.87f,1));
        var obj=new GameObject("Cima del Águila — paisaje único",typeof(SpriteRenderer));obj.transform.SetParent(decor,false);var art=obj.GetComponent<SpriteRenderer>();art.sprite=sprite;art.sharedMaterial=lit;art.sortingOrder=-2000;
        Set(camera.GetComponent<ForestCameraBounds>(),s=>{s.FindProperty("decoratedBounds").rectValue=new Rect(sprite.bounds.min.x,sprite.bounds.min.y,sprite.bounds.size.x,sprite.bounds.size.y);s.FindProperty("edgePadding").floatValue=.025f;});
        var pp=camera.GetComponent<PixelPerfectCamera>();pp.refResolutionX=256;pp.refResolutionY=144;pp.cropFrame=0;
        var route=new[]{PrepPx(sprite,1040,792),PrepPx(sprite,1595,792)};CaveCorridor(route,.29f);Arrival("cima_entrada",spawn);BindFinalWalkman();var steps=leo.GetComponent<LeoFootstepAudio>();if(steps!=null)steps.enabled=false;
        var rearLane=GameObject.Find("Borde rocoso norte").GetComponent<EdgeCollider2D>();rearLane.points=rearLane.points.Select(p=>p+Vector2.up*.16f).ToArray();
        var beacon=MakeFinalBeacon(PrepPx(sprite,1548,181),.04f);
        var host=new GameObject("Desenlace definitivo",typeof(FinaleController),typeof(MountainAtmosphere));host.transform.SetParent(decor,false);
        ConfigureLastWind(host.GetComponent<MountainAtmosphere>(),beacon.transform,"n4_final_repair","Repara el transmisor",.13f,8);
        var h=new GameObject("Helicóptero de rescate",typeof(SpriteRenderer),typeof(RescueHelicopter));h.transform.SetParent(decor,false);var helicopterArt=h.GetComponent<SpriteRenderer>();
        var sheet=AssetDatabase.LoadAssetAtPath<Texture2D>(FinaleArt+"HelicopteroRescate.png");var frames=new Sprite[4];
        for(int k=0;k<4;k++){frames[k]=Sprite.Create(sheet,new Rect(sheet.width*k/4f,0,sheet.width/4f,sheet.height),new Vector2(.5f,.5f),128,0,SpriteMeshType.FullRect);AssetDatabase.CreateAsset(frames[k],FinaleArt+"Helicoptero_"+k+".asset");}
        helicopterArt.sprite=frames[0];helicopterArt.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");helicopterArt.sortingOrder=-1900;h.transform.localScale=Vector3.one*(.53f/frames[0].bounds.size.x);
        Set(h.GetComponent<RescueHelicopter>(),s=>{s.FindProperty("artwork").objectReferenceValue=helicopterArt;s.FindProperty("start").vector2Value=PrepPx(sprite,320,250);s.FindProperty("end").vector2Value=PrepPx(sprite,1280,300);var a=s.FindProperty("rotorFrames");a.arraySize=4;for(int k=0;k<4;k++)a.GetArrayElementAtIndex(k).objectReferenceValue=frames[k];});
        Set(host.GetComponent<FinaleController>(),s=>
        {s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("director").objectReferenceValue=director;s.FindProperty("data").objectReferenceValue=finaleData;s.FindProperty("worldCamera").objectReferenceValue=camera;s.FindProperty("daylight").objectReferenceValue=GlobalLight();s.FindProperty("beacon").objectReferenceValue=beacon;s.FindProperty("atmosphere").objectReferenceValue=host.GetComponent<MountainAtmosphere>();s.FindProperty("helicopter").objectReferenceValue=h.GetComponent<RescueHelicopter>();s.FindProperty("lookoutPoint").vector2Value=PrepPx(sprite,1250,792);s.FindProperty("cinemaCameraPosition").vector2Value=new Vector2(.4f,.25f);s.FindProperty("cinemaCameraSize").floatValue=3.65f;});
        var transmitter=Place<FinalTransmitter>("Caja de conexiones principal",PrepPx(sprite,1498,790));
        Set(transmitter,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("data").objectReferenceValue=finaleData;s.FindProperty("finale").objectReferenceValue=host.GetComponent<FinaleController>();});Register(transmitter);
        TowerCutout(art,transmitter,"CajaFinal",new[]{new Vector2(1437,471),new Vector2(1576,469),new Vector2(1592,481),new Vector2(1590,654),new Vector2(1578,672),new Vector2(1440,672),new Vector2(1428,654),new Vector2(1428,484)});
        EditorSceneManager.SaveScene(scene,RepairScene);
    }
    static void ConnectFinaleRoute()
    {
        var scene=EditorSceneManager.OpenScene(IntermediateTowerPath);var forward=UnityEngine.Object.FindObjectsByType<TowerClimbPassage>().Single(p=>p.name.Contains("continuación"));
        Set(forward,s=>{s.FindProperty("destination").stringValue="Ascender hacia la plataforma superior";s.FindProperty("scenePath").stringValue=DeepScene;s.FindProperty("spawnId").stringValue="deep_entrada";});EditorSceneManager.SaveScene(scene);
        // Replace only the spoken exterior recording; the installation itself, text and controls remain unchanged.
        scene=EditorSceneManager.OpenScene(HutPath);var module=UnityEngine.Object.FindAnyObjectByType<M80Installation>();Set(module,s=>s.FindProperty("exteriorSound").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Ascensor/FallaMetalica.wav"));EditorSceneManager.SaveScene(scene);
    }
}
