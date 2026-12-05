using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace FrecuenciaCero
{
    // Oscurece todos los mapas jugables (N1_, N2_, N3_, N4_) al cargarlos, sin editar las escenas:
    // reduce la luz global original y añade un tenue brillo alrededor de Leo para no quedarse completamente ciego.
    // En el Editor / Development Build: F9 oscurece y F10 aclara para ajustar el nivel.
    public sealed class DarknessController : MonoBehaviour
    {
        // ---- Ajustes ----
        private const float DefaultFactor = .22f;      // multiplica la luz global original de cada escena
        private const float MinAmbient = .06f;         // luz global mínima resultante
        private const float MaxAmbient = .14f;         // luz global máxima resultante
        private const float GlowIntensity = .22f;      // brillo propio de Leo (0 = ninguno)
        private const float GlowRadius = 1.7f;         // radio del brillo de Leo, en unidades
        private static float factor = DefaultFactor;
        private static bool tuned;
        private AudioSource forestWindSource;
        private AudioClip forestWindClip;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindAnyObjectByType<DarknessController>() != null) return;
            GameObject host = new GameObject("Control de oscuridad", typeof(DarknessController));
            DontDestroyOnLoad(host);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnLoaded;
            var active = SceneManager.GetActiveScene();
            Apply(active);
            UpdateForestAmbience(active.name);
        }
        private void OnDisable() { SceneManager.sceneLoaded -= OnLoaded; forestWindSource?.Stop(); }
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

        private static void Apply(Scene scene)
        {
            if (!scene.IsValid() || !IsGameplay(scene.name)) return;
            foreach (Light2D light in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            {
                if (light.lightType != Light2D.LightType.Global) continue;
                DarknessTag tag = light.GetComponent<DarknessTag>();
                if (tag == null) { tag = light.gameObject.AddComponent<DarknessTag>(); tag.original = light.intensity; }
                float target = tag.original * factor;
                light.intensity = tuned ? Mathf.Clamp01(target) : Mathf.Clamp(target, MinAmbient, MaxAmbient);
            }
            SurvivalPlayer player = FindAnyObjectByType<SurvivalPlayer>();
            if (player == null) return;
            if (scene.name.StartsWith("N3_"))
            {
                // Los fondos del capítulo III se generaron con material sin luz: pasan a reaccionar a la oscuridad y a la linterna.
                SpriteRenderer leoArt = player.GetComponent<SpriteRenderer>();
                if (leoArt != null)
                    foreach (SpriteRenderer renderer in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                        if (renderer.name == "Fondo") renderer.sharedMaterial = leoArt.sharedMaterial;
            }
            if (GlowIntensity > 0f && player.transform.Find("Brillo ambiental de Leo") == null)
            {
                GameObject glow = new GameObject("Brillo ambiental de Leo", typeof(Light2D));
                glow.transform.SetParent(player.transform, false);
                glow.transform.localPosition = new Vector3(0f, .4f, 0f);
                Light2D light = glow.GetComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = new Color(.8f, .86f, 1f);
                light.intensity = GlowIntensity;
                light.pointLightOuterRadius = GlowRadius;
                light.pointLightInnerRadius = .2f;
            }
        }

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
        private static void Nudge(float delta)
        {
            tuned = true;
            factor = Mathf.Clamp(factor + delta, .02f, 1.5f);
            Apply(SceneManager.GetActiveScene());
            SurvivalPlayer.Notify("Brillo ambiental ×" + factor.ToString("0.00") + "  (F9 oscurece · F10 aclara)");
        }
#endif
    }

    // Recuerda la intensidad original de la luz global de cada escena.
    public sealed class DarknessTag : MonoBehaviour
    {
        public float original;
    }
}
