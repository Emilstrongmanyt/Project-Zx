using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.HeroEditor;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerCombat : MonoBehaviour
    {
        const float RestAngle = -65f;
        const float SwingAngle = 75f;
        const float WhirlwindRangeMultiplier = 1.2f;
        /// <summary>Standard single-target technique: +40% base damage.</summary>
        const float StandardDamageMultiplier = 1.4f;
        /// <summary>Paladin mace is about 30% weaker than the Batter swing, on both techniques.</summary>
        const float PaladinDamageMultiplier = 0.7f;

        /// <summary>10% shorter than the old 2.15 reach. Paladin stays at 80% of this. Archer is unchanged.</summary>
        [SerializeField] float attackRange = 1.935f;
        [SerializeField] float attackInterval = 0.5f;
        [SerializeField] float swingDuration = 0.22f;
        [SerializeField] float whirlwindDuration = 0.34f;

        float _cooldown;
        float _swingTimer;
        bool _swinging;
        bool _whirlwindSwing;
        bool _whirlwindDamageApplied;
        bool _swingFacingRight = true;
        Transform _batPivot;
        SpriteRenderer _bodyRenderer;

        public bool IsSwinging => _swinging;

        float BaseAttackRange
        {
            get
            {
                var stats = GetComponent<PlayerStats>();
                var rangeMul = stats != null ? stats.AttackRangeMultiplier : GameSave.AttackRangeMultiplier;
                rangeMul = StatCaps.ScaleAttackRangeMultiplier(BoundClass, rangeMul);
                var classMul = BoundClass == PlayerClass.Paladin ? 0.8f : 1f;
                return attackRange * rangeMul * classMul;
            }
        }

        float WhirlwindAttackRange => BaseAttackRange * WhirlwindRangeMultiplier;

        float ClassDamageMultiplier =>
            BoundClass == PlayerClass.Paladin ? PaladinDamageMultiplier : 1f;

        /// <summary>Batter by default. Paladin shares this attack and keeps its own technique key.</summary>
        public PlayerClass BoundClass { get; private set; } = PlayerClass.Batter;

        public void Configure(PlayerClass playerClass) => BoundClass = playerClass;

        bool UseWhirlwind =>
            GameSave.GetSelectedAttackMode(BoundClass) == AttackMode.Whirlwind
            && GameSave.WhirlwindUnlocked;

        void Awake()
        {
            _bodyRenderer = GetComponent<SpriteRenderer>();
            SetupBat();
        }

        void Start() => HeroEditorCombatBridge.HideLegacyWeapons(this);

        void SetupBat()
        {
            var pivotGo = new GameObject("BatPivot");
            pivotGo.transform.SetParent(transform, false);
            pivotGo.transform.localPosition = new Vector3(0.1f, -0.34f, 0f);
            _batPivot = pivotGo.transform;

            var batGo = new GameObject("BaseballBat");
            batGo.transform.SetParent(_batPivot, false);
            batGo.transform.localPosition = new Vector3(0.12f, -0.02f, 0f);
            batGo.transform.localScale = Vector3.one * 0.75f;

            var batRenderer = batGo.AddComponent<SpriteRenderer>();
            batRenderer.sprite = ArtLibrary.BaseballBat;
            batGo.AddComponent<YSortRenderer>().Configure(1);

            _batPivot.localRotation = Quaternion.Euler(0f, 0f, RestAngle);
        }

        void Update()
        {
            if (GetComponent<PlayerStats>().IsDead) return;

            UpdateSwingAnimation();
            if (_swinging) return;

            var stats = GetComponent<PlayerStats>();
            var attackSpeed = stats != null ? stats.EffectiveAttackSpeed : 1f;
            _cooldown -= Time.deltaTime * attackSpeed;
            if (_cooldown > 0f) return;

            if (UseWhirlwind)
            {
                if (!HasEnemyInRange(WhirlwindAttackRange)) return;
                PerformWhirlwind();
                return;
            }

            var enemy = FindClosestEnemy();
            if (enemy == null) return;

            var dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist > BaseAttackRange) return;

            PerformAttack(enemy);
        }

        void PerformAttack(EnemyActor enemy)
        {
            AudioManager.Instance?.PlaySwingSfx();
            _cooldown = attackInterval;
            _swinging = true;
            _whirlwindSwing = false;
            _whirlwindDamageApplied = false;
            _swingTimer = swingDuration;
            _swingFacingRight = enemy.transform.position.x >= transform.position.x;
            HeroEditorCombatBridge.Slash(this, _swingFacingRight, _bodyRenderer);

            var stats = GetComponent<PlayerStats>();
            CombatDamage.Apply(
                stats,
                enemy,
                StandardDamageMultiplier * ClassDamageMultiplier * (stats != null ? stats.FireDamageMultiplier : 1f),
                canApplyFrost: true,
                kindle: stats != null && stats.RunFireDamageBonus > 0.001f);
        }

        void PerformWhirlwind()
        {
            AudioManager.Instance?.PlaySwingSfx();
            _cooldown = attackInterval;
            _swinging = true;
            _whirlwindSwing = true;
            _whirlwindDamageApplied = false;
            _swingTimer = whirlwindDuration;
            _swingFacingRight = true;
            HeroEditorCombatBridge.Slash(this, true, _bodyRenderer);

            if (_batPivot != null)
                _batPivot.localScale = Vector3.one;
        }

        void UpdateSwingAnimation()
        {
            if (!_swinging) return;

            _swingTimer -= Time.deltaTime;
            var useHeroEditor = HeroEditorCombatBridge.IsActive(this);

            if (_whirlwindSwing)
            {
                var progress = 1f - Mathf.Clamp01(_swingTimer / whirlwindDuration);
                if (!useHeroEditor && _batPivot != null)
                {
                    var angle = Mathf.Lerp(0f, 360f, progress);
                    _batPivot.localRotation = Quaternion.Euler(0f, 0f, angle);
                }

                if (!_whirlwindDamageApplied && progress >= 0.55f)
                {
                    _whirlwindDamageApplied = true;
                    DamageEnemiesInRange(WhirlwindAttackRange);
                }
            }
            else if (!useHeroEditor && _batPivot != null)
            {
                var progress = 1f - Mathf.Clamp01(_swingTimer / swingDuration);
                var eased = Mathf.Sin(progress * Mathf.PI);
                var angle = Mathf.Lerp(RestAngle, SwingAngle, eased);
                if (!_swingFacingRight) angle = -angle;

                _batPivot.localScale = new Vector3(_swingFacingRight ? 1f : -1f, 1f, 1f);
                _batPivot.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (_swingTimer > 0f) return;

            _swinging = false;
            _whirlwindSwing = false;
            if (_batPivot != null)
            {
                _batPivot.localRotation = Quaternion.Euler(0f, 0f, RestAngle);
                _batPivot.localScale = Vector3.one;
            }
        }

        void DamageEnemiesInRange(float range)
        {
            var stats = GetComponent<PlayerStats>();
            var fire = stats != null ? stats.FireDamageMultiplier : 1f;
            var kindle = stats != null && stats.RunFireDamageBonus > 0.001f;
            foreach (var enemy in FindEnemiesInRange(range))
                CombatDamage.Apply(stats, enemy, ClassDamageMultiplier * fire, canApplyFrost: true, kindle: kindle);
        }

        bool HasEnemyInRange(float range)
        {
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (Vector2.Distance(transform.position, enemy.transform.position) <= range)
                    return true;
            }

            return false;
        }

        List<EnemyActor> FindEnemiesInRange(float range)
        {
            var hits = new List<EnemyActor>();
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (Vector2.Distance(transform.position, enemy.transform.position) <= range)
                    hits.Add(enemy);
            }

            return hits;
        }

        EnemyActor FindClosestEnemy()
        {
            EnemyActor best = null;
            var bestDist = float.MaxValue;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var d = Vector2.Distance(transform.position, enemy.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = enemy;
                }
            }

            return best;
        }
    }
}