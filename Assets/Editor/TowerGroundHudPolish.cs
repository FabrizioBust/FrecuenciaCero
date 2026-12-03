using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Patches the actual route, collision support, ladder and arrivals. Upper decks are kept intact.
public static partial class LateChaptersBuilder
{
    const string GroundArt="Assets/Art/Nivel04/BaseTierra/";
    [MenuItem("Frecuencia Cero/Capítulo IV/Corregir terreno inicial y conectar HUD M-80")]
    public static void ApplyTowerGroundAndHud()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena actual.");
        if(File.Exists(GroundArt+"MacizoInferior.asset"))throw new InvalidOperationException("La corrección ya está aplicada; no se duplica.");
        string original=SceneManager.GetActiveScene().path;Directory.CreateDirectory("Temp/BaseHudIV");
        try
        {
            LoadAssets();
            string path=GroundArt+"TorreBaseTierra.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=64;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.SaveAndReimport();
            var icon=AssetDatabase.LoadAssetAtPath<Sprite>(HeraldArt+"ModuloM80.png");
            foreach(string scenePath in new[]{AscentScene,SummitPath,HutPath,BaseTowerPath,IntermediateTowerPath})
            {
                var scene=EditorSceneManager.OpenScene(scenePath);var emitter=UnityEngine.Object.FindAnyObjectByType<WalkmanCounterfrequency>();
                if(emitter==null)throw new InvalidOperationException("Falta el Walkman en "+scenePath);
                Set(emitter,s=>s.FindProperty("hudIcon").objectReferenceValue=icon);
                if(scenePath==BaseTowerPath)PatchActualTowerGround();
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();File.WriteAllText("Temp/BaseHudIV/Construido.txt","OK: tierra y colisiones continuas, arranque de escalera, apariciones y HUD conectados. Recarga y Heraldo intactos.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void PatchActualTowerGround()
    {
        leo=UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;player=leo.GetComponent<SurvivalPlayer>();camera=Camera.main;decor=GameObject.Find("Contenido del capítulo").transform;
        var climber=leo.GetComponent<TowerClimbController>();var artwork=GameObject.Find("Estructura de la base").GetComponent<SpriteRenderer>();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(GroundArt+"TorreBaseTierra.png");
        if(texture.width!=1024||texture.height!=1536)throw new InvalidOperationException("Revisar proporciones del recurso antes de alinearlo.");
        // Use the generated lower section only. Every upper panorama and platform stays byte-for-byte original.
        var crop=Sprite.Create(texture,new Rect(0,0,1024,416),new Vector2(.5f,.5f),64,0,SpriteMeshType.FullRect);crop.name="Macizo inferior de tierra firme";AssetDatabase.CreateAsset(crop,GroundArt+"MacizoInferior.asset");
        var terrain=new GameObject("Tierra firme y cimentación",typeof(SpriteRenderer),typeof(PolygonCollider2D),typeof(TowerGroundSurface),typeof(FootstepSurfaceMap));terrain.transform.SetParent(decor,false);
        terrain.transform.position=new Vector3(0,-8.75f,0);var ground=terrain.GetComponent<SpriteRenderer>();ground.sprite=crop;ground.sharedMaterial=artwork.sharedMaterial;ground.sortingOrder=-1980;
        const float floorY=(768-1256)/64f;Vector2 spawn=new Vector2((235-512)/64f,floorY);
        var body=leo.GetComponent<Rigidbody2D>();leo.position=spawn;body.position=spawn;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        float supportY=floorY+(leo.GetComponent<Collider2D>().bounds.min.y-leo.position.y)-.02f;
        var solid=terrain.GetComponent<PolygonCollider2D>();solid.points=new[]{new Vector2(-8,-3.25f),new Vector2(8,-3.25f),new Vector2(8,supportY+8.75f),new Vector2(-8,supportY+8.75f)};
        Set(climber,s=>{var floor=s.FindProperty("decks").GetArrayElementAtIndex(0);floor.FindPropertyRelative("y").floatValue=floorY;floor.FindPropertyRelative("minX").floatValue=(186-512)/64f;floor.FindPropertyRelative("maxX").floatValue=(842-512)/64f;});
        Set(player,s=>s.FindProperty("safeCheckpoint").vector2Value=spawn);
        foreach(var arrival in UnityEngine.Object.FindObjectsByType<RetenArrival>())
        {var s=new SerializedObject(arrival);if(s.FindProperty("spawnId").stringValue=="torre_base")arrival.transform.position=spawn;}
        foreach(var exit in UnityEngine.Object.FindObjectsByType<TowerClimbPassage>())
        {var s=new SerializedObject(exit);if(s.FindProperty("deck").intValue==0)exit.transform.position=new Vector2(exit.transform.position.x,floorY);}
        camera.transform.position=new Vector3(spawn.x,spawn.y,-10);
        var first=UnityEngine.Object.FindObjectsByType<TowerLadder>().Single(l=>l.LowerDeck==0);first.transform.position=new Vector2(first.X,floorY);
        PatchFirstLadderArtwork(texture,artwork.sprite,first);
        // Concrete piers are actual obstacles outside the clear dirt access lane.
        GroundFooting("Cimentación de hormigón izquierda",new Rect(68,1183,105,71));
        GroundFooting("Cimentación de hormigón derecha",new Rect(880,1183,125,103));
        foreach(var cloud in UnityEngine.Object.FindObjectsByType<SpriteRenderer>())
            if(cloud.name.StartsWith("Nube de profundidad")&&cloud.transform.position.y<floorY-.3f)cloud.enabled=false;
        var map=terrain.GetComponent<FootstepSurfaceMap>();
        Set(map,s=>{s.FindProperty("terrain").intValue=0;var route=s.FindProperty("serviceTrail");route.arraySize=2;route.GetArrayElementAtIndex(0).vector2Value=new Vector2(-6,floorY);route.GetArrayElementAtIndex(1).vector2Value=new Vector2(6,floorY);});
        var steps=leo.GetComponent<LeoFootstepAudio>();
        if(steps!=null)Set(steps,s=>
        {
            s.FindProperty("surfaceMap").objectReferenceValue=map;
            var palettes=AssetDatabase.FindAssets("t:GameSoundPalette",new[]{"Assets/Audio"});if(palettes.Length>0)s.FindProperty("sounds").objectReferenceValue=AssetDatabase.LoadAssetAtPath<GameSoundPalette>(AssetDatabase.GUIDToAssetPath(palettes[0]));
        });
        Set(terrain.GetComponent<TowerGroundSurface>(),s=>{s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("footsteps").objectReferenceValue=steps;});
    }
    static void GroundFooting(string name,Rect pixels)
    {
        Vector2 a=new Vector2((pixels.xMin-512)/64f,(768-pixels.yMin)/64f),b=new Vector2((pixels.xMax-512)/64f,(768-pixels.yMax)/64f);
        Boundary(name,(a+b)/2,new Vector2(b.x-a.x,a.y-b.y));
    }
    static void PatchFirstLadderArtwork(Texture2D texture,Sprite reference,TowerLadder first)
    {
        float x=755,top=916,bottom=1256;var pixels=new[]{new Vector2(x-20,top),new Vector2(x+20,top),new Vector2(x+24,top+5),new Vector2(x+24,bottom-4),new Vector2(x+20,bottom),new Vector2(x-20,bottom),new Vector2(x-24,bottom-4),new Vector2(x-24,top+5)};
        var outlineComponent=UnityEngine.Object.FindObjectsByType<InteractionOutline>().Single(o=>new SerializedObject(o).FindProperty("target").objectReferenceValue==first);
        var renderer=(MeshRenderer)new SerializedObject(outlineComponent).FindProperty("meshArtwork").objectReferenceValue;
        var mesh=UnityEngine.Object.Instantiate(renderer.GetComponent<MeshFilter>().sharedMesh);mesh.name="Escalera a ras de tierra";mesh.vertices=pixels.Select(p=>(Vector3)TowerPx(reference,p.x,p.y)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/1024,1-p.y/1536)).ToArray();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,GroundArt+"EscaleraSuelo.asset");
        var material=new Material(renderer.sharedMaterial);material.mainTexture=texture;AssetDatabase.CreateAsset(material,GroundArt+"EscaleraSuelo.mat");renderer.sharedMaterial=material;renderer.GetComponent<MeshFilter>().sharedMesh=mesh;renderer.sortingOrder=-1970;
    }
}
