using System.Collections;
using UnityEngine;

namespace FrecuenciaCero
{
    [DefaultExecutionOrder(360)]
    public sealed class InquilinoEncounter : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private NarrativeDirector director;
        [SerializeField] private Inquilino inquilino;
        [SerializeField] private Vector2[] spawnCandidates = { new Vector2(3.2f, 1.4f), new Vector2(-3.2f, 1.4f) };
        [SerializeField] private float arrivalGraceSeconds = 1.4f;
        private bool awakeningInProgress;

        private IEnumerator Start()
        {
            if (inquilino == null) yield break;
            if (!RetenMission.Session.Chapters.InquilinoAwakened) yield break;
            while (RetenTravel.IsLoading) yield return null;
            yield return new WaitForSeconds(arrivalGraceSeconds);
            if (this == null || inquilino == null || inquilino.State != InquilinoState.Dormant) yield break;
            inquilino.Awaken(PickSafeSpawn());
        }

        public void TriggerAwakening()
        {
            if (awakeningInProgress || RetenMission.Session.Chapters.InquilinoAwakened) return;
            StartCoroutine(AwakeningRoutine());
        }

        private IEnumerator AwakeningRoutine()
        {
            awakeningInProgress = true;
            RetenMission.Session.AwakenInquilino();
            if (leo != null)
            {
                leo.Cinematic = true;
                var body = leo.GetComponent<Rigidbody2D>();
                if (body != null) body.linearVelocity = Vector2.zero;
            }

            var audio = FindAnyObjectByType<ChapterAudio>();
            audio?.PlayCue("knock");
            yield return new WaitForSeconds(.9f);

            if (inquilino != null)
                inquilino.Awaken(PickSafeSpawn());

            if (director != null)
            {
                var seq = ScriptableObject.CreateInstance<DialogueSequence>();
                seq.lines = new[]
                {
                    new DialogueLine { speaker = "LEO", text = "¿Qué fue ese golpe...? Alguien acaba de entrar en la cabaña." },
                    new DialogueLine { speaker = "SIGILO", text = "El Inquilino ronda estas habitaciones. Mantén CTRL para caminar lento sin hacer ruido y pulsa F para apagar la linterna si se acerca." }
                };
                bool closed = false;
                director.OpenDialogue(seq, () => closed = true);
                while (!closed) yield return null;
                Destroy(seq);
            }

            if (leo != null) leo.Cinematic = false;
            awakeningInProgress = false;
        }

        private Vector2 PickSafeSpawn()
        {
            Vector2 playerPos = leo != null ? (Vector2)leo.transform.position : Vector2.zero;
            Vector2 best = spawnCandidates != null && spawnCandidates.Length > 0 ? spawnCandidates[0] : new Vector2(3f, 1.2f);
            float bestDist = -1f;
            if (spawnCandidates == null) return best;
            foreach (var candidate in spawnCandidates)
            {
                float d = Vector2.SqrMagnitude(candidate - playerPos);
                if (d > bestDist) { bestDist = d; best = candidate; }
            }
            return best;
        }
    }
}
