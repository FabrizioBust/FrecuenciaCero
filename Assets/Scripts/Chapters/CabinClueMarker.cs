using UnityEngine;

namespace FrecuenciaCero
{
    // Reuse the furniture silhouette; no floating UI or additional lights.
    [DisallowMultipleComponent, RequireComponent(typeof(ForestDocument))]
    public sealed class CabinClueMarker : MonoBehaviour
    {
        private InteractionOutline outline;
        public bool IsVisible => outline != null && outline.IsHighlighted;
        private void Start()
        {
            var document = GetComponent<ForestDocument>();
            int index = CabinClues.IndexOf(document.DocumentName);
            if (index < 0) return;
            foreach (var candidate in FindObjectsByType<InteractionOutline>())
            {
                if (candidate.Target != document) continue;
                outline = candidate;
                outline.ShowUncollectedClue(index);
                return;
            }
            Debug.LogWarning("Clue has no linked InteractionOutline: " + document.DocumentName, this);
        }
    }
}
