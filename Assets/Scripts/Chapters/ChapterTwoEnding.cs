using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    public sealed class ChapterTwoEnding : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private ChapterAudio audioCues;
        [SerializeField] private Canvas view;
        [SerializeField] private CanvasGroup blackout, closingCard;
        [SerializeField] private Button continueButton;
        private bool begun, returning;
        private bool previousMovement;
        private System.IDisposable hiddenHud;
        public bool IsPlaying => begun && !CardReady;
        public bool CardReady { get; private set; }

        private void Awake()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(ReturnToMenu);
                continueButton.interactable = false;
            }
            if (blackout != null) blackout.alpha = 0;
            if (closingCard != null) closingCard.alpha = 0;
            if (view != null) view.gameObject.SetActive(false);
        }

        public void Begin()
        {
            if (begun || leo == null || leo.Dead || RetenTravel.IsLoading) return;
            begun = true;
            var movement = leo.GetComponent<LeoMovement>();
            previousMovement = movement != null && movement.enabled;
            leo.Cinematic = true;
            leo.Aiming = false;
            if (movement != null) movement.enabled = false;
            var body = leo.GetComponent<Rigidbody2D>();
            if (body != null) body.linearVelocity = Vector2.zero;
            hiddenHud = HudVisibility.HideForCinematic();
            if (view != null) view.gameObject.SetActive(true);
            StartCoroutine(Sequence());
        }

        private IEnumerator Sequence()
        {
            audioCues?.PlayCue("knock");
            yield return new WaitForSecondsRealtime(.65f);
            yield return Blend(blackout, 1f, 2.2f);
            RetenMission.Session.CompleteLevelTwo();
            yield return Blend(closingCard, 1f, .9f);
            CardReady = true;
            if (continueButton != null)
            {
                continueButton.interactable = true;
                if (EventSystem.current != null) continueButton.Select();
            }
        }

        public void ReturnToMenu()
        {
            if (!CardReady || returning) return;
            returning = true;
            if (continueButton != null) continueButton.interactable = false;
            StartCoroutine(ExitRoutine());
        }

        private IEnumerator ExitRoutine()
        {
            yield return Blend(closingCard, 0f, .5f);
            RetenMission.ResetSession();
            RetenTravel.Reset();
            HudVisibility.ResetSession();
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }

        private static IEnumerator Blend(CanvasGroup group, float target, float duration)
        {
            if (group == null) yield break;
            float origin = group.alpha;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(origin, target, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            group.alpha = target;
        }

        private void OnDisable()
        {
            hiddenHud?.Dispose();
            hiddenHud = null;
            if (begun && !returning && leo != null)
            {
                leo.Cinematic = false;
                var movement = leo.GetComponent<LeoMovement>();
                if (movement != null) movement.enabled = previousMovement;
            }
        }
    }
}
