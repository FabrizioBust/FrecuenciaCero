using System.Collections.Generic;
using UnityEngine;

namespace FrecuenciaCero
{
    // One scene controller selects one target; targets never read keys or draw prompts.
    public abstract class WorldInteraction : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public virtual Vector2 InteractionPoint => transform.position;
        public abstract bool IsAvailable(InteractionProbe player);
        public abstract void Interact(NarrativeDirector director);
    }

    public sealed class InteractionProbe
    {
        public Transform Leo { get; }
        public Rigidbody2D Body { get; }
        public Collider2D Feet { get; }
        public Vector2 Position => Feet != null ? (Vector2)Feet.bounds.center : (Vector2)Leo.position;
        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(8);
        private readonly bool visualDiscovery;

        public InteractionProbe(Transform leo, bool visualDiscovery = false)
        {
            this.visualDiscovery = visualDiscovery;
            Leo = leo;
            Body = leo.GetComponent<Rigidbody2D>();
            Feet = leo.GetComponent<Collider2D>();
        }

        public bool CanReach(Vector2 point, float range, Vector2 direction, float halfWidth)
        {
            if (Feet == null || !Feet.enabled) return false;
            // Used only by InteractionOutline to query target state. PlayerInteraction always
            // uses the default probe and keeps the original range, direction and collision rules.
            if (visualDiscovery) return true;
            Vector2 offset = Position - point;
            Vector2 front = direction.sqrMagnitude > .001f ? direction.normalized : Vector2.down;
            if (offset.sqrMagnitude > range * range || Vector2.Dot(offset, front) < -.12f ||
                Mathf.Abs(Vector2.Dot(offset, new Vector2(-front.y, front.x))) > halfWidth) return false;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(Leo.gameObject.layer));
            Physics2D.Linecast(Position, point, filter, hits);
            foreach (RaycastHit2D hit in hits)
                if (hit.collider != null && hit.collider != Feet && hit.rigidbody != Body &&
                    !hit.collider.transform.IsChildOf(Leo)) return false;
            return true;
        }
        public bool WithinDistance(Vector2 point, float range) => visualDiscovery || Vector2.Distance(Position, point) < range;
        public bool HasLineOfSight(Vector2 point, Transform target, Transform artwork)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(Leo.gameObject.layer));
            Physics2D.Linecast(Position, point, filter, hits);
            foreach (var hit in hits)
            {
                var c = hit.collider;
                if (c == null || c == Feet || c.attachedRigidbody == Body || c.transform.IsChildOf(Leo)) continue;
                if (target != null && c.transform.IsChildOf(target) || artwork != null && c.transform.IsChildOf(artwork)) continue;
                return false;
            }
            return true;
        }
    }
}
