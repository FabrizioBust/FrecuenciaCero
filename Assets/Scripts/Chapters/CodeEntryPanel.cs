using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // Panel numérico modal construido por código (como ChapterTransitionOverlay). Quien lo abre bloquea a Leo.
    // Controles: W/S o flechas arriba/abajo cambian el dígito, A/D o flechas laterales mueven el cursor,
    // teclas 0-9 escriben directamente, Enter confirma y Escape cancela.
    public sealed class CodeEntryPanel : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        private static readonly Key[] DigitKeys = { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
        private static readonly Color Green = new Color(.55f, 1f, .65f), Dim = new Color(.3f, .55f, .36f);
        private Text[] cells;
        private Text message;
        private int[] values;
        private int cursor, openedFrame;
        private string answer;
        private Action success, failure, closed;
        private bool resolved;

        public static CodeEntryPanel Open(string title, string hint, string answer, Action success, Action failure, Action closed)
        {
            if (IsOpen || string.IsNullOrEmpty(answer)) return null;
            GameObject root = new GameObject("Panel de código", typeof(Canvas), typeof(CanvasScaler), typeof(CodeEntryPanel));
            CodeEntryPanel panel = root.GetComponent<CodeEntryPanel>();
            panel.Build(title, hint, answer, success, failure, closed);
            IsOpen = true;
            return panel;
        }

        private void Build(string title, string hint, string correct, Action onSuccess, Action onFailure, Action onClosed)
        {
            answer = correct; success = onSuccess; failure = onFailure; closed = onClosed;
            openedFrame = Time.frameCount;
            values = new int[correct.Length];
            Canvas canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            Image dim = Box("Atenuación", transform, Vector2.zero, new Vector2(4000, 4000), new Color(0, 0, 0, .65f));
            dim.raycastTarget = false;
            Image panel = Box("Panel", transform, Vector2.zero, new Vector2(760, 430), new Color(.04f, .07f, .05f, .96f));
            panel.raycastTarget = false;
            Label(panel.transform, title, 38, new Vector2(0, 160), new Vector2(720, 60), Green);
            Label(panel.transform, hint, 24, new Vector2(0, 100), new Vector2(720, 50), Dim);
            cells = new Text[values.Length];
            float step = 110f, start = -(values.Length - 1) * step * .5f;
            for (int i = 0; i < values.Length; i++)
                cells[i] = Label(panel.transform, "0", 74, new Vector2(start + i * step, 10), new Vector2(100, 110), Green);
            message = Label(panel.transform, "", 28, new Vector2(0, -90), new Vector2(720, 50), Green);
            Label(panel.transform, "W/S cambiar · A/D mover · Enter confirmar · Esc salir", 22, new Vector2(0, -170), new Vector2(720, 40), Dim);
            Refresh();
        }

        private static Image Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position; rect.sizeDelta = size;
            Image image = obj.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static Text Label(Transform parent, string content, int size, Vector2 position, Vector2 box, Color color)
        {
            GameObject obj = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(parent, false);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = position; rect.sizeDelta = box;
            Text text = obj.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size; text.text = content; text.alignment = TextAnchor.MiddleCenter;
            text.color = color; text.raycastTarget = false;
            return text;
        }

        private void Refresh()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].text = i == cursor ? "[" + values[i] + "]" : " " + values[i] + " ";
                cells[i].color = i == cursor ? Green : Dim;
            }
        }

        private void Update()
        {
            if (resolved || GameplayPause.InputsBlocked || Time.frameCount <= openedFrame) return;
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame) { Close(0f); return; }
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) { cursor = Mathf.Max(0, cursor - 1); Refresh(); }
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) { cursor = Mathf.Min(values.Length - 1, cursor + 1); Refresh(); }
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) { values[cursor] = (values[cursor] + 1) % 10; Refresh(); }
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) { values[cursor] = (values[cursor] + 9) % 10; Refresh(); }
            for (int i = 0; i < DigitKeys.Length; i++)
            {
                if (!kb[DigitKeys[i]].wasPressedThisFrame) continue;
                values[cursor] = i;
                if (cursor < values.Length - 1) cursor++;
                Refresh();
            }
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Submit();
        }

        private void Submit()
        {
            string typed = "";
            for (int i = 0; i < values.Length; i++) typed += values[i].ToString();
            resolved = true;
            if (typed == answer)
            {
                message.text = "ACCESO CONCEDIDO"; message.color = Green;
                if (success != null) success();
            }
            else
            {
                message.text = "CLAVE INCORRECTA"; message.color = new Color(1f, .35f, .3f);
                if (failure != null) failure();
            }
            Close(.8f);
        }

        private void Close(float delay)
        {
            resolved = true;
            StartCoroutine(CloseAfter(delay));
        }

        private IEnumerator CloseAfter(float seconds)
        {
            if (seconds > 0) yield return new WaitForSecondsRealtime(seconds);
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            IsOpen = false;
            Action callback = closed;
            closed = null;
            if (callback != null) callback();
        }
    }
}
