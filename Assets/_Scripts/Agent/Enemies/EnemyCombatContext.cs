using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyCombatContext : Module
    {
        [Tooltip("공격 판정과 투척 위치를 포함하는 방향 전환 루트입니다. 비워두면 적 루트를 사용합니다.")]
        [SerializeField] private Transform facingRoot;

        public Transform Target { get; private set; }
        public Transform TargetAimPoint { get; private set; }
        public bool CombatEnabled { get; private set; } = true;
        public float FacingDirection => FacingRoot.localScale.x < 0f ? -1f : 1f;
        public bool HasTarget => Target != null && Target.gameObject.activeInHierarchy;

        private Transform FacingRoot => facingRoot != null ? facingRoot : (_owner != null ? _owner.transform : transform);

#if UNITY_EDITOR
        internal EnemyDamageGizmos DamageGizmos { get; } = new();

        private void OnDrawGizmos()
        {
            if (Application.isPlaying) DamageGizmos.Draw();
        }
#endif

        public void SetTarget(Transform target, Transform aimPoint = null)
        {
            Target = target;
            TargetAimPoint = aimPoint != null ? aimPoint : target;
        }

        public void SetCombatEnabled(bool value) => CombatEnabled = value;

        public void FaceTarget()
        {
            if (!HasTarget) return;

            Face(Target.position.x - _owner.transform.position.x);
        }

        public void Face(float direction)
        {
            if (_owner == null || Mathf.Abs(direction) < 0.01f) return;

            Transform root = FacingRoot;
            Vector3 scale = root.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
            root.localScale = scale;
        }
    }
}
