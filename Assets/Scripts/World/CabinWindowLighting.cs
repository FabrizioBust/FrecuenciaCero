using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FrecuenciaCero
{
    // Presentation only: all panes follow the original prologue's window fade.
    [DefaultExecutionOrder(400), DisallowMultipleComponent]
    public sealed class CabinWindowLighting : MonoBehaviour
    {
        [SerializeField] private Light2D storyWindow;
        [SerializeField] private float originalIntensity = .32f;
        [SerializeField] private Light2D[] extraWindows;
        [SerializeField] private SpriteRenderer[] darkPanes;
        [SerializeField] private SpriteRenderer[] windowGlows;

        private void LateUpdate()
        {
            if (storyWindow == null) return;
            float amount = Mathf.Clamp01(storyWindow.intensity / Mathf.Max(.001f, originalIntensity));
            foreach (var light in extraWindows)
                if (light != null) light.intensity = .085f * amount;
            foreach (var pane in darkPanes)
                if (pane != null) pane.color = new Color(.008f, .012f, .016f, 1 - amount);
            foreach (var glow in windowGlows)
                if (glow != null) glow.color = new Color(1, .63f, .3f, .24f * amount);
        }
    }
}
