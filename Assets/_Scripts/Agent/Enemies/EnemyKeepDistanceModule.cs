using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyKeepDistanceModule : Module
    {
        [SerializeField, Min(0f)] private float minimumDistance = 2f;
        [SerializeField, Min(0.07f)] private float retreatPadding = 0.15f;

        private EnemyCombatContext _combat;
        private EnemyMovementModule _movement;
        private float _lastTargetSide = 1f;
        private bool _retreating;

        private bool HasActiveTarget => isActiveAndEnabled && _combat != null && _combat.CombatEnabled &&
                                        _combat.HasTarget && _movement != null;
        private float RequiredDistance => _retreating ? minimumDistance + retreatPadding : minimumDistance;
        private Vector2 TargetOffset => _combat.Target.position - _owner.transform.position;

        public bool NeedsRetreat => HasActiveTarget && TargetOffset.sqrMagnitude < RequiredDistance * RequiredDistance;
#if UNITY_EDITOR
        internal float RetreatStartDistance => minimumDistance;
#endif

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _combat = owner.GetModule<EnemyCombatContext>();
            _movement = owner.GetModule<EnemyMovementModule>();
        }

        // 후퇴를 처리한 프레임에는 참을 반환합니다. blocked가 참이면 벽/발판 끝에서 멈춘 상태입니다.
        public bool TryRetreat(float speed, out float moveDirection, out bool blocked)
        {
            moveDirection = 0f;
            blocked = false;
            if (!NeedsRetreat)
            {
                _retreating = false;
                return false;
            }

            Transform target = _combat.Target;
            Vector2 offset = TargetOffset;
            float distanceSquared = offset.sqrMagnitude;

            if (Mathf.Abs(offset.x) > 0.01f) _lastTargetSide = Mathf.Sign(offset.x);

            float radius = minimumDistance + retreatPadding;
            float retreatX = target.position.x -
                             _lastTargetSide * Mathf.Sqrt(Mathf.Max(0f, radius * radius - offset.y * offset.y));
            moveDirection = _movement.MoveOnGroundTowards(retreatX, speed, out blocked);
            if (!blocked && moveDirection == 0f && distanceSquared >= minimumDistance * minimumDistance)
            {
                _retreating = false;
                return false;
            }

            _retreating = true;
            return true;
        }

        private void OnDisable() => _retreating = false;
    }
}
