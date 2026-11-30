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

// Capítulo III — Descenso en funicular, con los fondos de Assets/Art/Nivel03/Fondos.
// Cuatro escenas: estación (N3_Funicular) → vagón A → vagón B → llegada.
// Las posiciones están en píxeles de cada fondo (1024 px de ancho, origen arriba a la izquierda).
public static partial class LateChaptersBuilder
{
    const string Backgrounds = "Assets/Art/Nivel03/Fondos/";
    const string CarA = "N3_VagonA", CarB = "N3_VagonB", Arrival3 = "N3_Llegada";
    const float BgPpu = 128f;
    static Dictionary<string, Sprite> backdrops;
    static Material unlitMaterial;
    static float backdropHeightPx;
    static DialogueSequence sharedOutro;

    static string Scene3Path(string name) { return Scenes3 + name + ".unity"; }
    static Vector2 Px(float x, float y) { return new Vector2((x - 512f) / BgPpu, (backdropHeightPx * .5f - y) / BgPpu); }

    [MenuItem("Frecuencia Cero/Capítulo III/Construir escenas")]
    public static void BuildChapter3() { RunChapter3(); }

    [MenuItem("Frecuencia Cero/Capítulo III/Reconstruir (borra las escenas actuales de N3)")]
    public static void RebuildChapter3()
    {
        if (!EditorUtility.DisplayDialog("Frecuencia Cero",
            "Se borrarán las carpetas Assets/Scenes/Nivel03 y Assets/Narrative/Nivel03 y se volverá a construir el capítulo III con los fondos nuevos.\n\n¿Continuar?",
            "Reconstruir", "Cancelar")) return;
        DeleteChapter3();
        RunChapter3();
    }

    public static void DeleteChapter3()
    {
        AssetDatabase.DeleteAsset("Assets/Scenes/Nivel03");
        AssetDatabase.DeleteAsset("Assets/Narrative/Nivel03");
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Where(s => File.Exists(s.path)).ToArray();
        AssetDatabase.Refresh();
    }

    static void RunChapter3()
    {
        var paths = new[] { Scene3Path(Funicular), Scene3Path(CarA), Scene3Path(CarB), Scene3Path(Arrival3) };
        Prepare(paths);
        unlitMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat") ?? lit;
        ConfigureBackdrops();
        story = Story3;
        BuildStation(); BuildCarA(); BuildCarB(); BuildArrival();
        Register(paths);
        Debug.Log("Capítulo III construido: 4 escenas (estación, vagón A, vagón B, llegada) añadidas a Build Settings.");
    }

    static void ConfigureBackdrops()
    {
        backdrops = new Dictionary<string, Sprite>();
        foreach (var name in new[] { "Fondo_Estacion", "Fondo_VagonA", "Fondo_VagonB", "Fondo_Llegada" })
        {
            string path = Backgrounds + name + ".png";
            if (!File.Exists(path)) throw new InvalidOperationException("Falta el fondo " + path + " (copia la carpeta Assets del paquete).");
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = BgPpu;
            importer.spritePivot = new Vector2(.5f, .5f);
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
            backdrops[name] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }

    // Crea la escena con el fondo, los límites de la franja caminable (en píxeles: x0, y0, x1, y1) y la cámara ajustada.
    static Scene BeginScene(string backdrop, Vector2 spawnPx, Vector4 bandPx)
    {
        var sprite = backdrops[backdrop];
        backdropHeightPx = sprite.rect.height;
        float height = backdropHeightPx / BgPpu;
        var scene = Systems(8f, height, Px(spawnPx.x, spawnPx.y), .62f, new Color(.72f, .8f, .95f));
        var pixel = camera.GetComponent<PixelPerfectCamera>(); pixel.refResolutionX = 240; pixel.refResolutionY = 135;
        Set(camera.GetComponent<ForestCameraBounds>(), s => s.FindProperty("decoratedBounds").rectValue = new Rect(-4f, -height / 2f, 8f, height));
        var o = new GameObject("Fondo", typeof(SpriteRenderer));
        o.transform.SetParent(decor, false);
        var r = o.GetComponent<SpriteRenderer>(); r.sprite = sprite; r.sharedMaterial = unlitMaterial; r.sortingOrder = -2000;
        Vector2 topLeft = Px(bandPx.x, bandPx.y), bottomRight = Px(bandPx.z, bandPx.w);
        float left = topLeft.x, right = bottomRight.x, top = topLeft.y, bottom = bottomRight.y;
        float midX = (left + right) / 2f, midY = (top + bottom) / 2f, width = right - left, band = top - bottom;
        Boundary("Límite norte", new Vector2(midX, top + .125f), new Vector2(width + .5f, .25f));
        Boundary("Límite sur", new Vector2(midX, bottom - .125f), new Vector2(width + .5f, .25f));
        Boundary("Límite oeste", new Vector2(left - .125f, midY), new Vector2(.25f, band + .5f));
        Boundary("Límite este", new Vector2(right + .125f, midY), new Vector2(.25f, band + .5f));
        return scene;
    }

    static T Place<T>(string name, Vector2 at) where T : Component
    {
        var o = new GameObject(name, typeof(T));
        o.transform.SetParent(decor, false); o.transform.position = at;
        return o.GetComponent<T>();
    }

    // Registra una interacción sin contorno (el arte forma parte del fondo).
    static void Register(WorldInteraction target)
    {
        Set(director.GetComponent<PlayerInteraction>(), s =>
        {
            var a = s.FindProperty("targets"); int n = a.arraySize; a.arraySize++;
            a.GetArrayElementAtIndex(n).objectReferenceValue = target;
        });
    }

    static FunicularConnector Connector(string label, Vector2 at, string targetScene, string spawn, int lockKind = 0)
    {
        var c = Place<FunicularConnector>("Paso — " + label, at);
        Set(c, s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("targetScene").stringValue = Scene3Path(targetScene);
            s.FindProperty("targetSpawn").stringValue = spawn;
            s.FindProperty("destination").stringValue = label;
            s.FindProperty("lockKind").enumValueIndex = lockKind;
        });
        Register(c);
        return c;
    }

    static FunicularBrakeStation Brake(int index, Vector2 at, SpriteRenderer art)
    {
        var station = Place<FunicularBrakeStation>("Reparar — freno " + (index + 1), at);
        Set(station, s => { s.FindProperty("index").intValue = index; s.FindProperty("leo").objectReferenceValue = player; s.FindProperty("artwork").objectReferenceValue = art; });
        Register(station);
        return station;
    }

    static void CarController(List<FunicularBrakeStation> stations, Vector2[] windowsPx, DialogueSequence intro, DialogueSequence outro)
    {
        var spawns = new List<UnityEngine.Object>();
        foreach (var w in windowsPx)
        {
            var t = new GameObject("Ventana: aparición de siluetas").transform; t.SetParent(decor, false); t.position = Px(w.x, w.y); spawns.Add(t);
        }
        var alarm = Lamp("Alarma del vagón", Px(512, 300), .6f, 6f, new Color(1f, .2f, .15f));
        var ctrl = new GameObject("Control del vagón", typeof(FunicularController));
        ctrl.transform.SetParent(decor, false);
        Set(ctrl.GetComponent<FunicularController>(), s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("director").objectReferenceValue = director;
            FillArray(s.FindProperty("stations"), stations.Cast<UnityEngine.Object>().ToList());
            FillArray(s.FindProperty("spawnPoints"), spawns);
            s.FindProperty("alarmLight").objectReferenceValue = alarm;
            s.FindProperty("silhouetteMaterial").objectReferenceValue = lit;
            s.FindProperty("intro").objectReferenceValue = intro;
            s.FindProperty("outro").objectReferenceValue = outro;
            s.FindProperty("nextScene").stringValue = Scene3Path(Arrival3);
            s.FindProperty("nextSpawn").stringValue = "llegada_inicio";
        });
    }

    static void IntroOnce(string key, string objective, DialogueSequence dialogue)
    {
        var intro = Place<FunicularSceneIntro>("Diálogo de escena", Vector2.zero);
        Set(intro, s =>
        {
            s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("dialogue").objectReferenceValue = dialogue;
            s.FindProperty("key").stringValue = key;
            s.FindProperty("objective").stringValue = objective;
        });
    }

    // ---------- 1. Estación de salida ----------
    static void BuildStation()
    {
        var scene = BeginScene("Fondo_Estacion", new Vector2(340, 450), new Vector4(270, 400, 1000, 495));
        Arrival("funicular_entrada", Px(340, 450));
        Arrival("estacion_regreso", Px(900, 450));
        var terminalDialogue = Dialogue("Estacion_Terminal",
            "LEO|El terminal aún tiene presión. «FUNICULAR N.º 3 — DESCENSO A INSTALACIÓN 7».",
            "LEO|Última revisión de frenos: sin registro.",
            "LEO|No hay otro camino hacia la torre. Arranco el circuito.");
        var terminal = Place<FunicularTerminal>("Usar — terminal del funicular", Px(456, 412));
        Set(terminal, s => { s.FindProperty("leo").objectReferenceValue = player; s.FindProperty("dialogue").objectReferenceValue = terminalDialogue; });
        Register(terminal);
        Connector("Subir al vagón", Px(924, 412), CarA, "vagon_a_entrada", 1);
        IntroOnce("estacion", "Activar el terminal del funicular", Dialogue("Estacion_Intro",
            "LEO|Una estación excavada en la roca. El vagón sigue en el andén... como si esperara a alguien.",
            "LEO|Hay luz en el terminal. Alguien, o algo, lo mantiene encendido."));
        Pickup("funicular_estacion_bateria_01", SupplyKind.Battery, Px(620, 470));
        Lamp("Luz del terminal", Px(456, 330), .5f, 2.2f, new Color(.6f, .9f, 1f));
        Save3(scene, Funicular);
    }

    // ---------- 2. Vagón A (primer freno) ----------
    static void BuildCarA()
    {
        var scene = BeginScene("Fondo_VagonA", new Vector2(190, 490), new Vector4(60, 440, 1010, 528));
        Arrival("vagon_a_entrada", Px(190, 490));
        Arrival("vagon_a_regreso", Px(930, 490));
        Connector("Volver a la estación", Px(100, 450), Funicular, "estacion_regreso");
        Connector("Pasar al vagón siguiente", Px(975, 450), CarB, "vagon_b_entrada");
        // Panel de freno 1: el hueco de la pared; un indicador luminoso hace de contorno
        var lamp = Block("Indicador del freno 1", Px(527, 365), new Vector2(.22f, .22f), new Color(1f, .62f, .25f), 100);
        Lamp("Luz del freno 1", Px(527, 365), .6f, 2.4f, new Color(1f, .6f, .3f));
        var stations = new List<FunicularBrakeStation> { Brake(0, Px(527, 452), lamp) };
        Pickup("funicular_a_bateria_01", SupplyKind.Battery, Px(800, 500));
        var intro = Dialogue("Funicular_Inicio",
            "LEO|Se mueve. Ya no hay vuelta atrás.",
            "RADIO|Krrrr... Leo... los frenos... krrr...",
            "LEO|Tres paneles de freno. Si no los reparo, esto no se detiene hasta el fondo.",
            "LEO|Y las ventanas... algo se mueve al otro lado del cristal.");
        var outro = sharedOutro = Dialogue("Funicular_Final",
            "LEO|Se detiene. Por fin.",
            "LEO|Las sombras se han desvanecido con la última sacudida. Eso no ha sido suerte.");
        CarController(stations, new[] { new Vector2(288, 262), new Vector2(753, 262) }, intro, outro);
        Save3(scene, CarA);
    }

    // ---------- 3. Vagón B (frenos 2 y 3) ----------
    static void BuildCarB()
    {
        var scene = BeginScene("Fondo_VagonB", new Vector2(90, 495), new Vector4(40, 440, 1000, 535));
        Arrival("vagon_b_entrada", Px(90, 495));
        Connector("Volver al vagón anterior", Px(55, 445), CarA, "vagon_a_regreso");
        var cabinet2 = Prop("Panel de freno 2", "Armario_Oxido", Px(720, 470), .62f, 0, new Color(1f, .62f, .25f));
        var cabinet3 = Prop("Panel de freno 3", "Armario_Oxido", Px(170, 470), .62f, 0, new Color(1f, .62f, .25f));
        Lamp("Lámpara del freno 2", Px(720, 400), .5f, 2.2f, new Color(1f, .7f, .4f));
        Lamp("Lámpara del freno 3", Px(170, 400), .5f, 2.2f, new Color(1f, .7f, .4f));
        var stations = new List<FunicularBrakeStation> { Brake(1, Px(720, 448), cabinet2), Brake(2, Px(170, 448), cabinet3) };
        var hint = Place<FunicularHint>("Examinar — puerta de la cabina", Px(900, 452));
        Set(hint, s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("label").stringValue = "Puerta de la cabina";
            s.FindProperty("message").stringValue = "Está soldada. El frente del vagón no es el camino.";
        });
        Register(hint);
        Pickup("funicular_b_botiquin_01", SupplyKind.Medkit, Px(560, 505));
        var outro = sharedOutro;
        CarController(stations, new[] { new Vector2(270, 257), new Vector2(635, 257) }, null, outro);
        Save3(scene, CarB);
    }

    // ---------- 4. Estación de llegada ----------
    static void BuildArrival()
    {
        var scene = BeginScene("Fondo_Llegada", new Vector2(200, 520), new Vector4(140, 470, 1000, 545));
        Arrival("llegada_inicio", Px(200, 520));
        Lamp("Farol de la estación", Px(725, 275), 1.0f, 3.2f, new Color(1f, .86f, .55f));
        Pickup("funicular_llegada_bateria_01", SupplyKind.Battery, Px(400, 520));
        var rideDialogue = Dialogue("Llegada_Ascensor",
            "LEO|El ascensor sube. La instalación está justo encima.",
            "LEO|Sea lo que sea lo que me espera arriba, ya no puedo volver por donde vine.");
        var elevator = Place<FunicularElevator>("Usar — ascensor de la torre", Px(940, 478));
        Set(elevator, s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("dialogue").objectReferenceValue = rideDialogue;
            s.FindProperty("nextScene").stringValue = ScenePath(Reception);
            s.FindProperty("nextSpawn").stringValue = "torre_entrada";
        });
        Register(elevator);
        IntroOnce("llegada", "Subir en el ascensor de la torre", Dialogue("Llegada_Intro",
            "LEO|El túnel termina en una estación pequeña. Hay un farol encendido... alguien lo mantiene.",
            "LEO|Ese ascensor debe subir a la torre."));
        Save3(scene, Arrival3);
    }

    static void Save3(Scene scene, string name) { EditorSceneManager.SaveScene(scene, Scene3Path(name)); }
}
