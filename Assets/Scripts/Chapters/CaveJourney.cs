using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FrecuenciaCero
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class CaveJourney : MonoBehaviour
    {
        [SerializeField] private SurvivalPlayer leo;
        [SerializeField] private NarrativeDirector director;
        [SerializeField] private DialogueSequence arrival;
        [SerializeField] private Material shadowMaterial;
        [SerializeField] private AudioClip interference;
        [SerializeField] private float[] encounterX = { -4f, 8f };
        [SerializeField] private Vector2[] shadowPoints = { new Vector2(0,-3.8f), new Vector2(12,-3.1f) };
        private readonly List<TrepadoraSilhouette> shadows = new List<TrepadoraSilhouette>();
        private AudioSource source;
        private bool wasDead;
        public int SpawnedCount { get; private set; }

        private IEnumerator Start()
        {
            source = GetComponent<AudioSource>(); source.playOnAwake = false; source.loop = false; source.spatialBlend = 0;
            while (RetenTravel.IsLoading) yield return null;
            yield return new WaitForSeconds(.9f);
            RetenMission.Session.Objectives.Set("caves_escape", "Seguir los cables hasta la salida de las cuevas");
            if (FunicularState.Seen("caves_awake")) yield break;
            FunicularState.MarkSeen("caves_awake");
            yield return LateChapterTravel.Speak(director, arrival);
        }
        private void Update()
        {
            if (leo == null || GameplayPause.IsPaused || RetenTravel.IsLoading) return;
            if (source != null) source.volume = MenuPreferences.EffectsVolume * .22f;
            if (leo.Dead) { wasDead = true; return; }
            if (wasDead) { ClearShadows(); wasDead = false; }
            if (leo.Cinematic || director == null || director.IsOpen) return;
            float x = leo.transform.position.x;
            if (x > -6 && !FunicularState.Seen("caves_cables"))
            {
                FunicularState.MarkSeen("caves_cables");
                SurvivalPlayer.Notify("Los cables continúan por el túnel. Deben llegar hasta la torre.");
                if (interference != null) source.PlayOneShot(interference);
            }
            for (int i = 0; i < Mathf.Min(encounterX.Length, shadowPoints.Length); i++)
            {
                string key = "caves_shadow_" + i;
                if (x < encounterX[i] || FunicularState.Seen(key)) continue;
                // Passing a location never spawns a replacement behind or on top of Leo.
                if (x >= shadowPoints[i].x - .5f) { FunicularState.MarkSeen(key); continue; }
                if (Vector2.Distance(leo.transform.position, shadowPoints[i]) < 2.5f) continue;
                FunicularState.MarkSeen(key);
                var obj = new GameObject("Sombra de la galería", typeof(SpriteRenderer), typeof(TrepadoraSilhouette));
                obj.transform.position = shadowPoints[i];
                var shadow = obj.GetComponent<TrepadoraSilhouette>(); shadow.Configure(leo, shadowMaterial);
                shadows.Add(shadow); SpawnedCount++;
                SurvivalPlayer.Notify("La luz directa hace retroceder a la sombra.");
            }
        }
        private void ClearShadows()
        {
            foreach (var shadow in shadows) if (shadow != null) Destroy(shadow.gameObject);
            shadows.Clear();
        }
    }
}
