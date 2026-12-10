using System.Collections.Generic;
using _Scripts.Agent.Enemies.Skills;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;

namespace _Scripts.Agent.Enemies.HuntingCap
{
    [MovedFrom(true, "_Scripts.Agent.Enemies.Skills", "Assembly-CSharp", "EnemyLobSkill")]
    public sealed class HuntingCapThrowSkill : EnemyAttackSkill
    {
        [SerializeField] private Transform throwPoint;
        [SerializeField] private HuntingCapProjectile projectilePrefab;
        [Tooltip("벽과 발판의 레이어를 지정합니다.")]
        [SerializeField] private LayerMask terrainLayers;
        [SerializeField, Min(0f)] private float damage = 16f;
        [SerializeField, Min(0f)] private float throwAnimationTime = 0.18f;
        [SerializeField] private string preparationStateName = "Base Layer.ThrowPreparation";
        [SerializeField] private string throwStateName = "Base Layer.Throw";
        [SerializeField] private string recoveryStateName = "Base Layer.Recovery";

        private readonly List<RaycastHit2D> _throwPathHits = new();
        private float _throwDirection;
        private float _throwAnimationEndTime;

        protected override bool CanUseSkillCondition() =>
            base.CanUseSkillCondition() && projectilePrefab != null && throwPoint != null;

#if UNITY_EDITOR
        internal void DrawAttackRange(float range, float facing)
        {
            if (throwPoint == null || projectilePrefab == null) return;

            EnemyRangeGizmos.DrawThrowRange(throwPoint.position, facing,
                Mathf.Min(range, projectilePrefab.MaxDistance), projectilePrefab.GizmoRadius);
        }
#endif

        internal bool HasClearThrow(float attackRange)
        {
            if (throwPoint == null || projectilePrefab == null || !Combat.HasTarget) return false;

            Vector2 origin = throwPoint.position;
            float facing = Combat.FacingDirection;
            float range = Mathf.Min(attackRange, projectilePrefab.MaxDistance);
            float forwardDistance = (Combat.Target.position.x - origin.x) * facing;
            if (forwardDistance <= 0f || forwardDistance > range) return false;

            return projectilePrefab.CanHitTarget(origin, facing, range, Owner, Combat.Target, terrainLayers, _throwPathHits);
        }

        protected override void PrepareAttack()
        {
            _throwDirection = Combat.FacingDirection;
            PlayAnimation(preparationStateName);
            Debug.Log("[HuntingCap] Throw preparation", this);
        }

        protected override void ReleaseAttack()
        {
            if (projectilePrefab == null || throwPoint == null)
            {
                StopSkill();
                return;
            }

            var projectile = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(projectile.gameObject, Owner.gameObject.scene);
            projectile.Launch(Owner, CastTarget, _throwDirection, damage, terrainLayers);

            PlayAnimation(throwStateName);
            _throwAnimationEndTime = Time.time + throwAnimationTime;
            Debug.Log("[HuntingCap] Throw release", this);
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            if (IsUsing && HasReleased && !IsRecovering && Time.time >= _throwAnimationEndTime)
            {
                BeginRecovery(recoveryStateName);
                Debug.Log("[HuntingCap] Throw recovery", this);
            }
        }
    }
}
