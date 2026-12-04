using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    /// <summary>
    /// Eco de la Torre: patrulla las plataformas de la torre final y bloquea el paso.
    /// Se disuelve al apuntarle con la linterna o al recibir un pulso del M-80,
    /// reapareciendo después en otra plataforma.
    /// </summary>
    [DefaultExecutionOrder(260)]
    public sealed class TowerSignalSentinel : MonoBehaviour
    {
        [SerializeField] private float patrolSpeed = 1.15f, chaseSpeed = 1.85f, contactRadius = 0.55f;
        [SerializeField, Min(0.1f)] private float lightExposureSeconds = 2.4f, respawnDelay = 9f;

        private SurvivalPlayer leo;
        private TowerClimbController climber;
        private FlashlightController flashlight;
        private SpriteRenderer art;
        private Light2D aura;

        private int currentDeck = 1;
        private int patrolDirection = 1;
        private float exposure, fadeProgress = 1f, respawnAt, nextAttackAt;
        private bool dormant;

        public bool IsPresent => !dormant;

        public void Configure(SurvivalPlayer player, TowerClimbController towerClimber, Sprite sprite, Material material)
        {
            leo = player;
            climber = towerClimber;
            flashlight = player != null ? player.GetComponentInChildren<FlashlightController>() : null;

            art = GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
            if (sprite != null) art.sprite = sprite;
            if (material != null) art.sharedMaterial = material;
            art.color = new Color(0.28f, 0.06f, 0.14f, 0.88f);

            var lightObj = new GameObject("Aura de Eco de la Torre", typeof(Light2D));
            lightObj.transform.SetParent(transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            aura = lightObj.GetComponent<Light2D>();
            aura.lightType = Light2D.LightType.Point;
            aura.color = new Color(0.85f, 0.18f, 0.32f);
            aura.intensity = 0.45f;
            aura.pointLightOuterRadius = 1.8f;
            aura.pointLightInnerRadius = 0.1f;

            SpawnOnOtherDeck(preferDifferentDeck: false);
        }

        private void Update()
        {
            if(LateChapters.Progress.Finale.TransmissionRestored){gameObject.SetActive(false);return;}
            if (GameplayPause.InputsBlocked || leo == null || climber == null || climber.DeckCount < 2) return;

            if (leo.Dead)
            {
                dormant = true;
                respawnAt = Time.time + 5f;
                UpdateVisual(0f);
                return;
            }

            if (dormant)
            {
                UpdateVisual(0f);
                if (leo.CanAct && Time.time >= respawnAt)
                    SpawnOnOtherDeck(preferDifferentDeck: true);
                return;
            }

            if (flashlight == null) flashlight = leo.GetComponentInChildren<FlashlightController>();

            bool illuminated = leo.CanAct && !leo.Cinematic && flashlight != null &&
                flashlight.IsIlluminating(transform.position + new Vector3(0f, 0.5f, 0f), leo.transform, transform, 15f, true);

            exposure = illuminated ? exposure + Time.deltaTime : Mathf.Max(0f, exposure - Time.deltaTime * 0.6f);
            if (exposure >= lightExposureSeconds)
            {
                Dispel();
                return;
            }

            fadeProgress = Mathf.MoveTowards(fadeProgress, 1f, Time.deltaTime * 1.4f);
            MoveOnDeck(illuminated);
            CheckContact();
            UpdateVisual(fadeProgress);
        }

        private void MoveOnDeck(bool slowedByLight)
        {
            var deck = climber.GetDeck(currentDeck);
            float minX = deck.minX + 0.45f;
            float maxX = deck.maxX - 0.45f;
            bool sameDeck = !climber.IsClimbing && climber.CurrentDeck == currentDeck;

            float x = transform.position.x;
            float speed = sameDeck ? chaseSpeed : patrolSpeed;
            if (slowedByLight) speed *= 0.35f;

            if (sameDeck && leo.CanAct)
            {
                float targetX = Mathf.Clamp(leo.transform.position.x, minX, maxX);
                float nextX = Mathf.MoveTowards(x, targetX, speed * Time.deltaTime);
                if (Mathf.Abs(targetX - x) > 0.02f) art.flipX = targetX < x;
                x = nextX;
            }
            else
            {
                x += patrolDirection * speed * Time.deltaTime;
                if (x >= maxX) { x = maxX; patrolDirection = -1; }
                else if (x <= minX) { x = minX; patrolDirection = 1; }
                art.flipX = patrolDirection < 0;
            }

            transform.position = new Vector3(x, deck.y, transform.position.z);
            art.sortingOrder = Mathf.RoundToInt(-deck.y * 32f) - 1;
        }

        private void CheckContact()
        {
            if (!leo.CanAct || leo.Cinematic || climber.IsClimbing || climber.CurrentDeck != currentDeck) return;
            if (Time.time < nextAttackAt) return;
            if (Vector2.Distance(transform.position, leo.transform.position) <= contactRadius)
            {
                nextAttackAt = Time.time + 2.2f;
                leo.TakeDamage(1);
            }
        }

        public bool ReceiveCounterfrequency(Vector2 origin, float radius)
        {
            if (dormant || Vector2.Distance(origin, transform.position) > radius) return false;
            Dispel();
            return true;
        }

        private void Dispel()
        {
            dormant = true;
            exposure = 0f;
            fadeProgress = 0f;
            respawnAt = Time.time + respawnDelay;
            UpdateVisual(0f);
        }

        private void SpawnOnOtherDeck(bool preferDifferentDeck)
        {
            int maxIndex = Mathf.Max(1, climber.DeckCount - 2); // avoid ground (0) and very top exit
            int candidate = Random.Range(1, maxIndex + 1);
            if (preferDifferentDeck && maxIndex > 1 && candidate == currentDeck)
                candidate = (candidate % maxIndex) + 1;

            currentDeck = Mathf.Clamp(candidate, 0, climber.DeckCount - 1);
            var deck = climber.GetDeck(currentDeck);
            float left = deck.minX + 0.6f, right = deck.maxX - 0.6f;
            float spawnX = leo != null && Mathf.Abs(leo.transform.position.x - left) > Mathf.Abs(leo.transform.position.x - right)
                ? left : right;

            transform.position = new Vector3(spawnX, deck.y, 0f);
            patrolDirection = spawnX <= (left + right) * 0.5f ? 1 : -1;
            dormant = false;
            exposure = 0f;
            fadeProgress = 0f;
            nextAttackAt = Time.time + 1.5f;
        }

        private void UpdateVisual(float alpha)
        {
            if (art != null)
            {
                float reaction = Mathf.Clamp01(exposure / lightExposureSeconds);
                Color baseCol = new Color(0.28f, 0.06f, 0.14f, 0.88f * alpha);
                Color litCol = new Color(0.9f, 0.65f, 0.72f, 0.65f * alpha);
                art.color = Color.Lerp(baseCol, litCol, reaction);
                art.enabled = alpha > 0.01f;
            }
            if (aura != null)
            {
                aura.enabled = alpha > 0.01f;
                aura.intensity = 0.45f * alpha;
            }
        }
    }
}
