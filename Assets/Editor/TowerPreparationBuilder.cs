using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Phase one of the new ending: exactly two scenes, no old tower/ending builders.
public static partial class LateChaptersBuilder
{
    const string PrepArt="Assets/Art/Nivel04/Preparacion/",PrepStory="Assets/Narrative/Nivel04/Preparacion/";
    const string SummitPath="Assets/Scenes/Nivel04/N4_LlegadaTorre.unity",HutPath="Assets/Scenes/Nivel04/N4_Caseta.unity";
    static RadioTransmissionDefinition preparationSignal;
    static Vector2 PrepPx(Sprite sprite,float x,float y)=>new Vector2((x-sprite.rect.width*.5f)/sprite.pixelsPerUnit,(sprite.rect.height*.5f-y)/sprite.pixelsPerUnit);
    static void PrepImport(string name,float ppu)
    {
        string path=PrepArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=ppu;i.mipmapEnabled=false;i.filterMode=FilterMode.Point;i.textureCompression=TextureImporterCompression.Uncompressed;i.maxTextureSize=4096;i.SaveAndReimport();
    }
    [MenuItem("Frecuencia Cero/Capítulo IV/Crear llegada y caseta — nueva dirección narrativa")]
    public static void BuildTowerPreparation()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda tus cambios de escena.");
        if(File.Exists(SummitPath)||File.Exists(HutPath))throw new InvalidOperationException("Las escenas de preparación ya existen; no se sobrescriben.");
        string previous=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/PreparacionIV");
        try
        {
            Prepare(new[]{SummitPath,HutPath});Directory.CreateDirectory(PrepStory);AssetDatabase.Refresh();story=PrepStory;
            PrepImport("LlegadaTorre",84);PrepImport("Caseta",224);
            preparationSignal=ScriptableObject.CreateInstance<RadioTransmissionDefinition>();preparationSignal.interference=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_02.wav");AssetDatabase.CreateAsset(preparationSignal,PrepStory+"PortadorAnomalo.asset");
            PrepSummit();PrepHut();Register(new[]{SummitPath,HutPath});PrepConnectApproach();
            File.WriteAllText("Temp/PreparacionIV/Construido.txt","OK — N4_LlegadaTorre y N4_Caseta creadas y conectadas. Ascenso vertical y reparación final no construidos.");
        }
        finally{if(!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
    }
    static Scene PrepBase(string name,Vector2 start,bool cabin,out SpriteRenderer background)
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PrepArt+name+".png");
        var scene=Systems(sprite.bounds.size.x,sprite.bounds.size.y,start,.28f,new Color(.65f,.72f,.88f));
        var obj=new GameObject(name,typeof(SpriteRenderer));obj.transform.SetParent(decor,false);background=obj.GetComponent<SpriteRenderer>();background.sprite=sprite;background.sharedMaterial=lit;background.sortingOrder=-2000;
        Rect bounds=new Rect(sprite.bounds.min.x,sprite.bounds.min.y,sprite.bounds.size.x,sprite.bounds.size.y);
        Set(camera.GetComponent<ForestCameraBounds>(),s=>{s.FindProperty("decoratedBounds").rectValue=bounds;s.FindProperty("edgePadding").floatValue=.03f;});
        var pp=camera.GetComponent<PixelPerfectCamera>();pp.refResolutionX=cabin?224:320;pp.refResolutionY=cabin?126:180;pp.cropFrame=0;
        return scene;
    }
    static void PrepContext(TowerPreparationContext.Site site,DialogueSequence intro,Light2D[] windows=null,SpriteRenderer[] skyline=null)
    {
        var obj=new GameObject("Contexto y amanecer",typeof(TowerPreparationContext));obj.transform.SetParent(decor,false);
        Set(obj.GetComponent<TowerPreparationContext>(),s=>
        {
            s.FindProperty("site").intValue=(int)site;s.FindProperty("ambient").objectReferenceValue=GlobalLight();s.FindProperty("director").objectReferenceValue=director;s.FindProperty("introduction").objectReferenceValue=intro;
            s.FindProperty("nightIntensity").floatValue=site==TowerPreparationContext.Site.Approach?.3f:.26f;s.FindProperty("earlyDawnIntensity").floatValue=.44f;
            var a=s.FindProperty("windows");a.arraySize=windows?.Length??0;for(int i=0;i<a.arraySize;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=windows[i];
            a=s.FindProperty("skyline");a.arraySize=skyline?.Length??0;for(int i=0;i<a.arraySize;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=skyline[i];
        });
    }
    static void PrepDoor(string label,Vector2 position,string target,string spawn,Vector2 direction)
    {
        var door=Place<CabinRoomDoor>(label,position);
        Set(door,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("targetScene").stringValue=target;s.FindProperty("targetSpawn").stringValue=spawn;s.FindProperty("destination").stringValue=label;s.FindProperty("approachDirection").vector2Value=direction;});Register(door);
    }
    static void PrepSummit()
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PrepArt+"LlegadaTorre.png");
        Vector2 start=PrepPx(sprite,120,610);
        var scene=PrepBase("LlegadaTorre",start,false,out var bg);
        var path=new[]{PrepPx(sprite,75,610),PrepPx(sprite,640,610),PrepPx(sprite,1030,614),PrepPx(sprite,1550,587),PrepPx(sprite,2070,610)};
        CaveCorridor(path,.58f);ConfigureCaveSteps(path);Arrival("cima_llegada",start);Arrival("caseta_exterior",PrepPx(sprite,640,600));
        PrepDoor("Entrar en la caseta",PrepPx(sprite,640,565),HutPath,"caseta_entrada",Vector2.down);
        var cabinDoor=UnityEngine.Object.FindObjectsByType<CabinRoomDoor>(FindObjectsSortMode.None).Last();
        PrepCutout(bg,cabinDoor,"PuertaCaseta",new Rect(607,428,70,119));
        PrepDoor("Regresar al sendero",PrepPx(sprite,130,610),AscentScene,"cima_regreso",Vector2.down);
        var gate=Place<TowerPreparationGate>("Acceso de la torre",PrepPx(sprite,1570,550));
        var blocked=Dialogue("AccesoBloqueado","LEO|El enclavamiento no tiene alimentación auxiliar. Debo entrar en la caseta para habilitar el acceso.");
        var ready=Dialogue("AccesoHabilitado","LEO|La puerta ya está habilitada. El transmisor averiado se encuentra en la parte superior.","LEO|Tendré que subir y repararlo directamente.");
        var led=Lamp("Indicador de enclavamiento",PrepPx(sprite,1575,466),.08f,.28f,Color.red);
        Set(gate,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("locked").objectReferenceValue=blocked;s.FindProperty("ready").objectReferenceValue=ready;s.FindProperty("lockLamp").objectReferenceValue=led;});Register(gate);
        PrepCutout(bg,gate,"AccesoTorre",new Rect(1500,404,146,111));
        var intro=Dialogue("LlegadaCima","LEO|La torre continúa mucho más arriba... Desde aquí no alcanzo a ver el transmisor.","LEO|El acceso está bloqueado. Tengo que habilitarlo desde la caseta.");
        PrepContext(TowerPreparationContext.Site.Summit,intro);
        PrepAtmosphere(gate.transform,false);
        EditorSceneManager.SaveScene(scene,SummitPath);
    }
    static void PrepHut()
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PrepArt+"Caseta.png");Vector2 start=PrepPx(sprite,836,810);
        var scene=PrepBase("Caseta",start,true,out var bg);
        float left=PrepPx(sprite,45,0).x,right=PrepPx(sprite,1625,0).x,top=PrepPx(sprite,0,600).y,bottom=PrepPx(sprite,0,890).y;
        Boundary("Límite norte de la caseta",new Vector2((left+right)/2,top+.08f),new Vector2(right-left,.15f));Boundary("Límite sur de la caseta",new Vector2((left+right)/2,bottom-.08f),new Vector2(right-left,.15f));
        Boundary("Límite oeste de la caseta",new Vector2(left-.08f,(top+bottom)/2),new Vector2(.15f,top-bottom));Boundary("Límite este de la caseta",new Vector2(right+.08f,(top+bottom)/2),new Vector2(.15f,top-bottom));
        PrepFurniture(sprite,new Rect(45,685,310,230),"Banco de documentos");PrepFurniture(sprite,new Rect(1430,685,195,230),"Banco de procedimientos");
        ConfigureCaveSteps(new[]{PrepPx(sprite,150,725),PrepPx(sprite,1520,725)});Arrival("caseta_entrada",start);
        PrepDoor("Salir de la caseta",PrepPx(sprite,836,866),SummitPath,"caseta_exterior",Vector2.up);
        var missingPower=Dialogue("SinAuxiliar","LEO|Las lámparas de emergencia siguen encendidas, pero estos equipos no tienen alimentación auxiliar.");
        var missingSignal=Dialogue("FaltaPortador","LEO|El enclavamiento necesita alimentación auxiliar y el portador identificado. Primero revisaré el receptor.");
        var identified=Dialogue("PortadorIdentificado","LEO|Es el portador del informe. Esos patrones vocales no son ruido del receptor.");
        var unlocked=Dialogue("HabilitarTorre","LEO|Acceso a la torre habilitado.","LEO|El terminal indica una avería en el transmisor superior. Tendré que repararlo allí arriba.");
        PrepStation(bg,TowerMaintenanceStation.Task.AuxiliaryPower,new Vector2(328,612),new Rect(202,204,250,365),missingPower,missingSignal,identified,unlocked);
        PrepStation(bg,TowerMaintenanceStation.Task.Receiver,new Vector2(800,614),new Rect(720,300,238,103),missingPower,missingSignal,identified,unlocked);
        PrepStation(bg,TowerMaintenanceStation.Task.AccessConsole,new Vector2(1370,612),new Rect(1226,235,316,339),missingPower,missingSignal,identified,unlocked);
        PrepDocument(bg,"Informe1980","Informe de ensayo — 1980","ESTACIÓN DE RETRANSMISIÓN · ENSAYO DE 1980\n\nPortador principal: 93,7 MHz.\n\nEl experimento busca conservar patrones de conciencia dentro de una señal de radio sostenida. Se han registrado respuestas coherentes y recuerdos que persisten sin presencia de los participantes en la sala.\n\nLos operadores describen voces atrapadas en el portador. La interrupción de energía no ha eliminado los patrones. La revisión debe realizarla un técnico desde el transmisor superior.\n\nPara identificar el portador: alimentación auxiliar, ajuste fino y señal estable.",new Vector2(390,735),new Rect(195,615,134,95));
        PrepDocument(bg,"ProcedimientoAcceso","Procedimiento de mantenimiento","PREPARACIÓN DEL ACCESO\n\n1. Restablecer la alimentación auxiliar en el armario de fusibles.\n2. Sintonizar el receptor en el portador del informe de 1980. Mantener la señal estable y confirmar su identificación.\n3. Habilitar el enclavamiento desde la consola de acceso.\n\nUna vez habilitada la puerta, el transmisor debe repararse directamente en la plataforma superior. El sistema de esta caseta no sustituye la reparación física.",new Vector2(1405,735),new Rect(1471,613,128,92));
        var windows=new[]{Lamp("Luz de amanecer oeste",PrepPx(sprite,650,245),.12f,1.3f,new Color(.5f,.65f,.9f)),Lamp("Luz de amanecer este",PrepPx(sprite,1020,245),.12f,1.3f,new Color(.5f,.65f,.9f))};
        Lamp("Luz de emergencia",PrepPx(sprite,840,480),.28f,2.6f,new Color(1,.76f,.48f));
        PrepContext(TowerPreparationContext.Site.Cabin,null,windows);PrepAtmosphere(GameObject.Find("Consola de acceso").transform,true);
        EditorSceneManager.SaveScene(scene,HutPath);
    }
    static void PrepFurniture(Sprite sprite,Rect rect,string name)
    {
        Vector2 a=PrepPx(sprite,rect.xMin,rect.yMin),b=PrepPx(sprite,rect.xMax,rect.yMax);Boundary(name,(a+b)/2,new Vector2(b.x-a.x,a.y-b.y));
    }
    static void PrepStation(SpriteRenderer bg,TowerMaintenanceStation.Task kind,Vector2 px,Rect rect,DialogueSequence noPower,DialogueSequence noSignal,DialogueSequence identified,DialogueSequence unlocked)
    {
        string name=kind==TowerMaintenanceStation.Task.AccessConsole?"Consola de acceso":kind==TowerMaintenanceStation.Task.Receiver?"Receptor analógico":"Alimentación auxiliar";
        var task=Place<TowerMaintenanceStation>(name,PrepPx(bg.sprite,px.x,px.y));var art=PrepCutout(bg,task,"Equipo_"+kind,rect);
        var lamp=Lamp("Piloto "+name,PrepPx(bg.sprite,px.x,px.y-145),.055f,.15f,Color.red);
        Set(task,s=>
        {s.FindProperty("task").intValue=(int)kind;s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("transmission").objectReferenceValue=preparationSignal;s.FindProperty("missingPower").objectReferenceValue=noPower;s.FindProperty("missingSignal").objectReferenceValue=noSignal;s.FindProperty("identified").objectReferenceValue=identified;s.FindProperty("unlocked").objectReferenceValue=unlocked;s.FindProperty("artwork").objectReferenceValue=art;s.FindProperty("statusLamp").objectReferenceValue=lamp;});Register(task);
    }
    static MeshRenderer PrepCutout(SpriteRenderer background,WorldInteraction target,string id,Rect rect,bool clue=false)
    {
        var pixels=PrepSilhouette(id);
        var mesh=new Mesh{name=id};mesh.vertices=pixels.Select(p=>(Vector3)PrepPx(background.sprite,p.x,p.y)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/background.sprite.rect.width,1-p.y/background.sprite.rect.height)).ToArray();var tris=new int[18];for(int i=0;i<6;i++){tris[i*3]=0;tris[i*3+1]=i+1;tris[i*3+2]=i+2;}mesh.triangles=tris;mesh.colors=Enumerable.Repeat(Color.white,8).ToArray();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,PrepArt+id+".asset");
        var obj=new GameObject("Silueta "+id,typeof(MeshFilter),typeof(MeshRenderer),typeof(InteractionOutline));obj.transform.SetParent(decor,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(lit);material.mainTexture=background.sprite.texture;AssetDatabase.CreateAsset(material,PrepArt+id+".mat");var render=obj.GetComponent<MeshRenderer>();render.sharedMaterial=material;render.sortingOrder=-1995;
        Set(obj.GetComponent<InteractionOutline>(),s=>{s.FindProperty("meshArtwork").objectReferenceValue=render;s.FindProperty("target").objectReferenceValue=target;s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("director").objectReferenceValue=director;s.FindProperty("outlineMaterial").objectReferenceValue=outline;s.FindProperty("outlineMeshBoundary").boolValue=true;s.FindProperty("narrativeClue").boolValue=clue;});return render;
    }
    // Convex polygons traced along the illustrated objects, rather than their crop rectangles.
    static Vector2[] PrepSilhouette(string id)
    {
        float[] xy;
        switch(id)
        {
            case "PuertaCaseta":xy=new float[]{609,431,671,431,674,434,674,542,670,546,610,546,607,542,607,435};break;
            case "AccesoTorre":xy=new float[]{1502,404,1639,403,1645,409,1645,506,1639,511,1504,513,1500,508,1500,410};break;
            case "Equipo_AuxiliaryPower":xy=new float[]{184,192,456,188,468,198,468,573,457,578,193,578,184,566,184,205};break;
            case "Equipo_Receiver":xy=new float[]{740,300,938,300,953,315,953,397,939,402,728,402,726,385,726,315};break;
            case "Equipo_AccessConsole":xy=new float[]{1211,217,1540,217,1555,232,1565,565,1556,582,1233,582,1205,550,1203,235};break;
            case "Informe1980":xy=new float[]{235,619,328,630,317,654,275,695,260,700,179,695,195,663,218,636};break;
            case "ProcedimientoAcceso":xy=new float[]{1510,615,1559,620,1580,641,1615,678,1602,687,1555,685,1506,659,1487,623};break;
            default:throw new ArgumentOutOfRangeException(nameof(id),id,"Missing traced silhouette");
        }
        return Enumerable.Range(0,8).Select(i=>new Vector2(xy[i*2],xy[i*2+1])).ToArray();
    }
    [MenuItem("Frecuencia Cero/Capítulo IV/Actualizar siluetas de preparación")]
    public static void RefreshPreparationSilhouettes()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Detén Play antes de actualizar recursos.");
        foreach(string id in new[]{"PuertaCaseta","AccesoTorre","Equipo_AuxiliaryPower","Equipo_Receiver","Equipo_AccessConsole","Informe1980","ProcedimientoAcceso"})
        {
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(PrepArt+id+".asset");if(mesh==null)continue;
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PrepArt+(id=="PuertaCaseta"||id=="AccesoTorre"?"LlegadaTorre":"Caseta")+".png");
            var pixels=PrepSilhouette(id);mesh.vertices=pixels.Select(p=>(Vector3)PrepPx(sprite,p.x,p.y)).ToArray();
            mesh.uv=pixels.Select(p=>new Vector2(p.x/sprite.rect.width,1-p.y/sprite.rect.height)).ToArray();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
        }
        AssetDatabase.SaveAssets();
    }
    static void PrepDocument(SpriteRenderer bg,string id,string title,string text,Vector2 point,Rect rect)
    {
        var doc=ScriptableObject.CreateInstance<DocumentDefinition>();doc.title=title;doc.body=text;AssetDatabase.CreateAsset(doc,PrepStory+id+".asset");
        var target=Place<ForestDocument>(title,PrepPx(bg.sprite,point.x,point.y));Set(target,s=>{s.FindProperty("document").objectReferenceValue=doc;s.FindProperty("range").floatValue=1.1f;});Register(target);PrepCutout(bg,target,id,rect,true);
    }
    static void PrepAtmosphere(Transform target,bool indoor)
    {
        var obj=new GameObject("Ambiente de preparación",typeof(MountainAtmosphere));obj.transform.SetParent(decor,false);
        Set(obj.GetComponent<MountainAtmosphere>(),s=>
        {
            s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("lookout").objectReferenceValue=target;s.FindProperty("worldCamera").objectReferenceValue=camera;
            s.FindProperty("windLevel").floatValue=indoor?.035f:.14f;s.FindProperty("objectiveKey").stringValue="n4_caseta";s.FindProperty("objectiveText").stringValue="Entrar en la caseta de mantenimiento";
            var clips=s.FindProperty("interference");clips.arraySize=1;clips.GetArrayElementAtIndex(0).objectReferenceValue=preparationSignal.interference;
        });
    }
    static void PrepConnectApproach()
    {
        var scene=EditorSceneManager.OpenScene(AscentScene);var ascent=UnityEngine.Object.FindAnyObjectByType<MountainAscent>();
        var entry=UnityEngine.Object.FindAnyObjectByType<MountainRelayEntrance>();
        Set(entry,s=>{s.FindProperty("nextScene").stringValue=SummitPath;s.FindProperty("nextSpawn").stringValue="cima_llegada";s.FindProperty("travelLabel").stringValue="Continuar hacia la cima";});
        leo=UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;player=leo.GetComponent<SurvivalPlayer>();camera=Camera.main;director=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();decor=GameObject.Find("Contenido del capítulo").transform;
        Arrival("cima_regreso",entry.InteractionPoint+Vector2.left*.6f);
        var so=new SerializedObject(ascent);var far=(SpriteRenderer)so.FindProperty("distantLandscape").objectReferenceValue;
        PrepContext(TowerPreparationContext.Site.Approach,null,null,new[]{far});EditorSceneManager.SaveScene(scene);
    }
}
