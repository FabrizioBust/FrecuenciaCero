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

// Capítulo III — Descenso en funicular. Usa los ayudantes de LateChaptersBuilder.cs.
public static partial class LateChaptersBuilder
{
    [MenuItem("Frecuencia Cero/Capítulo III/Construir escenas")]
    public static void BuildChapter3()
    {
        var paths = new[] { ScenePath(Funicular) };
        Prepare(paths);
        BuildFunicular();
        Register(paths);
        Debug.Log("Capítulo III construido: escena N3_Funicular añadida a Build Settings.");
    }

    // ---------- Capítulo III ----------
    static void BuildFunicular()
    {
        story = Story3;
        float w = 14f, h = 6f; var start = new Vector2(0, -1.2f);
        var scene = Systems(w, h, start, .22f, new Color(.55f, .6f, .7f));
        Block("Suelo del carro", Vector2.zero, new Vector2(w + 1, h + 1.2f), new Color(.17f, .18f, .2f), -2000);
        for (int i = -3; i <= 3; i++) Block("Listón del carro", new Vector2(i * 2f, 0), new Vector2(.08f, h + 1.2f), new Color(.1f, .1f, .12f), -1990);
        Block("Barandilla norte", new Vector2(0, h / 2 + .1f), new Vector2(w + 1, .35f), new Color(.3f, .3f, .33f), -500);
        Block("Barandilla sur", new Vector2(0, -h / 2 - .2f), new Vector2(w + 1, .35f), new Color(.3f, .3f, .33f), -500);
        Block("Barandilla oeste", new Vector2(-w / 2 - .2f, 0), new Vector2(.35f, h + 1.2f), new Color(.3f, .3f, .33f), -500);
        Block("Barandilla este", new Vector2(w / 2 + .2f, 0), new Vector2(.35f, h + 1.2f), new Color(.3f, .3f, .33f), -500);
        Boundary("Colisión norte", new Vector2(0, h / 2), new Vector2(w, .25f));
        Boundary("Colisión sur", new Vector2(0, -h / 2), new Vector2(w, .25f));
        Boundary("Colisión oeste", new Vector2(-w / 2, 0), new Vector2(.25f, h));
        Boundary("Colisión este", new Vector2(w / 2, 0), new Vector2(.25f, h));

        // Paisaje que se desliza fuera del carro
        var scenery = new GameObject("Paisaje en movimiento").transform;
        var rng = new System.Random(7);
        int placed = 0;
        while (placed < 40)
        {
            float x = (float)(rng.NextDouble() * 26 - 13), y = (float)(rng.NextDouble() * 16 - 8);
            if (Mathf.Abs(x) < 7.6f && Mathf.Abs(y) < 3.6f) continue;
            string key = rng.Next(3) == 0 ? "Roca" : "Arbol";
            Sprite sp; SpriteRenderer r;
            if (sprites.TryGetValue(key, out sp))
            {
                var o = new GameObject("Paisaje " + placed, typeof(SpriteRenderer));
                o.transform.SetParent(scenery, false); o.transform.localPosition = new Vector3(x, y, 0);
                float scale = (float)(1.6 + rng.NextDouble() * 1.4);
                o.transform.localScale = new Vector3(scale, scale, 1);
                r = o.GetComponent<SpriteRenderer>(); r.sprite = sp;
            }
            else
            {
                var o = new GameObject("Paisaje " + placed, typeof(SpriteRenderer));
                o.transform.SetParent(scenery, false); o.transform.localPosition = new Vector3(x, y, 0);
                o.transform.localScale = new Vector3(1.2f, 2.2f, 1);
                r = o.GetComponent<SpriteRenderer>(); r.sprite = white;
            }
            r.sharedMaterial = lit; r.color = new Color(.12f, .15f, .17f); r.sortingOrder = -2500;
            placed++;
        }

        // Tres paneles de freno
        var stations = new List<FunicularBrakeStation>();
        for (int i = 0; i < 3; i++)
        {
            float x = -4.5f + i * 4.5f;
            var cabinet = Prop("Panel de freno " + (i + 1), "Armario_Oxido", new Vector2(x, 1.75f), .85f, .4f, new Color(1f, .62f, .25f));
            var o = new GameObject("Reparar — freno " + (i + 1), typeof(FunicularBrakeStation));
            o.transform.SetParent(decor, false); o.transform.position = new Vector2(x, 1.35f);
            var station = o.GetComponent<FunicularBrakeStation>();
            Set(station, s => { s.FindProperty("index").intValue = stations.Count; s.FindProperty("leo").objectReferenceValue = player; s.FindProperty("artwork").objectReferenceValue = cabinet; });
            Target(station, cabinet);
            stations.Add(station);
            Lamp("Lámpara del panel " + (i + 1), new Vector2(x, 2.5f), .55f, 2.6f, new Color(1f, .7f, .4f));
        }
        var alarm = Lamp("Alarma del carro", new Vector2(0, 0), .6f, 9f, new Color(1f, .2f, .15f));
        var spawns = new List<Transform>();
        foreach (var at in new[] { new Vector2(-7.8f, 3.3f), new Vector2(7.8f, 3.3f), new Vector2(-7.8f, -3.3f), new Vector2(7.8f, -3.3f) })
        {
            var t = new GameObject("Punto de aparición de siluetas").transform; t.SetParent(decor, false); t.position = at; spawns.Add(t);
        }
        Pickup("funicular_bateria_01", SupplyKind.Battery, new Vector2(3.2f, -1.9f));
        Pickup("funicular_botiquin_01", SupplyKind.Medkit, new Vector2(-3.2f, -1.9f));
        Arrival("funicular_entrada", start);

        var intro = Dialogue("Funicular_Inicio",
            "LEO|Lleva años sin moverse... y aun así baja.",
            "RADIO|Krrrr... Leo... los frenos... krrr...",
            "LEO|Los frenos están sueltos. Tres paneles. Si no los reparo, esto no se detiene hasta el fondo.",
            "LEO|Y no estoy solo en este carro.");
        var outro = Dialogue("Funicular_Final",
            "LEO|Se detiene. Por fin.",
            "LEO|Allí arriba está la torre. Todo esto empieza y termina ahí.");
        var ctrl = new GameObject("Control del funicular", typeof(FunicularController));
        ctrl.transform.SetParent(decor, false);
        Set(ctrl.GetComponent<FunicularController>(), s =>
        {
            s.FindProperty("leo").objectReferenceValue = player;
            s.FindProperty("director").objectReferenceValue = director;
            FillArray(s.FindProperty("stations"), stations.Cast<UnityEngine.Object>().ToList());
            FillArray(s.FindProperty("spawnPoints"), spawns.Cast<UnityEngine.Object>().ToList());
            s.FindProperty("alarmLight").objectReferenceValue = alarm;
            s.FindProperty("scenery").objectReferenceValue = scenery;
            s.FindProperty("silhouetteMaterial").objectReferenceValue = lit;
            s.FindProperty("intro").objectReferenceValue = intro;
            s.FindProperty("outro").objectReferenceValue = outro;
            s.FindProperty("nextScene").stringValue = ScenePath(Reception);
            s.FindProperty("nextSpawn").stringValue = "torre_entrada";
        });
        Save(scene, Funicular);
    }
}
