using _Scripts.Agent.SkillSystem.NormalSkill;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies.Skills
{
    public abstract class EnemyAttackSkill : AbstractCoolTimeSkill
    {
        [SerializeField] private Animator attackAnimator;
        [SerializeField, Min(0f)] private float preparationTime = 0.35f;
        [SerializeField, Min(0f)] private float recoveryTime = 0.65f;
        [SerializeField] private string idleStateName = "Base Layer.Idle";

        protected EnemyCombatContext Combat { get; private set; }
        protected Transform CastTarget { get; private set; }
        protected bool HasReleased { get; private set; }
        protected bool IsRecovering { get; private set; }

        public bool IsPreparing => IsUsing && !HasReleased;

        private float _releaseTime;
        private float _recoveryEndTime;
        private bool CanAttack => Combat != null && Combat.isActiveAndEnabled &&
                                  Combat.CombatEnabled && Combat.HasTarget;

        public override void InitSkill(ModuleOwner owner)
        {
            base.InitSkill(owner);
            Combat = owner.GetModule<EnemyCombatContext>();
        }

        protected override bool CanUseSkillCondition() => isActiveAndEnabled && !IsUsing && CanAttack;

        protected override void OnUseSkill()
        {
            if (!isActiveAndEnabled || !CanAttack)
            {
                EndSkill();
                return;
            }

            CastTarget = Combat.Target;
            HasReleased = false;
            IsRecovering = false;
            _releaseTime = Time.time + preparationTime;

            Combat.FaceTarget();
            PrepareAttack();
        }

        public override void UpdateSkill()
        {
            if (!IsUsing) return;
            if (!CanAttack || Combat.Target != CastTarget)
            {
                StopSkill();
                return;
            }

            if (!HasReleased && Time.time >= _releaseTime)
            {
                HasReleased = true;
                CoolTimeStartTime = Time.time;
                ReleaseAttack();
            }

            if (IsUsing && IsRecovering && Time.time >= _recoveryEndTime)
                EndSkill();
        }

        protected void BeginRecovery(string stateName)
        {
            IsRecovering = true;
            _recoveryEndTime = Time.time + recoveryTime;
            PlayAnimation(stateName);
        }

        protected void PlayAnimation(string stateName)
        {
            if (attackAnimator == null || !attackAnimator.isActiveAndEnabled ||
                attackAnimator.runtimeAnimatorController == null || string.IsNullOrEmpty(stateName)) return;

            int stateHash = Animator.StringToHash(stateName);
            if (attackAnimator.HasState(0, stateHash))
                attackAnimator.Play(stateHash, 0, 0f);
        }

        protected abstract void PrepareAttack();
        protected abstract void ReleaseAttack();

        protected override void OnEndSkill() => ClearAttack();
        protected override void OnStopSkill() => ClearAttack();

        private void OnDisable()
        {
            if (IsUsing) StopSkill();
        }

        private void ClearAttack()
        {
            HasReleased = false;
            IsRecovering = false;
            CastTarget = null;

            if (Combat != null && Combat.isActiveAndEnabled && Combat.CombatEnabled)
                PlayAnimation(idleStateName);
        }
    }
}
