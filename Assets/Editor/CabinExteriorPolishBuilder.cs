using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Explicit, scoped patch of the existing exterior. Never rebuilds the chapter or its interior.
public static class CabinExteriorPolishBuilder
{
    const string ScenePath = "Assets/Scenes/Nivel02/N2_SenderoCabana.unity";
    const string Art = "Assets/Art/Nivel02/ExteriorCabana/";
    static Scene scene;
    static Material lit, unlit;
    static Dictionary<string, Sprite> forest;
    static IEnumerable<T> All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));
    static Transform Find(string name) => All<Transform>().First(t => t.name == name);
    static void Set(Object obj, Action<SerializedObject> action)
    { var data = new SerializedObject(obj); action(data); data.ApplyModifiedPropertiesWithoutUndo(); }
    static void Ref(SerializedObject s, string field, Object value) => s.FindProperty(field).objectReferenceValue = value;
    static void Refs(SerializedObject s, string field, IEnumerable<Object> values)
    { var list = values.ToArray(); var p = s.FindProperty(field); p.arraySize = list.Length; for (int i = 0; i < list.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = list[i]; }

    [MenuItem("Frecuencia Cero/Capítulo II/Aplicar pulido del exterior de la cabaña")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Detener Play Mode y esperar a la compilación antes de aplicar.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Hay una escena con cambios sin guardar. No se sobrescribirá.");
        scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        if (All<Transform>().Any(t => t.name == "Exterior modular ampliado"))
            throw new InvalidOperationException("El pulido ya está aplicado. Ajustar la escena existente, sin reconstruirla.");
        lit = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");
        unlit = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");
        forest = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/Exterior/ExteriorReten_ProvisionalAtlas.png")
            .OfType<Sprite>().ToDictionary(s => s.name);
        var cabin = Import("CabanaGuardabosques.png", 123, new Vector2(.5f, .2f));
        var picnic = Import("MesaPicnic.png", 420, BottomPivot("MesaPicnic.png"));
        var logs = Import("LenaApilada.png", 510, BottomPivot("LenaApilada.png"));
        var barrel = Import("BarrilMadera.png", 1010, BottomPivot("BarrilMadera.png"));
        var crate = Import("CajaMadera.png", 1010, BottomPivot("CajaMadera.png"));
        var fence = Import("VallaMadera.png", 400, BottomPivot("VallaMadera.png"));
        var house = Find("Madera y techo envejecidos").GetComponent<SpriteRenderer>();
        house.sprite = cabin; house.transform.position = new Vector3(6.1f, 6.45f, 0); house.transform.localScale = Vector3.one;
        house.color = new Color(.86f, .89f, .92f);
        var wall = Find("Pared sólida de la cabaña").GetComponent<BoxCollider2D>();
        wall.transform.position = new Vector3(6.1f, 9.2f, 0); wall.size = new Vector2(11.7f, 5.2f);
        // Clear only obsolete decorative objects belonging to this exterior cabin.
        foreach (var t in Find("Cabaña del guardabosques").GetComponentsInChildren<Transform>().ToArray())
            if (t.name == "Leña junto a la pared" || t.name.StartsWith("Cerca ") || t.name == "Vegetación de la cabaña") Object.DestroyImmediate(t.gameObject);
        Find("Herramientas junto a la leña").position = new Vector3(-.3f, 5.9f, 0);

        var door = Find("Puerta de la cabaña"); door.position = new Vector3(5.994f, 6.12f, 0);
        var hinge = Find("Bisagra de madera"); hinge.position = new Vector3(5.54f, 6.4f, 0); hinge.localScale = Vector3.one;
        var leaf = Find("Hoja original de la puerta").GetComponent<SpriteRenderer>();
        leaf.transform.localPosition = Vector3.zero; leaf.transform.localScale = new Vector3(.94f * 64 / 65, 1.59f * 64 / 113, 1);
        leaf.sortingOrder = -204;
        var threshold = Find("Oscuridad tras el umbral").GetComponent<SpriteRenderer>();
        threshold.transform.position = new Vector3(6.01f, 7.2f, 0); Size(threshold, .97f, 1.64f); threshold.sortingOrder = -205;
        Find("Aparicion_sendero_cabana_puerta").position = new Vector3(5.99f, 5.55f, 0);
        Set(All<ChapterTwoPrologue>().Single(), s => s.FindProperty("cabinPoint").vector2Value = new Vector2(5.99f, 6.12f));
        Windows(house.transform.parent, house.sortingOrder);

        var root = new GameObject("Exterior modular ampliado").transform;
        ClearVegetation();
        Ground(root);
        Prop(root, "Mesa de picnic con bancos", picnic, new Vector2(10.7f, 2.6f), new Vector2(2.15f, .85f));
        Prop(root, "Leña apilada junto al porche", logs, new Vector2(-.4f, 6.4f), new Vector2(2.05f, .55f));
        Prop(root, "Barril de madera del guardabosques", barrel, new Vector2(1.3f, 5.9f), new Vector2(.55f, .45f));
        Prop(root, "Caja de madera junto al porche", crate, new Vector2(11.5f, 6.1f), new Vector2(.62f, .45f));
        Prop(root, "Valla del borde oeste", fence, new Vector2(-1.8f, 3.4f), new Vector2(2.5f, .22f));
        Prop(root, "Valla del borde este", fence, new Vector2(14.0f, 5.0f), new Vector2(2.5f, .22f));
        PlantRim(root);
        Boundary("Límite forestal oeste", new Vector2(-17, 1.25f), new Vector2(.8f, 32.5f));
        Boundary("Límite forestal este", new Vector2(19, 1.25f), new Vector2(.8f, 32.5f));
        Boundary("Límite forestal norte", new Vector2(1, 17.5f), new Vector2(36, .8f));
        Boundary("Límite forestal sur", new Vector2(1, -15), new Vector2(36, .8f));
        ConfigureFog();
        var camera = All<Camera>().Single(c => c.CompareTag("MainCamera"));
        Set(camera.GetComponent<ForestCameraBounds>(), s => s.FindProperty("decoratedBounds").rectValue = new Rect(-24, -20, 48, 40));
        var focus = new GameObject("Encuadre del sendero y la cabaña").transform;
        focus.SetParent(All<LeoMovement>().Single().transform, false); focus.localPosition = new Vector3(0, 2.2f, 0);
        Set(camera.GetComponent<SmoothCameraFollow>(), s => Ref(s, "target", focus));
        var ambience = new GameObject("Viento discreto entre los árboles", typeof(AudioSource), typeof(CabinForestAmbience));
        ambience.transform.SetParent(root, false);
        var source = ambience.GetComponent<AudioSource>(); source.playOnAwake = false; source.loop = false;
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar el exterior.");
        Debug.Log("Exterior de la cabaña actualizado. Interior, narrativa, batería y enemigos conservados.");
    }
    static Vector2 BottomPivot(string name)
    {
        var texture = new Texture2D(2, 2); texture.LoadImage(File.ReadAllBytes(Art + name));
        var pixels = texture.GetPixels32(); int bottom = texture.height;
        for (int y = 0; y < texture.height; y++)
        { for (int x = 0; x < texture.width; x++) if (pixels[y * texture.width + x].a > 100) { bottom = y; break; } if (bottom != texture.height) break; }
        var pivot = new Vector2(.5f, Mathf.Clamp01(bottom / (float)texture.height)); Object.DestroyImmediate(texture); return pivot;
    }
    static Sprite Import(string name, float ppu, Vector2 pivot)
    {
        string path = Art + name; AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu; importer.spritePivot = pivot; importer.alphaIsTransparency = true;
        var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings); settings.spriteAlignment = (int)SpriteAlignment.Custom; settings.spritePivot = pivot; importer.SetTextureSettings(settings);
        importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 2048; importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static void Size(SpriteRenderer r, float width, float height) => r.transform.localScale = new Vector3(width / r.sprite.bounds.size.x, height / r.sprite.bounds.size.y, 1);
    static SpriteRenderer Renderer(Transform root, string name, Sprite sprite, Vector2 position, Material material, int order)
    {
        var r = new GameObject(name, typeof(SpriteRenderer)).GetComponent<SpriteRenderer>(); r.transform.SetParent(root, false);
        r.transform.position = position; r.sprite = sprite; r.sharedMaterial = material; r.sortingOrder = order; return r;
    }
    static SpriteRenderer Prop(Transform root, string name, Sprite sprite, Vector2 position, Vector2 feet)
    {
        var r = Renderer(root, name, sprite, position, lit, Mathf.RoundToInt(-position.y * 32)); r.gameObject.AddComponent<YSort>();
        if (feet.x > 0) { var c = r.gameObject.AddComponent<BoxCollider2D>(); c.size = feet; c.offset = new Vector2(0, feet.y * .5f); }
        return r;
    }
    static void Boundary(string name, Vector2 position, Vector2 size)
    { var t = Find(name); t.position = position; t.GetComponent<BoxCollider2D>().size = size; }
    static void ClearVegetation()
    {
        var root = Find("Arboledas densas del capítulo II");
        foreach (Transform child in root.Cast<Transform>().ToArray())
        {
            Vector2 p = child.position;
            if (child.GetComponent<SpriteRenderer>() != null && p.x > -2.8f && p.x < 15.4f && p.y > 2.5f && p.y < 14.6f)
                Object.DestroyImmediate(child.gameObject);
        }
        foreach (var r in All<SpriteRenderer>().ToArray())
            if ((r.name == "Brotes húmedos" || r.name == "Raíces junto al sendero") &&
                r.transform.position.x > 1.8f && r.transform.position.x < 10 && r.transform.position.y > 2.8f && r.transform.position.y < 8)
                Object.DestroyImmediate(r.gameObject);
    }
    static void PlantRim(Transform root)
    {
        var spots = new[] { new Vector2(-3.1f, 5.8f), new Vector2(-2.9f, 9.4f), new Vector2(-2.8f, 13.6f),
            new Vector2(1,15), new Vector2(4.6f,15.5f), new Vector2(9.4f,15.2f), new Vector2(13.3f,15.4f),
            new Vector2(15.7f,12), new Vector2(16,8.4f), new Vector2(16.3f,4.3f), new Vector2(14.4f,1), new Vector2(2,2.6f) };
        for (int i = 0; i < spots.Length; i++)
        {
            var r = Prop(root, "Pino del perímetro ampliado " + i, forest[i % 2 == 0 ? "Pino_Alto" : "Pino_Mediano"], spots[i], Vector2.zero);
            r.transform.localScale = Vector3.one * (.82f + i % 3 * .08f); r.color = new Color(.73f, .8f, .81f);
            var c = r.gameObject.AddComponent<BoxCollider2D>(); c.offset = new Vector2(0, .18f); c.size = new Vector2(.6f, .35f);
            var bush = Prop(root, "Arbusto del claro " + i, forest["Arbusto"], spots[i] + new Vector2(.7f, -.6f), Vector2.zero);
            bush.transform.localScale = Vector3.one * .35f;
            if (i % 2 == 0)
            { var rock = Prop(root, "Piedra del claro " + i, forest["Roca_Musgo"], spots[i] + new Vector2(-.9f, -.4f), Vector2.zero); rock.transform.localScale = Vector3.one * .23f; }
        }
    }
    static void Ground(Transform root)
    {
        // Procedural terrain, following the existing ChapterPrologueBuilder technique.
        const int w = 896, h = 640, ppu = 32;
        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false); var data = new Color32[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            var p = new Vector2((x - w * .5f) / ppu + 6, (y - h * .5f) / ppu + 5);
            float noise = (float)ForestFogField.Hash(x / 3, y / 3), edge = Mathf.Sin(p.x * 1.3f) * .12f + Mathf.Sin(p.y * 1.7f + p.x * .5f) * .08f;
            float ellipse = Mathf.Sqrt(Mathf.Pow((p.x - 6.1f) / 9.3f, 2) + Mathf.Pow((p.y - 6.4f) / 7.4f, 2));
            float a = 1 - Mathf.SmoothStep(.75f + edge, 1.04f + edge, ellipse);
            float grain = noise * .032f;
            data[y * w + x] = new Color(.16f + grain, .135f + grain * .8f, .094f + grain * .6f, a * .92f);
        }
        texture.SetPixels32(data); texture.Apply(); string path = Art + "ClaroTierra.png";
        File.WriteAllBytes(path, texture.EncodeToPNG()); Object.DestroyImmediate(texture);
        var sprite = Import("ClaroTierra.png", ppu, new Vector2(.5f, .5f));
        Renderer(root, "Tierra irregular del claro ampliado", sprite, new Vector2(6, 5), lit, -1790);
        var leaves = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel01/VisualPolish/Hojarasca.png");
        for (int i = 0; i < 32; i++)
        {
            var p = new Vector2(-2 + (float)ForestFogField.Hash(i, 29) * 17, .5f + (float)ForestFogField.Hash(i, 77) * 13);
            if (p.x > 4.5f && p.x < 7.5f && p.y > 3 && p.y < 7) continue;
            var r = Renderer(root, "Hojarasca del claro " + i, leaves, p, lit, -1785); r.transform.localScale = Vector3.one * .8f;
        }
    }
    static void Windows(Transform root, int houseOrder)
    {
        var master = Find("Luz cálida de la ventana").GetComponent<Light2D>();
        var primary = Find("Cristales con luz tenue").GetComponent<SpriteRenderer>();
        var warmSprite = primary.sprite;
        var mask = Find("Oscuridad tras el umbral").GetComponent<SpriteRenderer>().sprite;
        var centers = new[] { new Vector2(298, 680), new Vector2(452, 680), new Vector2(1062, 680), new Vector2(1218, 680), new Vector2(939, 356) };
        var lights = new List<Object>(); var glows = new List<Object>(); var panes = new List<Object>();
        Vector2 World(Vector2 pixel) => new Vector2(6.1f + (pixel.x - 768) / 123, 6.45f + (1024 - pixel.y - 204.8f) / 123);
        for (int i = 0; i < centers.Length; i++)
        {
            var p = World(centers[i]);
            var glow = i == 0 ? primary : Renderer(root, "Cristales tenues adicionales " + i, warmSprite, p, unlit, houseOrder + 4);
            glow.transform.position = p; Size(glow, .83f, .87f); glow.sortingOrder = houseOrder + 4;
            if (i != 0) glows.Add(glow);
            if (i == 0) { master.transform.position = p; master.pointLightOuterRadius = 1.5f; master.intensity = .32f; }
            else { var light = Lamp(root, "Luz tenue de ventana " + i, p, .085f, 1.4f); lights.Add(light); }
            // Four independent glass panes leave the wooden mullions untouched.
            for (int pane = 0; pane < 4; pane++)
            {
                var r = Renderer(root, "Cristal oscurecido " + i + "-" + pane, mask,
                    p + new Vector2(pane % 2 == 0 ? -.21f : .21f, pane < 2 ? -.21f : .21f), unlit, houseOrder + 3);
                Size(r, .36f, .36f); r.color = Color.clear; panes.Add(r);
            }
        }
        Lamp(root, "Luz discreta del porche", new Vector2(5.99f, 8.15f), .13f, 2.25f);
        var sync = root.gameObject.AddComponent<CabinWindowLighting>();
        Set(sync, s => { Ref(s, "storyWindow", master); Refs(s, "extraWindows", lights); Refs(s, "darkPanes", panes); Refs(s, "windowGlows", glows); });
    }
    static Light2D Lamp(Transform root, string name, Vector2 p, float intensity, float radius)
    {
        var light = new GameObject(name, typeof(Light2D)).GetComponent<Light2D>(); light.transform.SetParent(root, false); light.transform.position = p;
        light.lightType = Light2D.LightType.Point; light.color = new Color(1, .57f, .25f); light.intensity = intensity;
        light.pointLightInnerRadius = .1f; light.pointLightOuterRadius = radius; return light;
    }
    static void ConfigureFog()
    {
        var fog = All<ForestFogController>().Single(); var shader = Shader.Find("FrecuenciaCero/Cabana/Niebla con linterna");
        if (shader == null) throw new InvalidOperationException("No se ha importado el shader de niebla.");
        string materialPath = Art + "NieblaCabana.mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, materialPath); }
        else { material.shader = shader; EditorUtility.SetDirty(material); AssetDatabase.SaveAssetIfDirty(material); }
        var data = new SerializedObject(fog);
        ((SpriteRenderer)data.FindProperty("ambient").objectReferenceValue).sharedMaterial = material;
        var pool = data.FindProperty("bankPool");
        for (int i = 0; i < pool.arraySize; i++) ((SpriteRenderer)pool.GetArrayElementAtIndex(i).objectReferenceValue).sharedMaterial = material;
        var flashlight = All<FlashlightController>().Single();
        var global = All<Light2D>().Single(l => l.lightType == Light2D.LightType.Global);
        global.color = new Color(.63f, .73f, .86f); global.intensity = .105f;
        Set(fog, s =>
        {
            s.FindProperty("generalDensity").floatValue = 1.6f; s.FindProperty("transparency").floatValue = .47f;
            s.FindProperty("movementSpeed").floatValue = .065f; s.FindProperty("variationIntensity").floatValue = .72f;
            s.FindProperty("ambientStrength").floatValue = .58f; s.FindProperty("bankStrength").floatValue = .9f;
            s.FindProperty("maximumLayerOpacity").floatValue = .43f; s.FindProperty("bankCount").intValue = 24;
            s.FindProperty("fogColor").colorValue = new Color(.57f, .68f, .8f, 1); s.FindProperty("bankTint").colorValue = new Color(.53f, .63f, .76f, 1);
            s.FindProperty("bankArea").rectValue = new Rect(-17, -15, 36, 32.5f);
            s.FindProperty("cabinVisibilityProfile").boolValue = true; s.FindProperty("depthSortedBanks").boolValue = true;
            Ref(s, "viewer", All<LeoMovement>().Single().transform); Ref(s, "flashlight", flashlight);
            Ref(s, "flashlightBeam", flashlight.GetComponent<Light2D>()); Ref(s, "ambientLight", global);
            s.FindProperty("ambientIntensity").floatValue = .105f; s.FindProperty("flashlightClearing").floatValue = .8f;
        });
    }
}
