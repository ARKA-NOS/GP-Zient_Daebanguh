using System.Collections.Generic;
using _Scripts.Agent.Enemies.Skills;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace _Scripts.Agent.Enemies.WhiteCap
{
    [MovedFrom(true, "_Scripts.Agent.Enemies.Skills", "Assembly-CSharp", "EnemyTimedMeleeSkill")]
    public sealed class WhiteCapMeleeSkill : EnemyAttackSkill
    {
        [SerializeField] private BoxCollider2D attackHitbox;
        [SerializeField] private string preparationStateName = "Base Layer.AttackPreparation";
        [SerializeField] private string attackStateName = "Base Layer.Attack";
        [SerializeField] private string recoveryStateName = "Base Layer.Recovery";
        [SerializeField, Min(0f)] private float damage = 12f;
        [SerializeField, Min(0.01f)] private float activeDuration = 0.08f;
        [SerializeField] private bool checkTerrainAtHit = true;

        private readonly List<Collider2D> _overlaps = new();
        private EnemyMovementModule _movement;
        private float _activeUntil;
        private Vector2 _direction;
        private bool _hitApplied;

        public override void InitSkill(ModuleOwner owner)
        {
            base.InitSkill(owner);
            _movement = owner.GetModule<EnemyMovementModule>();
        }

        private bool HasHitbox => attackHitbox != null && attackHitbox.enabled &&
                                  attackHitbox.isTrigger && attackHitbox.gameObject.activeInHierarchy;

        protected override bool CanUseSkillCondition() => base.CanUseSkillCondition() && HasHitbox;

        protected override void PrepareAttack()
        {
            _hitApplied = false;
            _direction = Vector2.right * Combat.FacingDirection;
            PlayAnimation(preparationStateName);
            Debug.Log("[WhiteCap] Punch preparation", this);
        }

        protected override void ReleaseAttack()
        {
            _activeUntil = Time.time + activeDuration;
            PlayAnimation(attackStateName);
            Debug.Log("[WhiteCap] Punch strike", this);
            TryHit();
        }

        public override void UpdateSkill()
        {
            base.UpdateSkill();
            if (!IsUsing || !HasReleased || IsRecovering) return;

            if (Time.time < _activeUntil)
                TryHit();
            else
            {
                BeginRecovery(recoveryStateName);
                Debug.Log("[WhiteCap] Punch recovery", this);
            }
        }

        private void TryHit()
        {
            if (_hitApplied || !HasHitbox || CastTarget == null) return;
            if (Vector2.Dot((Vector2)(CastTarget.position - Owner.transform.position), _direction) <= 0f) return;

            Physics2D.SyncTransforms();
            attackHitbox.Overlap(new ContactFilter2D { useTriggers = true }, _overlaps);
            foreach (Collider2D hit in _overlaps)
            {
                if (!EnemyDamageUtility.IsTargetCollider(hit, CastTarget)) continue;

                Vector2 point = hit.ClosestPoint(attackHitbox.bounds.center);
                if (checkTerrainAtHit && _movement != null && !_movement.HasClearPath(_movement.BodyCenter, point))
                    continue;
                if (!EnemyDamageUtility.TryApply(hit, CastTarget, Owner, damage, point, _direction))
                    continue;

                _hitApplied = true;
                break;
            }

#if UNITY_EDITOR
            Combat.DamageGizmos.RecordBox(attackHitbox, _hitApplied);
#endif
        }
    }
}
