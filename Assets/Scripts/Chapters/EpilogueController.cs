using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Epílogo: descenso al amanecer, radio en silencio, antena apagada y luces que se reencienden en la estación.
    public sealed class EpilogueController : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private DialogueSequence radio = null;
        [SerializeField] private Light2D globalLight = null;
        [SerializeField] private Light2D[] stationLights = new Light2D[0];
        [SerializeField] private SpriteRenderer[] windowGlows = new SpriteRenderer[0];
        [SerializeField] private Light2D antennaLight = null;
        [SerializeField] private string endScene = "Assets/Scenes/MainMenu.unity";
        [SerializeField, Min(1f)] private float walkSeconds = 8f;
        private System.IDisposable hud;

        private IEnumerator Start()
        {
            while (RetenTravel.IsLoading) yield return null;
            yield return null;
            if (leo == null) yield break;
            LeoMovement movement = leo.GetComponent<LeoMovement>();
            leo.Cinematic = true;
            movement.enabled = false;
            hud = HudVisibility.HideForCinematic();
            if (antennaLight != null) antennaLight.intensity = 0f;
            for (int i = 0; i < stationLights.Length; i++) if (stationLights[i] != null) stationLights[i].intensity = 0f;
            for (int i = 0; i < windowGlows.Length; i++) if (windowGlows[i] != null) windowGlows[i].color = new Color(1f, .85f, .5f, 0f);
            if (FindAnyObjectByType<ChapterTransitionOverlay>() == null)
            {
                GeneratorGateFade fade = GeneratorGateFade.Create();
                StartCoroutine(fade.Blend(1, 0, 1.5f));
            }
            StartCoroutine(Dawn(22f));
            CinematicWalk walker = leo.GetComponent<CinematicWalk>();
            if (walker == null) walker = leo.gameObject.AddComponent<CinematicWalk>();
            yield return new WaitForSeconds(1.5f);
            yield return walker.Walk(Vector2.right, walkSeconds, 1.1f);
            yield return new WaitForSeconds(.8f);
            yield return LateChapterTravel.Speak(director, radio);
            yield return new WaitForSeconds(2f);
            yield return LightsReturn(3.5f);
            yield return new WaitForSeconds(3f);
            PlayerPrefs.SetInt("FrecuenciaCero.Progress.GameCompleted", 1);
            PlayerPrefs.Save();
            yield return LateChapterTravel.Go(leo, "FRECUENCIA CERO", "FIN", endScene, null);
            if (hud != null) { hud.Dispose(); hud = null; }
        }

        private IEnumerator Dawn(float seconds)
        {
            if (globalLight == null) yield break;
            Color from = globalLight.color, to = new Color(1f, .82f, .65f);
            float startIntensity = globalLight.intensity;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / seconds);
                globalLight.color = Color.Lerp(from, to, k);
                globalLight.intensity = Mathf.Lerp(startIntensity, .85f, k);
                yield return null;
            }
        }

        private IEnumerator LightsReturn(float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0, 1, t / seconds);
                for (int i = 0; i < stationLights.Length; i++) if (stationLights[i] != null) stationLights[i].intensity = 1.2f * k;
                for (int i = 0; i < windowGlows.Length; i++)
                    if (windowGlows[i] != null) windowGlows[i].color = new Color(1f, .85f, .5f, k);
                yield return null;
            }
        }

        private void OnDisable()
        {
            if (hud != null) { hud.Dispose(); hud = null; }
        }
    }
}
