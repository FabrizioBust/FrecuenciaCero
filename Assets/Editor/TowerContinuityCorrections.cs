using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static partial class LateChaptersBuilder
{
    const string ContinuityArt="Assets/Art/Nivel04/ContinuidadTorre/";
    const float SummitFloor=(443.5f-746)/112;
    [MenuItem("Frecuencia Cero/Capítulo IV/Corregir accesos de escaleras y cima lateral")]
    public static void CorrectTowerContinuity()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena actual.");
        string original=SceneManager.GetActiveScene().path;
        try
        {
            foreach(string name in new[]{"HorizonteSinTorre","CimaLateral","TransmisorIndependiente","AccesoEscalera"})
            {
                string path=ContinuityArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;
                importer.spritePixelsPerUnit=name=="CimaLateral"?112:name=="AccesoEscalera"?512:64;
                if(name=="AccesoEscalera"||name=="TransmisorIndependiente")
                {var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=name=="AccesoEscalera"?new Vector2(.5f,(1024-680)/1024f):new Vector2(.5f,.06f);importer.SetTextureSettings(settings);}
                importer.SaveAndReimport();
            }
            PatchApproachHorizon();
            foreach(string name in new[]{"N4_TorreBase","N4_TorreIntermedia","N4_TorreSuperior","N4_AscensoFinal","N4_ReparacionFinal"})
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/Nivel04/"+name+".unity");
                if(name=="N4_ReparacionFinal")PatchSideOnSummit();
                var climb=UnityEngine.Object.FindAnyObjectByType<TowerClimbController>();
                if(name=="N4_TorreBase")
                {ConfigureTransfer("Subir al tramo intermedio",climb,4.8f,1,"base_regreso");}
                if(name=="N4_TorreIntermedia")
                {ConfigureTransfer("Descender a la base",climb,4.8f,-1,"torre_intermedia");ConfigureTransfer("Examinar continuación del ascenso",climb,4.5f,1,"intermedia_regreso");}
                if(name=="N4_TorreSuperior")
                {ConfigureTransfer("Descender al tramo intermedio",climb,4.5f,-1,"deep_entrada");ConfigureTransfer("Continuar al último ascenso",climb,4.7f,1,"deep_regreso");}
                if(name=="N4_AscensoFinal")
                {ConfigureTransfer("Regresar al tramo de Deep",climb,4.7f,-1,"ascenso_final");ConfigureTransfer("Alcanzar la plataforma de la antena",climb,3.1f,1,"ascenso_final_regreso");}
                if(name=="N4_ReparacionFinal")ConfigureTransfer("Descender al último tramo",climb,1.6f,-1,"cima_entrada");
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();File.WriteAllText("Temp/TorreAjustes/Aplicado.txt","OK: ocho accesos verticales con escaleras, apariciones alineadas, cima lateral y equipo independiente un 40% menor. Horizonte sin torre exclusivo del capítulo IV.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void PatchApproachHorizon()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Nivel04/N4_Ascenso.unity");var ascent=UnityEngine.Object.FindAnyObjectByType<MountainAscent>();var so=new SerializedObject(ascent);
        var far=(SpriteRenderer)so.FindProperty("distantLandscape").objectReferenceValue;var old=far.sprite;
        var clean=AssetDatabase.LoadAssetAtPath<Sprite>(ContinuityArt+"MontanasSinTorre.asset");
        if(clean==null){clean=Sprite.Create(AssetDatabase.LoadAssetAtPath<Texture2D>(ContinuityArt+"HorizonteSinTorre.png"),old.rect,new Vector2(old.pivot.x/old.rect.width,old.pivot.y/old.rect.height),old.pixelsPerUnit,0,SpriteMeshType.FullRect);clean.name="Montañas del ascenso sin baliza";AssetDatabase.CreateAsset(clean,ContinuityArt+"MontanasSinTorre.asset");}
        far.sprite=clean;
        var beacon=(Transform)so.FindProperty("beacon").objectReferenceValue;if(beacon!=null){beacon.gameObject.SetActive(false);beacon.name="Anclaje de composición — sin baliza";}
        EditorSceneManager.SaveScene(scene);
    }
    static void ConfigureTransfer(string objectName,TowerClimbController climb,float x,int direction,string arrivalId)
    {
        var passage=GameObject.Find(objectName).GetComponent<TowerClimbPassage>();var read=new SerializedObject(passage);int index=read.FindProperty("deck").intValue;float y=climb.DeckY(index);passage.transform.position=new Vector3(x,y,0);
        string artName="Escalera de transición — "+objectName;var root=GameObject.Find(artName);if(root==null)root=new GameObject(artName,typeof(MeshFilter),typeof(MeshRenderer),typeof(InteractionOutline));root.transform.SetParent(passage.transform.parent,false);root.transform.position=Vector3.zero;
        var renderer=root.GetComponent<MeshRenderer>();renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(PolishArt+"EscaleraMetalica.mat");renderer.sortingOrder=-1650;
        var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();const float ratio=.67f/452;float lower=direction>0?y-.08f:y-5,upper=direction>0?y+5:y+.32f;float cursor=lower;
        AddLadderQuad(v,uv,t,x,cursor,cursor+200*ratio,0,200);cursor+=200*ratio;float end=upper-220*ratio;
        while(cursor<end-.0001f){float h=Mathf.Min(146*ratio,end-cursor);AddLadderQuad(v,uv,t,x,cursor,cursor+h,2172-744,h/ratio);cursor+=h;}
        AddLadderQuad(v,uv,t,x,end,upper,2172-220,220);
        string path=ContinuityArt+SceneManager.GetActiveScene().name+"_"+(direction>0?"Subida":"Bajada")+".asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);root.GetComponent<MeshFilter>().sharedMesh=mesh;
        Set(passage,s=>{s.FindProperty("ladderDirection").intValue=direction;s.FindProperty("ladderArtwork").objectReferenceValue=root.transform;});
        var hero=UnityEngine.Object.FindAnyObjectByType<LeoMovement>();var directorNow=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        Set(root.GetComponent<InteractionOutline>(),s=>{s.FindProperty("meshArtwork").objectReferenceValue=renderer;s.FindProperty("target").objectReferenceValue=passage;s.FindProperty("leo").objectReferenceValue=hero.transform;s.FindProperty("director").objectReferenceValue=directorNow;s.FindProperty("outlineMaterial").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");});
        if(direction<0)
        {
            string hatchName="Abertura de seguridad — "+objectName;var hatch=GameObject.Find(hatchName);if(hatch==null)hatch=new GameObject(hatchName,typeof(SpriteRenderer));hatch.transform.SetParent(passage.transform.parent,false);hatch.transform.position=new Vector3(x,y,0);
            var art=hatch.GetComponent<SpriteRenderer>();art.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ContinuityArt+"AccesoEscalera.png");art.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");art.sortingOrder=-1600;
        }
        var arrival=UnityEngine.Object.FindObjectsByType<RetenArrival>().Single(a=>new SerializedObject(a).FindProperty("spawnId").stringValue==arrivalId);arrival.transform.position=new Vector3(x,y,0);
    }
    static void PatchSideOnSummit()
    {
        var host=UnityEngine.Object.FindAnyObjectByType<FinaleController>();var hero=UnityEngine.Object.FindAnyObjectByType<LeoMovement>();
        var bg=UnityEngine.Object.FindObjectsByType<SpriteRenderer>().Single(r=>r.sprite!=null&&(r.sprite.name=="PanoramaTransmisor1980"||r.sprite.name=="CimaLateral"));bg.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ContinuityArt+"CimaLateral.png");
        var transmitter=UnityEngine.Object.FindAnyObjectByType<FinalTransmitter>();var oldMarker=UnityEngine.Object.FindObjectsByType<InteractionOutline>().FirstOrDefault(o=>o.Target==transmitter&&new SerializedObject(o).FindProperty("meshArtwork").objectReferenceValue!=null);if(oldMarker!=null)oldMarker.gameObject.SetActive(false);
        var artObj=GameObject.Find("Transmisor soviético independiente");if(artObj==null)artObj=new GameObject("Transmisor soviético independiente",typeof(SpriteRenderer));artObj.transform.SetParent(bg.transform.parent,false);
        var art=artObj.GetComponent<SpriteRenderer>();art.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ContinuityArt+"TransmisorIndependiente.png");art.sharedMaterial=bg.sharedMaterial;art.sortingOrder=-1500;
        // Previous embedded cabinet was 309 source pixels high at 112 PPU. Keep 60% of that height.
        float height=309/112f*.60f;artObj.transform.localScale=Vector3.one*(height/art.sprite.bounds.size.y);artObj.transform.position=new Vector3(5.3f,SummitFloor,0);
        float width=art.bounds.size.x;transmitter.transform.position=new Vector3(5.3f-width*.39f-.23f,SummitFloor+.1f,0);Set(transmitter,s=>s.FindProperty("approachDirection").vector2Value=Vector2.left);
        var box=transmitter.GetComponent<BoxCollider2D>();box.size=new Vector2(width*.78f,height*.88f);box.offset=new Vector2(5.3f-transmitter.transform.position.x,height*.44f-.06f);box.enabled=true;
        var marker=artObj.GetComponent<InteractionOutline>();if(marker==null)marker=artObj.AddComponent<InteractionOutline>();Set(marker,s=>{s.FindProperty("artwork").objectReferenceValue=art;s.FindProperty("target").objectReferenceValue=transmitter;s.FindProperty("leo").objectReferenceValue=hero.transform;s.FindProperty("director").objectReferenceValue=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();s.FindProperty("outlineMaterial").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");});
        // The existing lateral tower controller now owns this one-level service platform as well.
        var climb=hero.GetComponent<TowerClimbController>();if(climb==null)climb=hero.gameObject.AddComponent<TowerClimbController>();Set(climb,s=>{var a=s.FindProperty("decks");a.arraySize=1;var d=a.GetArrayElementAtIndex(0);d.FindPropertyRelative("y").floatValue=SummitFloor;d.FindPropertyRelative("minX").floatValue=.4f;d.FindPropertyRelative("maxX").floatValue=6.8f;});
        foreach(var edge in UnityEngine.Object.FindObjectsByType<EdgeCollider2D>())edge.enabled=false;
        foreach(string name in new[]{"Rocas junto al ascensor","Borde de la salida"}){var obj=GameObject.Find(name);if(obj!=null)obj.GetComponent<BoxCollider2D>().enabled=false;}
        hero.transform.position=new Vector3(1.6f,SummitFloor,0);hero.GetComponent<Rigidbody2D>().position=hero.transform.position;Camera.main.transform.position=hero.transform.position+Vector3.back*10;
        Set(host,s=>s.FindProperty("lookoutPoint").vector2Value=new Vector2(3.24f,SummitFloor));
        var back=GameObject.Find("Descender al último tramo");if(back==null)
        {
            back=new GameObject("Descender al último tramo",typeof(TowerClimbPassage));back.transform.SetParent(bg.transform.parent,false);var target=back.GetComponent<TowerClimbPassage>();
            Set(target,s=>{s.FindProperty("leo").objectReferenceValue=hero.GetComponent<SurvivalPlayer>();s.FindProperty("climber").objectReferenceValue=climb;s.FindProperty("deck").intValue=0;s.FindProperty("destination").stringValue="Descender al último tramo";s.FindProperty("scenePath").stringValue="Assets/Scenes/Nivel04/N4_AscensoFinal.unity";s.FindProperty("spawnId").stringValue="ascenso_final_regreso";});
            var interaction=UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();Set(interaction,s=>{var a=s.FindProperty("targets");int n=a.arraySize;a.arraySize=n+1;a.GetArrayElementAtIndex(n).objectReferenceValue=target;});
        }
        else Set(back.GetComponent<TowerClimbPassage>(),s=>s.FindProperty("climber").objectReferenceValue=climb);
    }
}
