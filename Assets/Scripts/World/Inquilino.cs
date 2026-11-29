using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    public enum InquilinoState { Dormant, Patrol, Alert, Investigate, Chase, Search }

    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public sealed class Inquilino : MonoBehaviour
    {
        [SerializeField] private Transform leo;
        [SerializeField] private Vector2[] patrolWaypoints = { new Vector2(2f, .5f), new Vector2(-2f, .5f) };
        [SerializeField] private Rect navigationBounds = new Rect(-6f, -4f, 12f, 8f);
        [SerializeField, Range(0f, 1f)] private float sensitivity = .18f;
        [SerializeField] private float patrolSpeed = 1.3f, investigateSpeed = 1.95f, chaseSpeed = 2.65f;
        [SerializeField] private float darkSightRadius = 2.3f, flashlightSightRadius = 5.2f;
        [SerializeField] private float alertSeconds = .65f, searchSeconds = 4.5f, continuousNoiseWindow = 1.35f;
        [SerializeField] private float stoppingDistance = .5f, searchRadius = 1.15f;
        [SerializeField] private int contactDamage = 1;
        [SerializeField] private Sprite[] stalkFrames;
        [SerializeField] private Light2D auraLight;

        private Rigidbody2D body;
        private Collider2D solid;
        private SpriteRenderer artwork;
        private SurvivalPlayer survival;
        private FlashlightController flashlight;
        private NarrativeDirector director;
        private AudioSource cueSource;
        private AudioClip whisperClip;
        private readonly List<Vector2> path = new List<Vector2>();
        private int waypointIndex, patrolIndex, continuousSteps;
        private float stateSince, lastStep = -100f, nextPath, nextSearch, patrolPauseUntil, animTimer, searchAngle, appearance;
        private Vector2 destination;
        private Color originalColor;
        private bool frozen;

        public InquilinoState State { get; private set; } = InquilinoState.Dormant;
        public Vector2 LastHeard { get; private set; }
        public bool Frozen { get => frozen; set { frozen = value; if (value && body != null) body.linearVelocity = Vector2.zero; } }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            solid = GetComponent<Collider2D>();
            artwork = GetComponent<SpriteRenderer>();
            originalColor = artwork.color;
            if (leo == null) leo = FindAnyObjectByType<LeoMovement>()?.transform;
            if (leo != null)
            {
                survival = leo.GetComponent<SurvivalPlayer>();
                flashlight = leo.GetComponentInChildren<FlashlightController>();
            }
            director = FindAnyObjectByType<NarrativeDirector>();
            BuildCueAudio();
            SetState(InquilinoState.Dormant);
        }

        private void BuildCueAudio()
        {
            cueSource = gameObject.AddComponent<AudioSource>();
            cueSource.playOnAwake = false;
            cueSource.loop = false;
            cueSource.spatialBlend = 0f;
            int count = 11025;
            var samples = new float[count];
            var random = new System.Random(73);
            float low = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / 22050f;
                float env = Mathf.Sin(Mathf.PI * i / count);
                float n = (float)random.NextDouble() * 2f - 1f;
                low = low * .82f + n * .18f;
                samples[i] = (Mathf.Sin(t * Mathf.PI * 2f * 92f) * .12f + low * .24f) * env;
            }
            whisperClip = AudioClip.Create("Inquilino — presencia", count, 1, 22050, false);
            whisperClip.SetData(samples, 0);
        }

        private void OnEnable() => NoiseEvents.Emitted += Hear;

        private void OnDisable()
        {
            NoiseEvents.Emitted -= Hear;
            if (body != null) body.linearVelocity = Vector2.zero;
        }

        public void Awaken(Vector2 spawnPosition)
        {
            if (body == null) Awake();
            body.position = spawnPosition;
            transform.position = new Vector3(spawnPosition.x, spawnPosition.y, transform.position.z);
            body.linearVelocity = Vector2.zero;
            appearance = 0f;
            continuousSteps = 0;
            path.Clear();
            patrolIndex = FarthestWaypointFrom(spawnPosition);
            destination = patrolWaypoints.Length > 0 ? patrolWaypoints[patrolIndex] : spawnPosition;
            SetState(InquilinoState.Patrol);
            PlayPresenceCue(.55f);
        }

        public void ResetPatrol()
        {
            if (body == null) return;
            if (!RetenMission.Session.Chapters.InquilinoAwakened)
            {
                SetState(InquilinoState.Dormant);
                return;
            }
            Vector2 safeSpot = patrolWaypoints != null && patrolWaypoints.Length > 0
                ? patrolWaypoints[FarthestWaypointFrom(leo != null ? (Vector2)leo.position : Vector2.zero)]
                : (Vector2)transform.position;
            Awaken(safeSpot);
        }

        private int FarthestWaypointFrom(Vector2 target)
        {
            if (patrolWaypoints == null || patrolWaypoints.Length == 0) return 0;
            int best = 0;
            float bestDist = -1f;
            for (int i = 0; i < patrolWaypoints.Length; i++)
            {
                float d = Vector2.SqrMagnitude(patrolWaypoints[i] - target);
                if (d > bestDist) { bestDist = d; best = i; }
            }
            return best;
        }

        private void PlayPresenceCue(float scale)
        {
            if (cueSource == null || whisperClip == null) return;
            cueSource.volume = MenuPreferences.EffectsVolume * scale;
            cueSource.PlayOneShot(whisperClip);
        }

        public void Hear(NoiseEvent noise)
        {
            if (IsSimulationFrozen() || State == InquilinoState.Dormant) return;
            if (noise.Intensity < sensitivity || noise.Kind == NoiseKind.Soil || noise.Kind == NoiseKind.Sneak) return;
            if (Vector2.Distance(transform.position, noise.Position) > noise.Radius) return;

            LastHeard = noise.Position;
            bool step = noise.Kind == NoiseKind.Walk || noise.Kind == NoiseKind.Run;
            continuousSteps = step ? (Time.time - lastStep < continuousNoiseWindow ? continuousSteps + 1 : 1) : 0;
            if (step) lastStep = Time.time;
            destination = LastHeard;
            nextPath = 0f;

            if (State == InquilinoState.Patrol || State == InquilinoState.Search)
            {
                SetState(InquilinoState.Alert);
                PlayPresenceCue(.5f);
            }
            else if (continuousSteps >= 2 && step)
            {
                SetState(InquilinoState.Chase);
            }
            else
            {
                SetState(InquilinoState.Investigate);
            }
        }

        private bool IsSimulationFrozen() =>
            GameplayPause.IsPaused || frozen || StorageCodeLock.AnyOpen ||
            (director != null && director.IsOpen) ||
            (survival != null && (survival.Dead || survival.Cinematic));

        private void SetState(InquilinoState state)
        {
            State = state;
            stateSince = Time.time;
            bool visible = state != InquilinoState.Dormant;
            if (artwork != null) artwork.enabled = visible;
            if (solid != null) solid.enabled = visible;
            if (auraLight != null) auraLight.enabled = visible;
            if (state == InquilinoState.Search)
            {
                nextSearch = nextPath = 0f;
                Vector2 offset = body.position - LastHeard;
                searchAngle = Mathf.Atan2(offset.y, offset.x);
            }
            else if (state == InquilinoState.Patrol)
            {
                nextPath = 0f;
                patrolPauseUntil = Time.time + .4f;
                if (patrolWaypoints != null && patrolWaypoints.Length > 0)
                    destination = patrolWaypoints[patrolIndex % patrolWaypoints.Length];
            }
        }

        private bool CanSeeLeo()
        {
            if (leo == null) return false;
            float range = flashlight != null && flashlight.IsOn ? flashlightSightRadius : darkSightRadius;
            Vector2 from = body.position;
            Vector2 to = leo.position;
            float distance = Vector2.Distance(from, to);
            if (distance > range) return false;

            foreach (var hit in Physics2D.LinecastAll(from, to))
            {
                if (hit.collider == null || hit.collider.isTrigger || hit.collider == solid) continue;
                if (hit.collider.GetComponentInParent<LeoMovement>() != null) continue;
                if (hit.collider.GetComponentInParent<Inquilino>() != null) continue;
                return false;
            }
            return true;
        }

        private void FixedUpdate()
        {
            if (State == InquilinoState.Dormant || IsSimulationFrozen())
            {
                body.linearVelocity = Vector2.zero;
                return;
            }

            bool seesLeo = CanSeeLeo();
            if (seesLeo)
            {
                LastHeard = leo.position;
                destination = LastHeard;
                lastStep = Time.time;
                if (State == InquilinoState.Patrol || State == InquilinoState.Search)
                {
                    SetState(InquilinoState.Alert);
                    PlayPresenceCue(.6f);
                }
                else if (State == InquilinoState.Investigate || (State == InquilinoState.Alert && Time.time - stateSince >= alertSeconds))
                {
                    SetState(InquilinoState.Chase);
                }
            }

            if (State == InquilinoState.Alert)
            {
                body.linearVelocity = Vector2.zero;
                if (Mathf.Abs(destination.x - body.position.x) > .05f)
                    artwork.flipX = destination.x < body.position.x;
                if (Time.time - stateSince >= alertSeconds)
                    SetState(seesLeo ? InquilinoState.Chase : InquilinoState.Investigate);
                return;
            }

            if (State == InquilinoState.Chase && !seesLeo && Time.time - lastStep > continuousNoiseWindow)
                SetState(InquilinoState.Investigate);

            if (State == InquilinoState.Search)
            {
                if (Time.time - stateSince > searchSeconds)
                {
                    SetState(InquilinoState.Patrol);
                    return;
                }
                if (Time.time > nextSearch)
                {
                    searchAngle += .8f;
                    destination = LastHeard + new Vector2(Mathf.Cos(searchAngle), Mathf.Sin(searchAngle)) * searchRadius;
                    nextSearch = Time.time + 1.05f;
                    nextPath = 0f;
                }
            }

            if (State == InquilinoState.Patrol)
            {
                if (Time.time < patrolPauseUntil)
                {
                    body.linearVelocity = Vector2.zero;
                    return;
                }
                if (patrolWaypoints != null && patrolWaypoints.Length > 0)
                    destination = patrolWaypoints[patrolIndex % patrolWaypoints.Length];
            }

            float stop = State == InquilinoState.Chase ? .28f : stoppingDistance;
            if (Vector2.Distance(body.position, destination) < stop)
            {
                body.linearVelocity = Vector2.zero;
                if (State == InquilinoState.Patrol)
                {
                    if (patrolWaypoints != null && patrolWaypoints.Length > 1)
                        patrolIndex = (patrolIndex + 1) % patrolWaypoints.Length;
                    patrolPauseUntil = Time.time + .95f;
                    nextPath = 0f;
                }
                else if (State == InquilinoState.Investigate || State == InquilinoState.Chase)
                {
                    SetState(InquilinoState.Search);
                }
                return;
            }

            if (Time.time >= nextPath)
            {
                path.Clear();
                var computed = ForestNavigation.Find(body.position, destination, navigationBounds, solid);
                if (computed.Count > 0) path.AddRange(computed);
                else path.Add(destination);
                waypointIndex = 0;
                nextPath = Time.time + (State == InquilinoState.Chase ? .45f : .95f);
            }

            while (waypointIndex < path.Count && Vector2.Distance(body.position, path[waypointIndex]) < .12f)
                waypointIndex++;

            if (waypointIndex >= path.Count)
            {
                body.linearVelocity = Vector2.zero;
                if (State == InquilinoState.Patrol && patrolWaypoints != null && patrolWaypoints.Length > 1)
                    patrolIndex = (patrolIndex + 1) % patrolWaypoints.Length;
                else if (State != InquilinoState.Patrol && Time.time - stateSince > searchSeconds)
                    SetState(InquilinoState.Patrol);
                return;
            }

            Vector2 direction = (path[waypointIndex] - body.position).normalized;
            float speed = State == InquilinoState.Chase ? chaseSpeed :
                State == InquilinoState.Investigate || State == InquilinoState.Search ? investigateSpeed : patrolSpeed;
            body.linearVelocity = direction * speed;
            if (Mathf.Abs(direction.x) > .05f) artwork.flipX = direction.x < 0f;
        }

        private void LateUpdate()
        {
            if (State == InquilinoState.Dormant)
            {
                appearance = 0f;
                return;
            }
            appearance = Mathf.MoveTowards(appearance, 1f, Time.deltaTime * 1.4f);
            artwork.color = new Color(originalColor.r, originalColor.g, originalColor.b, originalColor.a * appearance);
            artwork.sortingOrder = Mathf.RoundToInt(-transform.position.y * 32f);
            if (stalkFrames != null && stalkFrames.Length > 0)
            {
                animTimer += Time.deltaTime * (body.linearVelocity.sqrMagnitude > .04f ? 5.5f : 1.8f);
                artwork.sprite = stalkFrames[(int)animTimer % stalkFrames.Length];
            }
            if (auraLight != null)
            {
                bool hostile = State == InquilinoState.Chase || State == InquilinoState.Alert;
                auraLight.color = Color.Lerp(auraLight.color, hostile ? new Color(.92f, .34f, .28f) : new Color(.64f, .76f, .86f), Time.deltaTime * 5f);
                auraLight.intensity = (hostile ? .58f : .34f) * appearance * (.92f + Mathf.PerlinNoise(Time.time * 6f, 0f) * .16f);
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (State == InquilinoState.Dormant || IsSimulationFrozen()) return;
            collision.gameObject.GetComponent<SurvivalPlayer>()?.TakeDamage(contactDamage);
        }

        private void OnDestroy()
        {
            if (whisperClip != null) Destroy(whisperClip);
        }
    }
}
