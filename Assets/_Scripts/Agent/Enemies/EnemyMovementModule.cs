using System.Collections.Generic;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyMovementModule : Module
    {
        [SerializeField] private Collider2D bodyCollider;
        [Tooltip("벽과 발판의 레이어를 지정합니다.")]
        [SerializeField] private LayerMask terrainLayers;
        [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.1f;
        [SerializeField, Min(0.01f)] private float obstacleCheckDistance = 0.3f;
        [SerializeField, Min(0.01f)] private float horizontalTolerance = 0.06f;

        private const float Skin = 0.04f;

        private readonly List<RaycastHit2D> _hits = new();
        private Rigidbody2D _body;
        private ContactFilter2D _terrainFilter;

        public bool IsGrounded => Ready && _body.linearVelocityY <= 0.1f &&
            CastTerrain(BodyCenter, ProbeSize, Vector2.down, groundCheckDistance + Skin, out _, 0.5f);

        public Vector2 BodyCenter => Ready ? (Vector2)bodyCollider.bounds.center : (Vector2)transform.position;
#if UNITY_EDITOR
        internal Vector3 GizmoBodyCenter => bodyCollider != null ? bodyCollider.bounds.center : transform.position;
#endif
        private Vector2 ProbeSize => Vector2.Max((Vector2)bodyCollider.bounds.size - Vector2.one * Skin, Vector2.one * Skin);
        private bool Ready => isActiveAndEnabled && _body != null && _body.simulated &&
                              bodyCollider != null && bodyCollider.enabled;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _body = owner.GetComponent<Rigidbody2D>();
            if (_body != null && bodyCollider == null)
            {
                foreach (Collider2D candidate in owner.GetComponentsInChildren<Collider2D>())
                {
                    if (candidate.isTrigger || candidate.attachedRigidbody != _body) continue;

                    bodyCollider = candidate;
                    break;
                }
            }

            _terrainFilter = new ContactFilter2D { useTriggers = false };
            _terrainFilter.SetLayerMask(terrainLayers);
        }

        public float MoveOnGroundTowards(float destinationX, float speed, out bool blocked)
        {
            blocked = false;
            if (!IsGrounded || speed <= 0f)
            {
                Stop();
                return 0f;
            }

            float difference = destinationX - _body.position.x;
            if (Mathf.Abs(difference) <= horizontalTolerance)
            {
                Stop();
                return 0f;
            }

            float direction = Mathf.Sign(difference);
            if (!CanMoveOnGround(direction, speed))
            {
                blocked = true;
                Stop();
                return 0f;
            }

            _body.linearVelocityX = direction * Mathf.Min(speed, Mathf.Abs(difference) / Time.fixedDeltaTime);
            return direction;
        }

        public bool CanMoveOnGround(float direction, float speed)
        {
            if (!IsGrounded || Mathf.Approximately(direction, 0f)) return false;

            direction = Mathf.Sign(direction);
            float lookAhead = Mathf.Max(obstacleCheckDistance, Mathf.Max(0f, speed) * Time.fixedDeltaTime + Skin);
            bool wall = CastTerrain(BodyCenter, ProbeSize, Vector2.right * direction, lookAhead, out _, minimumOppositionX: 0.5f);

            Bounds bounds = bodyCollider.bounds;
            Vector2 nextFoot = new(bounds.center.x + direction * (bounds.extents.x + lookAhead), bounds.min.y + Skin);
            return !wall && CastTerrain(nextFoot, Vector2.one * Skin, Vector2.down, groundCheckDistance + Skin * 2f, out _, 0.5f);
        }

        public bool HasClearPath(Vector2 origin, Vector2 destination)
        {
            if (!Ready) return false;

            Vector2 offset = destination - origin;
            return offset.sqrMagnitude < 0.0001f ||
                   !CastTerrain(origin, Vector2.one * Skin, offset.normalized, offset.magnitude, out _);
        }

        private bool CastTerrain(Vector2 origin, Vector2 size, Vector2 direction, float distance,
            out RaycastHit2D nearest, float minimumNormalY = -1f, float minimumOppositionX = -1f)
        {
            nearest = default;
            float nearestDistance = float.PositiveInfinity;
            Physics2D.BoxCast(origin, size, 0f, direction, _terrainFilter, _hits, distance);

            foreach (RaycastHit2D hit in _hits)
            {
                if (hit.collider == null || hit.rigidbody == _body || hit.normal.y < minimumNormalY ||
                    -hit.normal.x * direction.x < minimumOppositionX) continue;

                if (hit.distance < nearestDistance)
                {
                    nearest = hit;
                    nearestDistance = hit.distance;
                }
            }

            return nearest.collider != null;
        }

        public void Stop()
        {
            if (_body != null) _body.linearVelocityX = 0f;
        }

        private void OnDisable() => Stop();
    }
}
