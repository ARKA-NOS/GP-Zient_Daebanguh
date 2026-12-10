using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Scripts.Agent.Enemies.Skills
{
    public sealed class EnemyLobSkill : EnemyAttackSkill
    {
        [SerializeField] private Transform throwPoint;
        [SerializeField] private EnemyLobProjectile projectilePrefab;
        [Tooltip("벽과 발판의 레이어를 지정합니다.")]
        [SerializeField] private LayerMask terrainLayers;
        [SerializeField, Min(0f)] private float damage = 16f;
        [SerializeField, Min(0f)] private float throwAnimationTime = 0.18f;
        [SerializeField] private string preparationStateName = "Base Layer.ThrowPreparation";
        [SerializeField] private string throwStateName = "Base Layer.Throw";
        [SerializeField] private string recoveryStateName = "Base Layer.Recovery";

        private Vector2 _aimPoint;
        private float _throwAnimationEndTime;

        protected override bool CanUseSkillCondition() =>
            base.CanUseSkillCondition() && projectilePrefab != null && throwPoint != null;

        protected override void PrepareAttack()
        {
            Transform aim = Combat.TargetAimPoint != null ? Combat.TargetAimPoint : CastTarget;
            _aimPoint = aim.position;
            PlayAnimation(preparationStateName);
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
            projectile.Launch(Owner, CastTarget, _aimPoint, damage, terrainLayers);

            PlayAnimation(throwStateName);
            _throwAnimationEndTime = Time.time + throwAnimationTime;
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            if (IsUsing && HasReleased && !IsRecovering && Time.time >= _throwAnimationEndTime)
                BeginRecovery(recoveryStateName);
        }
    }
}
