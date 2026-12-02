using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Edits the existing mountain scene in place. Never calls the chapter scene builders.
public static class MountainFinalPolish
{
    const string ScenePath = "Assets/Scenes/Nivel03/N3_SalidaMontana.unity";
    const string Art = "Assets/Art/Nivel03/Descenso/SalidaMontanaPanorama.png";
    static void Set(UnityEngine.Object target,Action<SerializedObject> edit)
    { var so=new SerializedObject(target);edit(so);so.ApplyModifiedPropertiesWithoutUndo(); }
    static Vector2 Point(Sprite sprite,float u,float v) => new Vector2((u-.5f)*sprite.bounds.size.x,(.5f-v)*sprite.bounds.size.y);

    [MenuItem("Frecuencia Cero/Capítulo III/Aplicar pulido del mirador existente")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Detén Play y guarda los cambios de escena antes de aplicar el pulido.");
        Directory.CreateDirectory("Temp/PulidoFinalIII");
        string original=SceneManager.GetActiveScene().path;
        try
        {
            AssetDatabase.ImportAsset(Art,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(Art);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=84;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;importer.SaveAndReimport();
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art);
            var art=GameObject.Find("SalidaMontana").GetComponent<SpriteRenderer>();art.sprite=sprite;
            var leo=UnityEngine.Object.FindAnyObjectByType<SurvivalPlayer>();
            var director=UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
            var camera=Camera.main;
            var route=new[] { Point(sprite,.04f,.80f),Point(sprite,.22f,.80f),Point(sprite,.35f,.76f),Point(sprite,.43f,.755f),Point(sprite,.51f,.84f),Point(sprite,.59f,.86f),Point(sprite,.68f,.80f),Point(sprite,.78f,.74f),Point(sprite,.89f,.67f),Point(sprite,.965f,.62f) };
            const float halfWidth=.52f;
            var edges=UnityEngine.Object.FindObjectsByType<EdgeCollider2D>(FindObjectsSortMode.None);
            if(edges.Length!=2) throw new InvalidOperationException("Se esperaban dos bordes del sendero.");
            foreach(var edge in edges) { int sign=edge.name.EndsWith("sur")?-1:1;edge.points=route.Select(p=>p+Vector2.up*halfWidth*sign).ToArray(); }
            var caps=UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None);
            if(caps.Length!=2) throw new InvalidOperationException("Se esperaban dos límites del recorrido.");
            foreach(var cap in caps)
            {
                bool left=cap.transform.position.x<0;
                cap.transform.position=left?route[0]+Vector2.left*.15f:route[route.Length-1]+Vector2.right*.3f;
                cap.size=new Vector2(.25f,1.7f);cap.name=left?"Rocas junto a la cueva":"Final del mirador";
            }
            Vector2 spawn=route[0]+Vector2.right*.65f;
            leo.transform.position=spawn;leo.GetComponent<Rigidbody2D>().position=spawn;
            Set(leo,s=>s.FindProperty("safeCheckpoint").vector2Value=spawn);
            UnityEngine.Object.FindAnyObjectByType<RetenArrival>().transform.position=spawn;
            UnityEngine.Object.FindAnyObjectByType<FunicularConnector>().transform.position=spawn+new Vector2(-.2f,.13f);
            Rect framing=new Rect(sprite.bounds.min.x,sprite.bounds.min.y,sprite.bounds.size.x,sprite.bounds.size.y);
            Set(camera.GetComponent<ForestCameraBounds>(),s=>s.FindProperty("decoratedBounds").rectValue=framing);
            var pixel=camera.GetComponent<PixelPerfectCamera>();pixel.refResolutionX=320;pixel.refResolutionY=180;
            camera.orthographicSize=2.8125f;camera.transform.position=new Vector3(spawn.x,spawn.y,-10);
            var ending=UnityEngine.Object.FindAnyObjectByType<MountainChapterEnding>();ending.transform.position=Point(sprite,.90f,.66f);
            var parent=art.transform.parent;
            var beacon=GameObject.Find("Foco distante del mirador");
            if(beacon==null) { beacon=new GameObject("Foco distante del mirador",typeof(SpriteRenderer));beacon.transform.SetParent(parent,false); }
            beacon.transform.position=Point(sprite,.916f,.24f);beacon.transform.localScale=Vector3.one*.035f;
            var unlit=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");
            var point=beacon.GetComponent<SpriteRenderer>();point.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel03/Blanco.png");point.sharedMaterial=unlit;point.color=new Color(1,.91f,.72f,.9f);point.sortingOrder=-1900;
            Set(ending,s=>
            {
                s.FindProperty("worldCamera").objectReferenceValue=camera;s.FindProperty("narrative").objectReferenceValue=director;
                s.FindProperty("distantBeacon").objectReferenceValue=beacon.transform;s.FindProperty("framingBounds").rectValue=framing;
                s.FindProperty("zoomOutSeconds").floatValue=2.6f;s.FindProperty("zoomScale").floatValue=1.3f;
            });
            var mist=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel01/VisualPolish/BrumaBosque.png");
            if(mist==null) throw new InvalidOperationException("Falta la bruma existente.");
            var fog=new SpriteRenderer[3];
            for(int i=0;i<fog.Length;i++)
            {
                string label="Bruma de ladera "+i;var obj=GameObject.Find(label);
                if(obj==null) { obj=new GameObject(label,typeof(SpriteRenderer));obj.transform.SetParent(parent,false); }
                obj.transform.position=Point(sprite,.22f+i*.27f,.52f+i*.04f);
                obj.transform.localScale=Vector3.one*(framing.width*.44f/mist.bounds.size.x);
                fog[i]=obj.GetComponent<SpriteRenderer>();fog[i].sprite=mist;fog[i].sharedMaterial=unlit;
                fog[i].color=new Color(.63f,.73f,.83f,.055f-i*.01f);fog[i].sortingOrder=-1850+i;
            }
            var host=GameObject.Find("Ambiente de la ladera");
            if(host==null) { host=new GameObject("Ambiente de la ladera",typeof(MountainAtmosphere));host.transform.SetParent(parent,false); }
            Set(host.GetComponent<MountainAtmosphere>(),s=>
            {
                s.FindProperty("leo").objectReferenceValue=leo.transform;s.FindProperty("lookout").objectReferenceValue=ending.transform;s.FindProperty("worldCamera").objectReferenceValue=camera;
                var f=s.FindProperty("fog");f.arraySize=fog.Length;for(int i=0;i<fog.Length;i++) f.GetArrayElementAtIndex(i).objectReferenceValue=fog[i];
                var clips=s.FindProperty("interference");clips.arraySize=2;
                for(int i=0;i<2;i++) clips.GetArrayElementAtIndex(i).objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_0"+(i+1)+".wav");
            });
            Set(UnityEngine.Object.FindAnyObjectByType<FootstepSurfaceMap>(),s=>
            { var a=s.FindProperty("serviceTrail");a.arraySize=route.Length;for(int i=0;i<route.Length;i++) a.GetArrayElementAtIndex(i).vector2Value=route[i]; });
            EditorSceneManager.SaveScene(scene);
            SetLine("Assets/Narrative/Nivel03/Llegada_Intro.asset",1,"Ese ascensor debe llevarme de nuevo a la superficie.");
            SetLine("Assets/Narrative/Nivel03/Llegada_Ascensor.asset",0,"El ascensor parece subir hacia la superficie.");
            SetLine("Assets/Narrative/Nivel03/Llegada_Ascensor.asset",1,"Necesito regresar al exterior.");
            SetLine("Assets/Narrative/Nivel03/Estacion_Terminal.asset",2,"El circuito sigue funcionando. Quizá encuentre una salida al otro lado.");
            SetLine("Assets/Narrative/Nivel03/Descenso/EntradaAscensor.asset",0,"El ascensor todavía tiene corriente. Debería devolverme a la superficie.");
            var final=AssetDatabase.LoadAssetAtPath<DialogueSequence>("Assets/Narrative/Nivel03/Descenso/FinalCapituloIII.asset");
            final.lines=new[] { new DialogueLine {speaker="LEO",text="Creo que, después de todo, tendré que llegar hasta ese punto y arreglarlo",soundCue=""},new DialogueLine {speaker="LEO",text="Si esa señal es la causa de todo esto, tengo que detenerla",soundCue=""} };
            EditorUtility.SetDirty(final);AssetDatabase.SaveAssetIfDirty(final);
            string arrivalPath="Assets/Scenes/Nivel03/N3_Llegada.unity",text=File.ReadAllText(arrivalPath);
            text=Regex.Replace(text,@"(?m)^  objective:.*$","  objective: "+FunicularElevator.ReturnObjective);File.WriteAllText(arrivalPath,text);
            AssetDatabase.Refresh();
            float length=0;for(int i=1;i<route.Length;i++) length+=Vector2.Distance(route[i-1],route[i]);
            File.WriteAllText("Temp/PulidoFinalIII/Aplicado.txt","OK\nSendero: "+length+" unidades (antes 11.2)\nAparición: "+spawn+"\nMirador: "+ending.transform.position);
        }
        finally { if(!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original); }
    }
    static void SetLine(string path,int index,string content)
    {
        var dialogue=AssetDatabase.LoadAssetAtPath<DialogueSequence>(path);dialogue.lines[index].text=content;
        EditorUtility.SetDirty(dialogue);AssetDatabase.SaveAssetIfDirty(dialogue);
    }
}
