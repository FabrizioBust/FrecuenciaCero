using UnityEngine;
namespace FrecuenciaCero
{
    [DefaultExecutionOrder(20), RequireComponent(typeof(LeoMovement), typeof(Rigidbody2D))]
    public sealed class MovementNoise : MonoBehaviour
    {
        [SerializeField] private float walkInterval = .48f, runInterval = .28f, sneakInterval = .72f;
        [SerializeField] private float walkRadius = 6f, runRadius = 13f, sneakRadius = 2.4f;
        [SerializeField, Range(0f, 1f)] private float sneakIntensity = .12f;
        private LeoMovement movement;
        private Rigidbody2D body;
        private Collider2D feet;
        private Vector2 previous;
        private float next;
        public float Level { get; private set; }
        private void Awake() { movement = GetComponent<LeoMovement>(); body = GetComponent<Rigidbody2D>(); feet = GetComponent<Collider2D>(); previous = body.position; }
        private void FixedUpdate()
        {
            float displacement = (body.position - previous).magnitude;
            previous = body.position;
            bool moving = movement.enabled && !movement.IsBlocked && body.linearVelocity.sqrMagnitude > .04f && displacement > .001f && displacement < .5f;
            bool sneaking = movement.IsSneaking;
            bool running = movement.IsRunning;
            Level = moving ? (running ? 1f : sneaking ? sneakIntensity : .45f) : 0f;
            if (!moving) { next = 0; return; }
            if (Time.time < next) return;
            next = Time.time + (running ? runInterval : sneaking ? sneakInterval : walkInterval);
            NoiseEvents.Emit(new NoiseEvent(feet.bounds.center, running ? 1f : sneaking ? sneakIntensity : .45f,
                running ? runRadius : sneaking ? sneakRadius : walkRadius,
                running ? NoiseKind.Run : sneaking ? NoiseKind.Sneak : NoiseKind.Walk));
        }
    }
}
