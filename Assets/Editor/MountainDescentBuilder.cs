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
using UnityEngine.UI;

// Additive authoring only. Existing chapter scenes are never rebuilt or deleted.
public static partial class LateChaptersBuilder
{
    const string DescentArt = "Assets/Art/Nivel03/Descenso/";
    const string DescentStory = "Assets/Narrative/Nivel03/Descenso/";
    static readonly string[] DescentScenes = { "N3_Ascensor", "N3_Cuevas", "N3_SalidaMontana" };

    [MenuItem("Frecuencia Cero/Capítulo III/Añadir descenso y cuevas (solo si no existen)")]
    public static void BuildMountainDescent()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Detén Play y guarda tus cambios de escena antes de construir.");
        string original = SceneManager.GetActiveScene().path;
        var paths = DescentScenes.Select(n => Scenes3 + n + ".unity").ToArray();
        foreach (string name in new[] { "Ascensor", "Cuevas", "SalidaMontana" })
            if (!File.Exists(DescentArt + name + ".png")) throw new InvalidOperationException("Falta arte definitivo: " + name);
        if (Directory.Exists(DescentStory) && Directory.GetFiles(DescentStory,"*.asset").Length > 0)
            throw new InvalidOperationException("Ya existe narrativa del descenso. No se sobrescribe.");
        try
        {
            Prepare(paths);
            Directory.CreateDirectory(DescentStory); AssetDatabase.Refresh(); story = DescentStory;
            ImportDescentArt("Ascensor",128); ImportDescentArt("Cuevas",64); ImportDescentArt("SalidaMontana",128);
            BuildElevator(); BuildCaves(); BuildMountainExit();
            var entry = Dialogue("EntradaAscensor", "LEO|El ascensor todavía tiene corriente. Los cables suben hacia la torre.");
            Register(paths);
            PatchArrivalElevator(entry);
            AssetDatabase.Refresh();
        }
        finally { if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original); }
    }
    static void ImportDescentArt(string name,float ppu)
    {
        string path = DescentArt + name + ".png";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed; importer.maxTextureSize = 4096; importer.SaveAndReimport();
    }
    static Scene DescentBase(string image,Vector2 spawn,float ambient,bool wideView,out SpriteRenderer background)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(DescentArt + image + ".png");
        float w = sprite.bounds.size.x, h = sprite.bounds.size.y;
        var scene = Systems(w,h,spawn,ambient,new Color(.72f,.8f,.92f));
        var obj = new GameObject(image,typeof(SpriteRenderer)); obj.transform.SetParent(decor,false);
        background = obj.GetComponent<SpriteRenderer>(); background.sprite = sprite; background.sharedMaterial = lit; background.sortingOrder = -2000;
        var pixel = camera.GetComponent<PixelPerfectCamera>(); pixel.refResolutionX = wideView ? 384 : 240; pixel.refResolutionY = wideView ? 216 : 135;
        Set(camera.GetComponent<ForestCameraBounds>(),s => s.FindProperty("decoratedBounds").rectValue = new Rect(-w/2,-h/2,w,h));
        if (wideView) camera.transform.position = new Vector3(0,0,-10);
        return scene;
    }
    static AudioClip DescentClip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Ascensor/" + name + ".wav");
    static AudioClip StaticClip() => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Procesados/Radio/Interferencia_01.wav");
    static void BuildElevator()
    {
        Vector2 spawn = new Vector2(0,-2.8f);
        var scene = DescentBase("Ascensor",spawn,.36f,true,out var background);
        Arrival("ascensor_entrada",spawn);
        var lamp = Lamp("Lámpara del ascensor",new Vector2(0,.7f),.65f,5,new Color(1,.83f,.57f));
        var host = new GameObject("Ascenso, falla y caída",typeof(MountainElevatorRide));
        host.transform.SetParent(decor,false);
        var ui = new GameObject("Subtítulos del ascensor",typeof(Canvas),typeof(CanvasScaler)); ui.transform.SetParent(host.transform,false);
        ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay; ui.GetComponent<Canvas>().sortingOrder = 30000;
        var scaler = ui.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920,1080);
        var caption = new GameObject("Subtítulo",typeof(RectTransform),typeof(Text)); caption.transform.SetParent(ui.transform,false);
        var rect = caption.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f,0); rect.anchoredPosition = new Vector2(0,115); rect.sizeDelta = new Vector2(1600,90);
        var text = caption.GetComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize = 31; text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
        Set(host.GetComponent<MountainElevatorRide>(),s =>
        {
            s.FindProperty("leo").objectReferenceValue = player; s.FindProperty("worldCamera").objectReferenceValue = camera;
            s.FindProperty("backdrop").objectReferenceValue = background.transform; s.FindProperty("cabinLamp").objectReferenceValue = lamp;
            s.FindProperty("subtitle").objectReferenceValue = text;
            s.FindProperty("mechanism").objectReferenceValue = DescentClip("MecanismoAscensor");
            s.FindProperty("failure").objectReferenceValue = DescentClip("FallaMetalica");
            s.FindProperty("impact").objectReferenceValue = DescentClip("ImpactoAscensor");
            s.FindProperty("interference").objectReferenceValue = StaticClip();
        });
        // No footstep material is faked for metal; only the cinematic machinery is played here.
        var steps = leo.GetComponent<LeoFootstepAudio>(); if (steps != null) UnityEngine.Object.DestroyImmediate(steps);
        EditorSceneManager.SaveScene(scene,Scenes3 + DescentScenes[0] + ".unity");
    }
    static Vector2 CavePoint(float u,float v)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(DescentArt + "Cuevas.png");
        return new Vector2((u-.5f)*sprite.bounds.size.x,(.5f-v)*sprite.bounds.size.y);
    }
    static void BuildCaves()
    {
        Vector2 start = CavePoint(.205f,.84f);
        var scene = DescentBase("Cuevas",start,.22f,false,out var background);
        var route = new[] { CavePoint(.18f,.84f), CavePoint(.36f,.86f), CavePoint(.55f,.83f), CavePoint(.72f,.79f), CavePoint(.85f,.78f), CavePoint(.955f,.745f) };
        CaveCorridor(route,.62f);
        Arrival("cueva_accidente",start); Arrival("cueva_salida",route[route.Length-1] + Vector2.left*.7f);
        ConfigureCaveSteps(route);
        DescentSupply("cueva_bateria_accidente",SupplyKind.Battery,start+new Vector2(.8f,.13f));
        DescentSupply("cueva_botella_soportes",SupplyKind.Bottle,CavePoint(.39f,.84f));
        DescentSupply("cueva_botiquin_panel",SupplyKind.Medkit,CavePoint(.65f,.79f));
        DescentSupply("cueva_bateria_galeria",SupplyKind.Battery,CavePoint(.75f,.775f));
        var guide = new GameObject("Exploración de las galerías",typeof(CaveJourney)); guide.transform.SetParent(decor,false);
        var arrival = Dialogue("DespertarCuevas","LEO|Sigo aquí... El ascensor no volverá a moverse.","LEO|Esos cables siguen hacia el interior de la montaña. Necesito encontrar una salida.");
        Set(guide.GetComponent<CaveJourney>(),s =>
        {
            s.FindProperty("leo").objectReferenceValue = player; s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("arrival").objectReferenceValue = arrival; s.FindProperty("shadowMaterial").objectReferenceValue = lit;
            s.FindProperty("interference").objectReferenceValue = StaticClip();
            var points = s.FindProperty("shadowPoints"); points.arraySize = 2;
            points.GetArrayElementAtIndex(0).vector2Value = CavePoint(.53f,.83f);
            points.GetArrayElementAtIndex(1).vector2Value = CavePoint(.87f,.78f);
        });
        var panel = Place<FunicularHint>("Caja de distribución antigua",CavePoint(.43f,.815f));
        Set(panel,s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("label").stringValue = "Examinar los cables";
            s.FindProperty("message").stringValue = "Las conducciones ascienden por la roca. La instalación de la torre también continúa bajo la montaña.";
        }); Register(panel);
        DescentDoor("Salir a la ladera",route[route.Length-1] + Vector2.up*.08f,"N3_SalidaMontana","montana_salida");
        EditorSceneManager.SaveScene(scene,Scenes3 + DescentScenes[1] + ".unity");
    }
    static void CaveCorridor(Vector2[] route,float halfWidth)
    {
        foreach (int side in new[] {-1,1})
        {
            var obj = new GameObject(side < 0 ? "Borde rocoso sur" : "Borde rocoso norte",typeof(EdgeCollider2D)); obj.transform.SetParent(decor,false);
            obj.GetComponent<EdgeCollider2D>().points = route.Select(p => p + Vector2.up * halfWidth * side).ToArray();
        }
        Boundary("Rocas junto al ascensor",route[0] + Vector2.left*.15f,new Vector2(.25f,halfWidth*2.5f));
        Boundary("Borde de la salida",route[route.Length-1] + Vector2.right*.3f,new Vector2(.25f,halfWidth*2.5f));
    }
    static void ConfigureCaveSteps(Vector2[] route)
    {
        var map = decor.gameObject.AddComponent<FootstepSurfaceMap>();
        Set(map,s => { s.FindProperty("terrain").intValue = (int)FootstepSurfaceMap.Terrain.ExteriorReten; var a=s.FindProperty("serviceTrail"); a.arraySize=route.Length; for(int i=0;i<route.Length;i++) a.GetArrayElementAtIndex(i).vector2Value=route[i]; });
        var steps = leo.GetComponent<LeoFootstepAudio>(); if (steps == null) steps = leo.gameObject.AddComponent<LeoFootstepAudio>();
        var palette = AssetDatabase.FindAssets("t:GameSoundPalette").Select(AssetDatabase.GUIDToAssetPath).Select(p=>AssetDatabase.LoadAssetAtPath<GameSoundPalette>(p)).FirstOrDefault();
        Set(steps,s => { s.FindProperty("sounds").objectReferenceValue = palette; s.FindProperty("surfaceMap").objectReferenceValue = map; });
    }
    static void DescentSupply(string id,SupplyKind kind,Vector2 point)
    {
        string path = kind == SupplyKind.Battery ? "Assets/Art/Nivel01/Survival/Bateria.png" : kind == SupplyKind.Medkit ? "Assets/Art/Nivel01/Survival/BotiquinRojo.png" : "Assets/Art/Nivel01/VisualPolish/BotellaRecogible.png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) throw new InvalidOperationException("Falta el suministro existente " + path);
        sprites[id] = sprite; var art = Prop("Suministro — " + id,id,point,kind == SupplyKind.Bottle ? .23f : .35f);
        var pickup = art.gameObject.AddComponent<SupplyPickup>();
        Set(pickup,s=> { s.FindProperty("uniqueId").stringValue=id; s.FindProperty("kind").intValue=(int)kind; s.FindProperty("artwork").objectReferenceValue=art; });
        Target(pickup,art); Set(art.GetComponent<InteractionOutline>(),s=>s.FindProperty("yellowPickupOutline").boolValue=true);
    }
    static void DescentDoor(string label,Vector2 point,string scene,string spawn)
    {
        var door = Place<FunicularConnector>(label,point);
        Set(door,s=> { s.FindProperty("leo").objectReferenceValue=player; s.FindProperty("targetScene").stringValue=Scenes3+scene+".unity"; s.FindProperty("targetSpawn").stringValue=spawn; s.FindProperty("destination").stringValue=label; }); Register(door);
    }
    static void BuildMountainExit()
    {
        Vector2 start = new Vector2(-4.8f,-2.65f);
        var scene = DescentBase("SalidaMontana",start,.65f,true,out var background);
        var route = new[] { new Vector2(-5.6f,-2.7f),new Vector2(5.6f,-2.7f) }; CaveCorridor(route,.6f); ConfigureCaveSteps(route);
        Arrival("montana_salida",start);
        DescentDoor("Volver a las cuevas",start + new Vector2(-.35f,.13f),"N3_Cuevas","cueva_salida");
        var ending = Place<MountainChapterEnding>("Mirador hacia la torre",new Vector2(3.7f,-2.5f));
        var lines = Dialogue("FinalCapituloIII","LEO|La torre... Está al otro lado de la ladera.","LEO|Los mismos cables llegan hasta sus instalaciones. Todo este recorrido estaba conectado.","LEO|Si quiero entender Frecuencia Cero, tengo que seguir hacia allí.");
        Set(ending,s=> { s.FindProperty("leo").objectReferenceValue=player; s.FindProperty("dialogue").objectReferenceValue=lines; }); Register(ending);
        EditorSceneManager.SaveScene(scene,Scenes3 + DescentScenes[2] + ".unity");
    }
    static void PatchArrivalElevator(DialogueSequence entry)
    {
        string path = Scenes3 + "N3_Llegada.unity", text = File.ReadAllText(path);
        string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(entry)); int found=0;
        text = Regex.Replace(text,@"(?m)^--- !u!114 &\d+\r?\n(?:(?!^---).)*",m=>
        {
            if (!m.Value.Contains("FrecuenciaCero.FunicularElevator")) return m.Value;
            found++;
            string scriptGuid = AssetDatabase.AssetPathToGUID("Assets/Scripts/Chapters/FunicularElevator.cs");
            string value = Regex.Replace(m.Value,@"(?m)^  m_Script:.*$","  m_Script: {fileID: 11500000, guid: " + scriptGuid + ", type: 3}");
            value = Regex.Replace(value,@"(?m)^  nextScene:.*$","  nextScene: " + Scenes3 + "N3_Ascensor.unity");
            value = Regex.Replace(value,@"(?m)^  nextSpawn:.*$","  nextSpawn: ascensor_entrada");
            return Regex.Replace(value,@"(?m)^  dialogue:.*$","  dialogue: {fileID: 11400000, guid: " + guid + ", type: 2}");
        },RegexOptions.Singleline);
        if (found != 1) throw new InvalidOperationException("No se encontró un único ascensor en N3_Llegada.");
        File.WriteAllText(path,text);
    }
}
