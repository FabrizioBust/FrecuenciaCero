using System;
using System.IO;
using System.Linq;
using FrecuenciaCero;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Instala el final del capítulo II en N2_CabanaAlmacen: notas, El Inquilino, compuerta al funicular.
public static class CabinFinaleBuilder
{
    const string SceneFile = "Assets/Scenes/Nivel02/N2_CabanaAlmacen.unity";
    const string Story = "Assets/Narrative/Nivel02/Cabana/";
    static Transform leo, decor;
    static SurvivalPlayer player;
    static NarrativeDirector director;
    static Material lit, unlit, outline;

    static void Set(UnityEngine.Object o, Action<SerializedObject> edit) { var s = new SerializedObject(o); edit(s); s.ApplyModifiedPropertiesWithoutUndo(); }

    [MenuItem("Frecuencia Cero/Capítulo II/Construir final del almacén")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Detener Play.");
        if (!File.Exists(SceneFile)) throw new InvalidOperationException("Falta " + SceneFile);
        var scene = EditorSceneManager.OpenScene(SceneFile);
        if (UnityEngine.Object.FindAnyObjectByType<CabinFinaleController>() != null)
            throw new InvalidOperationException("El final del almacén ya está construido en esta escena.");
        leo = UnityEngine.Object.FindAnyObjectByType<LeoMovement>().transform;
        player = leo.GetComponent<SurvivalPlayer>();
        director = UnityEngine.Object.FindAnyObjectByType<NarrativeDirector>();
        lit = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalLit.mat");
        unlit = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/ProvisionalUnlit.mat");
        outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Nivel01/GeneratorPolish/Contorno.mat");
        var atlas = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Nivel01/Interior/InteriorReten_Atlas.png").OfType<Sprite>();
        Sprite doorSprite = atlas.FirstOrDefault(s => s.name == "Puerta_Madera");
        Directory.CreateDirectory(Story); AssetDatabase.Refresh();
        decor = new GameObject("Final del capítulo II").transform;

        // Documentos sobre objetos que ya existen en la escena
        Document("Almacen_Inventario", "Inventario del almacén",
            "Cuerda, 40 m.\nBidones de aceite, 6.\nFrascos de conserva, 12.\nPilas para linterna, 4 (faltan 3).\nLlave inglesa grande.\n\nLlave de la compuerta: perdida. La atranqué por dentro y la tiré.\n\nFunicular: no lo uses sin revisar los frenos. Son tres, en el carro.",
            "Estante de suministros y mantenimiento");
        Document("Almacen_UltimaNota", "Nota sobre la leña",
            "«Lo que se sienta a mi mesa no está vivo. Se quedó en la casa porque cree que sigue siendo suya. Repite mi rutina: la cocina, las tazas, las tres de la madrugada.\n\nNo soporta la luz. Si la linterna lo toca, se detiene. Si miras a otro lado, camina.\n\nLa compuerta de hierro lleva al funicular. La atranqué desde dentro la noche que bajé... y volví. No sé por qué volví.\n\nSi llegaste hasta aquí con el código, perdóname: no pude llevármelo conmigo».",
            "Madera seca almacenada");

        // Compuerta de hierro hacia el funicular (pared norte, esquina este)
        SpriteRenderer gate;
        if (doorSprite != null)
        {
            var o = new GameObject("Compuerta de hierro", typeof(SpriteRenderer), typeof(YSort));
            o.transform.SetParent(decor, false); o.transform.position = new Vector2(2.7f, 2.2f);
            float scale = 1.05f / (doorSprite.rect.width / doorSprite.pixelsPerUnit);
            o.transform.localScale = new Vector3(scale, scale, 1);
            gate = o.GetComponent<SpriteRenderer>(); gate.sprite = doorSprite; gate.sharedMaterial = lit;
            gate.sortingOrder = Mathf.RoundToInt(-2.2f * 32); gate.color = new Color(.5f, .55f, .62f);
        }
        else throw new InvalidOperationException("No se encontró el sprite Puerta_Madera en el atlas del retén.");
        Lamp("Corriente fría de la compuerta", new Vector2(2.7f, 1.9f), .35f, 2.2f, new Color(.55f, .75f, 1f));

        var inquilinoObj = new GameObject("El Inquilino", typeof(SpriteRenderer), typeof(InquilinoEntity));
        inquilinoObj.transform.SetParent(decor, false);
        inquilinoObj.transform.position = new Vector2(-2.9f, 2.3f);
        inquilinoObj.GetComponent<SpriteRenderer>().sharedMaterial = unlit;
        var inquilino = inquilinoObj.GetComponent<InquilinoEntity>();
        Set(inquilino, s =>
        {
            s.FindProperty("player").objectReferenceValue = player;
            s.FindProperty("flashlight").objectReferenceValue = leo.GetComponentInChildren<FlashlightController>();
            s.FindProperty("home").vector2Value = new Vector2(-2.9f, 2.3f);
        });

        var entry = Dialogue("Almacen_Entrada",
            "LEO|Aceite, humedad... y el candado estaba echado por fuera. Aquí no entra nadie desde hace años.",
            "LEO|Hay una compuerta de hierro al fondo. Y una nota sobre la leña.");
        var awaken = Dialogue("Almacen_Despierta",
            "LEO|Algo se ha levantado en la esquina. Si la luz lo toca, se queda quieto.",
            "LEO|Tengo que forzar esa compuerta antes de que me alcance.");
        var ending = Dialogue("Almacen_Compuerta",
            "LEO|Cede. Una escalera baja hacia el funicular.",
            "INQUILINO|¿Ya te vas? Todavía nadie ha venido a buscarme.",
            "LEO|Si salgo de esta montaña, avisaré a alguien.",
            "INQUILINO|Eso dijo el otro.");

        var point = new GameObject("Forzar — compuerta de hierro", typeof(CabinPassageGate));
        point.transform.SetParent(decor, false); point.transform.position = new Vector2(2.7f, 1.75f);
        var gateScript = point.GetComponent<CabinPassageGate>();
        Set(gateScript, s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("artwork").objectReferenceValue = gate;
            s.FindProperty("inquilino").objectReferenceValue = inquilino;
            s.FindProperty("ending").objectReferenceValue = ending;
        });
        Target(gateScript, gate);

        var ctrl = new GameObject("Control del final del almacén", typeof(CabinFinaleController));
        ctrl.transform.SetParent(decor, false);
        Set(ctrl.GetComponent<CabinFinaleController>(), s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("director").objectReferenceValue = director;
            s.FindProperty("inquilino").objectReferenceValue = inquilino;
            s.FindProperty("entry").objectReferenceValue = entry;
            s.FindProperty("awaken").objectReferenceValue = awaken;
        });
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Final del capítulo II instalado en N2_CabanaAlmacen.");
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
    static void Document(string id, string title, string body, string propName)
    {
        var found = GameObject.Find(propName);
        if (found == null || found.GetComponent<SpriteRenderer>() == null) throw new InvalidOperationException("No se encontró el objeto '" + propName + "' en el almacén.");
        var art = found.GetComponent<SpriteRenderer>();
        var d = ScriptableObject.CreateInstance<DocumentDefinition>();
        d.title = title; d.body = body;
        AssetDatabase.CreateAsset(d, Story + id + ".asset");
        var o = new GameObject("Examinar — " + title, typeof(ForestDocument));
        o.transform.SetParent(decor, false);
        o.transform.position = (Vector2)art.transform.position + Vector2.down * .5f;
        Set(o.GetComponent<ForestDocument>(), s => { s.FindProperty("document").objectReferenceValue = d; s.FindProperty("range").floatValue = 1.15f; });
        Target(o.GetComponent<ForestDocument>(), art);
    }
    static DialogueSequence Dialogue(string id, params string[] lines)
    {
        var d = ScriptableObject.CreateInstance<DialogueSequence>();
        d.lines = lines.Select(l =>
        {
            int i = l.IndexOf('|');
            return new DialogueLine { speaker = l.Substring(0, i), text = l.Substring(i + 1), soundCue = "" };
        }).ToArray();
        AssetDatabase.CreateAsset(d, Story + id + ".asset");
        return d;
    }
    static void Lamp(string name, Vector2 p, float strength, float radius, Color color)
    {
        var o = new GameObject(name, typeof(Light2D));
        o.transform.SetParent(decor, false); o.transform.position = p;
        var l = o.GetComponent<Light2D>();
        l.lightType = Light2D.LightType.Point; l.color = color; l.intensity = strength; l.pointLightOuterRadius = radius; l.pointLightInnerRadius = .12f;
    }
}
