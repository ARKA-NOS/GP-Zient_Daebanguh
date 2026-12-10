using _Scripts.Agent.Enemies;
using _Scripts.Agent.Enemies.HuntingCap;
using _Scripts.Agent.Enemies.Skills;
using _Scripts.Agent.Enemies.WhiteCap;
using _Scripts.Agent.HealthSystem.NewHealthSystem;
using _Scripts.Agent.SkillSystem;
using _Scripts.DevLib.BattleSystem;
using _Scripts.DevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace _Scripts.Test.Enemy
{
    public sealed class EnemyTestControls : MonoBehaviour
    {
        [SerializeField] private GameObject attackerTemplate;
        [SerializeField] private GameObject whiteCapPrefab;
        [SerializeField] private GameObject huntingCapPrefab;
        [SerializeField] private EnemyTestDummy dummy;
        [SerializeField] private Transform wall;
        [SerializeField] private SkillSO punchSkill;
        [FormerlySerializedAs("lobSkill")]
        [SerializeField] private SkillSO throwSkill;
        [SerializeField, Min(0.01f)] private float retreatSpeed = 3.5f;
        [SerializeField] private Vector2 startPosition = new(-1.6f, -1.1f);
        [SerializeField] private Vector2 edgePosition = new(-3.6f, -1.1f);

        private static readonly Vector2 CloseOffset = new(1.12f, 0f);
        private static readonly Vector2 FarOffset = new(4.5f, 0f);
        private static readonly Vector2 AirOffset = new(4.5f, 2f);
        private static readonly Vector2 OutsideOffset = new(13f, 0f);

        private Rigidbody2D _attacker;
        private EnemyMovementModule _movement;
        private EnemyKeepDistanceModule _keepDistance;
        private SkillModule _skills;
        private EnemyAttackSkill _activeAttack;
        private WhiteCapFsm _whiteCap;
        private HuntingCapFsm _huntingCap;
        private EnemyDamageReceiver _damageReceiver;
        private Mode _mode;
        private bool _retreating;
        private WallPosition _wallPosition;
        private string _status;

        private enum Mode
        {
            Manual,
            WhiteCap,
            HuntingCap
        }

        private enum WallPosition
        {
            Off,
            InFront,
            Behind
        }

        private void Start()
        {
            if (attackerTemplate == null || dummy == null || wall == null || punchSkill == null || throwSkill == null)
            {
                Debug.LogError("[Enemy test] Scene references are missing.", this);
                enabled = false;
                return;
            }

            ResetTest();
        }

        private void Update()
        {
            if (_activeAttack != null && !_activeAttack.IsUsing)
            {
                _activeAttack = null;
                _status = "Attack finished";
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.rKey.wasPressedThisFrame) ResetTest();
            if (keyboard.gKey.wasPressedThisFrame) ResetAtEdge();
            if (keyboard.qKey.wasPressedThisFrame) PlaceClose();
            if (keyboard.wKey.wasPressedThisFrame) PlaceFar();
            if (keyboard.eKey.wasPressedThisFrame) PlaceInAir();
            if (keyboard.xKey.wasPressedThisFrame) PlaceOutside();
            if (keyboard.fKey.wasPressedThisFrame) CycleWall();
            if (keyboard.digit1Key.wasPressedThisFrame) Punch();
            if (keyboard.digit2Key.wasPressedThisFrame) Throw();
            if (keyboard.digit3Key.wasPressedThisFrame) Retreat();
            if (keyboard.digit4Key.wasPressedThisFrame) ToggleWhiteCap();
            if (keyboard.digit5Key.wasPressedThisFrame) ToggleHuntingCap();
            if (keyboard.hKey.wasPressedThisFrame) HitEnemy();
            if (keyboard.kKey.wasPressedThisFrame) DefeatEnemy();
        }

        private void FixedUpdate()
        {
            if (!_retreating) return;

            bool needsRetreat = _keepDistance.TryRetreat(retreatSpeed, out float direction, out bool blocked);
            if (needsRetreat && !blocked && direction != 0f) return;

            _movement.Stop();
            _retreating = false;
            _status = blocked ? "Retreat: blocked by wall or ledge" : "Retreat: stopped";
        }

        public void ResetTest() => ResetAt(startPosition);
        public void ResetAtEdge() => ResetAt(edgePosition);
        public void PlaceClose() => PlaceDummy(CloseOffset);
        public void PlaceFar() => PlaceDummy(FarOffset);
        public void PlaceInAir() => PlaceDummy(AirOffset);
        public void PlaceOutside() => PlaceDummy(OutsideOffset);
        public void Punch() => StartAttack(punchSkill, "Punch");
        public void Throw() => StartAttack(throwSkill, "Throw");
        public void HitEnemy() => DamageEnemy(10f);

        public void DefeatEnemy()
        {
            if (_damageReceiver != null) DamageEnemy(_damageReceiver.MaxHealth);
        }

        private void DamageEnemy(float amount)
        {
            if (_damageReceiver == null || _attacker == null || _damageReceiver.CurrentHealth <= 0f) return;

            Vector2 from = dummy.transform.position;
            Vector2 direction = (_attacker.position - from).normalized;
            if (direction == Vector2.zero) direction = Vector2.right;

            Vector2 point = _damageReceiver.GetComponent<Collider2D>().ClosestPoint(from);
            var damage = new DamageData { DamageAmount = amount, TargetType = HealthType.All };
            _damageReceiver.ApplyDamage(damage, point, direction, -direction);
        }

        public void ToggleWhiteCap()
        {
            if (whiteCapPrefab == null) return;

            _mode = _mode == Mode.WhiteCap ? Mode.Manual : Mode.WhiteCap;
            ResetTest();
        }

        public void ToggleHuntingCap()
        {
            if (huntingCapPrefab == null) return;

            _mode = _mode == Mode.HuntingCap ? Mode.Manual : Mode.HuntingCap;
            ResetTest();
        }

        public void Retreat()
        {
            if (!CanUseManualControls()) return;
            if (!_movement.IsGrounded)
            {
                _status = "Retreat: wait for the attacker to land";
                return;
            }

            _retreating = true;
            _status = "Retreat: moving";
        }

        public void CycleWall()
        {
            if (_attacker == null) return;

            _wallPosition = _wallPosition switch
            {
                WallPosition.Off => WallPosition.InFront,
                WallPosition.InFront => WallPosition.Behind,
                _ => WallPosition.Off
            };

            wall.gameObject.SetActive(_wallPosition != WallPosition.Off);
            if (!wall.gameObject.activeSelf) return;

            float targetSide = dummy.transform.position.x < _attacker.position.x ? -1f : 1f;
            float wallSide = _wallPosition == WallPosition.InFront ? targetSide : -targetSide;
            Vector3 position = wall.position;
            position.x = _attacker.position.x + wallSide * 0.58f;
            wall.position = position;
            Physics2D.SyncTransforms();
        }

        private void ResetAt(Vector2 position)
        {
            // Projectiles and blood effects are roots that can outlive the test attacker.
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out EnemyHitParticle bloodEffect))
                {
                    bloodEffect.Release();
                    continue;
                }

                if (!root.TryGetComponent<HuntingCapProjectile>(out _)) continue;

                root.SetActive(false);
                Destroy(root);
            }

            if (_attacker != null)
            {
                _attacker.gameObject.SetActive(false);
                Destroy(_attacker.gameObject);
            }

            _activeAttack = null;
            _retreating = false;
            _wallPosition = WallPosition.Off;
            wall.gameObject.SetActive(false);

            GameObject template = _mode switch
            {
                Mode.WhiteCap => whiteCapPrefab,
                Mode.HuntingCap => huntingCapPrefab,
                _ => attackerTemplate
            };
            GameObject attacker = Instantiate(template, position, Quaternion.identity, transform);
            attacker.name = _mode == Mode.Manual ? "Test Attacker" : template.name;
            attacker.SetActive(true);
            _attacker = attacker.GetComponent<Rigidbody2D>();
            var owner = attacker.GetComponent<ModuleOwner>();
            _movement = owner.GetModule<EnemyMovementModule>();
            _keepDistance = owner.GetModule<EnemyKeepDistanceModule>();
            _skills = owner.GetModule<SkillModule>();
            _whiteCap = owner.GetModule<WhiteCapFsm>();
            _huntingCap = owner.GetModule<HuntingCapFsm>();
            _damageReceiver = owner.GetModule<EnemyDamageReceiver>();
            if (_mode == Mode.Manual) owner.GetModule<EnemyCombatContext>().SetTarget(dummy.transform);

            dummy.ResetHits();
            if (_mode == Mode.Manual)
                PlaceClose();
            else
                PlaceOutside();

            _status = "Ready";
        }

        private void PlaceDummy(Vector2 offset)
        {
            if (_attacker == null) return;

            dummy.transform.position = _attacker.position + offset;
            Physics2D.SyncTransforms();
        }

        private bool CanUseManualControls() =>
            _mode == Mode.Manual && _attacker != null && !_retreating && (_activeAttack == null || !_activeAttack.IsUsing);

        private void StartAttack(SkillSO skill, string label)
        {
            if (!CanUseManualControls()) return;
            if (!_skills.CanUseSkill(skill))
            {
                _status = $"{label}: unavailable";
                return;
            }

            _skills.UseSkill(skill, true);
            _activeAttack = (EnemyAttackSkill)_skills.GetSkill(skill);
            _status = label;
        }

        private void OnGUI()
        {
            if (_status == null) return;

            Matrix4x4 previousMatrix = GUI.matrix;
            float scale = Mathf.Clamp(Mathf.Min(Screen.width / 900f, Screen.height / 500f), 0.6f, 3f);
            GUI.matrix = previousMatrix * Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float panelHeight = _mode == Mode.Manual ? 212f : 250f;
            GUILayout.BeginArea(new Rect(12f, 12f, 340f, panelHeight), GUI.skin.box);
            GUILayout.Label("Enemy module test");
            GUILayout.BeginHorizontal();
            string whiteCapButton = _mode == Mode.WhiteCap ? "4  Manual" : "4  WhiteCap FSM";
            string huntingCapButton = _mode == Mode.HuntingCap ? "5  Manual" : "5  HuntingCap FSM";
            if (whiteCapPrefab != null && GUILayout.Button(whiteCapButton)) ToggleWhiteCap();
            if (huntingCapPrefab != null && GUILayout.Button(huntingCapButton)) ToggleHuntingCap();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            bool previousEnabled = GUI.enabled;
            GUI.enabled = previousEnabled && CanUseManualControls();
            if (GUILayout.Button("1  Punch")) Punch();
            if (GUILayout.Button("2  Throw")) Throw();
            if (GUILayout.Button("3  Retreat")) Retreat();
            GUI.enabled = previousEnabled;
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Q  Close")) PlaceClose();
            if (GUILayout.Button("W  Far")) PlaceFar();
            if (GUILayout.Button("E  Air")) PlaceInAir();
            if (GUILayout.Button("X  Outside")) PlaceOutside();
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button($"F  Wall: {_wallPosition}")) CycleWall();
            if (GUILayout.Button("G  Edge")) ResetAtEdge();
            if (GUILayout.Button("R  Reset")) ResetTest();
            GUILayout.EndHorizontal();

            if (_mode != Mode.Manual)
            {
                GUILayout.BeginHorizontal();
                GUI.enabled = previousEnabled && _damageReceiver != null && _damageReceiver.CurrentHealth > 0f;
                if (GUILayout.Button("H  Hit enemy")) HitEnemy();
                if (GUILayout.Button("K  Defeat enemy")) DefeatEnemy();
                GUI.enabled = previousEnabled;
                GUILayout.EndHorizontal();

                if (_damageReceiver != null)
                    GUILayout.Label($"Enemy HP: {_damageReceiver.CurrentHealth:0.##} / {_damageReceiver.MaxHealth:0.##}");
            }

            string status = _status;
            if (_activeAttack != null)
                status += _activeAttack.IsPreparing ? ": preparing" : ": released / recovering";
            if (_whiteCap != null)
                status = $"WhiteCap: {_whiteCap.CurrentState}";
            if (_huntingCap != null)
                status = _huntingCap.IsRetreating ? "HuntingCap: Approach (retreat)" : $"HuntingCap: {_huntingCap.CurrentState}";
            if (_attacker == null)
                status = "Enemy defeated";

            GUILayout.Label(status);
            GUILayout.Label($"Hits: {dummy.HitCount}   Total damage: {dummy.TotalDamage:0.##}");
            if (_attacker != null)
                GUILayout.Label($"Target distance: {Vector2.Distance(_attacker.position, dummy.transform.position):0.00}");
            GUILayout.EndArea();
            GUI.matrix = previousMatrix;
        }
    }
}
