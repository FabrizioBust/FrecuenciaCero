using UnityEngine;

namespace FrecuenciaCero
{
    // Scene-local natural ambience. Same filtered-noise technique as MountainAtmosphere;
    // no dialogue, music, enemy noise events or changes to the player's sound system.
    [DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
    public sealed class CabinForestAmbience : MonoBehaviour
    {
        [SerializeField, Range(0, .2f)] private float volume = .045f;
        [SerializeField] private Vector2 silenceBetweenGusts = new Vector2(14, 24);
        private AudioSource source;
        private AudioClip wind;
        private float nextGust;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            wind = CreateWind(); source.clip = wind; nextGust = Time.time + 4;
        }
        private void Update()
        {
            if (GameplayPause.IsPaused) return;
            source.volume = volume * MenuPreferences.EffectsVolume;
            if (Time.time < nextGust) return;
            source.Play();
            nextGust = Time.time + wind.length + Random.Range(silenceBetweenGusts.x, silenceBetweenGusts.y);
        }
        private static AudioClip CreateWind()
        {
            const int rate = 22050, seconds = 12;
            var samples = new float[rate * seconds];
            var random = new System.Random(2917);
            float low = 0, mid = 0, peak = .001f;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)rate, noise = (float)random.NextDouble() * 2 - 1;
                low = Mathf.Lerp(low, noise, .018f); mid = Mathf.Lerp(mid, noise, .18f);
                float envelope = Mathf.SmoothStep(0, 1, Mathf.Min(t, seconds - t) / 1.8f);
                float leaves = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * 2.3f)), 6) * .12f;
                samples[i] = (low * .7f + (mid - low) * (.18f + leaves)) * envelope *
                    (.55f + .18f * Mathf.Sin(t * .8f) + .12f * Mathf.Sin(t * 1.7f));
                peak = Mathf.Max(peak, Mathf.Abs(samples[i]));
            }
            for (int i = 0; i < samples.Length; i++) samples[i] *= .62f / peak;
            var clip = AudioClip.Create("Viento suave entre hojas — cabaña", samples.Length, 1, rate, false);
            clip.SetData(samples, 0); return clip;
        }
        private void OnDisable() { if (source != null) source.Stop(); }
        private void OnDestroy() { if (wind != null) Destroy(wind); }
    }
}
