using System.IO;
using UnityEditor;
using UnityEngine;

// Ofrece construir (o reconstruir) el capítulo III con los fondos nuevos la primera vez que Unity compila este paquete.
[InitializeOnLoad]
public static class Chapter3AutoInstall
{
    const string NewMarker = "Assets/Scenes/Nivel03/N3_Llegada.unity";
    const string OldScene = "Assets/Scenes/Nivel03/N3_Funicular.unity";
    static Chapter3AutoInstall() { EditorApplication.delayCall += Run; }
    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
        if (File.Exists(NewMarker) || SessionState.GetBool("FC_Ch3v2Asked", false)) return;
        SessionState.SetBool("FC_Ch3v2Asked", true);
        bool hasOld = File.Exists(OldScene);
        string message = hasOld
            ? "El capítulo III ahora usa los fondos nuevos (estación, vagones y llegada).\n\nSe borrará Assets/Scenes/Nivel03 y Assets/Narrative/Nivel03 y se volverá a construir. ¿Continuar?"
            : "Falta construir el capítulo III (Descenso en funicular) con los fondos nuevos.\n\n¿Construirlo ahora? Se añadirá a Build Settings.";
        if (!EditorUtility.DisplayDialog("Frecuencia Cero", message, hasOld ? "Reconstruir" : "Construir ahora", "Más tarde")) return;
        try
        {
            if (hasOld) LateChaptersBuilder.DeleteChapter3();
            LateChaptersBuilder.BuildChapter3();
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo construir el capítulo III: " + e);
            EditorUtility.DisplayDialog("Frecuencia Cero", "No se pudo construir el capítulo III:\n" + e.Message, "Aceptar");
        }
    }
}
