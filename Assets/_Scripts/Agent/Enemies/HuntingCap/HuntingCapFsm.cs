using _Scripts._Core._FSM;
using _Scripts.Agent.SkillSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies.HuntingCap
{
    [DisallowMultipleComponent]
    public sealed class HuntingCapFsm : Module
    {
        public enum State
        {
            Idle,
            Approach,
            Attack
        }

        [SerializeField] private SkillSO throwSkill;
        [SerializeField, Min(0f)] private float detectionRange = 6f;
        [SerializeField, Min(0f)] private float chaseReleaseRange = 12f;
        [SerializeField, Min(0f)] private float attackRange = 3.8f;
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField, Min(0f)] private float retreatSpeed = 3.5f;
        [SerializeField] private Animator animator;
        [SerializeField] private string idleAnimation = "Base Layer.Idle";
        [SerializeField] private string approachAnimation = "Base Layer.Approach";
        [SerializeField] private string retreatAnimation = "Base Layer.Retreat";

        private EnemyCombatContext _combat;
        private EnemyMovementModule _movement;
        private EnemyKeepDistanceModule _keepDistance;
        private EnemyTargetModule _targeting;
        private SkillModule _skills;
        private HuntingCapThrowSkill _throw;
        private StateMachine<State> _machine;
        private bool _retreating;

        public State CurrentState { get; private set; }
        public bool IsRetreating => _retreating;

#if UNITY_EDITOR
        internal void DrawRanges()
        {
            ModuleOwner owner = GetComponentInParent<ModuleOwner>();
            if (owner == null) return;

            Vector3 center = owner.transform.position;
            EnemyRangeGizmos.DrawTargetRanges(center, detectionRange, Mathf.Max(detectionRange, chaseReleaseRange));

            var keepDistance = owner.GetComponentInChildren<EnemyKeepDistanceModule>(true);
            if (keepDistance != null) EnemyRangeGizmos.DrawRetreat(center, keepDistance.RetreatStartDistance);

            var combat = owner.GetComponentInChildren<EnemyCombatContext>(true);
            var skill = owner.GetComponentInChildren<HuntingCapThrowSkill>(true);
            if (combat != null && skill != null) skill.DrawAttackRange(attackRange, combat.FacingDirection);
        }
#endif

        private bool CanKeepTarget => IsTargetInRange(Mathf.Max(detectionRange, chaseReleaseRange));

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _combat = owner.GetModule<EnemyCombatContext>();
            _movement = owner.GetModule<EnemyMovementModule>();
            _keepDistance = owner.GetModule<EnemyKeepDistanceModule>();
            _targeting = owner.GetModule<EnemyTargetModule>();
            _skills = owner.GetModule<SkillModule>();
        }

        private void Start()
        {
            if (_combat == null || _movement == null || _keepDistance == null || _targeting == null ||
                _skills == null || _skills.GetSkill(throwSkill) is not HuntingCapThrowSkill skill)
            {
                Debug.LogError("[HuntingCap] Combat, movement, targeting, keep distance or throw is missing.", this);
                enabled = false;
                return;
            }

            _throw = skill;
            _machine = new StateMachine<State>();
            _machine.AddState(State.Idle, new IdleState(this));
            _machine.AddState(State.Approach, new ApproachState(this));
            _machine.AddState(State.Attack, new AttackState(this));
            ChangeState(State.Idle);
        }

        private void OnEnable()
        {
            if (_machine != null) ChangeState(State.Idle);
        }

        private void OnDisable()
        {
            if (_machine == null) return;

            _skills.ForceStopCurrentSkill();
            _movement.Stop();
            _retreating = false;
        }

        private void Update()
        {
            if (_machine == null) return;

            _targeting.RefreshTarget();
            _machine.Update();
        }

        private void FixedUpdate() => _machine?.FixedUpdate();

        private void ChangeState(State state)
        {
            CurrentState = state;
            _machine.ChangeState(state);
            Debug.Log($"[HuntingCap] {state}", this);
        }

        private bool IsTargetInRange(float range)
        {
            if (!_combat.isActiveAndEnabled || !_combat.CombatEnabled || !_combat.HasTarget) return false;

            Vector2 offset = _combat.Target.position - _owner.transform.position;
            return offset.sqrMagnitude <= range * range;
        }

        private bool CanThrow()
        {
            if (!_movement.IsGrounded || _keepDistance.NeedsRetreat) return false;

            _combat.FaceTarget();
            return _throw.HasClearThrow(attackRange);
        }

        private void MoveToThrowRange()
        {
            if (!CanKeepTarget || CanThrow())
            {
                _movement.Stop();
                return;
            }

            _combat.FaceTarget();
            bool needsRetreat = _keepDistance.TryRetreat(retreatSpeed, out float direction, out _);
            bool retreating = needsRetreat && direction != 0f;
            if (_retreating != retreating)
            {
                _retreating = retreating;
                PlayStateAnimation(retreating ? retreatAnimation : approachAnimation);
                Debug.Log(retreating ? "[HuntingCap] Retreat" : "[HuntingCap] Retreat stopped", this);
            }

            if (!needsRetreat)
                _movement.MoveOnGroundTowards(_combat.Target.position.x, moveSpeed, out _);
        }

        private void PlayStateAnimation(string stateName)
        {
            if (animator == null || !animator.isActiveAndEnabled ||
                animator.runtimeAnimatorController == null || string.IsNullOrEmpty(stateName)) return;

            int stateHash = Animator.StringToHash(stateName);
            if (animator.HasState(0, stateHash)) animator.Play(stateHash, 0, 0f);
        }

        private sealed class IdleState : AbstractState
        {
            private readonly HuntingCapFsm _enemy;

            public IdleState(HuntingCapFsm enemy) => _enemy = enemy;

            public override void Enter()
            {
                _enemy._movement.Stop();
                _enemy.PlayStateAnimation(_enemy.idleAnimation);
            }

            public override void StateUpdate()
            {
                if (_enemy.IsTargetInRange(_enemy.detectionRange)) _enemy.ChangeState(State.Approach);
            }

            public override void StateFixedUpdate() { }
            public override void Exit() { }
        }

        private sealed class ApproachState : AbstractState
        {
            private readonly HuntingCapFsm _enemy;

            public ApproachState(HuntingCapFsm enemy) => _enemy = enemy;

            public override void Enter() => _enemy.PlayStateAnimation(_enemy.approachAnimation);

            public override void StateUpdate()
            {
                if (!_enemy.CanKeepTarget)
                    _enemy.ChangeState(State.Idle);
                else if (_enemy.CanThrow())
                    _enemy.ChangeState(State.Attack);
            }

            public override void StateFixedUpdate() => _enemy.MoveToThrowRange();

            public override void Exit()
            {
                _enemy._retreating = false;
                _enemy._movement.Stop();
            }
        }

        private sealed class AttackState : AbstractState
        {
            private readonly HuntingCapFsm _enemy;

            public AttackState(HuntingCapFsm enemy) => _enemy = enemy;

            public override void Enter() => _enemy._movement.Stop();

            public override void StateUpdate()
            {
                if (!_enemy.CanKeepTarget)
                    _enemy.ChangeState(State.Idle);
                else if (!_enemy._throw.IsUsing)
                {
                    if (!_enemy.CanThrow())
                        _enemy.ChangeState(State.Approach);
                    else if (_enemy._skills.CanUseSkill(_enemy.throwSkill))
                        _enemy._skills.UseSkill(_enemy.throwSkill, true);
                }
            }

            public override void StateFixedUpdate() { }
            public override void Exit() => _enemy._skills.ForceStopCurrentSkill();
        }
    }
}
