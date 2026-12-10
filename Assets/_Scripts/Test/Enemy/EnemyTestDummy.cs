using System.Collections.Generic;
using _Scripts.DevLib.BattleSystem;
using UnityEngine;

namespace _Scripts.Test.Enemy
{
    public sealed class EnemyTestDummy : MonoBehaviour, IDamageable
    {
        private readonly HashSet<object> _invincibilitySources = new();

        public int HitCount { get; private set; }
        public float TotalDamage { get; private set; }

        public void ApplyDamage(DamageData damageData, Vector2 hitPoint, Vector2 hitDirection, Vector2 hitNormal)
        {
            if (_invincibilitySources.Count > 0) return;

            HitCount++;
            TotalDamage += damageData.DamageAmount;
            Debug.Log($"[Enemy test] Hit {HitCount}: {damageData.DamageAmount:0.##} damage at {hitPoint}.", this);
        }

        public void SetInvincibility(object source, bool value)
        {
            if (value)
                _invincibilitySources.Add(source);
            else
                _invincibilitySources.Remove(source);
        }

        public void ResetHits()
        {
            HitCount = 0;
            TotalDamage = 0f;
            _invincibilitySources.Clear();
        }
    }
}
