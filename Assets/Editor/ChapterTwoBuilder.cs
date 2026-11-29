using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ChapterTwoBuilder
{
    private const string Scenes = "Assets/Scenes/Nivel02/";
    private const string Art    = "Assets/Art/Nivel02/";
    private const string Story  = "Assets/Narrative/Nivel02/Cabana/";

    private const string Sendero   = Scenes + "N2_SenderoCabana.unity";
    private const string Sala      = Scenes + "N2_CabanaGuardabosques.unity";
    private const string Cocina    = Scenes + "N2_CabanaCocina.unity";
    private const string Comedor   = Scenes + "N2_CabanaComedor.unity";
    private const string Despacho  = Scenes + "N2_CabanaDespacho.unity";
    private const string Dormitorio= Scenes + "N2_CabanaDormitorio.unity";
    private const string Almacen   = Scenes + "N2_CabanaAlmacen.unity";

    private static Material lit, outline;
    private static Sprite[] inquilinoFrames;
    private static Sprite symbolSprite, diarySprite, bottleSprite, doorSprite;
    private static readonly List<string> errors = new List<string>();

    private static void Set(UnityEngine.Object obj, Action<SerializedObject> edit)
    {
        var so = new SerializedObject(obj);
        edit(so);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Helpers that log instead of crashing on null
    private static T Require<T>(T obj, string label) where T : class
    {
        if (obj == null) errors.Add($"No encontrado: {label}");
        return obj;
    }

    private static GameObject FindGO(string name)
    {
        var go = GameObject.Find(name);
        if (go == null) errors.Add($"GameObject no encontrado: \"{name}\"");
        return go;
    }

    [MenuItem("Frecuencia Cero/Completar Capítulo 2 (Cabaña, El Inquilino y Funicular)")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Detén el modo Play antes de construir el Capítulo 2.");

        errors.Clear();
        Directory.CreateDirectory(Art);
        Directory.CreateDirectory(Story);

        lit     = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");
        outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");
        bottleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Nivel01/Survival/Botella.png");
        doorSprite   = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/Interior/InteriorReten_Atlas.png")
                           .OfType<Sprite>().FirstOrDefault(s => s.name == "Puerta_Madera");

        if (lit == null)       errors.Add("Material ProvisionalLit.mat no encontrado en Assets/Art/Placeholders/");
        if (outline == null)   errors.Add("Material Contorno.mat no encontrado en Assets/Art/Nivel01/GeneratorPolish/");
        if (bottleSprite == null) errors.Add("Sprite Botella.png no encontrado en Assets/Art/Nivel01/Survival/");

        CreatePixelArt();

        RunScene("Sendero",    Sendero,    BuildSendero);
        RunScene("Sala",       Sala,       BuildSala);
        RunScene("Cocina",     Cocina,     BuildCocina);
        RunScene("Comedor",    Comedor,    BuildComedor);
        RunScene("Despacho",   Despacho,   BuildDespacho);
        RunScene("Dormitorio", Dormitorio, BuildDormitorio);
        RunScene("Almacén",    Almacen,    BuildAlmacen);

        AssetDatabase.SaveAssets();

        if (errors.Count > 0)
        {
            var msg = string.Join("\n• ", errors);
            Debug.LogWarning($"Capítulo 2 construido con {errors.Count} advertencia(s):\n• {msg}");
        }
        else
        {
            Debug.Log("Frecuencia Cero: Capítulo 2 completado correctamente en las escenas de Nivel02.");
        }
    }

    private static void RunScene(string label, string path, Action build)
    {
        try
        {
            EditorSceneManager.OpenScene(path);
            build();
        }
        catch (Exception ex)
        {
            errors.Add($"Error en escena {label}: {ex.GetType().Name} — {ex.Message}");
            Debug.LogError($"[ChapterTwoBuilder] Escena {label} falló: {ex}");
        }
    }

    // ─────────────────────────── pixel art ───────────────────────────

    private static void CreatePixelArt()
    {
        symbolSprite = BakePixelArt("SimboloFrecuencia", 32, 32, 48, (x, y) =>
        {
            float dx = x - 15.5f, dy = y - 15.5f;
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Atan2(dy, dx);
            bool outerRing   = Mathf.Abs(r - 12f) < 1.2f;
            bool innerSpiral = Mathf.Abs(r - (2.5f + ((a + Mathf.PI) / (2f * Mathf.PI)) * 6.5f)) < 1.05f && r < 9.5f;
            bool verticalBar = Mathf.Abs(dx) < .9f && Mathf.Abs(dy) < 13f;
            bool crossSlash  = Mathf.Abs(dx - dy * .65f) < .85f && r < 10f && y > 8 && y < 24;
            if (outerRing || innerSpiral || verticalBar || crossSlash)
                return new Color32(196, 178, 134, 240);
            return Color.clear;
        });

        diarySprite = BakePixelArt("PaginaDiario", 32, 32, 48, (x, y) =>
        {
            if (x < 5 || x > 26 || y < 3 || y > 28) return Color.clear;
            if (x == 5 || x == 26 || y == 3 || y == 28) return new Color32(52, 46, 38, 255);
            bool lines  = (y == 22 || y == 18 || y == 14 || y == 10) && x >= 8 && x <= 23 && (x + y) % 3 != 0;
            bool smudge = (x - 20) * (x - 20) + (y - 7) * (y - 7) <= 7;
            if (lines)  return new Color32(72, 63, 52, 255);
            if (smudge) return new Color32(138, 122, 98, 255);
            return new Color32(204, 193, 165, 255);
        });

        inquilinoFrames = new[]
        {
            BakeInquilino("Inquilino_0", 0),
            BakeInquilino("Inquilino_1", 1)
        };
    }

    private static Sprite BakeInquilino(string name, int step)
    {
        return BakePixelArt(name, 32, 48, 32, (x, y) =>
        {
            float cx = 15.5f + (step == 0 ? 0f : .4f);
            float dx = Mathf.Abs(x - cx);
            if (y >= 34 && y <= 44)
            {
                float headW = y > 41 ? 3.5f : 4.5f;
                if (dx <= headW)
                {
                    if (y == 39 && (Mathf.Abs(x - (cx - 1.6f)) < .8f || Mathf.Abs(x - (cx + 1.6f)) < .8f))
                        return new Color32(215, 228, 232, 255);
                    if (dx > headW - 1f || y == 44) return new Color32(12, 16, 18, 255);
                    return new Color32(24, 30, 34, 255);
                }
            }
            if (y >= 10 && y <= 34)
            {
                float coatHalf = y > 28 ? 7.5f - (34 - y) * .1f : 6.2f + (28 - y) * .08f;
                if (y < 14 && (x + step * 2) % 4 == 0) coatHalf -= 1.2f;
                if (dx <= coatHalf)
                {
                    if (dx > coatHalf - 1.1f) return new Color32(10, 14, 16, 255);
                    if (y > 18 && dx < 1.2f)  return new Color32(38, 44, 48, 255);
                    return new Color32(22, 27, 31, 255);
                }
            }
            if (y >= 2 && y < 10)
            {
                float leftX  = cx - 2.3f + (step == 1 ? -.8f : .2f);
                float rightX = cx + 2.3f + (step == 1 ? .8f : -.2f);
                if (Mathf.Abs(x - leftX) <= 1.3f || Mathf.Abs(x - rightX) <= 1.3f)
                    return new Color32(14, 18, 20, 255);
            }
            return Color.clear;
        });
    }

    private static Sprite BakePixelArt(string name, int width, int height, int ppu, Func<int, int, Color32> pixel)
    {
        string path = Art + name + ".png";
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = pixel(x, y);
        tex.SetPixels32(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType       = TextureImporterType.Sprite;
        imp.spriteImportMode  = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        imp.filterMode        = FilterMode.Point;
        imp.mipmapEnabled     = false;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.alphaIsTransparency = true;
        var settings = new TextureImporterSettings();
        imp.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot     = new Vector2(.5f, .08f);
        imp.SetTextureSettings(settings);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // ─────────────────────────── narrative assets ───────────────────────────

    private static DocumentDefinition SaveDocument(string id, string title, string body, Sprite illustration = null)
    {
        string path = Story + id + ".asset";
        var doc = AssetDatabase.LoadAssetAtPath<DocumentDefinition>(path);
        if (doc == null)
        {
            doc = ScriptableObject.CreateInstance<DocumentDefinition>();
            AssetDatabase.CreateAsset(doc, path);
        }
        doc.title       = title;
        doc.body        = body;
        doc.illustration = illustration;
        EditorUtility.SetDirty(doc);
        return doc;
    }

    // ─────────────────────────── BuildSendero ───────────────────────────
    // The ChapterTwoPrologue and CabinDoor are already wired in the scene YAML.
    // This method only refreshes the PlayerInteraction targets list so the
    // cabin door is discoverable after script recompilation, and optionally
    // ensures the ChapterAudio component is on the NarrativeDirector.

    private static void BuildSendero()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();
        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildSala ───────────────────────────

    private static void BuildSala()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        SaveDocument("RadioSala", "Radio vieja",
            "Una radio doméstica de madera. El dial quedó clavado en la misma frecuencia muerta del retén y alguien reparó el cable hace poco, como si hubiera intentado seguir escuchando.");

        var doc1 = SaveDocument("RegistroDesaparicionesSala", "Registros de desapariciones",
            "Recortes amarillentos y folios archivados entre los libros de la biblioteca:\n\n" +
            "«1968 — Tres excursionistas desaparecidos en la ladera norte.\n" +
            "1974 — Dos operarios del antiguo funicular sin rastro tras reportar voces en la radio.\n" +
            "1989 — Guardabosques de turno extraviado durante la tormenta de noviembre.»\n\n" +
            "En el margen izquierdo alguien anotó con tinta reciente:\n" +
            "«Lo que ocurre en esta montaña no empezó ayer. Cada ciclo la señal vuelve a llamar.\n" +
            "Clave del almacén — I: 4».", diarySprite);

        var shelfGO = FindGO("Biblioteca doméstica y cajones");
        if (shelfGO != null)
        {
            var shelf = shelfGO.GetComponent<SpriteRenderer>();
            AttachClue("Examinar — Registros de desapariciones", shelf, doc1, "clue_1",
                new Vector2(4.15f, .25f), false, false);
        }

        EnsureInquilino(
            new Rect(-5.2f, -2.8f, 10.4f, 5.6f),
            new[] { new Vector2(-2.6f, 1.0f), new Vector2(2.6f, 1.0f), new Vector2(2.8f, -1.2f), new Vector2(-1.4f, -1.3f) },
            new[] { new Vector2(3.5f, 1.2f), new Vector2(-3.4f, -1.1f) });

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildCocina ───────────────────────────

    private static void BuildCocina()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        var doc2 = SaveDocument("SimboloCocina", "Símbolo tallado y nota",
            "Un símbolo idéntico a las marcas del bosque ha sido tallado profundamente en la madera, junto a una nota rasgada:\n\n" +
            "«Llevan décadas grabando esta marca en troncos y puertas. No es un aviso nuestro: es la señal de territorio de quien responde en la radio.\n\n" +
            "Se hace llamar El Inquilino. Si entra en la cabaña, apaga la linterna (F) y mantén CTRL para caminar lento sin hacer ruido.\n" +
            "Clave del almacén — II: 7».", symbolSprite);

        var mark = EnsureSpriteProp("Símbolo tallado en la pared", symbolSprite, new Vector2(1.0f, 2.55f), .68f, -450);
        AttachClue("Examinar — Símbolo de la cocina", mark, doc2, "clue_2",
            new Vector2(1.0f, 1.15f), false, false);

        EnsurePickup("cabana_cocina_botella_01", SupplyKind.Bottle, new Vector2(-2.7f, -1.55f), bottleSprite);

        EnsureInquilino(
            new Rect(-3.8f, -2.8f, 7.6f, 5.6f),
            new[] { new Vector2(1.8f, -1.2f), new Vector2(-1.3f, 0.9f), new Vector2(1.4f, 0.2f) },
            new[] { new Vector2(2.5f, -1.2f), new Vector2(-2.7f, 1.2f) });

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildComedor ───────────────────────────

    private static void BuildComedor()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        SaveDocument("DosTazas", "Dos tazas",
            "Dos tazas usadas descansan sobre el mantel desgastado. Una conserva café frío; la otra tiene manchas de ceniza y barro seco, como si alguien hubiera estado sentado frente al guardabosques al caer la noche.");

        var nota = SaveDocument("NotaComedor", "Nota de vigilancia",
            "Una hoja doblada dentro del armario de vajilla:\n\n" +
            "«Día 14. Vuelvo a oír pasos en el porche cuando apago la estufa. El Inquilino imita mi voz desde el receptor del despacho.\n\n" +
            "Si alguien de la central sube hasta esta cabaña, que revise mi bitácora y mi diario antes de intentar seguir hacia el funicular.»", symbolSprite);

        // The cupboard is named "Armario de vajilla" (no special chars) in the Comedor scene
        var cupboardGO = FindGO("Armario de vajilla");
        if (cupboardGO != null)
        {
            var cupboard = cupboardGO.GetComponent<SpriteRenderer>();
            AttachClue("Examinar — Nota de vigilancia", cupboard, nota, null,
                new Vector2(-2.8f, .9f), false, false);
        }

        EnsureInquilino(
            new Rect(-3.8f, -2.8f, 7.6f, 5.6f),
            new[] { new Vector2(-2.1f, -1.2f), new Vector2(2.1f, -1.2f), new Vector2(2.1f, 1.3f), new Vector2(-2.0f, 1.3f) },
            new[] { new Vector2(2.2f, 1.3f), new Vector2(-2.2f, 1.3f) });

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildDespacho ───────────────────────────

    private static void BuildDespacho()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        var doc3 = SaveDocument("CuadernoDespacho", "Bitácora del guardabosques",
            "Anotaciones técnicas apretadas junto a frecuencias de radio:\n\n" +
            "«Llevo semanas triangulando la señal antes de que cortaran el servicio. Las lecturas suben todas hacia la vieja estación del funicular en la cumbre.\n\n" +
            "Las desapariciones de 1974 y 1989 siguieron el mismo patrón. Algo en la montaña aprende nuestras voces para atraernos al bosque. Voy a bajar al almacén para preparar la ruta al funicular.\n" +
            "Clave del almacén — III: 2».", diarySprite);

        SaveDocument("MapaDespacho", "Mapa forestal",
            "Un mapa antiguo del bosque y la montaña. Líneas rojas conectan los puntos de desaparición desde 1968 hasta hoy, convergiendo en la estación del Funicular.\n\n" +
            "Un trazo a lápiz señala una salida de mantenimiento detrás del almacén de esta cabaña que desciende hacia las vías del funicular.");

        var docSymbol = SaveDocument("SimboloDespacho", "Esquema de la señal",
            "Un diagrama con ondas superpuestas y el símbolo de la montaña dibujado con pulso tembloroso:\n\n" +
            "«Cuatro dígitos separan el despacho del paso trasero al funicular. Si El Inquilino ronda el pasillo, distráelo con una botella (Q + clic) o muévete despacio (CTRL).»", symbolSprite);

        ReplaceDeskClue(doc3);

        var cabinetGO = FindGO("Archivero metálico antiguo");
        if (cabinetGO != null)
        {
            var cabinet = cabinetGO.GetComponent<SpriteRenderer>();
            AttachClue("Examinar — Esquema de la señal", cabinet, docSymbol, null,
                new Vector2(3.65f, .45f), false, false);
        }

        // Wire 4-digit code lock onto the locked storage door
        // The door GameObject is named "Acceso — Entrar al almacén" in this scene
        var storageDoor = UnityEngine.Object.FindObjectsByType<CabinRoomDoor>(FindObjectsSortMode.None)
            .FirstOrDefault(d => d.name.Contains("almac"));
        if (storageDoor != null)
        {
            var codeLock = storageDoor.GetComponent<StorageCodeLock>() ?? storageDoor.gameObject.AddComponent<StorageCodeLock>();
            Set(codeLock,     s => s.FindProperty("linkedDoor").objectReferenceValue = storageDoor);
            Set(storageDoor,  s => s.FindProperty("codeLock").objectReferenceValue   = codeLock);
        }
        else
        {
            errors.Add("Despacho: no se encontró ningún CabinRoomDoor con 'almac' en el nombre para conectar la cerradura.");
        }

        EnsureInquilino(
            new Rect(-4.3f, -3.3f, 8.6f, 6.6f),
            new[] { new Vector2(-2.2f, -1.5f), new Vector2(2.2f, -1.5f), new Vector2(2.2f, 1.7f), new Vector2(-2.2f, 1.7f) },
            new[] { new Vector2(2.5f, 1.6f), new Vector2(-2.5f, -1.5f) });

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildDormitorio ───────────────────────────

    private static void BuildDormitorio()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        var doc4 = SaveDocument("BaulDormitorio", "Diario personal del guardabosques",
            "Escondido bajo una tabla suelta del baúl:\n\n" +
            "«Última entrada. No sé cuánto tiempo me queda antes de que cruce el umbral.\n\n" +
            "El Inquilino estuvo llamando a la ventana toda la noche. Sabe que descubrí la relación entre las desapariciones y la torre del funicular. Guardé las llaves de la salida trasera dentro del almacén del despacho.\n\n" +
            "Si lees esto, yo ya no salí del bosque. Último dígito del almacén — IV: 9.\n" +
            "Guarda silencio si escuchas crujir la madera.»", diarySprite);

        var trunkObj = GameObject.Find("Examinar — Baúl antiguo");
        if (trunkObj != null)
        {
            var oldDoc = trunkObj.GetComponent<ForestDocument>();
            if (oldDoc != null) UnityEngine.Object.DestroyImmediate(oldDoc);
            var clue = trunkObj.GetComponent<CabinClueDocument>() ?? trunkObj.AddComponent<CabinClueDocument>();
            Set(clue, s =>
            {
                s.FindProperty("document").objectReferenceValue         = doc4;
                s.FindProperty("clueId").stringValue                    = "clue_4";
                s.FindProperty("awakenInquilinoOnClose").boolValue      = true;
                s.FindProperty("range").floatValue                      = 1.2f;
            });
            var trunkArtGO = FindGO("Baúl de madera privado");
            if (trunkArtGO != null)
            {
                var trunkArt = trunkArtGO.GetComponent<SpriteRenderer>();
                UpdateOutlineTarget(trunkArt.gameObject, clue, trunkArt);
            }
        }
        else
        {
            errors.Add("Dormitorio: GameObject 'Examinar — Baúl antiguo' no encontrado.");
        }

        EnsurePickup("cabana_dormitorio_botella_01", SupplyKind.Bottle, new Vector2(-2.6f, 1.25f), bottleSprite);

        EnsureInquilino(
            new Rect(-3.8f, -2.8f, 7.6f, 5.6f),
            new[] { new Vector2(1.8f, 1.2f), new Vector2(1.8f, -1.5f), new Vector2(-2.4f, -1.5f) },
            new[] { new Vector2(1.9f, 1.3f), new Vector2(-2.5f, -1.4f) });

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── BuildAlmacen ───────────────────────────

    private static void BuildAlmacen()
    {
        var scene = EditorSceneManager.GetActiveScene();
        EnsureChapterAudio();

        var docFinal = SaveDocument("RegistroFinalAlmacen", "Nota final y ruta al funicular",
            "Junto a unas herramientas y un manojo de llaves oxidadas descansa la última nota del guardabosques:\n\n" +
            "«Detrás de esta puerta trasera nace el sendero de servicio hacia la estación del funicular. Allí se origina la señal que ha estado reclamando a la gente de la región durante décadas.\n\n" +
            "Si lograste abrir el candado, no mires atrás. Sal hacia el funicular antes de que El Inquilino te alcance.»", diarySprite);

        var shelfGO = FindGO("Estante de suministros y mantenimiento");
        if (shelfGO != null)
        {
            var shelf = shelfGO.GetComponent<SpriteRenderer>();
            AttachClue("Examinar — Ruta al funicular", shelf, docFinal, null,
                new Vector2(-2.15f, .8f), false, true);
        }

        EnsurePickup("cabana_almacen_botella_01", SupplyKind.Bottle, new Vector2(1.45f, -1.2f), bottleSprite);

        // Shift tools slightly left so rear exit door sits cleanly on the north wall
        var tools = GameObject.Find("Cuerdas y herramientas colgadas");
        if (tools != null) tools.transform.position = new Vector3(-1.35f, 2.5f, 0f);

        var ending  = EnsureChapterTwoEnding();
        var exitArt = EnsureSpriteProp("Puerta trasera hacia el funicular", doorSprite, new Vector2(.85f, 2.05f), 1.05f, null);

        var rootName = "Vivienda forestal \u2014 N2_CabanaAlmacen";
        var rootGO   = GameObject.Find(rootName);
        if (rootGO == null)
        {
            // fallback: any Vivienda forestal parent
            rootGO = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                         .Select(t => t.gameObject)
                         .FirstOrDefault(g => g.name.StartsWith("Vivienda forestal"));
        }

        var exitObj = GameObject.Find("Salida \u2014 Funicular") ?? new GameObject("Salida \u2014 Funicular");
        if (rootGO != null) exitObj.transform.SetParent(rootGO.transform, false);
        exitObj.transform.position = new Vector3(.85f, 2.05f, 0f);

        var exitDoor = exitObj.GetComponent<FunicularExitDoor>() ?? exitObj.AddComponent<FunicularExitDoor>();
        var leo      = UnityEngine.Object.FindAnyObjectByType<SurvivalPlayer>();
        Set(exitDoor, s =>
        {
            s.FindProperty("leo").objectReferenceValue              = leo;
            s.FindProperty("ending").objectReferenceValue           = ending;
            s.FindProperty("approachDirection").vector2Value        = Vector2.down;
        });
        if (exitArt != null) UpdateOutlineTarget(exitArt.gameObject, exitDoor, exitArt);

        // Cold blue outdoor draft light by the rear door
        if (GameObject.Find("Corriente fría hacia el funicular") == null)
        {
            var draft = new GameObject("Corriente fría hacia el funicular", typeof(Light2D));
            draft.transform.SetParent(exitObj.transform, false);
            draft.transform.position = new Vector3(.85f, 2.2f, 0f);
            var l = draft.GetComponent<Light2D>();
            l.lightType              = Light2D.LightType.Point;
            l.color                  = new Color(.52f, .72f, .92f);
            l.intensity              = .55f;
            l.pointLightOuterRadius  = 2.6f;
            l.pointLightInnerRadius  = .15f;
        }

        RefreshInteractionTargets();
        EditorSceneManager.SaveScene(scene);
    }

    // ─────────────────────────── helpers ───────────────────────────

    private static void ReplaceDeskClue(DocumentDefinition doc3)
    {
        var deskInteract = GameObject.Find("Examinar \u2014 Escritorio y cajones");
        if (deskInteract == null) { errors.Add("Despacho: 'Examinar — Escritorio y cajones' no encontrado."); return; }
        var oldDoc = deskInteract.GetComponent<ForestDocument>();
        if (oldDoc != null) UnityEngine.Object.DestroyImmediate(oldDoc);
        var clue = deskInteract.GetComponent<CabinClueDocument>() ?? deskInteract.AddComponent<CabinClueDocument>();
        Set(clue, s =>
        {
            s.FindProperty("document").objectReferenceValue = doc3;
            s.FindProperty("clueId").stringValue            = "clue_3";
            s.FindProperty("range").floatValue              = 1.15f;
        });
        var deskArtGO = FindGO("Escritorio: radio, libros, cajones y lámpara");
        if (deskArtGO != null)
        {
            var deskArt = deskArtGO.GetComponent<SpriteRenderer>();
            UpdateOutlineTarget(deskArt.gameObject, clue, deskArt);
        }
    }

    private static void AttachClue(string objName, SpriteRenderer artwork, DocumentDefinition doc, string clueId,
        Vector2 point, bool awaken, bool unlockFunicular)
    {
        if (artwork == null) { errors.Add($"AttachClue: artwork es null para '{objName}'."); return; }
        var parent   = artwork.transform.parent;
        var existing = GameObject.Find(objName) ?? new GameObject(objName);
        existing.transform.SetParent(parent, false);
        existing.transform.position = point;
        var old = existing.GetComponent<ForestDocument>();
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        var clue = existing.GetComponent<CabinClueDocument>() ?? existing.AddComponent<CabinClueDocument>();
        Set(clue, s =>
        {
            s.FindProperty("document").objectReferenceValue              = doc;
            s.FindProperty("clueId").stringValue                        = clueId ?? "";
            s.FindProperty("awakenInquilinoOnClose").boolValue          = awaken;
            s.FindProperty("unlockFunicularRouteOnClose").boolValue     = unlockFunicular;
            s.FindProperty("range").floatValue                          = 1.15f;
        });
        UpdateOutlineTarget(artwork.gameObject, clue, artwork);
    }

    private static void UpdateOutlineTarget(GameObject owner, WorldInteraction target, SpriteRenderer artwork)
    {
        var leoComp   = UnityEngine.Object.FindAnyObjectByType<LeoMovement>();
        var director  = UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        if (leoComp == null || director == null) return; // scene may not have Leo yet
        var o = owner.GetComponent<InteractionOutline>() ?? owner.AddComponent<InteractionOutline>();
        Set(o, s =>
        {
            s.FindProperty("artwork").objectReferenceValue         = artwork;
            s.FindProperty("target").objectReferenceValue         = target;
            s.FindProperty("leo").objectReferenceValue            = leoComp.transform;
            s.FindProperty("director").objectReferenceValue       = director;
            s.FindProperty("outlineMaterial").objectReferenceValue = outline;
        });
    }

    private static SpriteRenderer EnsureSpriteProp(string name, Sprite sprite, Vector2 p, float width, int? fixedOrder = null)
    {
        if (sprite == null) { errors.Add($"EnsureSpriteProp: sprite es null para '{name}'."); return null; }
        var existing = GameObject.Find(name);
        GameObject o;
        if (existing != null)
        {
            o = existing;
        }
        else
        {
            var decor = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                            .FirstOrDefault(t => t.name.StartsWith("Vivienda forestal"));
            o = new GameObject(name, typeof(SpriteRenderer), typeof(YSort));
            if (decor != null) o.transform.SetParent(decor, false);
        }
        float scale = width / (sprite.rect.width / sprite.pixelsPerUnit);
        o.transform.position   = p;
        o.transform.localScale = new Vector3(scale, scale, 1f);
        var r = o.GetComponent<SpriteRenderer>();
        r.sprite          = sprite;
        r.sharedMaterial  = lit;
        if (fixedOrder.HasValue)
        {
            var ysort = o.GetComponent<YSort>();
            if (ysort != null) UnityEngine.Object.DestroyImmediate(ysort);
            r.sortingOrder = fixedOrder.Value;
        }
        else r.sortingOrder = Mathf.RoundToInt(-p.y * 32f);
        return r;
    }

    private static void EnsurePickup(string uniqueId, SupplyKind kind, Vector2 p, Sprite sprite)
    {
        if (sprite == null) return;
        var existing = UnityEngine.Object.FindObjectsByType<SupplyPickup>(FindObjectsSortMode.None)
                           .FirstOrDefault(s => s.UniqueId == uniqueId);
        if (existing != null) return;

        var decor = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                        .FirstOrDefault(t => t.name.StartsWith("Vivienda forestal"));
        float scale = (kind == SupplyKind.Bottle ? .28f : .35f) / (sprite.rect.width / sprite.pixelsPerUnit);
        var o = new GameObject("Suministro doméstico \u2014 " + uniqueId,
                               typeof(SpriteRenderer), typeof(YSort), typeof(SupplyPickup));
        if (decor != null) o.transform.SetParent(decor, false);
        o.transform.position   = p;
        o.transform.localScale = new Vector3(scale, scale, 1f);
        var r = o.GetComponent<SpriteRenderer>();
        r.sprite         = sprite;
        r.sharedMaterial = lit;
        r.sortingOrder   = Mathf.RoundToInt(-p.y * 32f);
        var pickup = o.GetComponent<SupplyPickup>();
        Set(pickup, s =>
        {
            s.FindProperty("uniqueId").stringValue              = uniqueId;
            s.FindProperty("kind").intValue                     = (int)kind;
            s.FindProperty("artwork").objectReferenceValue      = r;
        });
        UpdateOutlineTarget(o, pickup, r);
    }

    private static void EnsureInquilino(Rect bounds, Vector2[] waypoints, Vector2[] spawns)
    {
        var leo      = UnityEngine.Object.FindAnyObjectByType<SurvivalPlayer>();
        var director = UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        if (leo == null) { errors.Add("EnsureInquilino: SurvivalPlayer no encontrado en la escena."); return; }

        var existing = UnityEngine.Object.FindAnyObjectByType<Inquilino>();
        GameObject obj = existing != null ? existing.gameObject : new GameObject("El Inquilino");
        obj.transform.position = spawns[0];

        var sr = obj.GetComponent<SpriteRenderer>() ?? obj.AddComponent<SpriteRenderer>();
        sr.sprite        = inquilinoFrames[0];
        sr.sharedMaterial = lit;
        sr.color         = new Color(.88f, .92f, .95f, .92f);

        var rb = obj.GetComponent<Rigidbody2D>() ?? obj.AddComponent<Rigidbody2D>();
        rb.gravityScale         = 0f;
        rb.freezeRotation       = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = obj.GetComponent<CircleCollider2D>() ?? obj.AddComponent<CircleCollider2D>();
        col.radius = .22f;
        col.offset = new Vector2(0f, .12f);

        var aura = obj.GetComponentInChildren<Light2D>(true);
        if (aura == null)
        {
            var lightObj = new GameObject("Aura de El Inquilino", typeof(Light2D));
            lightObj.transform.SetParent(obj.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, .75f, 0f);
            aura = lightObj.GetComponent<Light2D>();
            aura.lightType             = Light2D.LightType.Point;
            aura.pointLightOuterRadius = 1.85f;
            aura.pointLightInnerRadius = .08f;
            aura.color                 = new Color(.64f, .76f, .86f);
            aura.intensity             = .34f;
        }

        var inquilino = obj.GetComponent<Inquilino>() ?? obj.AddComponent<Inquilino>();
        Set(inquilino, s =>
        {
            s.FindProperty("leo").objectReferenceValue              = leo.transform;
            s.FindProperty("navigationBounds").rectValue            = bounds;
            s.FindProperty("auraLight").objectReferenceValue        = aura;
            var wp = s.FindProperty("patrolWaypoints");
            wp.arraySize = waypoints.Length;
            for (int i = 0; i < waypoints.Length; i++) wp.GetArrayElementAtIndex(i).vector2Value = waypoints[i];
            var frames = s.FindProperty("stalkFrames");
            frames.arraySize = inquilinoFrames.Length;
            for (int i = 0; i < inquilinoFrames.Length; i++)
                frames.GetArrayElementAtIndex(i).objectReferenceValue = inquilinoFrames[i];
        });

        var encObj = GameObject.Find("Encuentro \u2014 El Inquilino") ?? new GameObject("Encuentro \u2014 El Inquilino");
        var enc    = encObj.GetComponent<InquilinoEncounter>() ?? encObj.AddComponent<InquilinoEncounter>();
        Set(enc, s =>
        {
            s.FindProperty("leo").objectReferenceValue              = leo;
            s.FindProperty("director").objectReferenceValue         = director;
            s.FindProperty("inquilino").objectReferenceValue        = inquilino;
            var sc = s.FindProperty("spawnCandidates");
            sc.arraySize = spawns.Length;
            for (int i = 0; i < spawns.Length; i++) sc.GetArrayElementAtIndex(i).vector2Value = spawns[i];
        });
    }

    private static ChapterTwoEnding EnsureChapterTwoEnding()
    {
        var existing = UnityEngine.Object.FindAnyObjectByType<ChapterTwoEnding>();
        if (existing != null) return existing;

        var leo   = UnityEngine.Object.FindAnyObjectByType<SurvivalPlayer>();
        var audio = UnityEngine.Object.FindAnyObjectByType<ChapterAudio>();
        var root  = new GameObject("Cierre cinematográfico del capítulo II", typeof(ChapterTwoEnding));
        var ending = root.GetComponent<ChapterTwoEnding>();

        var canvasObj = new GameObject("Pantalla de cierre",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.transform.SetParent(root.transform, false);
        var canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 31000;
        var scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = .5f;

        var font  = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var black = MakeRect(canvasObj.transform, "Fundido del cierre", 0, 0, 1920, 1080);
        Stretch(black);
        black.gameObject.AddComponent<Image>().color = Color.black;
        var blackout = black.gameObject.AddComponent<CanvasGroup>();

        var card      = MakeRect(black, "Capítulo II completado", 0, 0, 1920, 1080);
        Stretch(card);
        var cardGroup = card.gameObject.AddComponent<CanvasGroup>();

        var bg = MakeRect(card, "Fondo nocturno del cierre", 0, 0, 1920, 1080);
        Stretch(bg);
        var bgTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Menu/Menu_FondoLimpio.png");
        var picture = bg.gameObject.AddComponent<RawImage>();
        picture.texture       = bgTex;
        picture.color         = new Color(.44f, .52f, .58f);
        picture.raycastTarget = false;
        if (bgTex != null)
        {
            var ratio = bg.gameObject.AddComponent<AspectRatioFitter>();
            ratio.aspectMode  = AspectRatioFitter.AspectMode.EnvelopeParent;
            ratio.aspectRatio = bgTex.width / (float)bgTex.height;
        }

        var vignette = MakeRect(card, "Oscurecimiento de bordes", 0, 0, 1920, 1080);
        Stretch(vignette);
        vignette.gameObject.AddComponent<ChapterVignetteGraphic>();

        var design = MakeRect(card, "Composición del cierre", 0, 0, 1920, 1080);
        design.anchorMin = design.anchorMax = design.pivot = new Vector2(.5f, .5f);
        design.anchoredPosition = Vector2.zero;
        design.gameObject.AddComponent<MenuDesignScale>();

        MakeLabel(design, font, "FRECUENCIA CERO",                340, 820, 1240, 62,  27, new Color(.75f, .81f, .83f));
        MakeLabel(design, font, "LA CABAÑA DEL GUARDABOSQUES",    210, 690, 1500, 110, 54, new Color(.91f, .93f, .91f), FontStyle.Bold);
        MakeLabel(design, font, "Capítulo II completado",         340, 622, 1240, 55,  28, new Color(.8f, .38f, .35f));
        MakeLabel(design, font, "«La señal no empezó ayer... y alguien en esta montaña aún espera respuesta».", 310, 470, 1300, 100, 29, new Color(.78f, .83f, .83f), FontStyle.Italic);
        MakeLabel(design, font, "Próximo destino: Capítulo III — El Funicular",  340, 380, 1240, 46, 22, new Color(.64f, .76f, .78f));

        var buttonRect = MakeRect(design, "VOLVER AL MENÚ PRINCIPAL", 730, 265, 460, 70);
        buttonRect.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .62f);
        var button    = buttonRect.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        var highlight = buttonRect.gameObject.AddComponent<ChapterContinueHighlight>();
        highlight.label  = MakeLabel(buttonRect, font, "VOLVER AL MENÚ PRINCIPAL", 50, 0, 380, 70, 24, new Color(.8f, .79f, .75f));
        highlight.marker = MakeLabel(buttonRect, font, "▶", 14, 0, 45, 70, 20, Color.clear);
        var edgeImg = MakeRect(buttonRect, "Borde de selección", 0, 0, 3, 70).gameObject.AddComponent<Image>();
        highlight.border = edgeImg;
        var border = MakeRect(buttonRect, "Contorno", 0, 0, 460, 70).gameObject.AddComponent<MenuBorderGraphic>();
        border.edge           = edgeImg;
        border.raycastTarget  = false;
        var nav           = button.navigation;
        nav.mode          = Navigation.Mode.Explicit;
        nav.selectOnUp    = nav.selectOnDown = button;
        button.navigation = nav;

        var events = new GameObject("EventSystem del cierre II", typeof(EventSystem), typeof(InputSystemUIInputModule));
        events.transform.SetParent(root.transform, false);
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

        Set(ending, s =>
        {
            s.FindProperty("leo").objectReferenceValue              = leo;
            s.FindProperty("audioCues").objectReferenceValue        = audio;
            s.FindProperty("view").objectReferenceValue             = canvas;
            s.FindProperty("blackout").objectReferenceValue         = blackout;
            s.FindProperty("closingCard").objectReferenceValue      = cardGroup;
            s.FindProperty("continueButton").objectReferenceValue   = button;
        });
        canvasObj.SetActive(false);
        return ending;
    }

    private static void EnsureChapterAudio()
    {
        var director = UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        if (director != null && director.GetComponent<ChapterAudio>() == null)
            director.gameObject.AddComponent<ChapterAudio>();
    }

    private static void RefreshInteractionTargets()
    {
        var interaction = UnityEngine.Object.FindAnyObjectByType<PlayerInteraction>();
        if (interaction == null) return;
        var all = UnityEngine.Object.FindObjectsByType<WorldInteraction>(FindObjectsSortMode.None)
                      .OrderBy(t => t.name).ToArray();
        Set(interaction, s =>
        {
            var a = s.FindProperty("targets");
            a.arraySize = all.Length;
            for (int i = 0; i < all.Length; i++) a.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
        });
    }

    // ─────────────────────────── UI helpers ───────────────────────────

    private static RectTransform MakeRect(Transform p, string name, float x, float y, float w, float h)
    {
        var obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(p, false);
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta        = new Vector2(w, h);
        return r;
    }

    private static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        r.pivot     = new Vector2(.5f, .5f);
    }

    private static Text MakeLabel(Transform p, Font font, string content,
        float x, float y, float w, float h, int size, Color tint, FontStyle style = FontStyle.Normal)
    {
        var text = MakeRect(p, content, x, y, w, h).gameObject.AddComponent<Text>();
        text.font      = font;
        text.fontSize  = size;
        text.text      = content;
        text.color     = tint;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }
}
