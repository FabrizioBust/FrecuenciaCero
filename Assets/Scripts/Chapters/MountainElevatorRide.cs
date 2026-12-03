using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Owns only the short elevator cinematic. Travel still uses RetenTravel's snapshot.
    [DefaultExecutionOrder(400), RequireComponent(typeof(AudioSource))]
    public sealed class MountainElevatorRide : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Transform backdrop;
        [SerializeField] private Light2D cabinLamp;
        [SerializeField] private AudioClip mechanism, failure, impact, interference;
        [SerializeField] private Text subtitle;
        [SerializeField] private string destination = "Assets/Scenes/Nivel03/N3_Cuevas.unity";
        [SerializeField,Min(.5f)] private float framingSize = 2.45f;
        [SerializeField] private Vector2 framingCenter = new Vector2(0,-.8f);
        private AudioSource source;
        private System.IDisposable hud;
        private LeoMovement movement;
        private SmoothCameraFollow follow;
        private ForestCameraBounds bounds;
        private CinematicWalk walker;
        private bool oldMovement, oldFollow, oldBounds, ownsControl;
        private float shake, drift;
        private Vector3 artOrigin, cameraOrigin;
        private PixelPerfectCamera pixelPerfect;
        private SpriteRenderer backdropRenderer;
        private bool oldPixelPerfect;
        private float oldSize;
        private Rect oldViewport;
        public bool ImpactReached { get; private set; }

        private IEnumerator Start()
        {
            while (RetenTravel.IsLoading) yield return null;
            yield return null;
            if (leo == null || worldCamera == null || backdrop == null) yield break;
            if (!Application.CanStreamedLevelBeLoaded(destination))
            { Debug.LogError("Falta habilitar la escena de cuevas: " + destination, this); yield break; }
            source = GetComponent<AudioSource>(); source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            movement = leo.GetComponent<LeoMovement>(); oldMovement = movement.enabled;
            follow = worldCamera.GetComponent<SmoothCameraFollow>(); bounds = worldCamera.GetComponent<ForestCameraBounds>();
            oldFollow = follow != null && follow.enabled; oldBounds = bounds != null && bounds.enabled;
            if (follow != null) follow.enabled = false;
            if (bounds != null) bounds.enabled = false;
            pixelPerfect=worldCamera.GetComponent<PixelPerfectCamera>();oldPixelPerfect=pixelPerfect!=null&&pixelPerfect.enabled;
            oldSize=worldCamera.orthographicSize;oldViewport=worldCamera.rect;
            if(pixelPerfect!=null)pixelPerfect.enabled=false;
            backdropRenderer=backdrop.GetComponent<SpriteRenderer>();
            worldCamera.rect=new Rect(0,0,1,1);ApplyFraming();
            worldCamera.transform.position = new Vector3(framingCenter.x,framingCenter.y,-10);
            cameraOrigin = worldCamera.transform.position; artOrigin = backdrop.position;
            leo.Cinematic = true; leo.Aiming = false; movement.enabled = false; ownsControl = true;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hud = HudVisibility.HideForCinematic();
            walker = leo.GetComponent<CinematicWalk>();
            if (walker == null) walker = leo.gameObject.AddComponent<CinematicWalk>();
            var animator = leo.GetComponent<LeoSpriteAnimator>();
            if (animator != null) animator.Face(Vector2.up);
            yield return walker.Walk(Vector2.up, 1.4f, .8f);
            Say("LEO — Esto debería llevarme de nuevo a la superficie.");
            Play(mechanism);
            yield return Motion(3.1f, .012f, .06f);
            Say("");
            yield return Motion(1.2f, .018f, .06f);
            Play(failure); Play(interference, .3f);
            Say("LEO — Espera... se ha detenido.");
            yield return Motion(1.4f, .035f, 0);
            if (cabinLamp != null) cabinLamp.intensity = .035f;
            Say("LEO — ¡El cable!");
            Play(failure, .85f);
            yield return Motion(.9f, .07f, -.45f);
            var black = GeneratorGateFade.Create();
            yield return black.Blend(0, 1, .12f);
            ImpactReached = true;
            source.Stop(); Play(impact);
            Say("");
            yield return new WaitForSeconds(1.2f);
            FunicularState.MarkSeen("elevator_crashed");
            RetenMission.Session.Objectives.Set("caves_escape", "Encontrar una salida de las cuevas");
            if (RetenTravel.Begin(destination, "cueva_accidente", leo.GetComponentInChildren<FlashlightBattery>(), leo.GetComponentInChildren<FlashlightController>()))
            { black.FinishAfterTravel(); yield break; }
            yield return black.Blend(1, 0, .4f);
            Destroy(black.gameObject); Release();
        }
        private IEnumerator Motion(float seconds, float amount, float velocity)
        {
            shake = amount;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                drift = Mathf.Clamp(drift + velocity * Time.deltaTime, -.25f, .3f);
                if (cabinLamp != null) cabinLamp.intensity = .65f * (1f - .8f * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Time.time * 12.7f)), 18));
                yield return null;
            }
        }
        private void LateUpdate()
        {
            if (!ownsControl || GameplayPause.IsPaused) return;
            ApplyFraming();
            source.volume = MenuPreferences.EffectsVolume * .65f;
            // Small deterministic vibration, no large camera rotation or motion blur.
            worldCamera.transform.position = cameraOrigin + new Vector3(Mathf.Sin(Time.time * 31) * shake, Mathf.Sin(Time.time * 43) * shake * .7f, 0);
            backdrop.position = artOrigin + Vector3.up * drift;
        }
        private void Play(AudioClip clip, float gain = 1) { if (clip != null) source.PlayOneShot(clip, gain); }
        private void Say(string text) { if (subtitle != null) subtitle.text = text; }
        private void ApplyFraming()
        {
            float size=framingSize;
            if(backdropRenderer!=null&&backdropRenderer.sprite!=null)
                size=Mathf.Min(size,(backdropRenderer.sprite.bounds.extents.x*Mathf.Abs(backdrop.lossyScale.x)-.16f)/Mathf.Max(.1f,worldCamera.aspect));
            worldCamera.orthographicSize=Mathf.Max(.5f,size);
        }
        private void Release()
        {
            if (!ownsControl) return;
            ownsControl = false; walker?.Stop(); hud?.Dispose(); hud = null; source?.Stop();
            if (leo != null) { leo.Cinematic = false; movement.enabled = oldMovement; movement.IsBlocked = false; }
            if (follow != null) follow.enabled = oldFollow;
            if (bounds != null) bounds.enabled = oldBounds;
            if(worldCamera!=null){worldCamera.rect=oldViewport;worldCamera.orthographicSize=oldSize;}
            if(pixelPerfect!=null)pixelPerfect.enabled=oldPixelPerfect;
        }
        private void OnDisable() => Release();
    }
}
