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

// Genera las escenas de los capítulos III y IV con el mismo método que CabinInteriorBuilder:
// copia los sistemas de una escena existente (Leo, cámara, HUD, luz) y añade el contenido nuevo.
// Usa formas simples y sprites que ya existen; el arte definitivo se sustituye después.
public static partial class LateChaptersBuilder
{
    const string Source = "Assets/Scenes/Nivel02/N2_CabanaGuardabosques.unity";
    const string Scenes3 = "Assets/Scenes/Nivel03/", Scenes4 = "Assets/Scenes/Nivel04/";
    const string Story3 = "Assets/Narrative/Nivel03/", Story4 = "Assets/Narrative/Nivel04/", ArtDir = "Assets/Art/Nivel03/";
    const string MainMenu = "Assets/Scenes/MainMenu.unity";
    const string Funicular = "N3_Funicular", Reception = "N4_TorreRecepcion", Archive = "N4_TorreArchivo",
        Lab = "N4_TorreLaboratorio", Machines = "N4_TorreMaquinas", Control = "N4_TorreControl", Descent = "N4_Descenso";
    static readonly string[] TowerScenes = { Reception, Archive, Lab, Machines, Control, Descent };

    static Dictionary<string, Sprite> sprites;
    static Sprite white;
    static Material lit, outline;
    static Transform leo, decor;
    static NarrativeDirector director;
    static Camera camera;
    static SurvivalPlayer player;
    static string story = Story4;

    static void Set(UnityEngine.Object o, Action<SerializedObject> edit)
    {
        var s = new SerializedObject(o); edit(s); s.ApplyModifiedPropertiesWithoutUndo();
    }
    static string ScenePath(string name) { return (name == Funicular ? Scenes3 : Scenes4) + name + ".unity"; }

    // ---------- Preparación y registro (compartido por los capítulos III y IV) ----------
    static void Prepare(string[] scenePaths)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Detener Play.");
        if (!File.Exists(Source)) throw new InvalidOperationException("Falta la escena fuente " + Source);
        if (scenePaths.Any(File.Exists))
            throw new InvalidOperationException("Ya existen escenas de este capítulo. No se sobrescriben: bórralas antes de reconstruir.");
        foreach (var dir in new[] { Scenes3, Scenes4, Story3, Story4, ArtDir }) Directory.CreateDirectory(dir);
        AssetDatabase.Refresh();
        LoadAssets();
    }
    static void Register(IEnumerable<string> scenePaths)
    {
        var list = EditorBuildSettings.scenes.ToList();
        foreach (var path in scenePaths) if (!list.Any(s => s.path == path)) list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    // ---------- Recursos ----------
    static void LoadAssets()
    {
        sprites = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/Interior/InteriorReten_Atlas.png")
            .OfType<Sprite>().GroupBy(s => s.name).ToDictionary(g => g.Key, g => g.First());
        foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Art/Nivel02/Interiores" }))
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
            if (sp != null && !sprites.ContainsKey(sp.name)) sprites[sp.name] = sp;
        }
        foreach (var name in new[] { "Arbol", "Roca" })
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Placeholders/" + name + ".png");
            if (sp != null) sprites[name] = sp;
        }
        lit = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");
        outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");
        white = MakeWhite();
    }
    static Sprite MakeWhite()
    {
        string path = ArtDir + "Blanco.png";
        if (!File.Exists(path))
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color32[16];
            for (int i = 0; i < 16; i++) pixels[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(pixels); tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 4;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // ---------- Escena base (copia de los sistemas existentes) ----------
    static Scene Systems(float width, float height, Vector2 start, float ambient, Color ambientColor)
    {
        var old = EditorSceneManager.OpenScene(Source);
        var sourceLeo = UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;
        var target = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var roots = new[]
        {
            sourceLeo.root.gameObject, Camera.main.gameObject,
            UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>().gameObject,
            UnityEngine.Object.FindAnyObjectByType<BatteryUI>().gameObject, GameObject.Find("Global Light 2D")
        };
        foreach (var o in roots)
        {
            var copy = UnityEngine.Object.Instantiate(o); copy.name = o.name;
            SceneManager.MoveGameObjectToScene(copy, target);
        }
        EditorSceneManager.CloseScene(old, true);
        SceneManager.SetActiveScene(target);
        leo = UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;
        player = leo.GetComponent<SurvivalPlayer>();
        director = UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        camera = Camera.main;
        leo.position = start; leo.GetComponent<Rigidbody2D>().position = start;
        camera.transform.position = new Vector3(start.x, start.y, -10);
        camera.GetComponent<SmoothCameraFollow>().Configure(leo);
        var pixel = camera.GetComponent<PixelPerfectCamera>(); pixel.assetsPPU = 32; pixel.refResolutionX = 320; pixel.refResolutionY = 180;
        Set(camera.GetComponent<ForestCameraBounds>(), s => s.FindProperty("decoratedBounds").rectValue =
            new Rect(-width / 2 - .8f, -height / 2 - 1, width + 1.6f, height + 2.6f));
        Set(leo.GetComponentInChildren<FlashlightController>(), s => s.FindProperty("worldCamera").objectReferenceValue = camera);
        Set(player, s => { s.FindProperty("forestCheckpoint").boolValue = true; s.FindProperty("safeCheckpoint").vector2Value = start; });
        Set(leo.root.GetComponentInChildren<SurvivalHUD>(), s => s.FindProperty("player").objectReferenceValue = player);
        var battery = UnityEngine.Object.FindAnyObjectByType<BatteryUI>();
        Set(battery, s =>
        {
            s.FindProperty("battery").objectReferenceValue = leo.GetComponentInChildren<FlashlightBattery>();
            s.FindProperty("flashlight").objectReferenceValue = leo.GetComponentInChildren<FlashlightController>();
        });
        Set(director, s =>
        {
            s.FindProperty("movement").objectReferenceValue = leo.GetComponent<LeoMovement>();
            s.FindProperty("allowInteriorEvents").boolValue = false;
            s.FindProperty("allowGeneratorEvents").boolValue = false;
        });
        Set(director.GetComponent<PlayerInteraction>(), s => { s.FindProperty("leo").objectReferenceValue = leo; s.FindProperty("targets").arraySize = 0; });
        var global = GameObject.Find("Global Light 2D").GetComponent<Light2D>();
        global.intensity = ambient; global.color = ambientColor;
        decor = new GameObject("Contenido del capítulo").transform;
        return target;
    }
    static Light2D GlobalLight() { return GameObject.Find("Global Light 2D").GetComponent<Light2D>(); }

    // ---------- Primitivas ----------
    static SpriteRenderer Block(string name, Vector2 p, Vector2 size, Color color, int order, bool solid = false)
    {
        var o = new GameObject(name, typeof(SpriteRenderer));
        o.transform.SetParent(decor, false); o.transform.position = p; o.transform.localScale = new Vector3(size.x, size.y, 1);
        var r = o.GetComponent<SpriteRenderer>();
        r.sprite = white; r.color = color; r.sharedMaterial = lit; r.sortingOrder = order;
        if (solid) o.AddComponent<BoxCollider2D>();
        return r;
    }
    static SpriteRenderer Prop(string name, string key, Vector2 p, float width, float depth = 0, Color? tint = null)
    {
        Sprite sprite;
        if (!sprites.TryGetValue(key, out sprite))
            return Block(name, p + new Vector2(0, width * .35f), new Vector2(width, width * .7f), tint ?? new Color(.3f, .32f, .36f), Mathf.RoundToInt(-p.y * 32), depth > 0);
        float scale = width / (sprite.rect.width / sprite.pixelsPerUnit);
        var o = new GameObject(name, typeof(SpriteRenderer), typeof(YSort));
        o.transform.SetParent(decor, false); o.transform.position = p; o.transform.localScale = new Vector3(scale, scale, 1);
        var r = o.GetComponent<SpriteRenderer>();
        r.sprite = sprite; r.sharedMaterial = lit; r.sortingOrder = Mathf.RoundToInt(-p.y * 32);
        if (tint.HasValue) r.color = tint.Value;
        if (depth > 0)
        {
            var c = o.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0, depth * .5f / scale); c.size = new Vector2(width * .82f / scale, depth / scale);
        }
        return r;
    }
    static void Boundary(string name, Vector2 p, Vector2 size)
    {
        var o = new GameObject(name, typeof(BoxCollider2D));
        o.transform.SetParent(decor, false); o.transform.position = p; o.GetComponent<BoxCollider2D>().size = size;
    }
    static Light2D Lamp(string name, Vector2 p, float strength, float radius, Color color)
    {
        var o = new GameObject(name, typeof(Light2D));
        o.transform.SetParent(decor, false); o.transform.position = p;
        var l = o.GetComponent<Light2D>();
        l.lightType = Light2D.LightType.Point; l.color = color; l.intensity = strength;
        l.pointLightOuterRadius = radius; l.pointLightInnerRadius = .12f;
        return l;
    }
    static Light2D Cold(Vector2 p, float strength = .8f, float radius = 3.6f) { return Lamp("Luz fría", p, strength, radius, new Color(.68f, .84f, 1f)); }
    static void Shell(float w, float h, Color floor, Color wall)
    {
        Block("Suelo", Vector2.zero, new Vector2(w + 1, h + 1.2f), floor, -2000);
        WallBlock("Pared norte", new Vector2(0, h / 2 - .1f), new Vector2(w + 1, 1.2f), wall);
        WallBlock("Pared sur", new Vector2(0, -h / 2 - .4f), new Vector2(w + 1, .75f), wall);
        WallBlock("Pared oeste", new Vector2(-w / 2 - .22f, 0), new Vector2(.5f, h + 1.8f), wall);
        WallBlock("Pared este", new Vector2(w / 2 + .22f, 0), new Vector2(.5f, h + 1.8f), wall);
        Boundary("Colisión norte", new Vector2(0, h / 2), new Vector2(w, .25f));
        Boundary("Colisión sur", new Vector2(0, -h / 2), new Vector2(w, .25f));
        Boundary("Colisión oeste", new Vector2(-w / 2, 0), new Vector2(.25f, h));
        Boundary("Colisión este", new Vector2(w / 2, 0), new Vector2(.25f, h));
    }
    static void WallBlock(string name, Vector2 p, Vector2 size, Color color) { Block(name, p, size, color, -500); }

    // ---------- Interacción ----------
    static void Arrival(string id, Vector2 p)
    {
        var o = new GameObject("Aparicion_" + id, typeof(RetenArrival));
        o.transform.SetParent(decor, false); o.transform.position = p;
        Set(o.GetComponent<RetenArrival>(), s =>
        {
            s.FindProperty("spawnId").stringValue = id;
            s.FindProperty("leo").objectReferenceValue = leo;
            s.FindProperty("worldCamera").objectReferenceValue = camera;
            s.FindProperty("battery").objectReferenceValue = leo.GetComponentInChildren<FlashlightBattery>();
            s.FindProperty("flashlight").objectReferenceValue = leo.GetComponentInChildren<FlashlightController>();
        });
    }
    static void Target(WorldInteraction target, SpriteRenderer art)
    {
        var o = art.gameObject.AddComponent<InteractionOutline>();
        Set(o, s =>
        {
            s.FindProperty("artwork").objectReferenceValue = art;
            s.FindProperty("target").objectReferenceValue = target;
            s.FindProperty("leo").objectReferenceValue = leo;
            s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("outlineMaterial").objectReferenceValue = outline;
        });
        Set(director.GetComponent<PlayerInteraction>(), s =>
        {
            var a = s.FindProperty("targets"); int n = a.arraySize; a.arraySize++;
            a.GetArrayElementAtIndex(n).objectReferenceValue = target;
        });
    }
    static void Document(string id, string title, string body, SpriteRenderer art, Vector2? point = null)
    {
        var d = ScriptableObject.CreateInstance<DocumentDefinition>();
        d.title = title; d.body = body;
        AssetDatabase.CreateAsset(d, story + id + ".asset");
        var o = new GameObject("Examinar — " + title, typeof(ForestDocument));
        o.transform.SetParent(decor, false);
        o.transform.position = point ?? ((Vector2)art.transform.position + Vector2.down * .5f);
        Set(o.GetComponent<ForestDocument>(), s => { s.FindProperty("document").objectReferenceValue = d; s.FindProperty("range").floatValue = 1.15f; });
        Target(o.GetComponent<ForestDocument>(), art);
    }
    static DialogueSequence Dialogue(string id, params string[] lines)
    {
        var d = ScriptableObject.CreateInstance<DialogueSequence>();
        d.lines = lines.Select(l =>
        {
            int i = l.IndexOf('|'); string speaker = l.Substring(0, i);
            string cue = speaker == "RADIO" ? "radio_static" : speaker == "HERALDO" ? "heraldo_voice" : "";
            return new DialogueLine { speaker = speaker, text = l.Substring(i + 1), soundCue = cue };
        }).ToArray();
        AssetDatabase.CreateAsset(d, story + id + ".asset");
        return d;
    }
    static void Pickup(string id, SupplyKind kind, Vector2 p)
    {
        string path = kind == SupplyKind.Battery ? "Assets/Art/Nivel01/Survival/Bateria.png" : "Assets/Art/Nivel01/Survival/BotiquinRojo.png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) return;
        sprites[id] = sprite;
        var r = Prop("Suministro — " + id, id, p, .35f);
        var pickup = r.gameObject.AddComponent<SupplyPickup>();
        Set(pickup, s =>
        {
            s.FindProperty("uniqueId").stringValue = id;
            s.FindProperty("kind").intValue = (int)kind;
            s.FindProperty("artwork").objectReferenceValue = r;
        });
        Target(pickup, r);
    }
    static void Save(Scene scene, string name) { EditorSceneManager.SaveScene(scene, ScenePath(name)); }

    static void FillArray(SerializedProperty array, List<UnityEngine.Object> items)
    {
        array.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }
}
