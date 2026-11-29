using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // Utilidades compartidas. RetenTravel sigue siendo el único cargador de escenas.
    public static class LateChapterTravel
    {
        // Muestra el rótulo del capítulo, carga la escena y revela al llegar (mismo patrón que ChapterOneEnding).
        public static IEnumerator Go(SurvivalPlayer leo, string title, string subtitle, string scenePath, string spawnId)
        {
            ChapterTransitionOverlay overlay = ChapterTransitionOverlay.Create(title, subtitle);
            yield return overlay.Cover();
            yield return overlay.ShowTitle();
            FlashlightBattery battery = leo != null ? leo.GetComponentInChildren<FlashlightBattery>() : null;
            FlashlightController flashlight = leo != null ? leo.GetComponentInChildren<FlashlightController>() : null;
            if (RetenTravel.Begin(scenePath, spawnId, battery, flashlight))
            {
                overlay.StartCoroutine(RevealAfterArrival(overlay));
                yield break;
            }
            yield return overlay.Reveal();
        }

        private static IEnumerator RevealAfterArrival(ChapterTransitionOverlay overlay)
        {
            while (RetenTravel.IsLoading) yield return null;
            yield return null;
            yield return overlay.Reveal();
        }

        // Abre un diálogo y espera a que termine.
        public static IEnumerator Speak(NarrativeDirector director, DialogueSequence dialogue)
        {
            if (director == null || dialogue == null) yield break;
            while (director.IsOpen) yield return null;
            bool done = false;
            if (!director.OpenDialogue(dialogue, () => done = true)) yield break;
            while (!done) yield return null;
        }
    }
}
