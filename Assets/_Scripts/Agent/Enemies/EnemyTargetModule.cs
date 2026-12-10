using _Scripts.DevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    [MovedFrom(true, "_Scripts.Agent.Enemies.WhiteCap", "Assembly-CSharp", "WhiteCapTargetModule")]
    public sealed class EnemyTargetModule : Module
    {
        private const float SearchInterval = 0.2f;
        private const string PlayerTag = "Player";

        [SerializeField] private Transform targetOverride;

        private EnemyCombatContext _combat;
        private float _nextSearchTime;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _combat = owner.GetModule<EnemyCombatContext>();
            _nextSearchTime = 0f;
        }

        internal void RefreshTarget()
        {
            if (targetOverride != null)
            {
                Transform target = targetOverride.gameObject.activeInHierarchy ? targetOverride : null;
                if (_combat.Target != target) _combat.SetTarget(target);
                return;
            }

            if (_combat.HasTarget) return;
            _combat.SetTarget(null);
            if (Time.time < _nextSearchTime) return;

            _nextSearchTime = Time.time + SearchInterval;
            GameObject player = GameObject.FindWithTag(PlayerTag);
            if (player != null) _combat.SetTarget(player.transform);
        }
    }
}
