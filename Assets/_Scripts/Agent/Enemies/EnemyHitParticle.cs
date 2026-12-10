using Lean.Pool;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace _Scripts.Agent.Enemies
{
    [MovedFrom(true, "CTJ.Enemies", "Assembly-CSharp", "EnemyHitParticle")]
    [DisallowMultipleComponent, RequireComponent(typeof(ParticleSystem), typeof(EnemyBloodParticle))]
    public sealed class EnemyHitParticle : MonoBehaviour
    {
        private ParticleSystem _particles;
        private EnemyBloodParticle _blood;
        private EnemyParticleModule _owner;
        private bool _playing;
        private float _expiresAt;

        private void Awake()
        {
            _particles = GetComponent<ParticleSystem>();
            _blood = GetComponent<EnemyBloodParticle>();
        }

        internal void Play(EnemyParticleModule owner)
        {
            _owner = owner;
            _expiresAt = Time.time + _blood.MaximumLifetime;
            _playing = true;

            _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _particles.Play(true);
            _blood.Emit();
        }

        private void Update()
        {
            if (_playing && (!_blood.HasParticles || Time.time >= _expiresAt))
                Release();
        }

        internal void Release()
        {
            if (!_playing) return;

            _playing = false;
            if (LeanPool.Links.TryGetValue(gameObject, out var pool) && pool != null)
            {
                LeanPool.Despawn(this);
                return;
            }

            // A clone can outlive its pool if the pool's scene unloads first.
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void OnDisable()
        {
            _playing = false;
            if (_owner != null) _owner.RemoveActiveEffect(this);
            _owner = null;
        }

        private void OnDestroy()
        {
            if (LeanPool.Links.TryGetValue(gameObject, out var pool))
                LeanPool.Detach(gameObject, pool != null);
        }
    }
}
