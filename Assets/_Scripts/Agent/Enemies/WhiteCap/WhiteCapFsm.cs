using _Scripts._Core._FSM;
using _Scripts.Agent.SkillSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies.WhiteCap
{
    [DisallowMultipleComponent]
    public sealed class WhiteCapFsm : Module
    {
        public enum State
        {
            Idle,
            Approach,
            Attack
        }

        [SerializeField] private SkillSO punchSkill;
        [SerializeField, Min(0f)] private float detectionRange = 6f;
        [SerializeField, Min(0f)] private float chaseReleaseRange = 12f;
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField, Min(0f)] private float attackRange = 1.2f;
        [SerializeField, Min(0f)] private float attackHeightTolerance = 0.55f;

        [SerializeField] private Animator animator;
        [SerializeField] private string idleAnimation = "Base Layer.Idle";
        [SerializeField] private string approachAnimation = "Base Layer.Approach";

        private EnemyCombatContext _combat;
        private EnemyMovementModule _movement;
        private EnemyTargetModule _targeting;
        private SkillModule _skills;
        private WhiteCapMeleeSkill _punch;
        private StateMachine<State> _machine;

        public State CurrentState { get; private set; }

#if UNITY_EDITOR
        internal void DrawRanges()
        {
            ModuleOwner owner = GetComponentInParent<ModuleOwner>();
            if (owner == null) return;

            Vector3 center = owner.transform.position;
            EnemyRangeGizmos.DrawTargetRanges(center, detectionRange, Mathf.Max(detectionRange, chaseReleaseRange));

            var movement = owner.GetComponentInChildren<EnemyMovementModule>(true);
            if (movement != null) center = movement.GizmoBodyCenter;
            EnemyRangeGizmos.DrawAttackBox(center, attackRange, attackHeightTolerance);
        }
#endif

        private bool CanKeepTarget => IsTargetInRange(Mathf.Max(detectionRange, chaseReleaseRange));

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _combat = owner.GetModule<EnemyCombatContext>();
            _movement = owner.GetModule<EnemyMovementModule>();
            _targeting = owner.GetModule<EnemyTargetModule>();
            _skills = owner.GetModule<SkillModule>();
        }

        private void Start()
        {
            if (_combat == null || _movement == null || _targeting == null ||
                _skills == null || _skills.GetSkill(punchSkill) is not WhiteCapMeleeSkill punch)
            {
                Debug.LogError("[WhiteCap] Combat, movement, targeting or punch is missing.", this);
                enabled = false;
                return;
            }

            _punch = punch;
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
            Debug.Log($"[WhiteCap] {state}", this);
        }

        private bool IsTargetInRange(float range)
        {
            if (!_combat.isActiveAndEnabled || !_combat.CombatEnabled || !_combat.HasTarget) return false;

            Vector2 offset = _combat.Target.position - _owner.transform.position;
            return offset.sqrMagnitude <= range * range;
        }

        private bool CanReachTarget()
        {
            if (!_combat.HasTarget || !_movement.IsGrounded) return false;

            Vector2 origin = _movement.BodyCenter;
            Vector2 target = _combat.Target.position;
            Vector2 offset = target - origin;
            return Mathf.Abs(offset.x) <= attackRange && Mathf.Abs(offset.y) <= attackHeightTolerance &&
                   _movement.HasClearPath(origin, target);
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
            private readonly WhiteCapFsm _enemy;

            public IdleState(WhiteCapFsm enemy) => _enemy = enemy;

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
            private readonly WhiteCapFsm _enemy;

            public ApproachState(WhiteCapFsm enemy) => _enemy = enemy;

            public override void Enter() => _enemy.PlayStateAnimation(_enemy.approachAnimation);

            public override void StateUpdate()
            {
                if (!_enemy.CanKeepTarget)
                    _enemy.ChangeState(State.Idle);
                else if (_enemy.CanReachTarget())
                    _enemy.ChangeState(State.Attack);
            }

            public override void StateFixedUpdate()
            {
                if (!_enemy.CanKeepTarget)
                {
                    _enemy._movement.Stop();
                    return;
                }

                float targetX = _enemy._combat.Target.position.x;
                if (Mathf.Abs(targetX - _enemy._movement.BodyCenter.x) <= _enemy.attackRange)
                {
                    _enemy._movement.Stop();
                    return;
                }

                _enemy._combat.FaceTarget();
                _enemy._movement.MoveOnGroundTowards(targetX, _enemy.moveSpeed, out _);
            }

            public override void Exit() => _enemy._movement.Stop();
        }

        private sealed class AttackState : AbstractState
        {
            private readonly WhiteCapFsm _enemy;

            public AttackState(WhiteCapFsm enemy) => _enemy = enemy;

            public override void Enter() => _enemy._movement.Stop();

            public override void StateUpdate()
            {
                if (!_enemy.CanKeepTarget)
                    _enemy.ChangeState(State.Idle);
                else if (!_enemy._punch.IsUsing)
                {
                    if (!_enemy.CanReachTarget())
                        _enemy.ChangeState(State.Approach);
                    else if (_enemy._skills.CanUseSkill(_enemy.punchSkill))
                        _enemy._skills.UseSkill(_enemy.punchSkill, true);
                }
            }

            public override void StateFixedUpdate() { }
            public override void Exit() => _enemy._skills.ForceStopCurrentSkill();
        }
    }
}
