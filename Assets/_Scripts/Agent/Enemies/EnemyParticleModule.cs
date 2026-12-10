using System.Collections.Generic;
using Lean.Pool;
using _Scripts.DevLib.BattleSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyParticleModule : Module, IAfterInitModule
    {
        [SerializeField] private EnemyHitParticle hitBloodSpray;
        [SerializeField] private EnemyHitParticle deathBloodBurst;
        [SerializeField, Min(2)] private int maxConcurrentEffects = 6;

        private readonly List<EnemyHitParticle> _activeEffects = new();
        private EnemyDamageReceiver _receiver;
        private EnemyMovementModule _movement;

        private Vector3 BodyCenter
        {
            get
            {
                Vector3 center = _owner.transform.position;
                if (_movement != null)
                {
                    Vector2 bodyCenter = _movement.BodyCenter;
                    center.x = bodyCenter.x;
                    center.y = bodyCenter.y;
                }

                return center;
            }
        }

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _receiver = owner.GetModule<EnemyDamageReceiver>();
            _movement = owner.GetModule<EnemyMovementModule>();
        }

        public void AfterInit()
        {
            if (_receiver == null) return;

            _receiver.DamageReceived += PlayHit;
            _receiver.Died += PlayDeath;
        }

        private void OnDestroy()
        {
            if (_receiver == null) return;

            _receiver.DamageReceived -= PlayHit;
            _receiver.Died -= PlayDeath;
        }

        private void PlayHit(DamageData damage, Vector2 point, Vector2 direction, Vector2 normal)
        {
            if (!isActiveAndEnabled || hitBloodSpray == null) return;

            Vector3 center = BodyCenter;
            Vector3 position = IsFinite(point) ? new Vector3(point.x, point.y, center.z) : center;
            if (!HasDirection(direction) && damage.Dealer != null)
                direction = center - damage.Dealer.transform.position;
            if (!HasDirection(direction)) direction = -normal;
            if (!HasDirection(direction)) direction = Vector2.right;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Spawn(hitBloodSpray, position, Quaternion.Euler(0f, 0f, angle));
        }

        private void PlayDeath()
        {
            if (isActiveAndEnabled && deathBloodBurst != null)
                Spawn(deathBloodBurst, BodyCenter, Quaternion.identity);
        }

        private void Spawn(EnemyHitParticle prefab, Vector3 position, Quaternion rotation)
        {
            _activeEffects.RemoveAll(effect => effect == null);
            if (_activeEffects.Count >= Mathf.Max(2, maxConcurrentEffects))
            {
                EnemyHitParticle oldest = _activeEffects[0];
                _activeEffects.RemoveAt(0);
                oldest.Release();
            }

            EnemyHitParticle effect = LeanPool.Spawn(prefab, position, rotation);
            if (effect == null) return;

            if (effect.gameObject.scene != _owner.gameObject.scene)
                SceneManager.MoveGameObjectToScene(effect.gameObject, _owner.gameObject.scene);

            effect.Play(this);
            _activeEffects.Add(effect);
        }

        internal void RemoveActiveEffect(EnemyHitParticle effect) => _activeEffects.Remove(effect);

        private static bool IsFinite(Vector2 value) => float.IsFinite(value.x) && float.IsFinite(value.y);
        private static bool HasDirection(Vector2 value) => IsFinite(value) && value.sqrMagnitude > 0.0001f;
    }
}
