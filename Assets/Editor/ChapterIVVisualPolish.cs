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

// Targeted edits to existing scenes. Never calls a scene reconstruction command.
public static partial class LateChaptersBuilder
{
    const string PolishArt="Assets/Art/Nivel04/PulidoFinal/";
    static readonly string[] PolishScenes={"N4_Ascenso","N4_LlegadaTorre","N4_Caseta","N4_TorreBase","N4_TorreIntermedia","N4_TorreSuperior","N4_AscensoFinal","N4_ReparacionFinal"};
    [MenuItem("Frecuencia Cero/Capítulo IV/Aplicar pulido de amanecer, escaleras y transmisor")]
    public static void PolishChapterIV()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Detén Play y guarda la escena actual antes del pulido.");
        string original=SceneManager.GetActiveScene().path;
        try
        {
            foreach(string name in new[]{"PanoramaTransmisor1980","AscensoAmanecer","DeepAmanecer","EscaleraMetalica","RellanoAntena"})
            {
                string path=PolishArt+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=name=="PanoramaTransmisor1980"?112:name=="RellanoAntena"?384:64;
                importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
                if(name=="RellanoAntena"){var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.5f,(1024-590)/1024f);importer.SetTextureSettings(settings);}
                importer.SaveAndReimport();
            }
            var railMaterial=AssetDatabase.LoadAssetAtPath<Material>(PolishArt+"EscaleraMetalica.mat");
            if(railMaterial==null){railMaterial=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat"));AssetDatabase.CreateAsset(railMaterial,PolishArt+"EscaleraMetalica.mat");}
            railMaterial.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(PolishArt+"EscaleraMetalica.png");EditorUtility.SetDirty(railMaterial);
            float[] phases={0,.12f,.24f,.54f,.63f,.76f,.85f,.95f};
            for(int i=0;i<PolishScenes.Length;i++)
            {
                string name=PolishScenes[i];var scene=EditorSceneManager.OpenScene("Assets/Scenes/Nivel04/"+name+".unity");
                TowerDawnLighting.Apply(UnityEngine.Object.FindObjectsByType<Light2D>().Single(l=>l.lightType==Light2D.LightType.Global),phases[i]);
                if(name=="N4_TorreSuperior")GameObject.Find("Estructura de Deep").GetComponent<SpriteRenderer>().sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PolishArt+"DeepAmanecer.png");
                if(name=="N4_AscensoFinal")PolishLastLanding();
                if(name.StartsWith("N4_Torre")||name=="N4_AscensoFinal")foreach(var ladder in UnityEngine.Object.FindObjectsByType<TowerLadder>())PolishLadder(ladder,name,railMaterial);
                if(name=="N4_ReparacionFinal")PolishFinalWorkArea();
                EditorSceneManager.SaveScene(scene);
            }
            var presentation=AssetDatabase.LoadAssetAtPath<FinalePresentationData>(FinaleStory+"PresentacionFinal.asset");
            presentation.endingMusicCredits="Ave Maria\n\nJohann Sebastian Bach & Charles Gounod\n\nInterpretación al piano\nKassia\n\n℗ 2020 Kassia";EditorUtility.SetDirty(presentation);
            AssetDatabase.SaveAssets();File.WriteAllText("Temp/PolishIV/Aplicado.txt","OK: escenas existentes ajustadas; amanecer, escaleras continuas, rellano superior y área física del transmisor. Créditos actualizados.");
        }
        finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original);}
    }
    static void PolishLastLanding()
    {
        var bg=GameObject.Find("Último ascenso exterior").GetComponent<SpriteRenderer>();bg.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PolishArt+"AscensoAmanecer.png");
        var climber=UnityEngine.Object.FindAnyObjectByType<TowerClimbController>();
        // Add one short, genuinely playable connection above the previous final deck.
        if(climber.DeckCount==5)
        {
            Set(climber,s=>{var a=s.FindProperty("decks");a.arraySize=6;var d=a.GetArrayElementAtIndex(5);d.FindPropertyRelative("y").floatValue=10.15f;d.FindPropertyRelative("minX").floatValue=2.85f;d.FindPropertyRelative("maxX").floatValue=5.65f;});
            var landing=new GameObject("Rellano anclado de acceso a la antena",typeof(SpriteRenderer));landing.transform.SetParent(bg.transform.parent,false);landing.transform.position=new Vector3(4,10.15f,0);
            var art=landing.GetComponent<SpriteRenderer>();art.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PolishArt+"RellanoAntena.png");art.sharedMaterial=bg.sharedMaterial;art.sortingOrder=-1800;
            var ladderObj=new GameObject("Escalera de acceso a la antena",typeof(TowerLadder));ladderObj.transform.SetParent(bg.transform.parent,false);ladderObj.transform.position=new Vector3(4.5f,climber.DeckY(4),0);
            var ladder=ladderObj.GetComponent<TowerLadder>();Set(ladder,s=>{s.FindProperty("climber").objectReferenceValue=climber;s.FindProperty("lowerDeck").intValue=4;s.FindProperty("upperDeck").intValue=5;});
            var interaction=UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();Set(interaction,s=>{var a=s.FindProperty("targets");int n=a.arraySize;a.arraySize=n+1;a.GetArrayElementAtIndex(n).objectReferenceValue=ladder;});
        }
        Set(climber,s=>s.FindProperty("decks").GetArrayElementAtIndex(5).FindPropertyRelative("y").floatValue=10.15f);
        GameObject.Find("Rellano anclado de acceso a la antena").transform.position=new Vector3(4,10.15f,0);
        var exit=UnityEngine.Object.FindObjectsByType<TowerClimbPassage>().Single(p=>p.name=="Alcanzar la plataforma de la antena");
        exit.transform.position=new Vector3(4.6f,10.15f,0);Set(exit,s=>s.FindProperty("deck").intValue=5);
    }
    static void PolishLadder(TowerLadder ladder,string sceneName,Material material)
    {
        var climber=UnityEngine.Object.FindAnyObjectByType<TowerClimbController>();float lower=climber.DeckY(ladder.LowerDeck),upper=climber.DeckY(ladder.UpperDeck);
        var marker=UnityEngine.Object.FindObjectsByType<InteractionOutline>().FirstOrDefault(o=>o.Target==ladder);
        MeshRenderer renderer;
        if(marker!=null)renderer=(MeshRenderer)new SerializedObject(marker).FindProperty("meshArtwork").objectReferenceValue;
        else
        {
            var root=new GameObject("Peldaños continuos "+ladder.name,typeof(MeshFilter),typeof(MeshRenderer),typeof(InteractionOutline));root.transform.SetParent(ladder.transform.parent,false);renderer=root.GetComponent<MeshRenderer>();marker=root.GetComponent<InteractionOutline>();
        }
        renderer.transform.position=Vector3.zero;renderer.transform.rotation=Quaternion.identity;renderer.transform.localScale=Vector3.one;renderer.sharedMaterial=material;renderer.sortingOrder=-1700;
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
        const float width=.67f,ratio=width/452;float y=lower-.07f;
        AddLadderQuad(vertices,uv,triangles,ladder.X,y,y+200*ratio,0,200);y+=200*ratio;
        float end=upper+.32f-220*ratio;
        while(y<end-.0001f){float height=Mathf.Min(146*ratio,end-y);AddLadderQuad(vertices,uv,triangles,ladder.X,y,y+height,2172-744,height/ratio);y+=height;}
        AddLadderQuad(vertices,uv,triangles,ladder.X,end,upper+.32f,2172-220,220);
        string path=PolishArt+sceneName+"_Escalera"+ladder.LowerDeck+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}mesh.Clear();mesh.name="Escalera metálica continua "+ladder.LowerDeck;mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);renderer.GetComponent<MeshFilter>().sharedMesh=mesh;
        Set(marker,s=>{s.FindProperty("meshArtwork").objectReferenceValue=renderer;s.FindProperty("target").objectReferenceValue=ladder;s.FindProperty("leo").objectReferenceValue=climber.transform;s.FindProperty("director").objectReferenceValue=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();s.FindProperty("outlineMaterial").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");s.FindProperty("outlineMeshBoundary").boolValue=false;});
        // Existing marker material is retained when the project's outline lives at another path.
        var so=new SerializedObject(marker);if(so.FindProperty("outlineMaterial").objectReferenceValue==null)
        {var other=UnityEngine.Object.FindObjectsByType<InteractionOutline>().FirstOrDefault(o=>o!=marker&&new SerializedObject(o).FindProperty("outlineMaterial").objectReferenceValue!=null);if(other!=null)Set(marker,s=>s.FindProperty("outlineMaterial").objectReferenceValue=new SerializedObject(other).FindProperty("outlineMaterial").objectReferenceValue);}
    }
    static void AddLadderQuad(List<Vector3> v,List<Vector2> uv,List<int> t,float x,float bottom,float top,float textureY,float pixels)
    {
        int n=v.Count;v.Add(new Vector3(x-.335f,bottom));v.Add(new Vector3(x-.335f,top));v.Add(new Vector3(x+.335f,top));v.Add(new Vector3(x+.335f,bottom));
        float a=136f/724,b=588f/724,c=textureY/2172,d=(textureY+pixels)/2172;uv.Add(new Vector2(a,c));uv.Add(new Vector2(a,d));uv.Add(new Vector2(b,d));uv.Add(new Vector2(b,c));t.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
    }
    static Vector2 SummitPixel(float x,float y)=>new Vector2((x-887)/112,(443.5f-y)/112);
    static void PolishFinalWorkArea()
    {
        var art=UnityEngine.Object.FindObjectsByType<SpriteRenderer>().Single(r=>r.sprite!=null&&(r.sprite.name=="PanoramaCima"||r.sprite.name=="PanoramaTransmisor1980"));art.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(PolishArt+"PanoramaTransmisor1980.png");
        var transmitter=UnityEngine.Object.FindAnyObjectByType<FinalTransmitter>();transmitter.transform.position=SummitPixel(1420,736);
        var body=transmitter.GetComponent<BoxCollider2D>();if(body==null)body=transmitter.gameObject.AddComponent<BoxCollider2D>();
        body.size=new Vector2((1587-1157)/112f,(714-410)/112f);body.offset=SummitPixel((1587+1157)/2f,(714+410)/2f)-(Vector2)transmitter.transform.position;body.isTrigger=false;
        var north=GameObject.Find("Borde rocoso norte").GetComponent<EdgeCollider2D>();north.points=new[]{SummitPixel(900,790),SummitPixel(930,735),SummitPixel(1035,669),SummitPixel(1590,669)};
        var south=GameObject.Find("Borde rocoso sur").GetComponent<EdgeCollider2D>();south.points=new[]{SummitPixel(900,806),SummitPixel(1610,806)};
        var left=GameObject.Find("Rocas junto al ascensor");left.transform.position=SummitPixel(889,792);left.GetComponent<BoxCollider2D>().size=new Vector2(.20f,.35f);
        var right=GameObject.Find("Borde de la salida");right.transform.position=SummitPixel(1618,753);right.GetComponent<BoxCollider2D>().size=new Vector2(.20f,1.2f);
        // Close the sloped railing edge without placing a solid collider over the walkable surface.
        var edge=GameObject.Find("Barandilla derecha de la cima");if(edge==null)edge=new GameObject("Barandilla derecha de la cima",typeof(EdgeCollider2D));edge.transform.SetParent(art.transform.parent,false);edge.GetComponent<EdgeCollider2D>().points=new[]{SummitPixel(1590,669),SummitPixel(1610,806)};
        var marker=UnityEngine.Object.FindObjectsByType<InteractionOutline>().Single(o=>o.Target==transmitter);var renderer=(MeshRenderer)new SerializedObject(marker).FindProperty("meshArtwork").objectReferenceValue;
        Vector2[] pixels={new Vector2(1157,420),new Vector2(1270,411),new Vector2(1540,405),new Vector2(1588,431),new Vector2(1588,701),new Vector2(1550,718),new Vector2(1270,717),new Vector2(1157,694)};
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(PolishArt+"Transmisor1980.asset");if(mesh==null){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,PolishArt+"Transmisor1980.asset");}mesh.Clear();mesh.vertices=pixels.Select(p=>(Vector3)SummitPixel(p.x,p.y)).ToArray();mesh.uv=pixels.Select(p=>new Vector2(p.x/1774,1-p.y/887)).ToArray();mesh.triangles=new[]{0,1,2,0,2,3,0,3,4,0,4,5,0,5,6,0,6,7};mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);renderer.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=AssetDatabase.LoadAssetAtPath<Material>(PolishArt+"Transmisor1980.mat");if(material==null){material=new Material(art.sharedMaterial);AssetDatabase.CreateAsset(material,PolishArt+"Transmisor1980.mat");}material.mainTexture=art.sprite.texture;EditorUtility.SetDirty(material);renderer.sharedMaterial=material;
        var pp=Camera.main.GetComponent<PixelPerfectCamera>();pp.refResolutionX=224;pp.refResolutionY=126;Camera.main.orthographicSize=126/64f;
    }
}
