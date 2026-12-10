using System.Collections.Generic;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    public sealed class EnemyLobProjectile : MonoBehaviour
    {
        [SerializeField] private Transform visual;
        [SerializeField, Min(0.1f)] private float flightDuration = 0.72f;
        [SerializeField, Min(0.05f)] private float arcHeight = 1.05f;
        [SerializeField] private float spinSpeed = 570f;
        [SerializeField, Min(0.01f)] private float flightHitRadius = 0.18f;

        private readonly List<RaycastHit2D> _terrainHits = new();
        private readonly List<RaycastHit2D> _targetHits = new();
        private ContactFilter2D _terrain;
        private ModuleOwner _dealer;
        private Transform _target;
        private Vector2 _origin;
        private Vector2 _landingPoint;
        private Vector2 _position;
        private float _damage;
        private int _step;
        private int _steps;
        private bool _launched;

        public void Launch(ModuleOwner dealer, Transform target, Vector2 landingPoint, float damage, LayerMask terrainLayers)
        {
            _dealer = dealer;
            _target = target;
            _landingPoint = landingPoint;
            _origin = transform.position;
            _position = _origin;
            _damage = damage;
            _terrain = new ContactFilter2D { useTriggers = false };
            _terrain.SetLayerMask(terrainLayers);
            _step = 0;
            _steps = Mathf.Max(1, Mathf.CeilToInt(flightDuration / Time.fixedDeltaTime));
            _launched = true;
        }

        private void FixedUpdate()
        {
            if (!_launched) return;

            Vector2 next = ArcPoint(_origin, _landingPoint, ++_step, _steps);
            Vector2 travel = next - _position;
            float distance = travel.magnitude;
            if (distance > 0f)
            {
                Vector2 direction = travel / distance;
                if (CheckCollision(direction, distance))
                {
                    FinishFlight();
                    return;
                }
            }

            _position = next;
            transform.position = new Vector3(next.x, next.y, transform.position.z);

            if (visual != null) visual.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
            if (_step >= _steps) FinishFlight();
        }

        private bool CheckCollision(Vector2 direction, float distance)
        {
            Physics2D.CircleCast(_position, flightHitRadius, direction, _terrain, _terrainHits, distance);
            float nearestTerrain = float.PositiveInfinity;
            foreach (RaycastHit2D hit in _terrainHits)
            {
                if (hit.collider == null || EnemyDamageUtility.IsTargetCollider(hit.collider, _target)) continue;
                if (_dealer != null && hit.collider.transform.IsChildOf(_dealer.transform)) continue;

                nearestTerrain = Mathf.Min(nearestTerrain, hit.distance);
            }

            Physics2D.CircleCast(_position, flightHitRadius, direction,
                new ContactFilter2D { useTriggers = true }, _targetHits, distance);
            RaycastHit2D targetHit = default;
            float nearestTarget = nearestTerrain;
            foreach (RaycastHit2D hit in _targetHits)
            {
                if (hit.distance >= nearestTarget || !EnemyDamageUtility.IsTargetCollider(hit.collider, _target))
                    continue;

                nearestTarget = hit.distance;
                targetHit = hit;
            }

            if (targetHit.collider != null &&
                EnemyDamageUtility.TryApply(targetHit.collider, _target, _dealer, _damage, targetHit.point, direction))
                return true;

            return nearestTerrain < float.PositiveInfinity;
        }

        private void FinishFlight()
        {
            _launched = false;
            Destroy(gameObject);
        }

        private Vector2 ArcPoint(Vector2 origin, Vector2 end, int step, int steps)
        {
            float t = step / (float)steps;
            return Vector2.Lerp(origin, end, t) + Vector2.up * (4f * arcHeight * t * (1f - t));
        }
    }
}
