using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FrecuenciaCero
{
    [RequireComponent(typeof(LeoMovement))]
    public sealed class SurvivalPlayer : MonoBehaviour
    {
        [SerializeField, Min(.1f)] private float invulnerability = 1f;
        [SerializeField] private Vector2 safeCheckpoint = new Vector2(-8, 8);
        [SerializeField] private bool forestCheckpoint;
        private LeoMovement movement;
        private SpriteRenderer sprite;
        private NarrativeDirector director;
        private float immuneUntil;
        private float healedUntil;
        private Color originalColor;
        private bool retrying;
        [SerializeField, Tooltip("Opcional: grabación de recarga existente. Vacío si todavía no hay una.")]
        private AudioClip reloadSound;
        private FlashlightBattery flashlightBattery;
        private InputAction reload;
        private AudioSource reloadAudio;
        public bool Dead => RetenMission.Session.Survival.Health <= 0;
        public bool Cinematic { get; set; }
        public bool Aiming { get; set; }
        public bool CanAct => !GameplayPause.InputsBlocked && !Dead && !Cinematic && !RetenTravel.IsLoading && movement.enabled && (director == null || !director.IsOpen);
        public float DeathFade { get; private set; }
        public float HealPulse => Mathf.Clamp01((healedUntil - Time.time) / .55f);
        public static string Notice { get; private set; }
        public static float NoticeUntil { get; private set; }
        public static void Notify(string message) { Notice = message; NoticeUntil = GameplayPause.PresentationTime + 3f; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetNotice() { Notice = null; NoticeUntil = 0; }
        private void Awake()
        {
            movement = GetComponent<LeoMovement>(); sprite = GetComponent<SpriteRenderer>();
            director = FindAnyObjectByType<NarrativeDirector>(); originalColor = sprite.color;
            flashlightBattery = GetComponentInChildren<FlashlightBattery>();
            reload = new InputAction("ReloadFlashlight", InputActionType.Button, "<Keyboard>/r");
        }
        private void OnEnable() => reload?.Enable();
        private void OnDisable() => reload?.Disable();
        private void OnDestroy() => reload?.Dispose();
        private void Update()
        {
            if (GameplayPause.InputsBlocked) return;
            movement.IsBlocked = Dead || Cinematic || Aiming;
            // Healing is visual only: it grants no extra invulnerability and never masks a damage flash.
            sprite.color = Time.time < immuneUntil ? Color.Lerp(originalColor, new Color(1,.25f,.25f), Mathf.PingPong(Time.time * 14, 1)) :
                Time.time < healedUntil ? Color.Lerp(originalColor, new Color(.65f, 1f, .75f), Mathf.Clamp01((healedUntil - Time.time) / .55f)) : originalColor;
            if (Dead) DeathFade = Mathf.MoveTowards(DeathFade, .9f, Time.unscaledDeltaTime * .8f);
            if (Dead && DeathFade > .8f && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame) Retry();
            if (reload.WasPressedThisFrame()) TryReload();
            if (CanAct && !Aiming && Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame) UseMedkit();
        }
        public bool TryReload()
        {
            if (!CanAct || Aiming || flashlightBattery == null) return false;
            if (flashlightBattery.Percent >= 100f) { Notify("La linterna ya está cargada."); return false; }
            if (!RetenMission.Session.Survival.UseBattery()) { Notify("No tienes pilas de repuesto."); return false; }
            flashlightBattery.RestoreCharge(100);
            if (reloadSound != null)
            {
                if (reloadAudio == null)
                {
                    var sound = new GameObject("Recarga de linterna", typeof(AudioSource)); sound.transform.SetParent(transform, false);
                    reloadAudio = sound.GetComponent<AudioSource>(); reloadAudio.playOnAwake = false; reloadAudio.spatialBlend = 0;
                }
                reloadAudio.PlayOneShot(reloadSound, MenuPreferences.EffectsVolume);
            }
            Notify("Linterna recargada."); return true;
        }
        public bool UseMedkit()
        {
            if (!CanAct || Aiming || movement.IsBlocked) return false;
            var inventory = RetenMission.Session.Survival;
            if (inventory.Medkits <= 0) { Notify("No tienes botiquines."); return false; }
            if (inventory.Health >= inventory.MaximumHealth) { Notify("Salud completa. Botiquín conservado."); return false; }
            if (!inventory.UseMedkit()) return false;
            healedUntil = Time.time + .55f;
            Notify("Un corazón recuperado."); return true;
        }
        public bool TakeDamage(int amount = 1)
        {
            if (GameplayPause.IsPaused || Cinematic || Dead || Time.time < immuneUntil || !RetenMission.Session.Survival.Damage(amount)) return false;
            immuneUntil = Time.time + invulnerability;
            if (Dead) { Aiming = false; movement.IsBlocked = true; GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero; }
            return true;
        }
        // New traversal sections can advance the existing retry point without changing inventory.
        public void SetSafeCheckpoint(Vector2 point) { safeCheckpoint = point; forestCheckpoint = true; }
        public void Retry()
        {
            if (!Dead || retrying) return;
            retrying = true; StartCoroutine(RetryRoutine());
        }
        private IEnumerator RetryRoutine()
        {
            var fade = GeneratorGateFade.Create(); yield return fade.Blend(0, 1, .3f);
            RetenMission.Session.Survival.RetryHealth();
            // Collected IDs, spent items, mission and tutorial remain coherent across retries.
            if (forestCheckpoint)
            {
                foreach (var enemy in FindObjectsByType<Escarbador>(FindObjectsSortMode.None)) enemy.ResetAtHideout();
                foreach (var stalker in FindObjectsByType<Inquilino>(FindObjectsSortMode.None)) stalker.ResetPatrol();
                var body = GetComponent<Rigidbody2D>(); body.position = safeCheckpoint; body.linearVelocity = Vector2.zero;
                transform.position = new Vector3(safeCheckpoint.x, safeCheckpoint.y, transform.position.z);
                Physics2D.SyncTransforms(); Camera.main.transform.position = new Vector3(safeCheckpoint.x, safeCheckpoint.y, -10);
                immuneUntil = Time.time + invulnerability; DeathFade = 0; movement.IsBlocked = false;
                yield return fade.Blend(1, 0, .5f); Destroy(fade.gameObject); retrying = false;
            }
            else
            {
                if (RetenTravel.Begin("Assets/Scenes/Nivel01/N1_BosqueAbandonado.unity", "bosque_checkpoint",
                    GetComponentInChildren<FlashlightBattery>(), GetComponentInChildren<FlashlightController>())) fade.FinishAfterTravel();
                else { yield return fade.Blend(1, 0, .3f); Destroy(fade.gameObject); retrying = false; }
            }
        }
    }
}
