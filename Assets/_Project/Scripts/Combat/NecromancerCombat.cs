using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.HeroEditor;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Staff curses. Reach matches Magician Storm Burst: 3.6 × full range × 0.25.
    /// Each cast refreshes one curse on every living enemy in that radius.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class NecromancerCombat : MonoBehaviour
    {
        /// <summary>Same base reach as <see cref="MagicianCombat"/> before the Storm Burst cut.</summary>
        const float BaseReach = 3.6f;
        const float StormBurstRangeMultiplier = 0.25f;
        /// <summary>One full hit is about 1.61×. A curse is heavier, then paid out over time.</summary>
        const float CurseDamageMultiplier = 2.5f;
        const float AttackInterval = 1.05f;
        const float CastDuration = 0.32f;
        const float StaffRestAngle = -28f;
        const float StaffCastAngle = 18f;

        float _cooldown;
        float _castTimer;
        bool _casting;
        SpriteRenderer _bodyRenderer;
        Transform _staffPivot;

        float CurseRadius
        {
            get
            {
                var stats = GetComponent<PlayerStats>();
                var rangeMul = stats != null ? stats.AttackRangeMultiplier : GameSave.AttackRangeMultiplier;
                var scaled = StatCaps.ScaleAttackRangeMultiplier(PlayerClass.Necromancer, rangeMul);
                return BaseReach * scaled * StormBurstRangeMultiplier;
            }
        }

        void Awake()
        {
            _bodyRenderer = GetComponent<SpriteRenderer>();
            SetupStaff();
        }

        void Start() => HeroEditorCombatBridge.HideLegacyWeapons(this);

        void SetupStaff()
        {
            var pivotGo = new GameObject("StaffPivot");
            pivotGo.transform.SetParent(transform, false);
            pivotGo.transform.localPosition = new Vector3(0.08f, -0.22f, 0f);
            _staffPivot = pivotGo.transform;

            var staffGo = new GameObject("Staff");
            staffGo.transform.SetParent(_staffPivot, false);
            staffGo.transform.localPosition = new Vector3(0.28f, 0.04f, 0f);
            staffGo.transform.localScale = Vector3.one;

            var staffRenderer = staffGo.AddComponent<SpriteRenderer>();
            staffRenderer.sprite = ArtLibrary.GetClassWeaponSprite(PlayerClass.Necromancer);
            staffRenderer.color = new Color(0.62f, 0.38f, 0.92f, 1f);
            staffRenderer.sortingOrder = 20;
            staffGo.AddComponent<YSortRenderer>().Configure(3);

            _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffRestAngle);
        }

        void Update()
        {
            if (GetComponent<PlayerStats>().IsDead) return;

            _castTimer -= Time.deltaTime;
            if (_casting && _castTimer <= 0f)
            {
                _casting = false;
                if (_staffPivot != null)
                    _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffRestAngle);
            }

            if (_casting) return;

            var stats = GetComponent<PlayerStats>();
            var attackSpeed = stats != null ? stats.EffectiveAttackSpeed : 1f;
            _cooldown -= Time.deltaTime * attackSpeed;
            if (_cooldown > 0f) return;

            var radius = CurseRadius;
            var anchor = FindEnemyInRadius(radius);
            if (anchor == null) return;

            PerformCast(stats, anchor, radius);
        }

        void PerformCast(PlayerStats stats, EnemyActor anchor, float radius)
        {
            AudioManager.Instance?.PlaySwingSfx();
            _cooldown = AttackInterval;
            _casting = true;
            _castTimer = CastDuration;

            var faceRight = anchor.transform.position.x >= transform.position.x;
            HeroEditorCombatBridge.Slash(this, faceRight, _bodyRenderer);

            if (_staffPivot != null && !HeroEditorCombatBridge.IsActive(this))
                _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffCastAngle);

            var origin = (Vector2)transform.position;
            var radiusSq = radius * radius;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (((Vector2)enemy.transform.position - origin).sqrMagnitude > radiusSq) continue;
                var total = stats != null ? stats.RollDamage(enemy, CurseDamageMultiplier) : 1;
                enemy.ApplyCurse(total);
            }
        }

        EnemyActor FindEnemyInRadius(float radius)
        {
            var origin = (Vector2)transform.position;
            var radiusSq = radius * radius;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (((Vector2)enemy.transform.position - origin).sqrMagnitude <= radiusSq)
                    return enemy;
            }

            return null;
        }
    }
}
