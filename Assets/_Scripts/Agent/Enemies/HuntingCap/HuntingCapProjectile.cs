using System.Collections.Generic;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace _Scripts.Agent.Enemies.HuntingCap
{
    [MovedFrom(true, "_Scripts.Agent.Enemies", "Assembly-CSharp", "EnemyLobProjectile")]
    public sealed class HuntingCapProjectile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(0.01f)] private float speed = 9f;
        [SerializeField, Min(0.01f)] private float maxDistance = 8f;
        [SerializeField, Min(0.01f)] private float hitRadius = 0.18f;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.3f;

        private static readonly ContactFilter2D HitFilter = new() { useTriggers = true };
        private readonly List<RaycastHit2D> _hits = new();
        private ModuleOwner _dealer;
        private Transform _target;
        private LayerMask _terrain;
        private Vector2 _origin;
        private float _facing;
        private float _damage;
        private float _distance;
        private float _fadeTime;
        private Color _initialColor;
        private bool _flying;
        private bool _fading;

#if UNITY_EDITOR
        private EnemyDamageGizmos _damageGizmos;
#endif

        public float MaxDistance => maxDistance;
#if UNITY_EDITOR
        internal float GizmoRadius => hitRadius;
#endif

        public void Launch(ModuleOwner dealer, Transform target, float facing, float damage, LayerMask terrain)
        {
            _dealer = dealer;
            _target = target;
            _facing = Mathf.Sign(facing);
            _damage = damage;
            _terrain = terrain;
            _origin = transform.position;
            _distance = 0f;
            _fading = false;
            _flying = true;

#if UNITY_EDITOR
            _damageGizmos = dealer != null ? dealer.GetModule<EnemyCombatContext>()?.DamageGizmos : null;
#endif

            if (spriteRenderer != null) _initialColor = spriteRenderer.color;
        }

        private void FixedUpdate()
        {
            if (!_flying) return;

            float step = Mathf.Min(speed * Time.fixedDeltaTime, maxDistance - _distance);
            if (step > 0f && HitsSomething(step))
            {
                _flying = false;
                Destroy(gameObject);
                return;
            }

            _distance += step;
            transform.position = new Vector3(_origin.x + _facing * _distance, _origin.y, transform.position.z);
            if (_distance < maxDistance) return;

            _flying = false;
            _fading = true;
            _fadeTime = 0f;
        }

        private void Update()
        {
            if (!_fading) return;

            _fadeTime += Time.deltaTime;
            if (spriteRenderer != null)
            {
                Color color = _initialColor;
                color.a *= 1f - Mathf.Clamp01(_fadeTime / fadeDuration);
                spriteRenderer.color = color;
            }

            if (_fadeTime >= fadeDuration) Destroy(gameObject);
        }

        private bool HitsSomething(float distance)
        {
            Vector3 origin = transform.position;
            Vector3 direction = Vector3.right * _facing;
            var impact = Trace(origin, _facing, distance, _dealer, _target, _terrain, _hits);
            RaycastHit2D hit = impact.targetHit;
            bool appliedDamage = hit.collider != null &&
                                 EnemyDamageUtility.TryApply(hit.collider, _target, _dealer, _damage, hit.point, direction);

#if UNITY_EDITOR
            _damageGizmos?.RecordCircleCast(this, origin, direction, distance, hitRadius, appliedDamage, impact.blocked);
#endif
            return appliedDamage || impact.blocked;
        }

        internal bool CanHitTarget(Vector2 origin, float facing, float distance, ModuleOwner dealer,
            Transform target, LayerMask terrain, List<RaycastHit2D> hits)
        {
            return Trace(origin, facing, distance, dealer, target, terrain, hits).targetHit.collider != null;
        }

        private (RaycastHit2D targetHit, bool blocked) Trace(Vector2 origin, float facing, float distance,
            ModuleOwner dealer, Transform target, LayerMask terrain, List<RaycastHit2D> hits)
        {
            Physics2D.CircleCast(origin, hitRadius, Vector2.right * facing, HitFilter, hits, distance);

            float nearestTerrain = float.PositiveInfinity;
            RaycastHit2D nearestTarget = default;
            foreach (RaycastHit2D hit in hits)
            {
                Collider2D collider = hit.collider;
                if (collider == null || (dealer != null && collider.transform.IsChildOf(dealer.transform))) continue;

                if (EnemyDamageUtility.IsTargetCollider(collider, target))
                {
                    if (nearestTarget.collider == null || hit.distance < nearestTarget.distance)
                        nearestTarget = hit;
                }
                else if (!collider.isTrigger && (terrain.value & (1 << collider.gameObject.layer)) != 0)
                {
                    nearestTerrain = Mathf.Min(nearestTerrain, hit.distance);
                }
            }

            if (nearestTarget.distance >= nearestTerrain) nearestTarget = default;
            return (nearestTarget, nearestTerrain < float.PositiveInfinity);
        }
    }
}
