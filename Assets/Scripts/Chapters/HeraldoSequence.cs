using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Secuencia final de la torre: aparece el Heraldo, habla, se apaga el sistema y comienza el epílogo.
    public sealed class HeraldoSequence : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private SpriteRenderer heraldo = null;
        [SerializeField] private Light2D[] flicker = new Light2D[0];
        [SerializeField] private Light2D globalLight = null;
        [SerializeField] private LeoImitation imitation = null;
        [SerializeField] private DialogueSequence meeting = null, farewell = null;
        [SerializeField] private string nextScene = "", nextSpawn = "";
        private float[] baseIntensity;
        private System.IDisposable hud;
        public bool Started { get; private set; }

        private void Awake()
        {
            baseIntensity = new float[flicker.Length];
            for (int i = 0; i < flicker.Length; i++) if (flicker[i] != null) baseIntensity[i] = flicker[i].intensity;
            if (heraldo != null) SetAlpha(0f);
        }
        public void Begin()
        {
            if (Started) return;
            if (!LateChapters.Progress.BeginEnding()) return;
            Started = true;
            StartCoroutine(Run());
        }
        private IEnumerator Run()
        {
            leo.Cinematic = true;
            hud = HudVisibility.HideForCinematic();
            if (imitation != null) imitation.gameObject.SetActive(false);
            yield return Flicker(2.4f, 1f);
            yield return FadeHeraldo(0f, .8f, 2.5f);
            yield return LateChapterTravel.Speak(director, meeting);
            LateChapters.Progress.ActivateMaster();
            yield return Flicker(1.6f, .4f);
            yield return LateChapterTravel.Speak(director, farewell);
            yield return FadeHeraldo(.8f, 0f, 2.2f);
            yield return DimAll(2f);
            yield return LateChapterTravel.Go(leo, "EPÍLOGO", "AMANECER EN CIMA DEL ÁGUILA", nextScene, nextSpawn);
            if (hud != null) { hud.Dispose(); hud = null; }
            if (leo != null) leo.Cinematic = false;
        }
        private IEnumerator Flicker(float seconds, float strength)
        {
            float end = Time.time + seconds;
            while (Time.time < end)
            {
                float k = Random.value < .35f ? Random.Range(0f, .25f) : Random.Range(.6f, 1f);
                for (int i = 0; i < flicker.Length; i++) if (flicker[i] != null) flicker[i].intensity = baseIntensity[i] * Mathf.Lerp(1f, k, strength);
                yield return new WaitForSeconds(Random.Range(.03f, .12f));
            }
            for (int i = 0; i < flicker.Length; i++) if (flicker[i] != null) flicker[i].intensity = baseIntensity[i];
        }
        private IEnumerator DimAll(float seconds)
        {
            float startGlobal = globalLight != null ? globalLight.intensity : 0f;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                float k = 1f - Mathf.SmoothStep(0, 1, t / seconds);
                for (int i = 0; i < flicker.Length; i++) if (flicker[i] != null) flicker[i].intensity = baseIntensity[i] * k;
                if (globalLight != null) globalLight.intensity = startGlobal * k;
                yield return null;
            }
        }
        private IEnumerator FadeHeraldo(float from, float to, float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                SetAlpha(Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t / seconds)));
                yield return null;
            }
            SetAlpha(to);
        }
        private void SetAlpha(float alpha)
        {
            if (heraldo == null) return;
            Color c = heraldo.color; c.a = alpha; heraldo.color = c;
        }
        private void OnDisable()
        {
            if (hud != null) { hud.Dispose(); hud = null; }
        }
    }
}
