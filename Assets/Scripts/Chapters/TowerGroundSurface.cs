using UnityEngine;

namespace FrecuenciaCero
{
    // Dirt footsteps on ground (deck 0), metal grate footsteps on upper tower decks,
    // and ladder climbing sounds when ascending/descending.
    [DisallowMultipleComponent]
    public sealed class TowerGroundSurface : MonoBehaviour
    {
        [SerializeField] private TowerClimbController climber;
        [SerializeField] private LeoFootstepAudio footsteps;

        private Rigidbody2D body;
        private LeoMovement movement;
        private SurvivalPlayer leo;
        private AudioSource metalStepSource, ladderSource;
        private AudioClip metalStepClip, ladderClip;

        private void Awake()
        {
            if (climber != null)
            {
                body = climber.GetComponent<Rigidbody2D>();
                movement = climber.GetComponent<LeoMovement>();
                leo = climber.GetComponent<SurvivalPlayer>();
            }
            metalStepClip = Resources.Load<AudioClip>("Audio/PasosTorreMetal");
            ladderClip = Resources.Load<AudioClip>("Audio/EscaleraTorre");
            metalStepSource = CreateLoopSource("Audio — Pasos torre metal", metalStepClip);
            ladderSource = CreateLoopSource("Audio — Escalera torre", ladderClip);
        }

        private AudioSource CreateLoopSource(string label, AudioClip clip)
        {
            var obj = new GameObject(label, typeof(AudioSource));
            obj.transform.SetParent(transform, false);
            var src = obj.GetComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            return src;
        }

        private void Update()
        {
            if (climber == null) return;
            bool onGround = climber.CurrentDeck == 0 && !climber.IsClimbing;
            if (footsteps != null) footsteps.enabled = onGround;

            bool canHear = !GameplayPause.IsPaused && (leo == null || (!leo.Dead && !leo.Cinematic));

            // Ladder climbing audio
            float vy = body != null ? body.linearVelocity.y : 0f;
            bool climbingNow = canHear && climber.IsClimbing && Mathf.Abs(vy) > 0.05f;
            UpdateLoop(ladderSource, ladderClip, climbingNow, 0.52f, vy > 0f ? 1.04f : 0.94f);

            // Upper metal deck footsteps audio
            bool movingHoriz = body != null && Mathf.Abs(body.linearVelocity.x) > 0.05f;
            bool walkingMetal = canHear && !climber.IsClimbing && climber.CurrentDeck > 0 &&
                movingHoriz && movement != null && movement.enabled && !movement.IsBlocked;
            float stepGain = movement != null && movement.IsSneaking ? 0.22f
                : movement != null && movement.IsRunning ? 0.62f : 0.45f;
            float stepPitch = movement != null && movement.IsSneaking ? 0.78f
                : movement != null && movement.IsRunning ? 1.18f : 1.0f;
            UpdateLoop(metalStepSource, metalStepClip, walkingMetal, stepGain, stepPitch);
        }

        private static void UpdateLoop(AudioSource src, AudioClip clip, bool active, float gain, float pitch)
        {
            if (src == null || clip == null) return;
            src.volume = gain * MenuPreferences.EffectsVolume;
            src.pitch = pitch;
            if (active)
            {
                if (!src.isPlaying) src.Play();
            }
            else if (src.isPlaying)
            {
                src.Pause();
            }
        }

        private void OnDisable()
        {
            if (footsteps != null) footsteps.enabled = false;
            if (metalStepSource != null) metalStepSource.Stop();
            if (ladderSource != null) ladderSource.Stop();
        }
    }
}
