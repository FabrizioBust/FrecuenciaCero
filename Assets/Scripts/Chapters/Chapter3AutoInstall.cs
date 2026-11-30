using System.IO;
using UnityEditor;
using UnityEngine;

// Ofrece construir la escena del capítulo III la primera vez que Unity compila este paquete.
[InitializeOnLoad]
public static class Chapter3AutoInstall
{
    const string Scene = "Assets/Scenes/Nivel03/N3_Funicular.unity";
    static Chapter3AutoInstall() { EditorApplication.delayCall += Run; }
    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
        if (File.Exists(Scene) || SessionState.GetBool("FC_Ch3Asked", false)) return;
        SessionState.SetBool("FC_Ch3Asked", true);
        if (!EditorUtility.DisplayDialog("Frecuencia Cero", "Falta la escena del capítulo III (Descenso en funicular).\n\n¿Construirla ahora? Se añadirá a Build Settings.", "Construir ahora", "Más tarde")) return;
        try { LateChaptersBuilder.BuildChapter3(); }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo construir el capítulo III: " + e);
            EditorUtility.DisplayDialog("Frecuencia Cero", "No se pudo construir el capítulo III:\n" + e.Message, "Aceptar");
        }
    }
}
