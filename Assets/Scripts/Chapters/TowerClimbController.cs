using System;
using UnityEngine;

namespace FrecuenciaCero
{
    // Only added to tower traversal scenes. LeoMovement still owns input, walk speed and running.
    [DefaultExecutionOrder(500), RequireComponent(typeof(LeoMovement), typeof(SurvivalPlayer))]
    public sealed class TowerClimbController : MonoBehaviour
    {
        [Serializable] public struct Deck { public float y, minX, maxX; }
        [SerializeField] private Deck[] decks = Array.Empty<Deck>();
        [SerializeField, Min(.1f)] private float climbSpeed = 1.6f;
        private Rigidbody2D body;
        private LeoMovement movement;
        private SurvivalPlayer player;
        private TowerLadder ladder;
        private int deck = -1;
        public bool IsClimbing => ladder != null;
        public int CurrentDeck => deck;
        public int DeckCount => decks.Length;
        public Deck GetDeck(int index) => decks[index];
        public float DeckY(int index) => decks[index].y;
        private void Start()
        {
            body = GetComponent<Rigidbody2D>(); movement = GetComponent<LeoMovement>(); player = GetComponent<SurvivalPlayer>();
            if (decks.Length == 0) { enabled = false; return; }
            SelectDeck();
        }
        private void SelectDeck()
        {
            float best = float.PositiveInfinity;
            for (int i = 0; i < decks.Length; i++)
            {
                float distance = Mathf.Abs(body.position.y - decks[i].y);
                if (distance < best) { best = distance; deck = i; }
            }
            SetCheckpoint();
        }
        private void SetCheckpoint()
        {
            var floor = decks[deck];
            player.SetSafeCheckpoint(new Vector2(Mathf.Clamp(body.position.x, floor.minX + .25f, floor.maxX - .25f), floor.y));
        }
        public bool Mount(TowerLadder candidate)
        {
            if (candidate == null || IsClimbing || !player.CanAct || player.Aiming || !candidate.CanMount(this)) return false;
            ladder = candidate; body.linearVelocity = Vector2.zero;
            SurvivalPlayer.Notify("W/S o flechas: subir y bajar. Puedes detenerte o regresar por la escalera.");
            return true;
        }
        private void FixedUpdate()
        {
            if (body == null || deck < 0) return;
            if (player.Dead) { ladder = null; return; }
            if (!player.CanAct || movement.IsBlocked || player.Aiming) { body.linearVelocity = Vector2.zero; return; }
            if (ladder != null)
            {
                float vertical = body.linearVelocity.y;
                float direction = Mathf.Abs(vertical) > .01f ? Mathf.Sign(vertical) : 0;
                float lower = decks[ladder.LowerDeck].y, upper = decks[ladder.UpperDeck].y;
                float next = body.position.y + direction * climbSpeed * Time.fixedDeltaTime;
                if (direction > 0 && next >= upper || direction < 0 && next <= lower)
                {
                    deck = direction > 0 ? ladder.UpperDeck : ladder.LowerDeck;
                    body.position = new Vector2(ladder.X, decks[deck].y); body.linearVelocity = Vector2.zero;
                    ladder = null; SetCheckpoint();
                }
                else body.linearVelocity = new Vector2((ladder.X - body.position.x) / Time.fixedDeltaTime, direction * climbSpeed);
                return;
            }
            // Retry may have teleported Leo to a different landing. Never snap him to a stale floor.
            if (Mathf.Abs(body.position.y - decks[deck].y) > .65f) SelectDeck();
            var floor = decks[deck];
            float x = Mathf.Clamp(body.position.x, floor.minX, floor.maxX);
            float velocity = body.linearVelocity.x;
            if (x + velocity * Time.fixedDeltaTime < floor.minX || x + velocity * Time.fixedDeltaTime > floor.maxX) velocity = 0;
            body.position = new Vector2(x, floor.y); body.linearVelocity = new Vector2(velocity, 0);
        }
        private void OnDisable() { ladder = null; if (body != null) body.linearVelocity = Vector2.zero; }
    }
}
