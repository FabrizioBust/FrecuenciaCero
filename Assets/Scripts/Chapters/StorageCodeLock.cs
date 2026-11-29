using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrecuenciaCero
{
    public sealed class StorageCodeLock : MonoBehaviour
    {
        public const string CorrectCode = "4729";
        public static bool AnyOpen { get; private set; }

        [SerializeField] private CabinRoomDoor linkedDoor;
        private SurvivalPlayer leo;
        private bool isOpen, previousMovement, unlocking;
        private string entry = string.Empty;
        private string feedback = string.Empty;
        private float feedbackUntil;
        private System.IDisposable hiddenHud;
        private AudioSource clickAudio;
        private AudioClip clickClip, unlockClip, errorClip;
        private GUIStyle heading, body, digitStyle, buttonStyle, hintStyle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => AnyOpen = false;

        private void Awake()
        {
            clickAudio = gameObject.AddComponent<AudioSource>();
            clickAudio.playOnAwake = false;
            clickAudio.loop = false;
            clickAudio.spatialBlend = 0f;
            clickClip = MakeTone(780f, .04f, .18f);
            unlockClip = MakeTone(520f, .16f, .24f);
            errorClip = MakeTone(190f, .18f, .22f);
        }

        public void Open(SurvivalPlayer player)
        {
            if (isOpen || AnyOpen || player == null || RetenMission.Session.Chapters.StorageUnlocked) return;
            leo = player;
            isOpen = AnyOpen = true;
            unlocking = false;
            entry = string.Empty;
            feedback = string.Empty;
            previousMovement = leo.GetComponent<LeoMovement>().enabled;
            leo.Cinematic = true;
            leo.GetComponent<LeoMovement>().enabled = false;
            leo.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            hiddenHud = HudVisibility.HideForCinematic();
        }

        private void Update()
        {
            if (!isOpen || unlocking || GameplayPause.IsPaused) return;
            var k = Keyboard.current;
            if (k == null) return;

            if (k.escapeKey.wasPressedThisFrame) { StartCoroutine(CloseNextFrame()); return; }
            if (k.backspaceKey.wasPressedThisFrame) { Backspace(); return; }
            if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) { Submit(); return; }

            if (k.digit0Key.wasPressedThisFrame || k.numpad0Key.wasPressedThisFrame) AppendDigit('0');
            else if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) AppendDigit('1');
            else if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) AppendDigit('2');
            else if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) AppendDigit('3');
            else if (k.digit4Key.wasPressedThisFrame || k.numpad4Key.wasPressedThisFrame) AppendDigit('4');
            else if (k.digit5Key.wasPressedThisFrame || k.numpad5Key.wasPressedThisFrame) AppendDigit('5');
            else if (k.digit6Key.wasPressedThisFrame || k.numpad6Key.wasPressedThisFrame) AppendDigit('6');
            else if (k.digit7Key.wasPressedThisFrame || k.numpad7Key.wasPressedThisFrame) AppendDigit('7');
            else if (k.digit8Key.wasPressedThisFrame || k.numpad8Key.wasPressedThisFrame) AppendDigit('8');
            else if (k.digit9Key.wasPressedThisFrame || k.numpad9Key.wasPressedThisFrame) AppendDigit('9');
        }

        private void AppendDigit(char digit)
        {
            if (entry.Length >= 4) return;
            entry += digit;
            PlayClip(clickClip);
        }

        private void Backspace()
        {
            if (entry.Length == 0) return;
            entry = entry.Substring(0, entry.Length - 1);
            PlayClip(clickClip);
        }

        private void Submit()
        {
            if (entry.Length < 4)
            {
                feedback = "Introduce los 4 dígitos.";
                feedbackUntil = Time.unscaledTime + 1.5f;
                PlayClip(errorClip);
                return;
            }
            if (entry == CorrectCode)
            {
                unlocking = true;
                feedback = "CERRADURA DESBLOQUEADA";
                feedbackUntil = Time.unscaledTime + 2f;
                PlayClip(unlockClip);
                RetenMission.Session.UnlockCabinStorage();
                StartCoroutine(CloseAfterUnlock());
                return;
            }
            feedback = "CÓDIGO INCORRECTO";
            feedbackUntil = Time.unscaledTime + 1.5f;
            entry = string.Empty;
            PlayClip(errorClip);
        }

        private IEnumerator CloseAfterUnlock()
        {
            yield return new WaitForSecondsRealtime(.65f);
            Release();
            SurvivalPlayer.Notify("Almacén desbloqueado.");
        }

        private IEnumerator CloseNextFrame()
        {
            isOpen = false;
            yield return null;
            Release();
        }

        private void Release()
        {
            isOpen = AnyOpen = unlocking = false;
            hiddenHud?.Dispose();
            hiddenHud = null;
            if (leo != null)
            {
                leo.Cinematic = false;
                var movement = leo.GetComponent<LeoMovement>();
                if (movement != null) { movement.enabled = previousMovement; movement.IsBlocked = false; }
            }
        }

        private void OnGUI()
        {
            if (!isOpen || GameplayPause.IsPaused) return;
            EnsureStyles();
            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            int oldDepth = GUI.depth;
            float scale = NarrativePanels.Scale;
            float width = Screen.width / scale, height = Screen.height / scale;
            GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            GUI.depth = -350;

            try
            {
                Rect box = new Rect((width - 250f) / 2f, (height - 245f) / 2f, 250f, 245f);
                NarrativePanels.Panel(box, 1f);
                GUI.Label(new Rect(box.x + 14, box.y + 12, box.width - 28, 20), "CANDADO DEL ALMACÉN", heading);

                for (int i = 0; i < 4; i++)
                {
                    Rect slot = new Rect(box.x + 37 + i * 46, box.y + 38, 38, 32);
                    Fill(slot, new Color(.06f, .09f, .09f, .95f));
                    GUI.Label(slot, i < entry.Length ? entry[i].ToString() : "—", digitStyle);
                }

                string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "←", "0", "OK" };
                for (int i = 0; i < keys.Length; i++)
                {
                    int col = i % 3, row = i / 3;
                    Rect btn = new Rect(box.x + 56 + col * 47, box.y + 80 + row * 28, 42, 24);
                    if (GUI.Button(btn, keys[i], buttonStyle) && !unlocking)
                    {
                        if (keys[i] == "←") Backspace();
                        else if (keys[i] == "OK") Submit();
                        else AppendDigit(keys[i][0]);
                    }
                }

                var ch = RetenMission.Session.Chapters;
                string summary = $"Pistas: I[{(ch.HasClue("clue_1") ? "4" : "?")}]  II[{(ch.HasClue("clue_2") ? "7" : "?")}]  III[{(ch.HasClue("clue_3") ? "2" : "?")}]  IV[{(ch.HasClue("clue_4") ? "9" : "?")}]";
                GUI.Label(new Rect(box.x + 12, box.y + 197, box.width - 24, 18), summary, hintStyle);

                if (Time.unscaledTime < feedbackUntil && !string.IsNullOrEmpty(feedback))
                {
                    GUI.color = unlocking ? new Color(.55f, .92f, .65f) : new Color(.92f, .38f, .35f);
                    GUI.Label(new Rect(box.x + 12, box.y + 214, box.width - 24, 16), feedback, hintStyle);
                    GUI.color = Color.white;
                }
                else
                {
                    GUI.Label(new Rect(box.x + 12, box.y + 216, box.width - 24, 16), "Teclado 0-9 · Enter · Esc cerrar", hintStyle);
                }
            }
            finally
            {
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
                GUI.depth = oldDepth;
            }
        }

        private void EnsureStyles()
        {
            if (heading != null) return;
            NarrativePanels.EnsureStyles();
            heading = new GUIStyle(NarrativePanels.Heading) { alignment = TextAnchor.MiddleCenter };
            body = new GUIStyle(NarrativePanels.Body) { alignment = TextAnchor.MiddleCenter };
            digitStyle = new GUIStyle(NarrativePanels.Heading) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
            digitStyle.normal.textColor = new Color(.92f, .95f, .9f);
            hintStyle = new GUIStyle(NarrativePanels.Hint) { alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, fontStyle = FontStyle.Bold };
        }

        private static void Fill(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }

        private void PlayClip(AudioClip clip)
        {
            if (clickAudio == null || clip == null) return;
            clickAudio.volume = MenuPreferences.EffectsVolume * .65f;
            clickAudio.PlayOneShot(clip);
        }

        private static AudioClip MakeTone(float frequency, float seconds, float gain)
        {
            int count = Mathf.RoundToInt(seconds * 22050);
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / 22050f;
                samples[i] = Mathf.Sin(t * Mathf.PI * 2f * frequency) * Mathf.Exp(-t * 16f) * gain;
            }
            var clip = AudioClip.Create("LockTone", count, 1, 22050, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDisable() { if (isOpen || AnyOpen) Release(); }

        private void OnDestroy()
        {
            if (clickClip != null) Destroy(clickClip);
            if (unlockClip != null) Destroy(unlockClip);
            if (errorClip != null) Destroy(errorClip);
        }
    }
}
