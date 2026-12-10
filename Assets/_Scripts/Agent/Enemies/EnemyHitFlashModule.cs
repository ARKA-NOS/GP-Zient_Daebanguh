using _Scripts.DevLib.BattleSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;

namespace _Scripts.Agent.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyHitFlashModule : Module, IAfterInitModule
    {
        [SerializeField] private SpriteRenderer[] sprites;
        [SerializeField] private Material flashMaterial;
        [SerializeField, Min(0f)] private float duration = 0.08f;

        private static readonly int HitBlend = Shader.PropertyToID("_HitBlend");
        private static readonly int OriginalTint = Shader.PropertyToID("_OriginalTint");

        private EnemyDamageReceiver _receiver;
        private SpriteState[] _original;
        private MaterialPropertyBlock _flashProperties;
        private bool _flashing;
        private float _startTime;
        private float _endTime;

        private struct SpriteState
        {
            public Material Material;
            public Color Color;
            public MaterialPropertyBlock Properties;
        }

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _receiver = owner.GetModule<EnemyDamageReceiver>();
            _original = new SpriteState[sprites?.Length ?? 0];
            _flashProperties = new MaterialPropertyBlock();
        }

        public void AfterInit()
        {
            if (_receiver != null) _receiver.DamageReceived += Flash;
        }

        private void Flash(DamageData damage, Vector2 point, Vector2 direction, Vector2 normal)
        {
            if (!isActiveAndEnabled || flashMaterial == null || duration <= 0f) return;

            _startTime = Time.time;
            _endTime = _startTime + duration;
            if (!_flashing) BeginFlash();

            SetBlend(1f);
        }

        private void BeginFlash()
        {
            _flashing = true;
            for (int i = 0; i < _original.Length; i++)
            {
                SpriteRenderer sprite = sprites[i];
                if (sprite == null) continue;

                ref SpriteState original = ref _original[i];
                original.Material = sprite.sharedMaterial;
                original.Color = sprite.color;
                original.Properties ??= new MaterialPropertyBlock();
                sprite.GetPropertyBlock(original.Properties);

                sprite.sharedMaterial = flashMaterial;
                sprite.color = new Color(1f, 1f, 1f, original.Color.a);
            }
        }

        private void SetBlend(float blend)
        {
            for (int i = 0; i < _original.Length; i++)
            {
                SpriteRenderer sprite = sprites[i];
                SpriteState original = _original[i];
                if (sprite == null || original.Properties == null) continue;

                sprite.GetPropertyBlock(_flashProperties);
                _flashProperties.SetFloat(HitBlend, blend);
                _flashProperties.SetColor(OriginalTint, original.Color);
                sprite.SetPropertyBlock(_flashProperties);
            }
        }

        private void Update()
        {
            if (!_flashing) return;

            float time = Time.time;
            if (time >= _endTime)
            {
                Restore();
                return;
            }

            SetBlend(1f - Mathf.InverseLerp(_startTime, _endTime, time));
        }

        private void OnDisable() => Restore();

        private void OnDestroy()
        {
            if (_receiver != null) _receiver.DamageReceived -= Flash;
        }

        private void Restore()
        {
            if (!_flashing) return;

            _flashing = false;
            for (int i = 0; i < _original.Length; i++)
            {
                SpriteRenderer sprite = sprites[i];
                SpriteState original = _original[i];
                if (sprite == null || original.Properties == null) continue;

                sprite.sharedMaterial = original.Material;
                sprite.color = original.Color;
                sprite.SetPropertyBlock(original.Properties);
            }
        }
    }
}
