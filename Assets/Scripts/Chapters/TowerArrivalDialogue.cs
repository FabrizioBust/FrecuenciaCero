using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    // Diálogo de llegada a la torre: se muestra una sola vez por sesión.
    public sealed class TowerArrivalDialogue : MonoBehaviour
    {
        private static bool shown;
        [SerializeField] private NarrativeDirector director = null;
        [SerializeField] private DialogueSequence dialogue = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { shown = false; }

        private IEnumerator Start()
        {
            if (shown || LateChapters.Progress.SwitchesOn > 0) yield break;
            while (RetenTravel.IsLoading) yield return null;
            yield return new WaitForSeconds(2.2f);
            shown = true;
            yield return LateChapterTravel.Speak(director, dialogue);
        }
    }
}
