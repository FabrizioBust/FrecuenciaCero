using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;
using FrecuenciaCero;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class MetalFootstepAudioSetup
{
    [MenuItem("Frecuencia Cero/Audio/Conectar pisadas y escaleras metálicas")]
    public static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Detener Play Mode.");
        for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Hay una escena sin guardar; se conserva.");
        var originalScene=SceneManager.GetActiveScene().path;
        const string processed="Assets/Audio/Procesados/Pasos/";
        var palette=AssetDatabase.LoadAssetAtPath<GameSoundPalette>("Assets/Audio/Procesados/PaletaSonidos.asset");
        if(palette==null)throw new InvalidOperationException("Falta la paleta original.");
        var bank=new List<AudioClip[]>();
        foreach(var folder in new[]{"Metal","EscaleraMetal"})
        {
            var clips=new List<AudioClip>();
            foreach(var path in Directory.GetFiles(processed+folder,"*.wav").OrderBy(p=>p))
            {
                AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                var importer=(AudioImporter)AssetImporter.GetAtPath(path);var settings=importer.defaultSampleSettings;
                settings.preloadAudioData=true;settings.loadType=AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.PCM;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                importer.forceToMono=false;importer.defaultSampleSettings=settings;importer.SaveAndReimport();
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(path);if(clip==null||clip.samples<=0)throw new InvalidOperationException("Clip no importado: "+path);clips.Add(clip);
            }
            if(clips.Count!=8)throw new InvalidOperationException("Se esperaban ocho variantes por superficie.");bank.Add(clips.ToArray());
        }
        palette.metal=bank[0];palette.metalLadder=bank[1];EditorUtility.SetDirty(palette);AssetDatabase.SaveAssetIfDirty(palette);
        string report="";
        foreach(var path in new[]{"Assets/Scenes/Nivel03/N3_Ascensor.unity","Assets/Scenes/Nivel04/N4_TorreBase.unity","Assets/Scenes/Nivel04/N4_TorreIntermedia.unity","Assets/Scenes/Nivel04/N4_TorreSuperior.unity","Assets/Scenes/Nivel04/N4_AscensoFinal.unity","Assets/Scenes/Nivel04/N4_ReparacionFinal.unity"})
        {
            var scene=EditorSceneManager.OpenScene(path);
            var objects=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Where(c=>c!=null).ToArray();
            var invariant=objects.Where(c=>!(c is AudioSource)&&!(c is LeoFootstepAudio)&&!(c is FootstepSurfaceMap)&&!(c is TowerGroundSurface))
                .ToDictionary(c=>c.GetEntityId(),c=>EditorJsonUtility.ToJson(c));
            var actor=objects.OfType<SurvivalPlayer>().Single();var foot=actor.GetComponent<LeoFootstepAudio>();
            if(foot==null)foot=actor.gameObject.AddComponent<LeoFootstepAudio>();
            var map=objects.OfType<FootstepSurfaceMap>().FirstOrDefault();if(map==null)map=actor.gameObject.AddComponent<FootstepSurfaceMap>();
            bool ground=scene.name=="N4_TorreBase";
            if(!ground){var data=new SerializedObject(map);data.FindProperty("terrain").intValue=(int)FootstepSurfaceMap.Terrain.Metal;data.ApplyModifiedPropertiesWithoutUndo();}
            // Opening a scene may unload assets held only by a local variable. Resolve the
            // persistent asset again in this scene, then verify its serialized reference.
            var scenePalette=AssetDatabase.LoadAssetAtPath<GameSoundPalette>("Assets/Audio/Procesados/PaletaSonidos.asset");
            if(scenePalette==null)throw new InvalidOperationException("Se perdió la paleta al cambiar de escena.");
            var dataFoot=new SerializedObject(foot);dataFoot.FindProperty("sounds").objectReferenceValue=scenePalette;dataFoot.FindProperty("surfaceMap").objectReferenceValue=map;
            dataFoot.FindProperty("naturalGroundDeck").intValue=ground?0:-1;dataFoot.ApplyModifiedPropertiesWithoutUndo();foot.enabled=true;
            if(new SerializedObject(foot).FindProperty("sounds").objectReferenceValue==null)throw new InvalidOperationException("Paleta sin asignar en "+scene.name);
            var source=actor.GetComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;
            foreach(var c in objects)if(invariant.TryGetValue(c.GetEntityId(),out var before)&&EditorJsonUtility.ToJson(c)!=before)throw new InvalidOperationException("Cambió un componente ajeno al audio: "+c.name+" "+c.GetType().Name);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            report+=scene.name+": audio conectado; componentes ajenos al audio conservados; fuentes en Leo="+actor.GetComponents<AudioSource>().Length+Environment.NewLine;
        }
        if(!string.IsNullOrEmpty(originalScene)&&SceneManager.GetActiveScene().path!=originalScene)EditorSceneManager.OpenScene(originalScene);
        File.WriteAllText("Logs/AudioMetal/Integracion.txt",report);
    }
    [MenuItem("Frecuencia Cero/Audio/Analizar originales de metal")]
    public static void Analyze()
    {
        const string folder = "Logs/AudioMetal";
        Directory.CreateDirectory(folder);
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Detener Play Mode antes de preparar el audio.");
        string report = "";
        foreach (var name in new[] { "Subiendo_escaleras.wav", "Pasosdemetal.flac" })
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Sonidos/" + name);
            if (clip == null || !clip.LoadAudioData()) throw new InvalidOperationException("No importado: " + name);
            var samples = new float[clip.samples * clip.channels];
            if (!clip.GetData(samples, 0)) throw new InvalidOperationException("No decodificable: " + name);
            float peak = 0; double sum = 0;
            foreach (float v in samples) { peak = Mathf.Max(peak, Mathf.Abs(v)); sum += v * v; }
            report += name + "; duration=" + clip.length + "; rate=" + clip.frequency + "; channels=" + clip.channels + "; peak=" + peak + "; RMS=" + Math.Sqrt(sum / samples.Length) + Environment.NewLine;
            using (var w = new BinaryWriter(File.Create(Path.Combine(folder, Path.GetFileNameWithoutExtension(name) + "_Decodificado.wav"))))
            {
                w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + samples.Length * 2); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16); w.Write((short)1); w.Write((short)clip.channels); w.Write(clip.frequency); w.Write(clip.frequency * clip.channels * 2); w.Write((short)(clip.channels * 2)); w.Write((short)16);
                w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(samples.Length * 2);
                foreach (float v in samples) w.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -1, 1) * 32767));
            }
        }
        File.WriteAllText(Path.Combine(folder, "Originales.txt"), report);
    }
}
