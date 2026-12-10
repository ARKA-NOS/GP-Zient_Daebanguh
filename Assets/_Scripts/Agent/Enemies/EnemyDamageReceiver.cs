using System;
using System.Collections.Generic;
using _Scripts.Agent.HealthSystem.NewHealthSystem;
using _Scripts.Agent.SkillSystem;
using _Scripts.DevLib.BattleSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyDamageReceiver : Module, IAfterInitModule, IDamageable
    {
        [SerializeField, Min(0f)] private float deathDespawnDelay = 0.1f;

        private readonly HashSet<object> _invincibilitySources = new();
        private INewHealthModule _health;
        private bool _applyingDamage;
        private bool _dying;

        public float CurrentHealth => _health?.CurrentHealth ?? 0f;
        public float MaxHealth => _health?.MaxHealth ?? 0f;
        public event Action<DamageData, Vector2, Vector2, Vector2> DamageReceived;
        public event Action Died;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _health = owner.GetModule<INewHealthModule>();
        }

        public void AfterInit()
        {
            if (_health != null) _health.OnDead += OnHealthDead;
        }

        private void OnDestroy()
        {
            if (_health != null) _health.OnDead -= OnHealthDead;
        }

        public void ApplyDamage(DamageData damageData, Vector2 hitPoint, Vector2 hitDirection, Vector2 hitNormal)
        {
            if (!isActiveAndEnabled || _health == null || _health.IsDead || _dying || _applyingDamage ||
                _invincibilitySources.Count > 0 || !(damageData.DamageAmount > 0f)) return;

            float previousHealth = _health.CurrentHealth;
            _applyingDamage = true;
            try
            {
                _health.ApplyDamage(damageData.DamageAmount, damageData.TargetType);
            }
            finally
            {
                _applyingDamage = false;
            }

            if (_health.CurrentHealth < previousHealth)
                DamageReceived?.Invoke(damageData, hitPoint, hitDirection, hitNormal);

            if (_health.IsDead) Die();
        }

        public void SetInvincibility(object source, bool value)
        {
            if (value)
                _invincibilitySources.Add(source);
            else
                _invincibilitySources.Remove(source);
        }

        private void OnHealthDead()
        {
            // Let the killing hit deliver its own position and direction before playing the burst.
            if (!_applyingDamage) Die();
        }

        private void Die()
        {
            if (_dying) return;

            _dying = true;
            _owner.GetModule<EnemyCombatContext>()?.SetCombatEnabled(false);
            _owner.GetModule<SkillModule>()?.ForceStopCurrentSkill();
            Died?.Invoke();

            if (_owner.TryGetComponent(out Rigidbody2D body)) body.simulated = false;
            Destroy(_owner.gameObject, deathDespawnDelay);
        }
    }
}
