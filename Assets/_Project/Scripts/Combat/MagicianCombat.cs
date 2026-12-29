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
    public class MagicianCombat : MonoBehaviour
    {
        const float PrimaryDamageMultiplier = 1.15f;
        /// <summary>Standard single-target primary: +40% base damage.</summary>
        const float StandardDamageBonus = 1.4f;
        const float SplashDamageMultiplier = 0.55f;
        const float SplashRadius = 1.6f;
        /// <summary>Storm Burst reaches a quarter of the focused bolt.</summary>
        const float StormBurstRangeMultiplier = 0.25f;
        const int StormBurstBolts = 8;
        /// <summary>Focused bolts chain at 80%. Storm Burst chains at 40%. Each link still halves.</summary>
        const float StandardChainChance = 0.80f;
        const float StormChainChance = 0.40f;
        const float MageChainBonus = 0.40f;
        const float MageChainStackBonus = 0.20f;
        const float ChainChanceCap = 1.70f;

        /// <summary>10% shorter than the old 4.0 reach. Archer is unchanged.</summary>
        [SerializeField] float attackRange = 3.6f;
        [SerializeField] float attackInterval = 0.95f;
        [SerializeField] float castDuration = 0.32f;

        const float StaffRestAngle = -28f;
        const float StaffCastAngle = 18f;

        float _cooldown;
        float _castTimer;
        bool _casting;
        SpriteRenderer _bodyRenderer;
        Transform _staffPivot;

        public bool IsCasting => _casting;

        float AttackRange
        {
            get
            {
                var stats = GetComponent<PlayerStats>();
                var rangeMul = stats != null ? stats.AttackRangeMultiplier : GameSave.AttackRangeMultiplier;
                return attackRange * rangeMul;
            }
        }

        /// <summary>
        /// Quarter of the focused bolt, including shop and level-up range.
        /// Chain picks add chance only. They do not add reach.
        /// </summary>
        float StormBurstRange => AttackRange * StormBurstRangeMultiplier;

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
            staffRenderer.sprite = ArtLibrary.Staff;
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

            var enemy = FindClosestEnemy();
            if (enemy == null) return;

            var range = UseStormBurst ? StormBurstRange : AttackRange;
            var dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist > range) return;

            PerformCast(enemy, range);
        }

        bool UseStormBurst =>
            GameSave.GetSelectedAttackMode(PlayerClass.Magician) == AttackMode.StormBurst
            && GameSave.StormBurstUnlocked;

        void PerformCast(EnemyActor enemy, float range)
        {
            AudioManager.Instance?.PlaySwingSfx();
            _cooldown = attackInterval;
            _casting = true;
            _castTimer = castDuration;

            var faceRight = enemy.transform.position.x >= transform.position.x;
            HeroEditorCombatBridge.Slash(this, faceRight, _bodyRenderer);

            if (_staffPivot != null && !HeroEditorCombatBridge.IsActive(this))
                _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffCastAngle);

            var stats = GetComponent<PlayerStats>();
            var origin = transform.position + new Vector3(0f, 0.36f, 0f);
            if (UseStormBurst)
            {
                var alreadyHit = new HashSet<EnemyActor>();
                for (var i = 0; i < StormBurstBolts; i++)
                {
                    var angle = i * Mathf.PI * 2f / StormBurstBolts;
                    var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    LightningBoltProjectile.SpawnRay(
                        origin,
                        dir,
                        range,
                        stats,
                        PrimaryDamageMultiplier,
                        alreadyHit,
                        ChainChance(stats, storm: true),
                        chainBudget: 12,
                        halveChain: true);
                }

                return;
            }

            LightningBoltProjectile.Spawn(
                origin,
                enemy,
                stats,
                PrimaryDamageMultiplier * StandardDamageBonus,
                SplashDamageMultiplier,
                SplashRadius,
                ChainChance(stats, storm: false),
                chainBudget: 12,
                halveChain: true);
        }

        static float ChainChance(PlayerStats stats, bool storm)
        {
            var chance = storm ? StormChainChance : StandardChainChance;
            if (stats != null && stats.RunMageChain)
                chance += MageChainBonus;
            if (stats != null && stats.RunMageChainStacks > 0)
                chance += stats.RunMageChainStacks * MageChainStackBonus;
            return Mathf.Min(ChainChanceCap, chance);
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
                if (d >= bestDist) continue;
                bestDist = d;
                best = enemy;
            }

            return best;
        }
    }
}