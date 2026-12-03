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
        [SerializeField, Min(1f)] private float respawnDelay = 8f;
        private readonly List<TrepadoraSilhouette> shadows = new List<TrepadoraSilhouette>();
        private AudioSource source;
        private bool wasDead;
        private float nextRespawnAt;
        private int lastSpawnSide = 1;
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
            if (wasDead) { ClearShadows(); nextRespawnAt = 0f; wasDead = false; }
            shadows.RemoveAll(s => s == null);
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
                SpawnShadow(shadowPoints[i]);
                SurvivalPlayer.Notify("La luz directa hace retroceder a la sombra.");
            }
            if (nextRespawnAt > 0f && Time.time >= nextRespawnAt && shadows.Count == 0)
            {
                nextRespawnAt = 0f;
                SpawnShadow(PickRelocatedPoint());
            }
        }

        private void SpawnShadow(Vector2 point)
        {
            var obj = new GameObject("Sombra de la galería", typeof(SpriteRenderer), typeof(TrepadoraSilhouette));
            obj.transform.position = point;
            var shadow = obj.GetComponent<TrepadoraSilhouette>();
            shadow.Configure(leo, shadowMaterial);
            shadow.Repelled += () => nextRespawnAt = Time.time + respawnDelay;
            shadows.Add(shadow);
            SpawnedCount++;
        }

        private Vector2 PickRelocatedPoint()
        {
            lastSpawnSide = -lastSpawnSide;
            float x = Mathf.Clamp(leo.transform.position.x + lastSpawnSide * 6.5f, -12f, 15f);
            if (Mathf.Abs(x - leo.transform.position.x) < 4f)
                x = Mathf.Clamp(leo.transform.position.x - lastSpawnSide * 6.5f, -12f, 15f);
            float y = leo.transform.position.y;
            if (shadowPoints.Length > 0)
            {
                Vector2 nearest = shadowPoints[0];
                foreach (var p in shadowPoints)
                    if (Mathf.Abs(p.x - x) < Mathf.Abs(nearest.x - x)) nearest = p;
                y = nearest.y;
            }
            return new Vector2(x, y);
        }
        private void ClearShadows()
        {
            foreach (var shadow in shadows) if (shadow != null) Destroy(shadow.gameObject);
            shadows.Clear();
        }
    }
}
