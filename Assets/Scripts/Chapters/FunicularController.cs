using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Dirige los vagones del capítulo III: indicador de velocidad, alarma, Siluetas Trepadoras por las ventanas
    // y, al reparar los 3 frenos, el paso a la estación de llegada.
    public sealed class FunicularController : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo = null;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private FunicularBrakeStation[] stations = new FunicularBrakeStation[0];
        [SerializeField] private Transform[] spawnPoints = new Transform[0];
        [SerializeField] private Light2D alarmLight = null;
        [SerializeField,Range(0,1)] private float alarmIntensityScale = .2f;
        [SerializeField,Range(0,.1f)] private float alarmOverlayOpacity = .025f;
        [SerializeField] private Material silhouetteMaterial = null;
        [SerializeField] private DialogueSequence intro = null, outro = null;
        [SerializeField] private string nextScene = "", nextSpawn = "llegada_inicio";
        [SerializeField, Min(1)] private int maxSilhouettes = 3;
        [SerializeField, Min(1f)] private float spawnInterval = 11f, spawnIntervalWhileRepairing = 7f, firstSpawnDelay = 9f;
        private readonly List<TrepadoraSilhouette> silhouettes = new List<TrepadoraSilhouette>();
        private float nextSpawnAt, retryAt;
        private bool finishing, wasDead, noticed;
        private Text gauge;
        private Image flash;
        // One speed model shared by the HUD and the car's visual/audio presentation.
        public float CurrentSpeedKmh
        {
            get
            {
                var progress=LateChapters.Progress;
                float done=progress.BrakesRepaired/(float)LateChapterProgress.BrakeCount;
                return progress.FunicularCompleted?0:Mathf.Max(0,Mathf.Lerp(64,8,done)+Mathf.Sin(Time.time*7)*1.5f*(1-done));
            }
        }

        private IEnumerator Start()
        {
            LateChapters.Progress.StartFunicular();
            BuildGauge();
            nextSpawnAt = Time.time + firstSpawnDelay;
            while (RetenTravel.IsLoading) yield return null;
            yield return null;
            if (FindAnyObjectByType<ChapterTransitionOverlay>() == null && FindAnyObjectByType<GeneratorGateFade>() == null)
            {
                GeneratorGateFade fade = GeneratorGateFade.Create();
                StartCoroutine(fade.Blend(1, 0, 1f));
            }
            if (LateChapters.Progress.FunicularCompleted || FunicularState.Seen("car_intro")) yield break;
            yield return new WaitForSeconds(1.2f);
            FunicularState.MarkSeen("car_intro");
            yield return LateChapterTravel.Speak(director, intro);
            nextSpawnAt = Time.time + firstSpawnDelay;
        }

        private void Update()
        {
            if (GameplayPause.IsPaused) return;
            LateChapterProgress progress = LateChapters.Progress;
            float done = progress.BrakesRepaired / (float)LateChapterProgress.BrakeCount;
            UpdateGauge(progress, done);
            if (alarmLight != null)
                alarmLight.intensity = Mathf.Lerp(.15f, 1.1f, (Mathf.Sin(Time.time * 5f) + 1f) * .5f) * (1f - .85f * done) * alarmIntensityScale;
            if (leo == null) return;
            if (wasDead && !leo.Dead) { ClearSilhouettes(); nextSpawnAt = Time.time + firstSpawnDelay; }
            wasDead = leo.Dead;
            if (finishing) return;
            if (progress.FunicularCompleted) { if (Time.time >= retryAt) StartCoroutine(Finish()); return; }
            bool repairing = AnyRepairing();
            silhouettes.RemoveAll(s => s == null);
            foreach (TrepadoraSilhouette silhouette in silhouettes) silhouette.Rushing = repairing;
            if (leo.Dead || Time.time < nextSpawnAt || director == null || director.IsOpen) return;
            if (silhouettes.Count < maxSilhouettes) Spawn();
            nextSpawnAt = Time.time + (repairing ? spawnIntervalWhileRepairing : spawnInterval);
        }

        private bool AnyRepairing()
        {
            foreach (FunicularBrakeStation station in stations) if (station != null && station.Repairing) return true;
            return false;
        }

        private void Spawn()
        {
            if (spawnPoints.Length == 0 || leo == null) return;
            var safePoints = new List<Transform>();
            foreach (var candidate in spawnPoints)
                if (candidate != null && Vector2.Distance(candidate.position, leo.transform.position) >= 2f) safePoints.Add(candidate);
            if (safePoints.Count == 0) return;
            Transform point = safePoints[Random.Range(0, safePoints.Count)];
            GameObject obj = new GameObject("Silueta Trepadora", typeof(SpriteRenderer), typeof(TrepadoraSilhouette));
            obj.transform.position = new Vector3(point.position.x, point.position.y, leo.transform.position.z);
            TrepadoraSilhouette silhouette = obj.GetComponent<TrepadoraSilhouette>();
            silhouette.Configure(leo, silhouetteMaterial);
            silhouette.Repelled += () => nextSpawnAt = Mathf.Max(nextSpawnAt, Time.time + 6f);
            silhouettes.Add(silhouette);
            if (!noticed) { noticed = true; SurvivalPlayer.Notify("Algo entra por las ventanas del vagón."); }
        }

        private void ClearSilhouettes()
        {
            foreach (TrepadoraSilhouette silhouette in silhouettes) if (silhouette != null) Destroy(silhouette.gameObject);
            silhouettes.Clear();
        }

        private IEnumerator Finish()
        {
            finishing = true;
            ClearSilhouettes();
            leo.Cinematic = true;
            yield return new WaitForSeconds(1.2f);
            yield return LateChapterTravel.Speak(director, outro);
            if (UnityEngine.SceneManagement.SceneUtility.GetBuildIndexByScenePath(nextScene) < 0)
            {
                SurvivalPlayer.Notify("Falta la escena de llegada del capítulo III (reconstruye el capítulo desde el menú).");
                if (leo != null) leo.Cinematic = false;
                finishing = false; retryAt = Time.time + 8f;
                yield break;
            }
            yield return FunicularTravel.Fade(leo, nextScene, nextSpawn);
            if (leo != null) leo.Cinematic = false;
        }

        // ---------- Indicador de velocidad y destello de alarma (UI por código) ----------
        private void BuildGauge()
        {
            GameObject root = new GameObject("Indicador del funicular", typeof(Canvas), typeof(CanvasScaler));
            root.transform.SetParent(transform, false);
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 29000;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;

            GameObject flashObject = new GameObject("Destello de alarma", typeof(RectTransform), typeof(Image));
            flashObject.transform.SetParent(root.transform, false);
            RectTransform flashRect = flashObject.GetComponent<RectTransform>();
            flashRect.anchorMin = Vector2.zero; flashRect.anchorMax = Vector2.one; flashRect.offsetMin = flashRect.offsetMax = Vector2.zero;
            flash = flashObject.GetComponent<Image>(); flash.color = new Color(.8f, .05f, .05f, 0f); flash.raycastTarget = false;

            GameObject textObject = new GameObject("Velocidad", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(root.transform, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-50f, -170f); rect.sizeDelta = new Vector2(720f, 60f);
            gauge = textObject.GetComponent<Text>();
            gauge.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            gauge.fontSize = 30; gauge.alignment = TextAnchor.MiddleRight; gauge.raycastTarget = false;
        }

        private void UpdateGauge(LateChapterProgress progress, float done)
        {
            if (gauge == null) return;
            float speed = CurrentSpeedKmh;
            gauge.text = "DESCENSO  " + Mathf.Max(0, Mathf.RoundToInt(speed)) + " km/h   ·   FRENOS " + progress.BrakesRepaired + "/" + LateChapterProgress.BrakeCount;
            gauge.color = Color.Lerp(new Color(1f, .3f, .25f), new Color(.5f, 1f, .6f), done);
            if (flash != null) flash.color = new Color(.8f, .05f, .05f, progress.FunicularCompleted ? 0f : (Mathf.Sin(Time.time * 5f) + 1f) * .5f * alarmOverlayOpacity * (1f - done));
        }
    }
}
