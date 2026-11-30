using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    public static class FunicularTravel
    {
        // Fundido a negro, carga de la escena y revelado al llegar (mismo patrón que las puertas de la cabaña).
        public static IEnumerator Fade(SurvivalPlayer leo, string scenePath, string spawnId)
        {
            GeneratorGateFade fade = GeneratorGateFade.Create();
            yield return fade.Blend(0, 1, .45f);
            FlashlightBattery battery = leo != null ? leo.GetComponentInChildren<FlashlightBattery>() : null;
            FlashlightController flashlight = leo != null ? leo.GetComponentInChildren<FlashlightController>() : null;
            if (RetenTravel.Begin(scenePath, spawnId, battery, flashlight)) { fade.FinishAfterTravel(); yield break; }
            yield return fade.Blend(1, 0, .35f);
            Object.Destroy(fade.gameObject);
        }
    }
}
