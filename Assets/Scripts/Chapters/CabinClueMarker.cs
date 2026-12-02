using UnityEngine;
using UnityEngine.UI;

namespace FrecuenciaCero
{
    // A small unlit paper marker on the reachable side of the existing furniture.
    // No colliders, lights, noise or new input: ForestDocument still owns interaction.
    [DisallowMultipleComponent, RequireComponent(typeof(ForestDocument))]
    public sealed class CabinClueMarker : MonoBehaviour
    {
        private ForestDocument document;
        private Transform leo;
        private Canvas canvas;
        private Text label;
        private int index;
        public bool IsVisible => canvas != null && canvas.enabled;
        private static readonly string[] Marks = { "I", "II", "III", "IV" };

        private void Start()
        {
            document = GetComponent<ForestDocument>();
            index = CabinClues.IndexOf(document.DocumentName);
            if (index < 0) { enabled = false; return; }
            var movement = FindAnyObjectByType<LeoMovement>();
            leo = movement != null ? movement.transform : null;
            var root = new GameObject("Marca de pista " + Marks[index], typeof(RectTransform), typeof(Canvas));
            root.transform.SetParent(transform, false);
            canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 30000;
            var rect = root.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(130, 48);
            rect.localScale = Vector3.one * .006f;
            var plate = new GameObject("Etiqueta", typeof(RectTransform), typeof(Image));
            plate.transform.SetParent(root.transform, false);
            var pr = plate.GetComponent<RectTransform>(); pr.sizeDelta = new Vector2(130, 48);
            var image = plate.GetComponent<Image>(); image.color = new Color(.035f, .045f, .045f, .86f); image.raycastTarget = false;
            var edge = plate.AddComponent<Outline>(); edge.effectColor = new Color(.66f, .62f, .43f, .7f); edge.effectDistance = new Vector2(1, -1);
            var text = new GameObject("Marca", typeof(RectTransform), typeof(Text)); text.transform.SetParent(root.transform, false);
            label = text.GetComponent<Text>(); label.rectTransform.sizeDelta = new Vector2(128, 46);
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); label.fontSize = 22;
            label.alignment = TextAnchor.MiddleCenter; label.raycastTarget = false;
        }
        private void LateUpdate()
        {
            if (canvas == null) return;
            canvas.transform.position = (Vector3)document.InteractionPoint + new Vector3(0, .25f, 0);
            bool nearby = leo != null && Vector2.Distance(leo.position, document.InteractionPoint) < 5.5f;
            canvas.enabled = nearby && !CabinClues.Found(index) && !GameplayPause.IsPaused;
            var director = FindAnyObjectByType<NarrativeDirector>();
            if (director != null && director.IsOpen) canvas.enabled = false;
            var interaction = director != null ? director.GetComponent<PlayerInteraction>() : null;
            bool focused = interaction != null && interaction.FocusTarget == document;
            label.text = Marks[index] + (focused ? " · E" : " · PISTA");
            label.color = focused ? new Color(.98f, .91f, .65f) : new Color(.72f, .73f, .61f);
        }
    }
}
