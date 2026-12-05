using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace FrecuenciaCero
{
    // Existing lighting owner: night visibility, contextual dawn and the existing fog's light response.
    [DefaultExecutionOrder(900), DisallowMultipleComponent]
    public sealed class DarknessController : MonoBehaviour
    {
        private AudioSource forestWindSource;
        private AudioClip forestWindClip;
        [SerializeField, Range(.05f, 1)] private float ambientFactor = .22f;
        [SerializeField, Range(.025f, .2f)] private float minimumNightAmbient = .08f;
        [SerializeField, Range(.05f, .3f)] private float maximumNightAmbient = .14f;
        [SerializeField, Range(0, .25f)] private float playerGlowIntensity = .065f;
        [SerializeField, Range(.5f, 2)] private float playerGlowRadius = 1.2f;
        [SerializeField, Range(0, 1)] private float flashlightFogClearing = .8f;
        public static float AmbientIntensity { get; private set; } = .1f;
        private readonly List<Light2D> globals = new List<Light2D>();
        private readonly List<Light2D> localLights = new List<Light2D>();
        private static DarknessController owner;
        private readonly List<SpriteRenderer> fog = new List<SpriteRenderer>();
        private SurvivalPlayer player;
        private FlashlightController flashlight;
        private Light2D beam, playerGlow;
        private Material fogMaterial;
        private MaterialPropertyBlock properties;
        private bool gameplay, dawnManaged, tuned;
        private static readonly int Viewer = Shader.PropertyToID("_FogViewer"), BeamPosition = Shader.PropertyToID("_FogBeamPosition"),
            BeamDirection = Shader.PropertyToID("_FogBeamDirection"), BeamSettings = Shader.PropertyToID("_FogBeamSettings"),
            FogDistance = Shader.PropertyToID("_FogDistance");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindAnyObjectByType<DarknessController>() != null) return;
            GameObject host = new GameObject("Control de oscuridad", typeof(DarknessController));
            DontDestroyOnLoad(host);
        }

        private void OnEnable()
        {
            owner = this;
            SceneManager.sceneLoaded += OnLoaded;
            var active = SceneManager.GetActiveScene();
            Apply(active);
            UpdateForestAmbience(active.name);
        }
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnLoaded;
            forestWindSource?.Stop();
            if (owner == this) owner = null;
        }
        private void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            Apply(scene);
            UpdateForestAmbience(scene.name);
        }

        private void UpdateForestAmbience(string sceneName)
        {
            bool isForest = sceneName == "N1_BosqueAbandonado" || sceneName == "N1_ExteriorReten" ||
                            sceneName == "N2_SenderoCabana" || sceneName == "N4_Ascenso";
            if (!isForest)
            {
                if (forestWindSource != null && forestWindSource.isPlaying) forestWindSource.Stop();
                return;
            }
            if (forestWindClip == null) forestWindClip = Resources.Load<AudioClip>("Audio/VientoBosqueRaro");
            if (forestWindClip == null) return;
            if (forestWindSource == null)
            {
                forestWindSource = gameObject.AddComponent<AudioSource>();
                forestWindSource.clip = forestWindClip;
                forestWindSource.loop = true;
                forestWindSource.playOnAwake = false;
                forestWindSource.spatialBlend = 0f;
            }
            forestWindSource.volume = MenuPreferences.EffectsVolume * 0.24f;
            if (!forestWindSource.isPlaying) forestWindSource.Play();
        }

        private static bool IsGameplay(string sceneName)
        {
            return sceneName.StartsWith("N1_") || sceneName.StartsWith("N2_") || sceneName.StartsWith("N3_") || sceneName.StartsWith("N4_");
        }

        private void Apply(Scene scene)
        {
            globals.Clear(); localLights.Clear(); fog.Clear(); player = null; flashlight = null; beam = playerGlow = null;
            gameplay = scene.IsValid() && IsGameplay(scene.name);
            if (!gameplay) { AmbientIntensity = 1; return; }
            // Chapter IV's original controllers own the chronological sunrise; never clamp their daylight.
            dawnManaged = scene.name.StartsWith("N4_");
            foreach (var root in scene.GetRootGameObjects())
            {
                if (player == null) player = root.GetComponentInChildren<SurvivalPlayer>();
                foreach (var light in root.GetComponentsInChildren<Light2D>())
                {
                    if (light.lightType != Light2D.LightType.Global) continue;
                    globals.Add(light);
                    if (!dawnManaged && light.GetComponent<DarknessTag>() == null)
                        light.gameObject.AddComponent<DarknessTag>().original = light.intensity;
                }
            }
            if (player == null) return;
            foreach (var root in scene.GetRootGameObjects()) foreach (var light in root.GetComponentsInChildren<Light2D>())
                if (light.lightType == Light2D.LightType.Point && !light.transform.IsChildOf(player.transform)) localLights.Add(light);
            flashlight = player.GetComponentInChildren<FlashlightController>();
            if (flashlight != null) beam = flashlight.GetComponent<Light2D>();
            if (properties == null) properties = new MaterialPropertyBlock();
            if (fogMaterial == null)
            {
                var shader = Shader.Find("FrecuenciaCero/Cabana/Niebla con linterna");
                if (shader != null) fogMaterial = new Material(shader) { name = "Niebla existente — respuesta a la linterna" };
            }
            foreach (var root in scene.GetRootGameObjects()) foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>())
            {
                bool nightFog = !dawnManaged || scene.name == "N4_Ascenso" || scene.name == "N4_LlegadaTorre" || scene.name == "N4_Caseta";
                if (nightFog && fogMaterial != null && IsFog(renderer.transform))
                { renderer.sharedMaterial = fogMaterial; fog.Add(renderer); }
            }
            if (scene.name.StartsWith("N3_"))
            {
                // Los fondos del capítulo III se generaron con material sin luz: pasan a reaccionar a la oscuridad y a la linterna.
                SpriteRenderer leoArt = player.GetComponent<SpriteRenderer>();
                if (leoArt != null)
                    foreach (SpriteRenderer renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                        if (renderer.name == "Fondo") renderer.sharedMaterial = leoArt.sharedMaterial;
            }
            var existing = player.transform.Find("Brillo ambiental de Leo");
            if (existing != null) playerGlow = existing.GetComponent<Light2D>();
            if (playerGlow == null)
            {
                GameObject glow = new GameObject("Brillo ambiental de Leo", typeof(Light2D));
                glow.transform.SetParent(player.transform, false);
                glow.transform.localPosition = new Vector3(0f, .4f, 0f);
                playerGlow = glow.GetComponent<Light2D>();
                playerGlow.lightType = Light2D.LightType.Point;
                playerGlow.color = new Color(.8f, .86f, 1f);
                playerGlow.pointLightInnerRadius = .2f;
            }
            UpdateLighting();
        }
        private static bool IsFog(Transform t)
        {
            for (; t != null; t = t.parent)
            {
                string name = t.name.ToLowerInvariant();
                if (name.Contains("niebla") || name.Contains("bruma") || name.Contains("cloud") || name.Contains("fog")) return true;
            }
            return false;
        }
        private void LateUpdate() { if (gameplay) UpdateLighting(); }
        public static float LightLevelAt(Vector2 point)
        {
            float level = AmbientIntensity;
            if (owner == null) return level;
            foreach (var light in owner.localLights)
            {
                if (light == null || !light.isActiveAndEnabled || light.intensity <= 0) continue;
                Vector2 delta = point - (Vector2)light.transform.position;
                if (delta.sqrMagnitude >= light.pointLightOuterRadius * light.pointLightOuterRadius ||
                    Vector2.Angle(light.transform.up, delta) > light.pointLightOuterAngle * .5f) continue;
                level += light.intensity * (1 - Mathf.SmoothStep(0, 1, delta.magnitude / Mathf.Max(.01f, light.pointLightOuterRadius)));
            }
            return level;
        }
        private void UpdateLighting()
        {
            AmbientIntensity = 0;
            foreach (var light in globals)
            {
                if (light == null || !light.isActiveAndEnabled) continue;
                if (!dawnManaged)
                {
                    var original = light.GetComponent<DarknessTag>();
                    if (original != null)
                        light.intensity = tuned ? Mathf.Clamp01(original.original * ambientFactor) :
                            Mathf.Clamp(original.original * ambientFactor, minimumNightAmbient, maximumNightAmbient);
                }
                AmbientIntensity = Mathf.Max(AmbientIntensity, light.intensity);
            }
            if (playerGlow != null)
            { playerGlow.intensity = dawnManaged && AmbientIntensity >= .6f ? 0 : playerGlowIntensity; playerGlow.pointLightOuterRadius = playerGlowRadius; }
            if (player == null || beam == null || properties == null) return;
            bool on = flashlight.IsOn && beam.isActiveAndEnabled;
            var settings = new Vector4(beam.pointLightOuterRadius, Mathf.Cos(beam.pointLightOuterAngle * .5f * Mathf.Deg2Rad),
                on ? Mathf.Clamp01(beam.intensity / 1.6f) : 0, flashlightFogClearing);
            foreach (var r in fog)
            {
                if (r == null || !r.enabled) continue;
                r.GetPropertyBlock(properties);
                properties.SetVector(Viewer, player.transform.position);
                properties.SetVector(BeamPosition, beam.transform.position);
                properties.SetVector(BeamDirection, beam.transform.up);
                properties.SetVector(BeamSettings, settings);
                properties.SetVector(FogDistance, new Vector4(2.2f, 9, .24f, 0));
                r.SetPropertyBlock(properties);
            }
        }
        private void OnDestroy() { if (fogMaterial != null) Destroy(fogMaterial); }

        private void Update()
        {
            if (forestWindSource != null)
            {
                if (GameplayPause.IsPaused) { if (forestWindSource.isPlaying) forestWindSource.Pause(); }
                else
                {
                    forestWindSource.volume = MenuPreferences.EffectsVolume * 0.24f;
                    var s = SceneManager.GetActiveScene().name;
                    bool isForest = s == "N1_BosqueAbandonado" || s == "N1_ExteriorReten" || s == "N2_SenderoCabana" || s == "N4_Ascenso";
                    if (isForest && !forestWindSource.isPlaying) forestWindSource.Play();
                }
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.f9Key.wasPressedThisFrame) Nudge(-.04f);
            if (keyboard.f10Key.wasPressedThisFrame) Nudge(.04f);
#endif
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Nudge(float delta)
        {
            tuned = true;
            ambientFactor = Mathf.Clamp(ambientFactor + delta, .02f, 1.5f);
            UpdateLighting();
            SurvivalPlayer.Notify("Brillo ambiental ×" + ambientFactor.ToString("0.00") + "  (F9 oscurece · F10 aclara)");
        }
#endif
    }

    // Recuerda la intensidad original de la luz global de cada escena.
    public sealed class DarknessTag : MonoBehaviour
    {
        public float original;
    }
}
