using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Builds only the two new tower traversal sections. Existing scenes are never rebuilt.
public static partial class LateChaptersBuilder
{
    const string ClimbArt="Assets/Art/Nivel04/AscensoTorre/",ClimbStory="Assets/Narrative/Nivel04/AscensoTorre/";
    const string BaseTowerPath="Assets/Scenes/Nivel04/N4_TorreBase.unity",IntermediateTowerPath="Assets/Scenes/Nivel04/N4_TorreIntermedia.unity";
    static Vector2 TowerPx(Sprite sprite,float x,float y)=>new Vector2((x-sprite.rect.width*.5f)/sprite.pixelsPerUnit,(sprite.rect.height*.5f-y)/sprite.pixelsPerUnit);
    [MenuItem("Frecuencia Cero/Capítulo IV/Crear base y tramo intermedio de la torre")]
    public static void BuildTowerClimb()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena actual.");
        if(File.Exists(BaseTowerPath)||File.Exists(IntermediateTowerPath))throw new InvalidOperationException("Los tramos ya existen. Se conservan sin sobrescribir.");
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/TorreIV");
        try
        {
            Prepare(new[]{BaseTowerPath,IntermediateTowerPath});Directory.CreateDirectory(ClimbStory);AssetDatabase.Refresh();story=ClimbStory;
            foreach(string name in new[]{"TorreBase","TorreIntermedia","HeraldoDistante"})
            {
                string path=ClimbArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=64;i.alphaIsTransparency=true;i.filterMode=FilterMode.Point;i.mipmapEnabled=false;i.maxTextureSize=4096;i.textureCompression=TextureImporterCompression.Uncompressed;i.SaveAndReimport();
            }
            BuildTowerSection(false);BuildTowerSection(true);Register(new[]{BaseTowerPath,IntermediateTowerPath});ConnectPreparedTower();
            File.WriteAllText("Temp/TorreIV/Construido.txt","OK: base e intermedia registradas; llegada conectada. No se ha construido TorreSuperior ni el final.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void BuildTowerSection(bool middle)
    {
        var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ClimbArt+(middle?"TorreIntermedia":"TorreBase")+".png");
        float[] floors=middle?new float[]{1340,1048,774,478,222}:new float[]{1240,912,588,260};
        float[] ladderX=middle?new float[]{314,754,495,263}:new float[]{755,284,738};
        float[] left=middle?new float[]{124,120,125,134,176}:new float[]{175,94,127,172};
        float[] right=middle?new float[]{910,908,908,908,942}:new float[]{903,904,896,893};
        Vector2 start=TowerPx(sprite,middle?440:235,floors[0]);
        var scene=Systems(sprite.bounds.size.x,sprite.bounds.size.y,start,middle?.36f:.27f,new Color(.65f,.73f,.9f));
        var background=new GameObject(middle?"Estructura intermedia de la torre":"Estructura de la base",typeof(SpriteRenderer));background.transform.SetParent(decor,false);
        var art=background.GetComponent<SpriteRenderer>();art.sprite=sprite;art.sharedMaterial=lit;art.sortingOrder=-2000;
        Set(camera.GetComponent<ForestCameraBounds>(),s=>{s.FindProperty("decoratedBounds").rectValue=new Rect(sprite.bounds.min.x,sprite.bounds.min.y,sprite.bounds.size.x,sprite.bounds.size.y);s.FindProperty("edgePadding").floatValue=.03f;});
        var pp=camera.GetComponent<PixelPerfectCamera>();pp.refResolutionX=256;pp.refResolutionY=144;pp.cropFrame=0;
        var climber=leo.gameObject.AddComponent<TowerClimbController>();
        Set(climber,s=>
        {
            var a=s.FindProperty("decks");a.arraySize=floors.Length;
            for(int k=0;k<floors.Length;k++)
            {var d=a.GetArrayElementAtIndex(k);d.FindPropertyRelative("y").floatValue=TowerPx(sprite,0,floors[k]).y;d.FindPropertyRelative("minX").floatValue=TowerPx(sprite,left[k],0).x;d.FindPropertyRelative("maxX").floatValue=TowerPx(sprite,right[k],0).x;}
        });
        // There is no recorded metal footstep bank. Do not reuse dirt/wood footsteps on steel.
        var steps=leo.GetComponent<LeoFootstepAudio>();if(steps!=null)steps.enabled=false;
        Arrival(middle?"torre_intermedia":"torre_base",start);
        Arrival(middle?"intermedia_regreso":"base_regreso",TowerPx(sprite,middle?460:550,floors[floors.Length-1]));
        for(int k=0;k<ladderX.Length;k++)
        {
            var ladder=Place<TowerLadder>("Escalera "+(k+1),TowerPx(sprite,ladderX[k],floors[k]));
            Set(ladder,s=>{s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("lowerDeck").intValue=k;s.FindProperty("upperDeck").intValue=k+1;s.FindProperty("requirement").intValue=middle?(k==2?2:0):(k==1?1:0);});Register(ladder);
            float x=ladderX[k],top=floors[k+1]+4,bottom=floors[k]-4;
            TowerCutout(art,ladder,(middle?"Intermedia":"Base")+"_Escalera"+k,new[]{new Vector2(x-20,top),new Vector2(x+20,top),new Vector2(x+24,top+5),new Vector2(x+24,bottom-4),new Vector2(x+20,bottom),new Vector2(x-20,bottom),new Vector2(x-24,bottom-4),new Vector2(x-24,top+5)});
        }
        int repairDeck=middle?2:1;float repairX=middle?786:598;
        var mechanism=Place<TowerClimbMechanism>(middle?"Seccionador de cables averiados":"Mecanismo agarrotado",TowerPx(sprite,repairX,floors[repairDeck]-10));
        var pilot=Lamp(middle?"Piloto del seccionador":"Piloto del mecanismo",TowerPx(sprite,repairX,floors[repairDeck]-100),.07f,.45f,new Color(1,.3f,.1f));
        Set(mechanism,s=>{s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("deck").intValue=repairDeck;s.FindProperty("cableIsolation").boolValue=middle;s.FindProperty("indicator").objectReferenceValue=pilot;});Register(mechanism);
        var points=middle?new[]{new Vector2(746,651),new Vector2(824,651),new Vector2(845,667),new Vector2(845,734),new Vector2(828,749),new Vector2(745,737),new Vector2(727,721),new Vector2(727,665)}:new[]{new Vector2(499,796),new Vector2(638,790),new Vector2(685,806),new Vector2(702,845),new Vector2(692,876),new Vector2(549,895),new Vector2(483,880),new Vector2(483,809)};
        TowerCutout(art,mechanism,middle?"Seccionador":"Mecanismo",points);
        TowerPassage(climber,0,TowerPx(sprite,middle?195:208,floors[0]),middle?"Descender a la base":"Regresar a la cima",middle?BaseTowerPath:SummitPath,middle?"base_regreso":"torre_exterior",false,false,null);
        var boundary=middle?Dialogue("ContinuacionSuperior","LEO|La alimentación de este tramo ya está aislada. La escalera continúa hacia las antenas superiores."):null;
        TowerPassage(climber,floors.Length-1,TowerPx(sprite,middle?815:555,floors[floors.Length-1]),middle?"Examinar continuación del ascenso":"Subir al tramo intermedio",middle?"":IntermediateTowerPath,middle?"":"torre_intermedia",!middle,middle,boundary);
        ConfigureTowerAmbience(middle,climber,pilot,sprite);
        EditorSceneManager.SaveScene(scene,middle?IntermediateTowerPath:BaseTowerPath);
    }
    static void TowerPassage(TowerClimbController climber,int deckIndex,Vector2 point,string label,string targetScene,string spawn,bool drive,bool isolated,DialogueSequence dialogue)
    {
        var exit=Place<TowerClimbPassage>(label,point);
        Set(exit,s=>{s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("deck").intValue=deckIndex;s.FindProperty("destination").stringValue=label;s.FindProperty("scenePath").stringValue=targetScene;s.FindProperty("spawnId").stringValue=spawn;s.FindProperty("requireDrive").boolValue=drive;s.FindProperty("requireIsolatedCables").boolValue=isolated;s.FindProperty("boundaryDialogue").objectReferenceValue=dialogue;});Register(exit);
    }
    static void TowerCutout(SpriteRenderer background,WorldInteraction target,string id,Vector2[] pixels)
    {
        var mesh=new Mesh{name=id};mesh.vertices=pixels.Select(p=>(Vector3)TowerPx(background.sprite,p.x,p.y)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/background.sprite.rect.width,1-p.y/background.sprite.rect.height)).ToArray();
        var tris=new int[(pixels.Length-2)*3];for(int i=0;i<pixels.Length-2;i++){tris[i*3]=0;tris[i*3+1]=i+1;tris[i*3+2]=i+2;}mesh.triangles=tris;mesh.colors=Enumerable.Repeat(Color.white,pixels.Length).ToArray();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,ClimbArt+id+".asset");
        var obj=new GameObject("Silueta "+id,typeof(MeshFilter),typeof(MeshRenderer),typeof(InteractionOutline));obj.transform.SetParent(decor,false);obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(lit);material.mainTexture=background.sprite.texture;AssetDatabase.CreateAsset(material,ClimbArt+id+".mat");var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.sortingOrder=-1995;
        Set(obj.GetComponent<InteractionOutline>(),s=>{s.FindProperty("meshArtwork").objectReferenceValue=renderer;s.FindProperty("target").objectReferenceValue=target;s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("director").objectReferenceValue=director;s.FindProperty("outlineMaterial").objectReferenceValue=outline;s.FindProperty("outlineMeshBoundary").boolValue=true;});
    }
    static void ConfigureTowerAmbience(bool middle,TowerClimbController climber,Light2D pilot,Sprite sprite)
    {
        var obj=new GameObject("Altura, viento y primeras luces",typeof(TowerClimbAtmosphere),typeof(MountainAtmosphere));obj.transform.SetParent(decor,false);
        var cloudSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel01/VisualPolish/BrumaBosque.png");var clouds=new SpriteRenderer[7];
        for(int i=0;i<clouds.Length;i++)
        {
            var g=new GameObject("Nube de profundidad "+i,typeof(SpriteRenderer));g.transform.SetParent(decor,false);g.transform.position=new Vector3((i%2==0?-1:1)*2,-9+i*3.5f,0);
            g.transform.localScale=Vector3.one*(14/cloudSprite.bounds.size.x);var c=clouds[i]=g.GetComponent<SpriteRenderer>();c.sprite=cloudSprite;c.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");c.sortingOrder=-1900;c.color=new Color(.7f,.76f,.85f,middle?.055f:.025f);
        }
        SpriteRenderer herald=null;
        if(middle)
        {
            var h=new GameObject("Heraldo — aparición distante",typeof(SpriteRenderer));h.transform.SetParent(decor,false);herald=h.GetComponent<SpriteRenderer>();herald.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ClimbArt+"HeraldoDistante.png");herald.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");herald.sortingOrder=-1950;h.transform.localScale=Vector3.one*(.95f/herald.sprite.bounds.size.y);
        }
        Set(obj.GetComponent<TowerClimbAtmosphere>(),s=>
        {
            s.FindProperty("intermediate").boolValue=middle;s.FindProperty("leo").objectReferenceValue=player;s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("worldCamera").objectReferenceValue=camera;s.FindProperty("ambient").objectReferenceValue=GlobalLight();s.FindProperty("electricalLamp").objectReferenceValue=middle?pilot:null;
            s.FindProperty("distantHerald").objectReferenceValue=herald;s.FindProperty("metalCreak").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Ascensor/FallaMetalica.wav");s.FindProperty("distantVoice").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Nivel04/VozDistorsionada_01.wav");
            var a=s.FindProperty("cloudLayers");a.arraySize=clouds.Length;for(int i=0;i<a.arraySize;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=clouds[i];
        });
        var destination=new GameObject("Dirección de la señal");destination.transform.SetParent(decor,false);destination.transform.position=new Vector3(0,9,0);
        Set(obj.GetComponent<MountainAtmosphere>(),s=>
        {
            s.FindProperty("leo").objectReferenceValue=leo;s.FindProperty("lookout").objectReferenceValue=destination.transform;s.FindProperty("worldCamera").objectReferenceValue=camera;s.FindProperty("windLevel").floatValue=middle?.2f:.15f;s.FindProperty("signalRadius").floatValue=30;
            s.FindProperty("objectiveKey").stringValue="n4_tower";s.FindProperty("objectiveText").stringValue="Ascender por la estructura de la torre";
            var a=s.FindProperty("interference");a.arraySize=2;for(int i=0;i<2;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_0"+(i+1)+".wav");
        });
    }
    static void ConnectPreparedTower()
    {
        var scene=EditorSceneManager.OpenScene(SummitPath);var gate=UnityEngine.Object.FindAnyObjectByType<TowerPreparationGate>();
        Set(gate,s=>{s.FindProperty("futureScene").stringValue=BaseTowerPath;s.FindProperty("futureSpawn").stringValue="torre_base";});
        leo=UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;camera=Camera.main;decor=GameObject.Find("Contenido del capítulo").transform;
        Arrival("torre_exterior",gate.InteractionPoint+new Vector2(0,-.45f));EditorSceneManager.SaveScene(scene);
    }
}
