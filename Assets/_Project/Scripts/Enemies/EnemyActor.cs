using System.Collections.Generic;
using ProjectZx.Combat;
using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.Waves;
using ProjectZx.World;
using UnityEngine;
using StairBoss = ProjectZx.Waves.StackedBossId;

namespace ProjectZx.Enemies
{
    public enum EnemySpecialRole
    {
        None = 0,
        Mender = 1,
        Hexer = 2,
        Bulwark = 3,
        Volatile = 4
    }

    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyActor : MonoBehaviour
    {
        /// <summary>Max distance to start / sustain fire breath (engagement).</summary>
        const float FireBreathEngageRange = 6.75f;
        /// <summary>Damage only within the visible stream length (matches VFX). +20% vs prior 4.0.</summary>
        const float FireBreathDamageRange = 4.8f;
        // The sheet's burst starts a little in from the left edge. Pull the pivot
        // into the snout by this much so that burst touches the mouth.
        const float KilnBreathMouthInset = 0.55f;
        const float FireBreathDuration = 3f;
        const float FireBreathCooldown = 12f;
        const float FireBreathTick = 0.45f;
        const int FireBreathSortOffset = 40;
        /// <summary>Cosine of half-angle for breath damage cone (~35° half-angle — tighter to VFX).</summary>
        const float FireBreathConeDot = 0.82f;
        /// <summary>Bosses keep chasing while breathing, at reduced speed.</summary>
        const float FireBreathMoveSpeedMultiplier = 0.6f;
        const float CastSkin = 0.1f;
        /// <summary>Frost Tip: keep 40% speed for 1 second (−60% move).</summary>
        const float ChillSpeedMultiplier = 0.4f;
        const float ChillDuration = 1f;
        const float SprintDuration = 2f;
        const float SprintCooldown = 10f;
        const float SprintSpeedMultiplier = 2.1f;
        const float HpPotionDropChance = 0.05f;
        const float BossHpPotionDropChance = 0.12f;
        const float MapLootDropChance = 0.005f;
        /// <summary>Very rare ring/necklace/cape/helm drops for the camp treasure chest.</summary>
        // ~half prior rates so jewelry/capes stay rare.
        const float EquipmentDropChance = 0.0015f;
        const float EliteEquipmentDropChance = 0.025f;
        const float BossEquipmentDropChance = 0.12f;
        /// <summary>Emberwilds trash: half health, softer hits. Speed stays on the old 0.75 scale.</summary>
        const float OutsideZombieHpScale = 0.5f;
        const float OutsideZombieAttackScale = 0.65f;
        const float OutsideZombieSpeedScale = 0.75f;
        /// <summary>All enemies on Inside Survival map: −15% move speed.</summary>
        const float InsideMapSpeedScale = 0.85f;
        const float RoundFortyBossStatScale = 4.5f;
        /// <summary>Crypt R50 Minotaur: slightly above Dungeon R40 footprint before map mult.</summary>
        const float RoundFiftyBossStatScale = 5f;
        /// <summary>Crypt trash packs vs Dungeon elite baseline. Health and damage only; speed stays with the round cap.</summary>
        const float CryptTrashStatScale = 1.15f;
        /// <summary>Cinderfen trash. Health and damage only.</summary>
        const float CinderfenTrashStatScale = 1.22f;
        /// <summary>Hollow Choir trash. Health and damage only.</summary>
        const float HollowChoirTrashStatScale = 1.30f;
        /// <summary>Trash move speed uses rounds up to this, then further rounds add health instead.</summary>
        const int TrashSpeedRoundCap = 15;
        /// <summary>Scaling bosses stop gaining move speed after this round. Stage bosses set their own speed.</summary>
        const int BossSpeedRoundCap = 20;
        const float BossProjectileInterval = 1.5f;
        const float BossProjectileLifetime = 5f;
        const float BossProjectileSpeed = 2.2f;
        const float RangedPreferredMin = 4.2f;
        const float RangedPreferredMax = 7.5f;
        const float RangedShootRange = 9f;
        const float ChargeWindupSeconds = 0.35f;
        const float ChargeDashSeconds = 0.42f;
        const float ChargeRecoverSeconds = 0.55f;
        const float ChargeDashSpeedMultiplier = 3.6f;
        const float ChargeMinRange = 2.4f;
        const float ChargeMaxRange = 8.5f;
        const float ChargeCooldown = 4.5f;
        const float OrbitPreferredMin = 2.8f;
        const float OrbitPreferredMax = 5.2f;
        const float OrbitBiteSeconds = 1.1f;
        const float OrbitCircleSeconds = 2.4f;
        const float StrafeFlipSeconds = 0.55f;
        const float RangedProjectileInterval = 2.1f;
        const float RangedProjectileLifetime = 3.2f;
        const float RangedProjectileSpeed = 5.5f;
        const float RangedAttackAnimSeconds = 0.45f;
        const float MeleeAttackAnimSeconds = 0.5f;
        const float BaseContactRange = 0.75f;
        const float IgniteDuration = 3f;
        const int IgniteTickCount = 3;
        const int BleedTickCount = 2;
        /// <summary>First boss crystal guaranteed when the player can still pick; later bosses 45%.</summary>
        const float BossEpicCrystalDropChance = 0.45f;
        const float KilnEnragedBreathCooldown = 8f;
        const float AshMaulEnragedChargeCooldown = 3f;
        const float AshMaulImpactRadius = 2.2f;
        const float AshMaulImpactScale = 0.6f;
        const float HeraldRingRadius = 7.5f;
        const float HeraldPlayerClearance = 4f;
        const float HeraldAddSeparation = 3f;
        const float HeraldJitter = 0.4f;
        const float CinderInterval = 8f;
        const float CinderEnragedInterval = 6f;
        const float CinderRadius = 5.5f;
        const float CinderEnragedRadius = 7.5f;
        const float CinderTelegraphSeconds = 1f;
        const float ChoirInterval = 7f;
        const float ChoirDamageScale = 0.8f;
        const float OssuaryInterval = 9f;
        const float OssuaryWindupSeconds = 1f;
        const float OssuaryCleaveRange = 3.5f;
        const float OssuaryOpenSeconds = 1.2f;
        const float OssuaryFrontScale = 0.45f;
        const float BellInterval = 10f;
        const float BellHasteRadius = 16f;
        const float BellCommitRadius = 12f;
        const float BellHasteScale = 1.4f;
        const float BellHasteSeconds = 2f;
        const float BellShotGap = 0.35f;
        const int BellShotCount = 3;
        const float StackedBossPatrolRadius = 4f;
        static readonly float[] HeraldPlaceRadii = { HeraldRingRadius, 6f, 8f, 9f, 6f, 8f, 9f, 6f, 8f };

        public bool IsAlive { get; private set; } = true;
        public bool IsBoss { get; private set; }
        public bool IsRanged { get; private set; }
        public EnemySpecialRole SpecialRole { get; private set; }
        float _specialTimer;
        /// <summary>Bats / winged demons — chill/slow immune with bosses.</summary>
        public bool IsFlying { get; private set; }
        public bool IsSlowImmune => IsBoss || IsFlying;
        public bool IsRoundTwentyBoss { get; private set; }
        public bool IsRoundThirtyBoss { get; private set; }
        public bool IsRoundFortyBoss { get; private set; }
        public bool IsRoundFiftyBoss { get; private set; }
        public bool IsRoundSixtyBoss { get; private set; }
        public bool IsRoundSeventyBoss { get; private set; }
        /// <summary>Post-R20 elite trash: stronger stats/rewards, 1.3× visual scale applied by factory.</summary>
        public bool IsElite { get; private set; }
        public EnemyMovementMode MovementMode { get; private set; } = EnemyMovementMode.Chase;
        public StairBoss StackedBossId { get; private set; }
        /// <summary>Regulars keep StackedBossId.None, so the stair test is this flag.</summary>
        public bool IsStackedFront { get; private set; }
        public bool SuppressEpicCrystal { get; private set; }
        public StackedPack StackedPack => _stackedPack;
        /// <summary>Session clears this during the spawn lock. Boss timers do not advance while it is false.</summary>
        public bool AllowStackedTicks { get; set; } = true;
        public static System.Action<EnemyActor> StackedFrontKilled;
        /// <summary>World radius of the fitted boss circle. Zero for trash, whose origin stays the pivot.</summary>
        public float BodyRadiusWorld { get; private set; }

        /// <summary>Distance from a point to the hittable body. Bosses measure to the sprite edge.</summary>
        public float DistanceToBody(Vector2 point)
        {
            var gap = Vector2.Distance(point, transform.position);
            if (BodyRadiusWorld <= 0.05f) return gap;
            return Mathf.Max(0f, gap - BodyRadiusWorld);
        }

        int _hp;
        int _maxHp;
        int _attack;
        float _speed;
        float _chillTimer;
        float _hardFreezeTimer;
        Color _baseColor = Color.white;
        int _round;
        Transform _player;
        PlayerStats _playerStats;
        Rigidbody2D _rb;
        SpriteRenderer _renderer;
        float _contactCooldown;
        float _fireBreathCooldown;
        float _fireBreathTimer;
        float _fireBreathDamageTimer;
        bool _fireBreathing;
        int _fireAnimFrame;
        float _fireAnimTimer;
        Sprite _idleSprite;
        Sprite _attackSprite;
        Sprite _hitSprite;
        Sprite _hitSpriteAttack;
        float _hitSpriteTimer;
        Sprite[] _standFrames = System.Array.Empty<Sprite>();
        Sprite[] _walkFrames = System.Array.Empty<Sprite>();
        Sprite[] _attackFrames = System.Array.Empty<Sprite>();
        int _bodyAnimFrame;
        float _bodyAnimTimer;
        bool _facesRightByDefault = true;
        bool _bossBLowPhase;
        bool _wasMoving;
        GameObject _fireBreathFx;
        SpriteRenderer _fireBreathRenderer;
        Vector2 _fireBreathAim = Vector2.left;
        float _blockedTimer;
        bool _canSprint;
        bool _sprinting;
        float _sprintTimer;
        float _sprintCooldown;
        enum ChargePhase { Ready, Windup, Dash, Recover }
        ChargePhase _chargePhase = ChargePhase.Ready;
        float _chargeTimer;
        float _chargeCooldown;
        Vector2 _chargeDir = Vector2.right;
        float _orbitSign = 1f;
        float _orbitPhaseTimer;
        bool _orbitBiting;
        float _strafeSign = 1f;
        float _strafeFlipTimer;
        float _bossProjectileCooldown;
        float _rangedProjectileCooldown;
        float _rangedAttackAnimTimer;
        float _meleeAttackAnimTimer;
        float _contactRange = BaseContactRange;
        int _igniteTicksRemaining;
        float _igniteTickTimer;
        int _igniteDamageRemaining;
        int _bleedTicksRemaining;
        float _bleedTickTimer;
        int _bleedDamageRemaining;
        int _curseTicksRemaining;
        float _curseTickTimer;
        int _curseDamageRemaining;
        // EndFireBreath assigns this. An 8s write on the live cooldown would be replaced by the 12s const.
        float _fireBreathCooldownDuration = FireBreathCooldown;
        // Recover assigns this. Ash Maul's 3s would be replaced by the 4.5s const.
        float _chargeCooldownDuration = ChargeCooldown;
        StackedPack _stackedPack;
        Vector2 _stackedHome;
        Vector2 _roamPoint;
        float _roamTimer;
        bool _roamPointValid;
        bool _stackedBossHunting;
        bool _bossOriginSeated;
        Vector2 _bossPivot01 = new(0.5f, 0.5f);
        Vector2 _bossMouthLocal;
        bool _kilnHeat;
        bool _ashMaulEnraged;
        bool _ashMaulImpactPending;
        bool _wyrmImpactPending;
        float _revenantTimer = 2.2f;
        float _crownTimer = 6f;
        float _emberTimer = 7f;
        int _emberPhase;
        float _ossuaryFollowup;
        float _heraldTimer;
        int _heraldNextIndex;
        bool _heraldPulsing;
        bool _heraldCapBlocked;
        Vector2 _heraldCentroidSum;
        StackedPack _heraldPack;
        List<Vector2> _heraldPlaced;
        int _livingNonBossCap;
        StackedFrontStatRow _heraldRegular;
        int _heraldLootRound;
        float _cinderTimer;
        float _cinderInterval = CinderInterval;
        float _cinderRadius = CinderRadius;
        float _cinderTelegraph;
        bool _cinderTelegraphing;
        bool _cinderEnraged;
        float _choirTimer;
        StackedDetonationMark _choirMark;
        float _ossuaryTimer;
        float _ossuaryWindup;
        bool _ossuaryWinding;
        float _ossuaryOpenTimer;
        bool _ossuaryAnnounced;
        float _bellTimer;
        int _bellShotsLeft;
        float _bellShotGap;
        float _stackedHasteTimer;
        float _stackedHasteMultiplier = 1f;
        static readonly Collider2D[] SolidHits = new Collider2D[8];

        readonly List<RaycastHit2D> _castHits = new();
        const float BodyAnimFrameSeconds = 0.1f;

        static float BossHpPressure(int round)
        {
            if (round <= 10)
                return Mathf.Lerp(1.12f, 1.22f, Mathf.Clamp01((round - 1) / 9f));
            var decades = (round - 10) / 10f;
            return 1.22f + decades * 0.2f + decades * decades * 0.055f;
        }

        static float BossAttackPressure(int round)
        {
            if (round <= 10)
                return Mathf.Lerp(1.08f, 1.16f, Mathf.Clamp01((round - 1) / 9f));
            var decades = (round - 10) / 10f;
            return 1.16f + decades * 0.12f + decades * decades * 0.018f;
        }

        public void Initialize(
            int round,
            bool isBoss,
            bool isRoundTwentyBoss = false,
            EnemyZombieKind zombieKind = EnemyZombieKind.Outside,
            bool isRoundThirtyBoss = false,
            bool isRoundFortyBoss = false,
            bool isRanged = false,
            bool isRoundFiftyBoss = false,
            bool isElite = false,
            EnemyMovementMode? forcedMovementMode = null,
            MonsterAnimSet preloadedAnimSet = default,
            Transform player = null,
            EnemySpecialRole specialRole = EnemySpecialRole.None,
            bool isRoundSixtyBoss = false,
            bool isRoundSeventyBoss = false)
        {
            _round = round;
            IsBoss = isBoss;
            IsRanged = isRanged && !isBoss;
            IsElite = isElite && !isBoss;
            IsRoundTwentyBoss = isRoundTwentyBoss;
            IsRoundThirtyBoss = isRoundThirtyBoss;
            IsRoundFortyBoss = isRoundFortyBoss;
            IsRoundFiftyBoss = isRoundFiftyBoss;
            IsRoundSixtyBoss = isRoundSixtyBoss;
            IsRoundSeventyBoss = isRoundSeventyBoss;
            _hp = isBoss ? 250 + round * 34 : 18 + round * 6;
            _attack = isBoss ? 20 + round : 6 + Mathf.FloorToInt(round * 0.6f);
            var speedRound = Mathf.Min(round, isBoss ? BossSpeedRoundCap : TrashSpeedRoundCap);
            _speed = isBoss ? 1.5f + speedRound * 0.03f : 1.2f + speedRound * 0.07f;

            // Inside R30 stage boss: same footprint as Outside R20 boss, 3× that boss's stats.
            if (isRoundThirtyBoss)
            {
                const int outsideR20Hp = 220 + 20 * 30;
                const int outsideR20Attack = 18 + 20;
                const float outsideR20Speed = 1.5f + 20 * 0.03f;
                _hp = outsideR20Hp * 3;
                _attack = outsideR20Attack * 3;
                _speed = outsideR20Speed;
            }

            // Dungeon R40 final boss: same footprint, 4.5× Outside R20 stats (no fire breath).
            if (isRoundFortyBoss)
            {
                const int outsideR20Hp = 220 + 20 * 30;
                const int outsideR20Attack = 18 + 20;
                const float outsideR20Speed = 1.5f + 20 * 0.03f;
                _hp = Mathf.RoundToInt(outsideR20Hp * RoundFortyBossStatScale);
                _attack = Mathf.RoundToInt(outsideR20Attack * RoundFortyBossStatScale);
                _speed = outsideR20Speed;
            }

            // Crypt R50 Minotaur: heavier footprint than R40 before map mult.
            if (isRoundFiftyBoss)
            {
                const int outsideR20Hp = 220 + 20 * 30;
                const int outsideR20Attack = 18 + 20;
                const float outsideR20Speed = 1.5f + 20 * 0.03f;
                _hp = Mathf.RoundToInt(outsideR20Hp * RoundFiftyBossStatScale);
                _attack = Mathf.RoundToInt(outsideR20Attack * RoundFiftyBossStatScale);
                _speed = outsideR20Speed * 1.05f;
            }

            if (!isBoss)
            {
                var kindScale = zombieKind switch
                {
                    EnemyZombieKind.InsideElite => 2f,
                    EnemyZombieKind.Inside => 1.5f,
                    _ => 1f
                };

                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * kindScale));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * kindScale));
                // Higher enemy types stay a step quicker, not twice as fast. The old speed budget is health.
                var kindSpeed = zombieKind switch
                {
                    EnemyZombieKind.InsideElite => 1.08f,
                    EnemyZombieKind.Inside => 1.04f,
                    _ => 1f
                };
                var kindTank = zombieKind switch
                {
                    EnemyZombieKind.InsideElite => 1.45f,
                    EnemyZombieKind.Inside => 1.25f,
                    _ => 1f
                };
                _speed *= kindSpeed;
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * kindTank));

                var roundScale = Mathf.Pow(1.02f, Mathf.Max(0, round - 1));
                var speedRoundScale = Mathf.Pow(1.02f, Mathf.Max(0, Mathf.Min(round, TrashSpeedRoundCap) - 1));
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * roundScale));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * roundScale));
                _speed *= speedRoundScale;

                // Outside-kind packs on later maps keep the old 0.75 health and speed.
                // Emberwilds itself is the softer curve.
                if (zombieKind == EnemyZombieKind.Outside)
                {
                    if (GameSessionContext.SurvivalMap == SurvivalMapKind.Outside)
                    {
                        _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * OutsideZombieHpScale));
                        _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * OutsideZombieAttackScale));
                    }
                    else
                    {
                        _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * OutsideZombieSpeedScale));
                    }

                    _speed *= OutsideZombieSpeedScale;
                }

                // Crypt trash: tougher than Dungeon elite packs, without a speed bump.
                if (GameSessionContext.SurvivalMap == SurvivalMapKind.Crypt)
                {
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * CryptTrashStatScale));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * CryptTrashStatScale));
                }

                if (GameSessionContext.SurvivalMap == SurvivalMapKind.Cinderfen)
                {
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * CinderfenTrashStatScale));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * CinderfenTrashStatScale));
                }

                if (GameSessionContext.SurvivalMap == SurvivalMapKind.HollowChoir)
                {
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * HollowChoirTrashStatScale));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * HollowChoirTrashStatScale));
                }

                // Dungeon elites no longer outrun the round cap; a light slow keeps packs readable.
                if (GameSessionContext.SurvivalMap == SurvivalMapKind.Dungeon && round >= 15)
                {
                    var late = Mathf.InverseLerp(15f, 40f, round);
                    _speed *= Mathf.Lerp(0.96f, 0.88f, late);
                }

                // Past the speed cap, each round adds health instead of pace.
                // R40 ≈ 2.75×, R100 ≈ 6.95× the pre-cap health curve. Attack stays on a gentler slope.
                if (round > TrashSpeedRoundCap)
                {
                    var tank = 1f + (round - TrashSpeedRoundCap) * 0.07f;
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * tank));
                }

                if (round > 20)
                {
                    var lateAttack = 1f + (round - 20) * 0.035f;
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * lateAttack));
                }

                // Named elites: denser threats with better loot (visual scale applied in factory).
                if (IsElite)
                {
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 1.55f));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 1.35f));
                    _speed *= 1.08f;
                }
            }

            // Inside Survival map: every enemy (including bosses) moves 15% slower.
            if (GameSessionContext.SurvivalMap == SurvivalMapKind.Inside)
                _speed *= InsideMapSpeedScale;

            // Same pace scale as the hero, applied after map and kind modifiers.
            _speed *= TapMovement.MovePaceScale;

            // Inside Survival bosses: 1.5× HP and damage (including R30 stage boss).
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Inside)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 1.5f));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 1.5f));
            }

            // Dungeon Survival bosses: 2× HP and damage (including R40 stage boss).
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Dungeon)
            {
                _hp = Mathf.Max(1, _hp * 2);
                _attack = Mathf.Max(1, _attack * 2);
            }

            // Crypt Survival bosses: 2.5× HP and damage (including R50 Minotaur).
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Crypt)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 2.5f));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 2.5f));
            }

            // Cinderfen bosses: ×2.8 before pressure and the late lerp. RoundToInt stays in this block.
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Cinderfen)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 2.8f));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 2.8f));
            }

            // Hollow Choir bosses: ×3.2, same position in the curve.
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.HollowChoir)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 3.2f));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 3.2f));
            }

            // Unlimited Survival bosses: 5× HP and damage (every 10th-round boss + R100).
            if (isBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Unlimited)
            {
                _hp = Mathf.Max(1, _hp * 5);
                _attack = Mathf.Max(1, _attack * 5);
            }

            // Every boss, including stage bosses. Early rounds move a little.
            // Later rounds climb faster, and attack climbs with health.
            if (isBoss)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * BossHpPressure(round)));
                _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * BossAttackPressure(round)));
                if (GameSessionContext.SurvivalMap == SurvivalMapKind.Outside)
                {
                    // Emberwilds bosses stay a step above trash, then 25% less health.
                    // The 2×–8× curve is for later maps.
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 1.1f * 0.75f));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * 1.05f));
                }
                else
                {
                    // Round 1 is about 2× health. Round 100 is about 8×. Damage climbs with it, slower.
                    var late = Mathf.Clamp01((round - 1) / 99f);
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * Mathf.Lerp(2f, 8f, late)));
                    _attack = Mathf.Max(1, Mathf.RoundToInt(_attack * Mathf.Lerp(1.5f, 2.25f, late)));
                }
            }

            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _player = player != null
                ? player
                : GameObject.FindGameObjectWithTag("Player")?.transform;
            _playerStats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            _maxHp = Mathf.Max(1, _hp);
            if (preloadedAnimSet.IsValid)
                ApplyAnimSet(preloadedAnimSet);
            else
            {
                ApplySprites(
                    isBoss,
                    isRoundTwentyBoss || isRoundThirtyBoss || isRoundFortyBoss || isRoundFiftyBoss,
                    zombieKind,
                    IsRanged,
                    forcedMovementMode);
            }

            ResolveMovementMode(forcedMovementMode, round);

            if (_renderer != null)
            {
                _renderer.sprite = _idleSprite;
                _baseColor = Color.white;
                var tintMap = GameSessionContext.SurvivalMap;
                if (tintMap == SurvivalMapKind.Cinderfen)
                {
                    _baseColor = IsRoundSixtyBoss
                        ? new Color(1f, 0.55f, 0.28f, 1f)
                        : new Color(1f, 0.82f, 0.68f, 1f);
                }
                else if (tintMap == SurvivalMapKind.HollowChoir)
                {
                    _baseColor = IsRoundSeventyBoss
                        ? new Color(0.62f, 0.48f, 1f, 1f)
                        : new Color(0.82f, 0.78f, 1f, 1f);
                }

                _renderer.color = _baseColor;
                var flash = GetComponent<HitFlash>();
                if (flash != null) flash.SetBaseColor(_baseColor);
            }

            // Fire breath only on each map's final boss (Outside R20 / Inside R30).
            // Decade R10 bosses stay melee; R40 / R50 use projectiles instead.
            if (isRoundTwentyBoss || isRoundThirtyBoss)
                SetupFireBreathFx();

            if (isRoundFortyBoss || isRoundFiftyBoss)
                _bossProjectileCooldown = BossProjectileInterval * 0.5f;

            if (IsRanged || MovementMode == EnemyMovementMode.Kite)
            {
                // Slightly squishier casters that hang back and shoot.
                if (IsRanged)
                {
                    _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 0.85f));
                    _maxHp = Mathf.Max(1, _hp);
                    _speed *= 0.9f;
                }

                _rangedProjectileCooldown = Random.Range(0.4f, RangedProjectileInterval * 0.6f);
            }

            ApplySpecialRole(specialRole);

            _attack = Mathf.Max(1, _attack * 2);

            // Melee touch range follows the body-sized world collider (not full sprite extent).
            var col = GetComponent<CircleCollider2D>();
            if (col != null)
            {
                var worldRadius = col.radius * Mathf.Abs(transform.lossyScale.x);
                _contactRange = Mathf.Max(BaseContactRange, worldRadius + 0.25f);
            }
            else
            {
                _contactRange = IsBoss ? 1.2f : BaseContactRange;
            }

            if (IsBoss)
                SeatBossOrigin();

            // Sprint mode (and legacy chase with sprint unlocked) may burst.
            _canSprint = !isBoss
                        && MovementMode is EnemyMovementMode.Sprint or EnemyMovementMode.Chase
                        && !IsRanged
                        && !IsFlying
                        && (MovementMode == EnemyMovementMode.Sprint || round >= 10);
            if (MovementMode == EnemyMovementMode.Sprint)
                _canSprint = !isBoss && !IsFlying;
            _sprintCooldown = Random.Range(1.2f, SprintCooldown * 0.6f);
            _chargeCooldown = Random.Range(0.8f, ChargeCooldown * 0.5f);
            _orbitSign = Random.value < 0.5f ? -1f : 1f;
            _strafeSign = Random.value < 0.5f ? -1f : 1f;
            _strafeFlipTimer = StrafeFlipSeconds;
            _orbitPhaseTimer = OrbitCircleSeconds;

            if (IsFlying)
                CapFlyingMoveSpeed();

            EnemyRegistry.Register(this);
        }

        /// <summary>
        /// Stair stats and mode. Does not call Initialize: that forces every boss to Chase.
        /// </summary>
        public void InitializeStackedFront(
            StackedFrontStatRow stats,
            int lootAliasRound,
            bool isBoss,
            StairBoss bossId,
            bool isRanged,
            MonsterAnimSet animSet,
            bool elite = false)
        {
            if (!isBoss)
                bossId = StairBoss.None;
            if (isBoss)
                elite = false;

            _round = lootAliasRound;
            IsBoss = isBoss;
            IsStackedFront = true;
            SuppressEpicCrystal = true;
            StackedBossId = bossId;
            IsElite = elite;
            SpecialRole = EnemySpecialRole.None;

            var ranged = isRanged;
            var mode = EnemyMovementMode.Chase;
            if (bossId == StairBoss.AshMaul || bossId == StairBoss.CinderWyrm)
                mode = EnemyMovementMode.Charge;
            else if (bossId == StairBoss.AshHerald)
            {
                mode = EnemyMovementMode.Kite;
                ranged = true;
            }
            else if (ranged)
                mode = EnemyMovementMode.Kite;

            if (isBoss && bossId != StairBoss.AshHerald)
                ranged = false;

            _hp = Mathf.Max(1, stats.Hp);
            _attack = Mathf.Max(1, stats.Attack);
            _speed = stats.Speed;
            if (!isBoss && ranged)
            {
                _hp = Mathf.Max(1, Mathf.RoundToInt(_hp * 0.85f));
                _speed *= 0.9f;
            }

            _speed *= TapMovement.MovePaceScale;
            IsRanged = ranged;
            MovementMode = mode;

            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _player = GameObject.FindGameObjectWithTag("Player")?.transform;
            _playerStats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            _maxHp = Mathf.Max(1, _hp);
            _stackedHome = transform.position;
            ApplyAnimSet(animSet);
            // The kiln bear is drawn facing the camera. Its claw sheet travels to the
            // right of the cell, so the shared right-facing flip already aims that swipe.
            IsFlying = false;

            if (_renderer != null)
            {
                _renderer.sprite = _idleSprite;
                _baseColor = isBoss
                    ? StackedBossTint(bossId)
                    : elite ? new Color(1f, 0.55f, 0.22f, 1f) : Color.white;
                _renderer.color = _baseColor;
                var flash = GetComponent<HitFlash>();
                if (flash != null) flash.SetBaseColor(_baseColor);
            }

            if (bossId == StairBoss.KilnWarden)
                SetupFireBreathFx();

            if (IsRanged || MovementMode == EnemyMovementMode.Kite)
                _rangedProjectileCooldown = Random.Range(0.4f, RangedProjectileInterval * 0.6f);

            var col = GetComponent<CircleCollider2D>();
            if (col != null)
            {
                var worldRadius = col.radius * Mathf.Abs(transform.lossyScale.x);
                _contactRange = Mathf.Max(BaseContactRange, worldRadius + 0.25f);
            }
            else
            {
                _contactRange = IsBoss ? 1.2f : BaseContactRange;
            }

            if (isBoss)
                SeatBossOrigin();

            _chargeCooldown = Random.Range(0.8f, _chargeCooldownDuration * 0.5f);
            if (TryFloorOf(bossId, out var floor))
            {
                _livingNonBossCap = floor.LivingNonBossCap;
                _heraldRegular = floor.Regular;
                _heraldLootRound = floor.LootAliasRound;
            }
            if (bossId == StairBoss.AshHerald)
                _heraldTimer = StackedFrontCatalog.HeraldIntervalSeconds;
            if (bossId == StairBoss.CinderMaul)
                _cinderTimer = _cinderInterval;
            if (bossId == StairBoss.ChoirOfCinders)
                _choirTimer = ChoirInterval;
            if (bossId == StairBoss.IronOssuary)
                _ossuaryTimer = OssuaryInterval;
            if (bossId == StairBoss.GraveBell)
                _bellTimer = BellInterval;
            if (bossId == StairBoss.AshRevenant)
                _revenantTimer = 2.2f;
            if (bossId == StairBoss.CrownWarden)
                _crownTimer = 6f;
            if (bossId == StairBoss.LastEmber)
                _emberTimer = 7f;

            EnemyRegistry.Register(this);
        }

        public void AssignStackedPack(StackedPack pack)
        {
            _stackedPack = pack;
        }

        /// <summary>Assigns the multiplier. A second toll refreshes the end time instead of stacking.</summary>
        public void ApplyStackedHaste(float multiplier, float duration)
        {
            if (!IsAlive || multiplier <= 0f || duration <= 0f) return;
            _stackedHasteMultiplier = multiplier;
            _stackedHasteTimer = duration;
        }

        public void DespawnSilent()
        {
            if (!IsAlive) return;
            IsAlive = false;
            CancelStackedDeathEffects();
            EnemyRegistry.Unregister(this);
            if (_rb != null)
                _rb.linearVelocity = Vector2.zero;
            if (_fireBreathFx != null)
                _fireBreathFx.SetActive(false);
            Destroy(gameObject);
        }

        static Color StackedBossTint(StairBoss bossId)
        {
            switch (bossId)
            {
                case StairBoss.KilnWarden: return new Color(1f, 0.72f, 0.45f, 1f);
                case StairBoss.AshRevenant: return new Color(0.85f, 1f, 0.45f, 1f);
                case StairBoss.CinderWyrm: return new Color(0.45f, 0.95f, 0.55f, 1f);
                case StairBoss.CrownWarden: return new Color(0.72f, 0.45f, 1f, 1f);
                case StairBoss.LastEmber: return new Color(1f, 0.92f, 0.55f, 1f);
                case StairBoss.AshMaul: return new Color(1f, 0.62f, 0.40f, 1f);
                case StairBoss.AshHerald: return new Color(1f, 0.55f, 0.28f, 1f);
                case StairBoss.CinderMaul: return new Color(0.95f, 0.55f, 0.32f, 1f);
                case StairBoss.ChoirOfCinders: return new Color(1f, 0.55f, 0.35f, 1f);
                case StairBoss.IronOssuary: return new Color(0.78f, 0.78f, 0.82f, 1f);
                case StairBoss.GraveBell: return new Color(0.75f, 0.70f, 0.95f, 1f);
                default: return Color.white;
            }
        }

        void OnDestroy()
        {
            EnemyRegistry.Unregister(this);
        }

        void ResolveMovementMode(EnemyMovementMode? forced, int round)
        {
            if (IsBoss)
            {
                MovementMode = EnemyMovementMode.Chase;
                return;
            }

            if (forced.HasValue)
            {
                MovementMode = forced.Value;
            }
            else if (IsRanged)
            {
                MovementMode = EnemyMovementMode.Kite;
            }
            else if (IsFlying)
            {
                MovementMode = EnemyMovementMode.Fly;
            }
            else
            {
                MovementMode = RollAmbientMovementMode(round);
            }

            // Explicit mode wins over art-name flying for ground pressure packs.
            if (MovementMode == EnemyMovementMode.Fly)
                IsFlying = true;
            else if (MovementMode is EnemyMovementMode.Chase or EnemyMovementMode.Sprint
                     or EnemyMovementMode.Charge or EnemyMovementMode.Orbit or EnemyMovementMode.Strafe)
                IsFlying = false;

            if (MovementMode == EnemyMovementMode.Kite)
                IsRanged = true;
        }

        static EnemyMovementMode RollAmbientMovementMode(int round)
        {
            if (round < 6) return EnemyMovementMode.Chase;
            var roll = Random.value;
            if (round < 10)
                return roll < 0.7f ? EnemyMovementMode.Chase : EnemyMovementMode.Strafe;
            if (round < 20)
            {
                if (roll < 0.45f) return EnemyMovementMode.Chase;
                if (roll < 0.7f) return EnemyMovementMode.Sprint;
                if (roll < 0.85f) return EnemyMovementMode.Strafe;
                return EnemyMovementMode.Charge;
            }

            if (roll < 0.35f) return EnemyMovementMode.Chase;
            if (roll < 0.55f) return EnemyMovementMode.Sprint;
            if (roll < 0.7f) return EnemyMovementMode.Charge;
            if (roll < 0.85f) return EnemyMovementMode.Strafe;
            return EnemyMovementMode.Orbit;
        }

        public float HpRatio => _maxHp > 0 ? (float)_hp / _maxHp : 0f;
        public bool IsChilled => _chillTimer > 0f;
        public bool IsHardFrozen => _hardFreezeTimer > 0f;

        /// <summary>
        /// Flame Enchant: total burn = 40% of hit, dealt over 3 seconds (1 tick/sec). New hits refresh.
        /// </summary>
        public void ApplyIgnite(int hitDamage)
        {
            if (!IsAlive || hitDamage <= 0) return;

            var totalBurn = Mathf.Max(1, Mathf.RoundToInt(hitDamage * 0.4f));
            _igniteDamageRemaining = totalBurn;
            _igniteTicksRemaining = IgniteTickCount;
            _igniteTickTimer = 1f;
            EnsureBurnVfx();
        }

        /// <summary>
        /// Bloodletting epic: 20% of hit as bleed over 2 seconds (1 tick/sec). Refreshes on new hits.
        /// </summary>
        public void ApplyBleed(int hitDamage)
        {
            if (!IsAlive || hitDamage <= 0) return;

            var totalBleed = Mathf.Max(1, Mathf.RoundToInt(hitDamage * 0.2f));
            _bleedDamageRemaining = totalBleed;
            _bleedTicksRemaining = BleedTickCount;
            _bleedTickTimer = 1f;
            // Soft red tint (~50% strength) so bleed is readable without washing out the sprite.
            if (_renderer != null && !IsHardFrozen)
                _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.45f, 0.45f, 1f), 0.5f);
        }

        /// <summary>
        /// Necromancer curse. Total damage was rolled once. Eight ticks, one per second.
        /// A new cast refreshes the pool and keeps the current tick timer so damage is not delayed.
        /// </summary>
        public void ApplyCurse(int totalDamage)
        {
            if (!IsAlive || totalDamage <= 0) return;
            _curseDamageRemaining = totalDamage;
            _curseTicksRemaining = 8;
            if (_curseTickTimer <= 0f)
                _curseTickTimer = 1f;
            RefreshStatusTint();
        }

        /// <summary>Hero talent freeze. Stops bosses and flying enemies, unlike Frost Tip chill.</summary>
        public void ApplyHardFreeze(float duration)
        {
            if (!IsAlive || duration <= 0f) return;
            _hardFreezeTimer = Mathf.Max(_hardFreezeTimer, duration);
            if (_rb != null)
                _rb.linearVelocity = Vector2.zero;
            if (_renderer != null)
                _renderer.color = new Color(0.62f, 0.9f, 1f, 1f);
            if (_fireBreathing)
                EndFireBreath();
        }
        /// <summary>Legacy alias — Frost Tip now chills (slows) instead of hard-freezing.</summary>
        public bool IsFrozen => IsChilled;

        /// <summary>Chill: −60% move for 1s (Frost Tip). Bosses + flying immune.</summary>
        public void ApplyFreeze(float duration = ChillDuration)
        {
            if (!IsAlive || IsSlowImmune || duration <= 0f) return;
            _chillTimer = Mathf.Max(_chillTimer, duration);
            if (_renderer != null)
                _renderer.color = new Color(0.55f, 0.82f, 1f, 1f);
        }

        public void ApplyChill(float duration = ChillDuration) => ApplyFreeze(duration);

        void ApplySprites(
            bool isBoss,
            bool isStageBoss,
            EnemyZombieKind zombieKind,
            bool isRanged,
            EnemyMovementMode? forcedMode = null)
        {
            if (IsRoundFiftyBoss)
            {
                ApplyAnimSet(ArtLibrary.GetMinotaurBossAnimSet());
                return;
            }

            if (IsRoundFortyBoss)
            {
                _bossBLowPhase = HpRatio <= 0.5f;
                // Stable lord variant for this boss instance (no mid-fight palette swap).
                ApplyAnimSet(ArtLibrary.GetLordBossAnimSet(highPhase: !_bossBLowPhase, seed: _round * 17 + 40));
                return;
            }

            if (isBoss)
            {
                // Decade Rogue Adventure bosses when available; else classic golem.
                if (BossArtCatalog.TryGetDecadeBossSet(
                        GameSessionContext.SurvivalMap,
                        _round,
                        IsRoundTwentyBoss,
                        IsRoundThirtyBoss,
                        IsRoundFortyBoss,
                        IsRoundFiftyBoss,
                        out var rogueSet))
                {
                    ApplyAnimSet(rogueSet);
                    return;
                }

                ApplyAnimSet(ArtLibrary.GetGolemBossAnimSet(seed: _round * 31 + 7));
                return;
            }

            if (forcedMode == EnemyMovementMode.Fly)
            {
                ApplyAnimSet(ArtLibrary.GetFlyingEnemyAnimSet());
                return;
            }

            if (isRanged || forcedMode == EnemyMovementMode.Kite)
            {
                ApplyAnimSet(ArtLibrary.GetRangedEnemyAnimSet());
                return;
            }

            // Ground pressure packs must not accidentally roll flying art.
            var forbidFlying = forcedMode is EnemyMovementMode.Chase or EnemyMovementMode.Sprint
                or EnemyMovementMode.Charge or EnemyMovementMode.Orbit or EnemyMovementMode.Strafe;
            ApplyAnimSet(ArtLibrary.GetEnemyAnimSet(zombieKind, forbidFlying: forbidFlying));
        }

        void ApplyAnimSet(MonsterAnimSet set)
        {
            if (!set.IsValid)
            {
                // Legacy fallback if Resources/Monsters is missing (avoid ArtLibrary.Boss recursion).
                ArtLibrary.GetZombieSprites(EnemyZombieKind.Outside, out _idleSprite, out _hitSprite);
                if (_idleSprite == null)
                    _idleSprite = ArtLibrary.PlayerIdle;
                _attackSprite = _idleSprite;
                _hitSpriteAttack = _hitSprite ?? _idleSprite;
                _standFrames = _idleSprite != null ? new[] { _idleSprite } : System.Array.Empty<Sprite>();
                _walkFrames = _standFrames;
                _attackFrames = _standFrames;
                _facesRightByDefault = true;
                IsFlying = false;
                return;
            }

            _idleSprite = set.Idle;
            _attackSprite = set.Attack ?? set.Idle;
            _hitSprite = set.Hit ?? set.Idle;
            _hitSpriteAttack = set.HitAttack ?? _hitSprite;
            _standFrames = set.StandFrames != null && set.StandFrames.Length > 0
                ? set.StandFrames
                : new[] { set.Idle };
            _walkFrames = set.WalkFrames != null && set.WalkFrames.Length > 0
                ? set.WalkFrames
                : _standFrames;
            _attackFrames = set.AttackFrames != null && set.AttackFrames.Length > 0
                ? set.AttackFrames
                : new[] { _attackSprite };
            _facesRightByDefault = set.FacesRightByDefault;
            IsFlying = set.IsFlying;
            _bodyAnimFrame = 0;
            _bodyAnimTimer = BodyAnimFrameSeconds;
        }

        /// <summary>
        /// Stand, walk, and attack sheets for a raised minion. Skips the corpse's current
        /// frame, which is often a hit or death pose.
        /// </summary>
        public void CopyRaisedBody(
            out Sprite[] standFrames,
            out Sprite[] walkFrames,
            out Sprite[] attackFrames,
            out bool facesRightByDefault)
        {
            standFrames = _standFrames != null && _standFrames.Length > 0
                ? _standFrames
                : System.Array.Empty<Sprite>();
            walkFrames = _walkFrames != null && _walkFrames.Length > 0 ? _walkFrames : standFrames;
            attackFrames = _attackFrames != null && _attackFrames.Length > 0 ? _attackFrames : standFrames;
            facesRightByDefault = _facesRightByDefault;
        }

        /// <summary>
        /// Boss sheets are often pivoted at a cell corner, and the painted body does not
        /// fill the cell. Move the origin onto the opaque body and fit the circle to that
        /// silhouette. The picture stays where it was spawned.
        /// </summary>
        void SeatBossOrigin()
        {
            if (!IsBoss || _bossOriginSeated || _renderer == null || _renderer.sprite == null) return;
            _bossOriginSeated = true;
            FitBossBody(moveOrigin: true);
        }

        void FitBossBody(bool moveOrigin)
        {
            var sprite = _idleSprite != null ? _idleSprite : _renderer != null ? _renderer.sprite : null;
            if (sprite == null || !TryMeasureBody(sprite, out var body)) return;

            if (moveOrigin)
            {
                var shift = LocalOfPivot(sprite, body.Pivot01);
                if (shift.sqrMagnitude > 0.0004f)
                {
                    var world = transform.TransformVector(shift);
                    transform.position += world;
                    if (_rb != null)
                        _rb.position += (Vector2)world;
                    if (IsStackedFront)
                        _stackedHome += (Vector2)world;
                }
            }

            _bossPivot01 = body.Pivot01;
            _bossMouthLocal = body.MouthLocal;

            var localRadius = Mathf.Max(0.05f, Mathf.Min(body.Extents.x, body.Extents.y) * 0.92f);
            var col = GetComponent<CircleCollider2D>();
            if (col != null)
            {
                col.offset = Vector2.zero;
                col.radius = localRadius;
            }

            BodyRadiusWorld = localRadius * Mathf.Abs(transform.lossyScale.x);
            _contactRange = BodyRadiusWorld + 0.22f;
            CenterLoadedFrames();
        }

        struct BossBodyMeasure
        {
            public Vector2 Pivot01;
            public Vector2 Extents;
            public Vector2 MouthLocal;
        }

        /// <summary>
        /// Opaque box of the idle cell. Attack sheets share this pivot so a slash
        /// does not drag the body or the hitbox off the torso.
        /// </summary>
        static bool TryMeasureBody(Sprite sprite, out BossBodyMeasure measure)
        {
            measure = default;
            if (sprite == null) return false;
            var rect = sprite.rect;
            if (rect.width < 1f || rect.height < 1f) return false;
            var ppu = sprite.pixelsPerUnit > 0f ? sprite.pixelsPerUnit : 100f;

            var minX = 0f;
            var minY = 0f;
            var maxX = rect.width;
            var maxY = rect.height;
            var measured = false;
            var tex = sprite.texture;
            if (tex != null && tex.isReadable)
            {
                var x0 = Mathf.Clamp(Mathf.FloorToInt(rect.x), 0, tex.width - 1);
                var y0 = Mathf.Clamp(Mathf.FloorToInt(rect.y), 0, tex.height - 1);
                var x1 = Mathf.Clamp(Mathf.CeilToInt(rect.xMax), x0 + 1, tex.width);
                var y1 = Mathf.Clamp(Mathf.CeilToInt(rect.yMax), y0 + 1, tex.height);
                var step = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(rect.width, rect.height) / 96f));
                var found = false;
                var minPx = 0;
                var minPy = 0;
                var maxPx = 0;
                var maxPy = 0;
                for (var y = y0; y < y1; y += step)
                for (var x = x0; x < x1; x += step)
                {
                    if (tex.GetPixel(x, y).a < 0.12f) continue;
                    if (!found)
                    {
                        found = true;
                        minPx = maxPx = x;
                        minPy = maxPy = y;
                    }
                    else
                    {
                        if (x < minPx) minPx = x;
                        if (x > maxPx) maxPx = x;
                        if (y < minPy) minPy = y;
                        if (y > maxPy) maxPy = y;
                    }
                }

                if (found)
                {
                    minX = minPx - rect.x;
                    minY = minPy - rect.y;
                    maxX = Mathf.Min(rect.width, maxPx - rect.x + step);
                    maxY = Mathf.Min(rect.height, maxPy - rect.y + step);
                    var fillX = (maxX - minX) / rect.width;
                    var fillY = (maxY - minY) / rect.height;
                    if (fillX < 0.92f || fillY < 0.92f)
                        measured = true;
                }
            }

            if (!measured)
            {
                var bounds = sprite.bounds;
                minX = Mathf.Clamp(sprite.pivot.x + (bounds.center.x - bounds.extents.x) * ppu, 0f, rect.width);
                minY = Mathf.Clamp(sprite.pivot.y + (bounds.center.y - bounds.extents.y) * ppu, 0f, rect.height);
                maxX = Mathf.Clamp(sprite.pivot.x + (bounds.center.x + bounds.extents.x) * ppu, minX + 1f, rect.width);
                maxY = Mathf.Clamp(sprite.pivot.y + (bounds.center.y + bounds.extents.y) * ppu, minY + 1f, rect.height);
            }

            var cx = (minX + maxX) * 0.5f;
            var cy = (minY + maxY) * 0.5f;
            measure.Pivot01 = new Vector2(cx / rect.width, cy / rect.height);
            measure.Extents = new Vector2((maxX - minX) * 0.5f / ppu, (maxY - minY) * 0.5f / ppu);
            var mouthY = minY + (maxY - minY) * 0.9f;
            measure.MouthLocal = new Vector2(0f, (mouthY - cy) / ppu);
            return measure.Extents.x > 0.01f && measure.Extents.y > 0.01f;
        }

        static Vector3 LocalOfPivot(Sprite sprite, Vector2 pivot01)
        {
            var rect = sprite.rect;
            var ppu = sprite.pixelsPerUnit > 0f ? sprite.pixelsPerUnit : 100f;
            return new Vector3(
                (pivot01.x * rect.width - sprite.pivot.x) / ppu,
                (pivot01.y * rect.height - sprite.pivot.y) / ppu,
                0f);
        }

        void CenterLoadedFrames()
        {
            var pivot = _bossPivot01;
            _idleSprite = CenteredSprite(_idleSprite, pivot);
            _attackSprite = CenteredSprite(_attackSprite, pivot);
            _hitSprite = CenteredSprite(_hitSprite, pivot);
            _hitSpriteAttack = CenteredSprite(_hitSpriteAttack, pivot);
            _standFrames = CenterFrames(_standFrames, pivot);
            _walkFrames = CenterFrames(_walkFrames, pivot);
            _attackFrames = CenterFrames(_attackFrames, pivot);
            if (_renderer != null && _hitSpriteTimer <= 0f && !_fireBreathing)
                _renderer.sprite = _idleSprite;
        }

        static Sprite[] CenterFrames(Sprite[] frames, Vector2 pivot01)
        {
            if (frames == null || frames.Length == 0) return frames;
            var copy = new Sprite[frames.Length];
            for (var i = 0; i < frames.Length; i++)
                copy[i] = CenteredSprite(frames[i], pivot01);
            return copy;
        }

        static Sprite CenteredSprite(Sprite sprite, Vector2 pivot01)
        {
            if (sprite == null || sprite.texture == null) return sprite;
            var rect = sprite.rect;
            if (rect.width < 1f || rect.height < 1f) return sprite;
            var nx = sprite.pivot.x / rect.width;
            var ny = sprite.pivot.y / rect.height;
            if (Mathf.Abs(nx - pivot01.x) < 0.02f && Mathf.Abs(ny - pivot01.y) < 0.02f)
                return sprite;

            var key = SpriteCacheKey(sprite) + "|body|"
                      + pivot01.x.ToString("0.00") + "," + pivot01.y.ToString("0.00");
            if (CenteredSpriteCache.TryGetValue(key, out var cached) && cached != null)
                return cached;

            var ppu = sprite.pixelsPerUnit > 0f ? sprite.pixelsPerUnit : 100f;
            var centered = Sprite.Create(
                sprite.texture,
                rect,
                pivot01,
                ppu,
                0,
                SpriteMeshType.FullRect);
            centered.name = sprite.name + "_body";
            CenteredSpriteCache[key] = centered;
            return centered;
        }

        static readonly System.Collections.Generic.Dictionary<string, Sprite> CenteredSpriteCache = new();

        void ApplyBossBPhaseSprites()
        {
            if (!IsRoundFortyBoss) return;
            var low = HpRatio <= 0.5f;
            if (low == _bossBLowPhase && _idleSprite != null) return;
            _bossBLowPhase = low;
            ApplyAnimSet(ArtLibrary.GetLordBossAnimSet(highPhase: !low, seed: _round * 17 + 40));
            if (_renderer != null && _hitSpriteTimer <= 0f && !_fireBreathing)
                _renderer.sprite = _idleSprite;
            if (_bossOriginSeated)
                FitBossBody(moveOrigin: false);
        }

        void EnsureBurnVfx()
        {
            // Soft red tint (~25%) — same idea as chill blue, not a large flame sprite.
            if (_renderer == null || IsChilled || IsHardFrozen) return;
            _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.32f, 0.28f, 1f), 0.25f);
        }

        void ClearBurnVfx()
        {
            if (_renderer == null || IsHardFrozen) return;
            if (IsChilled) return;
            RefreshStatusTint();
        }

        void SetupFireBreathFx()
        {
            _fireBreathFx = new GameObject("FireBreath");
            _fireBreathFx.transform.SetParent(transform, false);
            _fireBreathRenderer = _fireBreathFx.AddComponent<SpriteRenderer>();
            _fireBreathRenderer.sprite = ArtLibrary.GetFireBreathFrame(0);
            // Large sort offset so breath draws above the boss body (higher world Y alone sorts behind).
            _fireBreathFx.AddComponent<YSortRenderer>().Configure(FireBreathSortOffset);
            ApplyFireBreathToward(_player != null ? _player.position : transform.position + Vector3.left);
            _fireBreathFx.SetActive(false);
        }

        Vector2 GetFireBreathAim(Vector3 target)
        {
            var toTarget = (Vector2)(target - transform.position);
            if (toTarget.sqrMagnitude < 0.0001f)
                return _fireBreathAim.sqrMagnitude > 0.0001f ? _fireBreathAim : Vector2.left;
            return toTarget.normalized;
        }

        /// <summary>
        /// Aim breath along the vector to the player. Authored art emits from the left
        /// edge and travels +X, so the pivot sits on that edge and rotation matches aim.
        /// World length is forced to <see cref="FireBreathDamageRange"/>.
        /// </summary>
        void ApplyFireBreathToward(Vector3 target)
        {
            if (_fireBreathFx == null) return;

            _fireBreathAim = GetFireBreathAim(target);

            var parentScale = Mathf.Max(0.001f, Mathf.Abs(transform.lossyScale.x));
            var inv = 1f / parentScale;
            var nativeWidth = _fireBreathRenderer != null && _fireBreathRenderer.sprite != null
                ? Mathf.Max(0.2f, _fireBreathRenderer.sprite.bounds.size.x)
                : 2f;
            // lossy width = nativeWidth * localScale * parentScale. Match the damage reach.
            var local = (FireBreathDamageRange / nativeWidth) * inv;
            _fireBreathFx.transform.position = GetFireBreathMouthWorld();
            _fireBreathFx.transform.localScale = new Vector3(local, local, 1f);

            if (StackedBossId == StairBoss.KilnWarden)
                UpdateFacingToward(target);
            // The sheet travels +X from a left-edge pivot. On the kiln that reads as
            // the burst coming from the player, so the quad is mirrored and turned
            // 180°. The mirrored mesh still runs from the snout toward the player.
            // Other breaths keep the unmirrored aim.
            var mirror = StackedBossId == StairBoss.KilnWarden;
            var angle = Mathf.Atan2(_fireBreathAim.y, _fireBreathAim.x) * Mathf.Rad2Deg;
            if (mirror)
                angle += 180f;
            _fireBreathFx.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            if (_fireBreathRenderer != null)
                _fireBreathRenderer.flipX = mirror;
        }

        /// <summary>
        /// Mouth sits on the visible body, then steps toward the player.
        /// Emberwilds golem art is left of the cell pivot, so a collider-center
        /// mouth shoots out of the empty side and reads as backwards.
        /// </summary>
        Vector3 GetFireBreathMouthWorld()
        {
            var dir = _fireBreathAim.sqrMagnitude > 0.0001f ? _fireBreathAim.normalized : Vector2.left;
            var col = GetComponent<CircleCollider2D>();
            var radius = 1.15f;
            if (col != null)
                radius = col.radius * Mathf.Abs(transform.lossyScale.x);

            var body = _renderer != null
                ? SpriteOpaqueCenterWorld(_renderer, IsRoundTwentyBoss)
                : transform.position;
            if (StackedBossId == StairBoss.KilnWarden && _bossOriginSeated && _renderer != null)
            {
                // Snout of the opaque body. The cell is mostly empty above the bear,
                // so a bounds-edge start left a gap in front of the face.
                var local = _bossMouthLocal;
                if (_renderer.flipX) local.x = -local.x;
                var world = _renderer.transform.TransformPoint(local);
                return world - (Vector3)(dir * KilnBreathMouthInset);
            }

            return body + (Vector3)(dir * radius * 0.42f) + Vector3.up * (radius * 0.22f);
        }

        static readonly System.Collections.Generic.Dictionary<string, Vector2> SpriteCenterCache = new();

        static Vector3 SpriteOpaqueCenterWorld(SpriteRenderer renderer, bool useGolemFallback)
        {
            if (renderer == null) return Vector3.zero;
            var sprite = renderer.sprite;
            if (sprite == null) return renderer.transform.position;

            var id = SpriteCacheKey(sprite);
            if (!SpriteCenterCache.TryGetValue(id, out var local))
            {
                local = OpaqueCenterLocal(sprite);
                SpriteCenterCache[id] = local;
            }

            // Device textures can strip read/write. Emberwilds R20 golem cells
            // still sit left of the pivot, so keep the mouth on the body.
            if (local.sqrMagnitude < 0.0004f && useGolemFallback)
                local = new Vector2(-0.16f * sprite.bounds.size.x, 0.04f * sprite.bounds.size.y);

            if (renderer.flipX) local.x = -local.x;
            return renderer.transform.position + renderer.transform.TransformVector(local);
        }

        static string SpriteCacheKey(Sprite sprite)
        {
            var rect = sprite.textureRect;
            var tex = sprite.texture != null ? sprite.texture.name : string.Empty;
            return tex + "|" + sprite.name + "|"
                   + rect.x.ToString("0") + "," + rect.y.ToString("0") + ","
                   + rect.width.ToString("0") + "," + rect.height.ToString("0");
        }

        static Vector2 OpaqueCenterLocal(Sprite sprite)
        {
            var tex = sprite.texture;
            if (tex == null || !tex.isReadable) return Vector2.zero;

            var rect = sprite.textureRect;
            var x0 = Mathf.Clamp(Mathf.FloorToInt(rect.x), 0, tex.width - 1);
            var y0 = Mathf.Clamp(Mathf.FloorToInt(rect.y), 0, tex.height - 1);
            var x1 = Mathf.Clamp(Mathf.CeilToInt(rect.xMax), x0 + 1, tex.width);
            var y1 = Mathf.Clamp(Mathf.CeilToInt(rect.yMax), y0 + 1, tex.height);
            var step = Mathf.Max(1, Mathf.RoundToInt(rect.width / 24f));

            double sx = 0;
            double sy = 0;
            var n = 0;
            for (var y = y0; y < y1; y += step)
            for (var x = x0; x < x1; x += step)
            {
                if (tex.GetPixel(x, y).a < 0.12f) continue;
                sx += x;
                sy += y;
                n++;
            }

            if (n == 0) return Vector2.zero;

            var nx = ((float)(sx / n) - rect.x) / Mathf.Max(1f, rect.width);
            var ny = ((float)(sy / n) - rect.y) / Mathf.Max(1f, rect.height);
            var px = sprite.pivot.x / Mathf.Max(1f, rect.width);
            var py = sprite.pivot.y / Mathf.Max(1f, rect.height);
            return new Vector2((nx - px) * sprite.bounds.size.x, (ny - py) * sprite.bounds.size.y);
        }

        NecromancerBossMinion TauntChampion =>
            NecromancerBossMinion.Nearest(transform.position, NecromancerBossMinion.TauntRadius);

        bool IsTauntedByGraveChampion => TauntChampion != null;

        Vector3 ThreatPoint =>
            TauntChampion != null
                ? TauntChampion.transform.position
                : _player != null ? _player.position : transform.position;

        bool IsPlayerInFireBreathCone(float maxRange)
        {
            if (_player == null) return false;
            return IsPointInFireBreathCone(_player.position, maxRange);
        }

        bool IsPointInFireBreathCone(Vector3 point, float maxRange)
        {
            // Measure from the breath mouth so side/back hits outside the stream do not damage.
            var mouthWorld = (Vector2)GetFireBreathMouthWorld();
            var toPoint = (Vector2)point - mouthWorld;
            var dist = toPoint.magnitude;
            if (dist > maxRange) return false;
            if (dist < 0.2f) return true;
            var need = StackedBossId == StairBoss.KilnWarden && _kilnHeat ? 0.5f : FireBreathConeDot;
            return Vector2.Dot(toPoint / dist, _fireBreathAim) >= need;
        }

        void FixedUpdate()
        {
            if (!IsAlive || _player == null) return;
            if (IsHardFrozen)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (HoldStackedStill())
                return;
            if (HoldForStackedIdle())
                return;

            // Hold still while casting a ranged bolt or swinging in melee.
            // Fire-breath bosses still move (at FireBreathMoveSpeedMultiplier via GetMoveSpeed).
            if (!_fireBreathing
                && ((IsRanged && _rangedAttackAnimTimer > 0f) || _meleeAttackAnimTimer > 0f)
                && _chargePhase != ChargePhase.Dash)
            {
                _rb.linearVelocity = Vector2.zero;
                UpdateFacingTowardPlayer();
                return;
            }

            // Toroidal delta so chase aims across the wrap seam instead of the long Euclidean way.
            var toPlayer = ArenaBounds.ToroidalDelta(transform.position, ThreatPoint);
            if (toPlayer.sqrMagnitude < 0.0001f && _chargePhase != ChargePhase.Dash)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (!TryComputeMoveDirection(toPlayer, out var dir, out var speedMul))
            {
                _rb.linearVelocity = Vector2.zero;
                UpdateFacingTowardPlayer();
                return;
            }

            MoveByDelta(dir * (GetMoveSpeed() * speedMul * Time.fixedDeltaTime));
            UpdateFacingTowardPlayer();
            ResolveAshMaulImpact();
            ResolveWyrmImpact();
        }

        void UpdateFacingTowardPlayer()
        {
            if (_player == null && !IsTauntedByGraveChampion) return;
            var delta = ArenaBounds.ToroidalDelta(transform.position, ThreatPoint);
            UpdateFacingToward(transform.position + (Vector3)delta);
        }

        /// <summary>
        /// Returns false when the unit should stand still this tick (e.g. kite band / charge windup).
        /// </summary>
        bool TryComputeMoveDirection(Vector2 toPlayer, out Vector2 dir, out float speedMul)
        {
            dir = Vector2.zero;
            speedMul = 1f;
            var dist = toPlayer.magnitude;
            var toward = dist > 0.0001f ? toPlayer / dist : Vector2.right;

            if (_fireBreathing)
            {
                dir = toward;
                return true;
            }

            switch (MovementMode)
            {
                case EnemyMovementMode.Kite:
                    if (dist > RangedPreferredMax) { dir = toward; return true; }
                    if (dist < RangedPreferredMin) { dir = -toward; return true; }
                    return false;

                case EnemyMovementMode.Charge:
                    return TryComputeChargeDirection(toward, dist, out dir, out speedMul);

                case EnemyMovementMode.Orbit:
                    return TryComputeOrbitDirection(toward, dist, out dir);

                case EnemyMovementMode.Strafe:
                {
                    _strafeFlipTimer -= Time.fixedDeltaTime;
                    if (_strafeFlipTimer <= 0f)
                    {
                        _strafeSign = -_strafeSign;
                        _strafeFlipTimer = StrafeFlipSeconds * Random.Range(0.75f, 1.25f);
                    }

                    var side = new Vector2(-toward.y, toward.x) * _strafeSign;
                    dir = (toward * 0.72f + side * 0.85f).normalized;
                    return true;
                }

                case EnemyMovementMode.Fly:
                    // Flying melee chase; flying kite uses Kite mode + IsFlying.
                    dir = toward;
                    return true;

                case EnemyMovementMode.Sprint:
                case EnemyMovementMode.Chase:
                default:
                    dir = toward;
                    return true;
            }
        }

        bool TryComputeChargeDirection(Vector2 toward, float dist, out Vector2 dir, out float speedMul)
        {
            dir = toward;
            speedMul = 1f;
            _chargeCooldown -= Time.fixedDeltaTime;

            switch (_chargePhase)
            {
                case ChargePhase.Ready:
                {
                    var chargeReach = StackedBossId == StairBoss.CinderWyrm ? 16f : ChargeMaxRange;
                    if (_chargeCooldown <= 0f && dist >= ChargeMinRange && dist <= chargeReach)
                    {
                        _chargePhase = ChargePhase.Windup;
                        _chargeTimer = ChargeWindupSeconds;
                        _chargeDir = toward;
                    }

                    dir = toward;
                    return true;
                }

                case ChargePhase.Windup:
                    _chargeTimer -= Time.fixedDeltaTime;
                    _chargeDir = toward;
                    if (_chargeTimer <= 0f)
                    {
                        _chargePhase = ChargePhase.Dash;
                        _chargeTimer = ChargeDashSeconds;
                    }

                    return false;

                case ChargePhase.Dash:
                    _chargeTimer -= Time.fixedDeltaTime;
                    dir = _chargeDir;
                    speedMul = ChargeDashSpeedMultiplier;
                    if (_chargeTimer <= 0f)
                    {
                        if (StackedBossId == StairBoss.AshMaul && _ashMaulEnraged)
                            _ashMaulImpactPending = true;
                        if (StackedBossId == StairBoss.CinderWyrm)
                            _wyrmImpactPending = true;
                        _chargePhase = ChargePhase.Recover;
                        _chargeTimer = ChargeRecoverSeconds;
                    }

                    return true;

                case ChargePhase.Recover:
                    _chargeTimer -= Time.fixedDeltaTime;
                    if (_chargeTimer <= 0f)
                    {
                        _chargePhase = ChargePhase.Ready;
                        _chargeCooldown = _chargeCooldownDuration;
                    }

                    dir = toward * 0.35f;
                    return dir.sqrMagnitude > 0.01f;
            }

            return true;
        }

        bool TryComputeOrbitDirection(Vector2 toward, float dist, out Vector2 dir)
        {
            _orbitPhaseTimer -= Time.fixedDeltaTime;
            if (_orbitPhaseTimer <= 0f)
            {
                _orbitBiting = !_orbitBiting;
                _orbitPhaseTimer = _orbitBiting
                    ? OrbitBiteSeconds * Random.Range(0.8f, 1.2f)
                    : OrbitCircleSeconds * Random.Range(0.8f, 1.2f);
                if (!_orbitBiting && Random.value < 0.35f)
                    _orbitSign = -_orbitSign;
            }

            if (_orbitBiting || dist > OrbitPreferredMax)
            {
                dir = toward;
                return true;
            }

            if (dist < OrbitPreferredMin)
            {
                dir = -toward;
                return true;
            }

            var tangent = new Vector2(-toward.y, toward.x) * _orbitSign;
            dir = (tangent * 0.9f + toward * 0.15f).normalized;
            return true;
        }

        void MoveByDelta(Vector2 delta)
        {
            if (delta.sqrMagnitude < 0.00001f)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            if (TryMoveDelta(delta))
            {
                _blockedTimer = 0f;
                return;
            }

            _blockedTimer += Time.fixedDeltaTime;
            var direction = delta.normalized;
            var distance = delta.magnitude;
            var perp = new Vector2(-direction.y, direction.x) * distance;

            if (TryMoveDelta(perp) || TryMoveDelta(-perp))
            {
                _blockedTimer = 0f;
                return;
            }

            // Slide around blockers with several angles (helps large BossJ on tree trunks).
            if (_blockedTimer > 0.12f)
            {
                for (var i = 0; i < 8; i++)
                {
                    var angle = i * 45f * Mathf.Deg2Rad;
                    var slide = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
                    if (!TryMoveDelta(slide)) continue;
                    _blockedTimer = 0f;
                    return;
                }
            }

            if (_blockedTimer > 0.45f)
            {
                var rng = Random.insideUnitCircle.normalized * (distance * 1.5f);
                if (TryMoveDelta(rng))
                    _blockedTimer = 0f;
            }

            _rb.linearVelocity = Vector2.zero;
        }

        bool TryMoveDelta(Vector2 delta)
        {
            if (delta.sqrMagnitude < 0.00001f) return false;

            var distance = delta.magnitude;
            var direction = delta / distance;
            var filter = new ContactFilter2D();
            filter.useTriggers = false;
            filter.useLayerMask = false;

            _castHits.Clear();
            var hitCount = _rb.Cast(direction, filter, _castHits, distance);
            var allowed = distance;

            if (hitCount > 0)
            {
                var blockingIndex = FindFirstBlockingHit(hitCount);
                if (blockingIndex < 0)
                    allowed = distance;
                else
                    allowed = Mathf.Max(0f, _castHits[blockingIndex].distance - CastSkin);
            }

            if (allowed <= 0.0001f) return false;

            var proposed = _rb.position + direction * allowed;
            if (ArenaBounds.WorldWrapEnabled)
            {
                ArenaBounds.ConstrainPosition(proposed, out var wrapped, out _);
                proposed = wrapped;
            }

            _rb.position = proposed;
            _rb.MovePosition(proposed);
            _rb.linearVelocity = direction * GetMoveSpeed();
            return true;
        }

        int FindFirstBlockingHit(int hitCount)
        {
            for (var i = 0; i < hitCount; i++)
            {
                var col = _castHits[i].collider;
                if (col == null) continue;
                // Pass through other enemies and the player so packs can stack on the hero.
                if (col.GetComponent<EnemyActor>() != null) continue;
                if (col.CompareTag("Player")) continue;
                // Large bosses clip through trees/rocks so R20 BossJ does not pin on trunks.
                if (IsBoss && IsSoftWorldObstacle(col)) continue;
                return i;
            }

            return -1;
        }

        static bool IsSoftWorldObstacle(Collider2D col)
        {
            if (col == null) return false;
            return col.GetComponent<TreeObstacle>() != null
                   || col.GetComponent<StoneObstacle>() != null
                   || col.GetComponent<ArenaObstacle>() != null;
        }

        void Update()
        {
            if (!IsAlive || _player == null) return;

            UpdateSpecialRole();
            _fireBreathCooldown -= Time.deltaTime;
            UpdateStackedBoss();
            UpdateHitSpriteTimer();
            UpdateBodyAnimation();
            UpdateChill();
            UpdateHardFreeze();
            UpdateIgnite();
            UpdateBleed();
            UpdateCurse();
            UpdateBossBPhase();
            _contactCooldown -= Time.deltaTime;
            if (_rangedAttackAnimTimer > 0f)
                _rangedAttackAnimTimer -= Time.deltaTime;
            if (_meleeAttackAnimTimer > 0f)
                _meleeAttackAnimTimer -= Time.deltaTime;
            if (_stackedHasteTimer > 0f)
                _stackedHasteTimer -= Time.deltaTime;

            if (IsHardFrozen)
            {
                if (_rb != null)
                    _rb.linearVelocity = Vector2.zero;
                return;
            }

            UpdateSprint();

            if (IsRoundFortyBoss || IsRoundFiftyBoss)
                UpdateBossProjectiles();
            else if (IsRoundTwentyBoss || IsRoundThirtyBoss)
            {
                UpdateFireBreath();
                if (_fireBreathing) return;
            }
            else if (IsRanged || MovementMode == EnemyMovementMode.Kite)
            {
                UpdateRangedAttack();
            }

            // Kiln breath and the Herald's bolt are the only stair skips. Survival casters still melee.
            if (StackedBossId == StairBoss.KilnWarden && _fireBreathing)
                return;
            if (StackedBossId == StairBoss.AshHerald && _rangedAttackAnimTimer > 0f)
                return;

            if (_contactCooldown > 0f) return;
            var threat = ThreatPoint;
            var reach = _contactRange;
            var taunt = TauntChampion;
            if (taunt != null)
                reach = Mathf.Max(_contactRange, taunt.BodyRadius);
            if (ArenaBounds.ToroidalDistance(transform.position, threat) > reach) return;

            var contactDamage = _attack;
            if (StackedBossId == StairBoss.AshMaul && _chargePhase == ChargePhase.Dash)
                contactDamage = Mathf.Max(1, Mathf.RoundToInt(_attack * 1.5f));

            if (taunt != null)
            {
                var champion = taunt;
                if (champion == null) return;
                BeginMeleeAttackAnim();
                champion.TakeHit(contactDamage);
                HitFlash.FlashSprite(gameObject);
                HitFlash.FlashSprite(champion.gameObject);
                _contactCooldown = 0.8f;
                return;
            }

            var stats = ResolvePlayerStats();
            if (stats == null || stats.IsDead) return;

            // Melee touch: play attack anim and apply contact damage.
            BeginMeleeAttackAnim();
            stats.TakeDamage(contactDamage, this);
            HitFlash.FlashSprite(gameObject);
            HitFlash.FlashSprite(_player.gameObject);
            _contactCooldown = 0.8f;
        }

        float GetMoveSpeed()
        {
            if (IsHardFrozen) return 0f;
            var speed = _speed;
            if (_sprinting || (MovementMode == EnemyMovementMode.Sprint && _sprinting))
                speed *= SprintSpeedMultiplier;
            if (IsChilled) speed *= ChillSpeedMultiplier;
            if (_fireBreathing) speed *= FireBreathMoveSpeedMultiplier;
            if (IsFlying)
            {
                var cap = ResolvePlayerMoveSpeedCap();
                if (cap > 0f)
                    speed = Mathf.Min(speed, cap);
            }

            // After pace, chill, and breath slow. Does not touch attack interval.
            if (_stackedHasteTimer > 0f)
                speed *= _stackedHasteMultiplier;
            return speed;
        }

        void CapFlyingMoveSpeed()
        {
            var cap = ResolvePlayerMoveSpeedCap();
            if (cap > 0f)
                _speed = Mathf.Min(_speed, cap);
        }

        float ResolvePlayerMoveSpeedCap()
        {
            var stats = ResolvePlayerStats();
            if (stats != null && !stats.IsDead)
                return Mathf.Max(0.5f, stats.EffectiveMoveSpeed);

            return TapMovement.DefaultBaseSpeed * GameSave.SpeedMultiplier;
        }

        PlayerStats ResolvePlayerStats()
        {
            if (_playerStats != null) return _playerStats;
            if (_player == null)
                _player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (_player == null) return null;
            _playerStats = _player.GetComponent<PlayerStats>();
            return _playerStats;
        }

        void UpdateChill()
        {
            if (_chillTimer <= 0f) return;
            _chillTimer -= Time.deltaTime;
            if (_chillTimer > 0f) return;
            _chillTimer = 0f;
            RefreshStatusTint();
        }

        void UpdateHardFreeze()
        {
            if (_hardFreezeTimer <= 0f) return;
            _hardFreezeTimer -= Time.deltaTime;
            if (_rb != null)
                _rb.linearVelocity = Vector2.zero;
            if (_hardFreezeTimer > 0f) return;

            _hardFreezeTimer = 0f;
            RefreshStatusTint();
        }

        void UpdateSprint()
        {
            if (!_canSprint || _fireBreathing || _player == null) return;

            _sprintCooldown -= Time.deltaTime;
            if (_sprinting)
            {
                _sprintTimer -= Time.deltaTime;
                if (_sprintTimer <= 0f)
                {
                    _sprinting = false;
                    _sprintCooldown = SprintCooldown;
                }

                return;
            }

            if (_sprintCooldown > 0f) return;

            var dist = ArenaBounds.ToroidalDistance(transform.position, ThreatPoint);
            if (dist < 2f || dist > 8.5f) return;

            _sprinting = true;
            _sprintTimer = SprintDuration;
        }

        void UpdateFacingToward(Vector3 target)
        {
            if (_renderer == null) return;
            var dx = target.x - transform.position.x;
            if (Mathf.Abs(dx) < 0.02f) return;
            // Sanctum demon/golem/lord packs face right by default.
            _renderer.flipX = _facesRightByDefault ? dx < 0f : dx > 0f;
        }

        bool IsFacingTarget(Vector3 target)
        {
            var dx = target.x - transform.position.x;
            if (Mathf.Abs(dx) < 0.02f) return true;
            var wantsFlip = _facesRightByDefault ? dx < 0f : dx > 0f;
            return _renderer == null || _renderer.flipX == wantsFlip;
        }

        bool IsPlayingAttackAnim()
        {
            return _fireBreathing
                   || _rangedAttackAnimTimer > 0f
                   || _meleeAttackAnimTimer > 0f
                   || IsInMeleeAttackPoseRange()
                   || IsInBossAttackPoseRange();
        }

        void UpdateBodyAnimation()
        {
            if (_renderer == null) return;

            // Attack anims always win over hit flash so brief player hits do not cancel swings.
            if (IsPlayingAttackAnim())
            {
                _hitSpriteTimer = 0f;
                // Only cycle full attack sheets during real wind-ups. Engage-range pose uses a
                // single frame — Rogue C/D/E packs include bright VFX that looked like constant
                // color swapping when looped the whole time the boss was near the player.
                var activeSwing = _fireBreathing || _rangedAttackAnimTimer > 0f || _meleeAttackAnimTimer > 0f;
                if (activeSwing && _attackFrames != null && _attackFrames.Length > 0)
                {
                    AdvanceAnimFrames(_attackFrames, ref _bodyAnimFrame, ref _bodyAnimTimer);
                    _renderer.sprite = _attackFrames[Mathf.Clamp(_bodyAnimFrame, 0, _attackFrames.Length - 1)];
                }
                else if (_attackSprite != null)
                {
                    _renderer.sprite = _attackSprite;
                }

                return;
            }

            if (_hitSpriteTimer > 0f) return;

            var moving = _rb != null && _rb.linearVelocity.sqrMagnitude > 0.0004f;
            if (moving != _wasMoving)
            {
                _wasMoving = moving;
                _bodyAnimFrame = 0;
                _bodyAnimTimer = 0f;
            }

            var frames = moving ? _walkFrames : _standFrames;
            AdvanceAnimFrames(frames, ref _bodyAnimFrame, ref _bodyAnimTimer);
            if (frames.Length > 0)
                _renderer.sprite = frames[Mathf.Clamp(_bodyAnimFrame, 0, frames.Length - 1)];
            else if (_idleSprite != null)
                _renderer.sprite = _idleSprite;
        }

        void BeginMeleeAttackAnim()
        {
            _meleeAttackAnimTimer = MeleeAttackAnimSeconds;
            _hitSpriteTimer = 0f;
            _bodyAnimFrame = 0;
            _bodyAnimTimer = 0f;
        }

        /// <summary>Near / in touch range — play attack loop (melee grunts, casters, Lord, golems).</summary>
        bool IsInMeleeAttackPoseRange()
        {
            if ((_player == null && !IsTauntedByGraveChampion) || _fireBreathing) return false;
            var dist = ArenaBounds.ToroidalDistance(transform.position, ThreatPoint);
            var reach = _contactRange * 1.25f;
            var poseChampion = TauntChampion;
            if (poseChampion != null)
                reach = Mathf.Max(reach, poseChampion.BodyRadius);
            return dist <= reach;
        }

        /// <summary>Map-final boss wind-up while breathing / about to breathe — not the whole engage range.</summary>
        bool IsInBossAttackPoseRange()
        {
            if ((!IsRoundTwentyBoss && !IsRoundThirtyBoss) || (_player == null && !IsTauntedByGraveChampion) || _fireBreathing) return false;
            var dist = ArenaBounds.ToroidalDistance(transform.position, ThreatPoint);
            if (dist <= _contactRange * 1.25f) return true;
            return dist <= FireBreathEngageRange && _fireBreathCooldown <= 0.35f;
        }

        static void AdvanceAnimFrames(Sprite[] frames, ref int frame, ref float timer)
        {
            if (frames == null || frames.Length == 0) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = BodyAnimFrameSeconds;
            frame = (frame + 1) % frames.Length;
        }

        void UpdateFireBreath()
        {
            var dist = ArenaBounds.ToroidalDistance(transform.position, ThreatPoint);
            UpdateFacingTowardPlayer();

            if (_fireBreathing)
            {
                _fireBreathTimer -= Time.deltaTime;
                _fireAnimTimer -= Time.deltaTime;
                if (_fireAnimTimer <= 0f)
                {
                    _fireAnimTimer = 0.08f;
                    _fireAnimFrame++;
                }

                // Body attack frames driven by UpdateBodyAnimation; keep breath VFX cycling.
                if (_fireBreathRenderer != null && _fireBreathFx != null)
                {
                    _fireBreathRenderer.sprite = ArtLibrary.GetFireBreathFrame(_fireAnimFrame);
                    ApplyFireBreathToward(ThreatPoint);
                }

                _fireBreathDamageTimer -= Time.deltaTime;
                if (_fireBreathDamageTimer <= 0f)
                {
                    _fireBreathDamageTimer = FireBreathTick;
                    var tickDamage = Mathf.RoundToInt(_attack * 0.55f);
                    var breathChampion = TauntChampion;
                    if (breathChampion != null)
                    {
                        var champion = breathChampion;
                        if (champion != null && IsPointInFireBreathCone(champion.transform.position, FireBreathDamageRange))
                        {
                            champion.TakeHit(tickDamage);
                            HitFlash.FlashSprite(champion.gameObject);
                        }
                    }
                    else
                    {
                        var stats = ResolvePlayerStats();
                        if (stats != null && !stats.IsDead
                            && IsPlayerInFireBreathCone(FireBreathDamageRange))
                        {
                            stats.TakeDamage(tickDamage, this);
                            HitFlash.FlashSprite(_player.gameObject);
                        }
                    }
                }

                if (_fireBreathTimer > 0f) return;

                EndFireBreath();
                return;
            }

            if (dist > FireBreathEngageRange)
                return;

            if (_fireBreathCooldown > 0f) return;

            BeginFireBreath();
        }

        void BeginFireBreath()
        {
            _fireBreathing = true;
            _fireBreathTimer = FireBreathDuration;
            _fireBreathDamageTimer = 0.15f;
            _fireAnimFrame = 0;
            _fireAnimTimer = 0.08f;
            if (_renderer != null) _renderer.sprite = _attackSprite;
            if (_fireBreathFx != null)
            {
                _fireBreathFx.SetActive(true);
                ApplyFireBreathToward(_player != null || IsTauntedByGraveChampion
                    ? ThreatPoint
                    : transform.position + Vector3.left);
                if (_fireBreathRenderer != null)
                    _fireBreathRenderer.sprite = ArtLibrary.GetFireBreathFrame(0);
            }
        }

        void EndFireBreath()
        {
            _fireBreathing = false;
            _fireBreathCooldown = _fireBreathCooldownDuration;
            if (_renderer != null) _renderer.sprite = _idleSprite;
            if (_fireBreathFx != null) _fireBreathFx.SetActive(false);
        }

        void ApplySpecialRole(EnemySpecialRole role)
        {
            SpecialRole = IsBoss ? EnemySpecialRole.None : role;
            if (SpecialRole == EnemySpecialRole.None || _renderer == null) return;

            var tint = SpecialRole switch
            {
                EnemySpecialRole.Mender => new Color(0.65f, 1f, 0.72f),
                EnemySpecialRole.Hexer => new Color(0.78f, 0.62f, 1f),
                EnemySpecialRole.Bulwark => new Color(0.68f, 0.82f, 1f),
                EnemySpecialRole.Volatile => new Color(1f, 0.7f, 0.42f),
                _ => Color.white
            };
            _baseColor = tint;
            _renderer.color = tint;
            var flash = GetComponent<HitFlash>();
            if (flash != null) flash.SetBaseColor(tint);
            _specialTimer = SpecialRole == EnemySpecialRole.Hexer ? 1.1f : 1.5f;
        }

        void UpdateSpecialRole()
        {
            if (SpecialRole != EnemySpecialRole.Mender && SpecialRole != EnemySpecialRole.Hexer) return;
            _specialTimer -= Time.deltaTime;
            if (_specialTimer > 0f) return;

            if (SpecialRole == EnemySpecialRole.Mender)
            {
                _specialTimer = 2.8f;
                MendNearby();
                return;
            }

            _specialTimer = 3.4f;
            HexThePlayer();
        }

        void MendNearby()
        {
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == this || !enemy.IsAlive || enemy.IsBoss) continue;
                if (Vector2.Distance(transform.position, enemy.transform.position) > 2.4f) continue;
                enemy.ReceiveMend(Mathf.Max(2, Mathf.RoundToInt(enemy._maxHp * 0.08f)));
            }
        }

        void HexThePlayer()
        {
            if (IsTauntedByGraveChampion) return;
            if (_player == null) return;
            if (Vector2.Distance(transform.position, _player.position) > 8f) return;
            var stats = _player.GetComponent<PlayerStats>();
            stats?.ApplyHex(3f);
        }

        bool PlayerIsInFront()
        {
            if (_player == null || _renderer == null) return false;
            var dx = _player.position.x - transform.position.x;
            var facingRight = _facesRightByDefault ? !_renderer.flipX : _renderer.flipX;
            if (facingRight) return dx > 0.2f;
            return dx < -0.2f;
        }

        void BurstOnDeath()
        {
            FireBurst.Spawn(transform.position);
            var burstChampion = TauntChampion;
            if (burstChampion != null)
            {
                var champion = burstChampion;
                if (champion != null && Vector2.Distance(transform.position, champion.transform.position) <= 1.8f)
                    champion.TakeHit(Mathf.Max(1, _attack));
                return;
            }

            if (_player == null) return;
            if (Vector2.Distance(transform.position, _player.position) > 1.8f) return;
            var stats = _player.GetComponent<PlayerStats>();
            if (stats == null || stats.IsDead) return;
            stats.TakeDamage(Mathf.Max(1, _attack), this);
        }

        public void ReceiveMend(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            _hp = Mathf.Min(_maxHp, _hp + amount);
        }

        public void TakeDamage(int amount, bool isCrit = false)
        {
            if (!IsAlive || amount <= 0) return;
            amount = ApplyIronOssuaryFront(amount);
            if (SpecialRole == EnemySpecialRole.Bulwark && PlayerIsInFront())
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * 0.45f));
            DpsTracker.Record(amount);
            ShowHitSprite();
            FloatingDamageNumber.Spawn(transform.position, amount, isHeroHit: false, isCrit: isCrit);
            _hp -= amount;
            UpdateBossBPhase();
            if (_hp <= 0) Die();
        }

        /// <summary>Minion swing. Death credit happens in <see cref="Die"/>.</summary>
        public void TakeMinionDamage(int amount, bool isCrit = false)
        {
            if (!IsAlive || amount <= 0) return;
            amount = ApplyIronOssuaryFront(amount);
            if (SpecialRole == EnemySpecialRole.Bulwark && PlayerIsInFront())
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * 0.45f));
            DpsTracker.Record(amount);
            ShowHitSprite();
            FloatingDamageNumber.Spawn(transform.position, amount, isHeroHit: false, isCrit: isCrit);
            _hp -= amount;
            UpdateBossBPhase();
            if (_hp <= 0)
                Die();
        }

        void TakeBurnDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            DpsTracker.Record(amount);
            ShowHitSprite();
            FloatingDamageNumber.SpawnBurn(transform.position, amount);
            _hp -= amount;
            UpdateBossBPhase();
            if (_hp <= 0) Die();
        }

        void TakeBleedDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            DpsTracker.Record(amount);
            ShowHitSprite();
            FloatingDamageNumber.SpawnBleed(transform.position, amount);
            _hp -= amount;
            UpdateBossBPhase();
            if (_hp <= 0) Die();
        }

        void UpdateIgnite()
        {
            if (_igniteTicksRemaining <= 0)
            {
                ClearBurnVfx();
                return;
            }

            _igniteTickTimer -= Time.deltaTime;
            if (_igniteTickTimer > 0f) return;

            _igniteTickTimer = 1f;
            var ticksLeft = _igniteTicksRemaining;
            var tickDamage = ticksLeft <= 1
                ? _igniteDamageRemaining
                : Mathf.Max(1, _igniteDamageRemaining / ticksLeft);
            _igniteDamageRemaining = Mathf.Max(0, _igniteDamageRemaining - tickDamage);
            _igniteTicksRemaining--;
            TakeBurnDamage(tickDamage);
            if (_igniteTicksRemaining <= 0)
                ClearBurnVfx();
        }

        void UpdateBleed()
        {
            if (_bleedTicksRemaining <= 0)
            {
                RefreshStatusTint();
                return;
            }

            _bleedTickTimer -= Time.deltaTime;
            if (_bleedTickTimer > 0f) return;

            _bleedTickTimer = 1f;
            var ticksLeft = _bleedTicksRemaining;
            var tickDamage = ticksLeft <= 1
                ? _bleedDamageRemaining
                : Mathf.Max(1, _bleedDamageRemaining / ticksLeft);
            _bleedDamageRemaining = Mathf.Max(0, _bleedDamageRemaining - tickDamage);
            _bleedTicksRemaining--;
            TakeBleedDamage(tickDamage);
            if (_bleedTicksRemaining <= 0)
                RefreshStatusTint();
        }

        void UpdateCurse()
        {
            if (_curseTicksRemaining <= 0) return;

            _curseTickTimer -= Time.deltaTime;
            if (_curseTickTimer > 0f) return;

            _curseTickTimer = 1f;
            var ticksLeft = _curseTicksRemaining;
            var tickDamage = ticksLeft <= 1
                ? _curseDamageRemaining
                : Mathf.Max(1, _curseDamageRemaining / ticksLeft);
            _curseDamageRemaining = Mathf.Max(0, _curseDamageRemaining - tickDamage);
            _curseTicksRemaining--;
            TakeCurseDamage(tickDamage);
            if (_curseTicksRemaining <= 0)
                RefreshStatusTint();
        }

        void TakeCurseDamage(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            DpsTracker.Record(amount);
            ShowHitSprite();
            FloatingDamageNumber.Spawn(transform.position, amount, isHeroHit: false, isCrit: false);
            _hp -= amount;
            UpdateBossBPhase();
            if (_hp <= 0)
                Die();
        }

        void RefreshStatusTint()
        {
            if (_renderer == null || IsHardFrozen) return;
            if (IsChilled)
            {
                _renderer.color = new Color(0.55f, 0.82f, 1f, 1f);
                return;
            }

            if (_bleedTicksRemaining > 0)
            {
                _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.45f, 0.45f, 1f), 0.5f);
                return;
            }

            if (_igniteTicksRemaining > 0)
            {
                _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.32f, 0.28f, 1f), 0.25f);
                return;
            }

            if (_curseTicksRemaining > 0)
            {
                _renderer.color = Color.Lerp(_baseColor, new Color(0.62f, 0.28f, 0.95f, 1f), 0.55f);
                return;
            }

            _renderer.color = _baseColor;
        }

        void UpdateBossBPhase()
        {
            if (!IsRoundFortyBoss || _renderer == null) return;
            ApplyBossBPhaseSprites();
            if (_hitSpriteTimer <= 0f)
                _renderer.sprite = _idleSprite;
        }

        void UpdateBossProjectiles()
        {
            if (!IsAlive || _player == null) return;
            UpdateFacingTowardPlayer();
            _bossProjectileCooldown -= Time.deltaTime;
            if (_bossProjectileCooldown > 0f) return;

            _bossProjectileCooldown = BossProjectileInterval;
            SpawnBossHandShot();
        }

        void SpawnBossHandShot()
        {
            if (_player == null) return;
            UpdateFacingTowardPlayer();
            var aim = ArenaBounds.ToroidalDelta(transform.position, ThreatPoint);
            if (aim.sqrMagnitude < 0.0001f)
                aim = _renderer != null && _renderer.flipX ? Vector2.right : Vector2.left;

            // Leading hand follows facing (art faces right by default).
            var leading = _renderer != null && _renderer.flipX ? -1f : 1f;
            var hand = (Vector2)transform.position + new Vector2(leading * 0.85f, 0.45f);
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.5f));
            BossFireProjectile.Spawn(hand, aim, damage, BossProjectileSpeed, BossProjectileLifetime, this);
        }

        void UpdateRangedAttack()
        {
            if (!IsAlive || _player == null) return;
            UpdateFacingTowardPlayer();

            _rangedProjectileCooldown -= Time.deltaTime;
            if (_rangedProjectileCooldown > 0f) return;

            var dist = ArenaBounds.ToroidalDistance(transform.position, ThreatPoint);
            if (dist > RangedShootRange || dist < 0.6f) return;

            _rangedProjectileCooldown = RangedProjectileInterval + Random.Range(-0.25f, 0.35f);
            _rangedAttackAnimTimer = RangedAttackAnimSeconds;
            _bodyAnimFrame = 0;
            _bodyAnimTimer = 0f;

            var aim = ArenaBounds.ToroidalDelta(transform.position, ThreatPoint);
            if (aim.sqrMagnitude < 0.0001f)
                aim = _renderer != null && _renderer.flipX ? Vector2.right : Vector2.left;

            var leading = _renderer != null && _renderer.flipX ? -1f : 1f;
            // Hand offset scales with large demon footprint so bolts leave the sprite, not the center.
            var handScale = Mathf.Max(1f, Mathf.Abs(transform.lossyScale.x) * 0.22f);
            var hand = (Vector2)transform.position + new Vector2(leading * 0.55f * handScale, 0.35f * handScale);
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.65f));
            EnemyRangedProjectile.Spawn(hand, aim, damage, RangedProjectileSpeed, RangedProjectileLifetime, this);
        }

        void ShowHitSprite()
        {
            if (_renderer == null || _hitSprite == null) return;
            // Do not interrupt an active attack pose — flash only via HitFlash color.
            if (IsPlayingAttackAnim()) return;
            var useAttackHit = _fireBreathing || _renderer.sprite == _attackSprite;
            _renderer.sprite = useAttackHit && _hitSpriteAttack != null ? _hitSpriteAttack : _hitSprite;
            _hitSpriteTimer = 0.35f;
        }

        void UpdateHitSpriteTimer()
        {
            if (_hitSpriteTimer <= 0f) return;
            _hitSpriteTimer -= Time.deltaTime;
            if (_hitSpriteTimer > 0f) return;
            RestoreSpriteAfterHit();
        }

        void RestoreSpriteAfterHit()
        {
            if (_renderer == null) return;

            if (_fireBreathing)
            {
                _renderer.sprite = _attackSprite;
                return;
            }

            if (IsPlayingAttackAnim() && _attackFrames.Length > 0)
            {
                _renderer.sprite = _attackFrames[Mathf.Clamp(_bodyAnimFrame, 0, _attackFrames.Length - 1)];
                return;
            }

            _renderer.sprite = _idleSprite;
        }

        int MaxHpForPotionDrop()
        {
            var stats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            return stats != null ? stats.MaxHp : 100;
        }

        void TryDropEpicCrystal(Vector2 pos)
        {
            var stats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            if (stats == null || !stats.CanAcceptEpicCrystal) return;

            // R10 / R20 bosses always drop elite talents when the player can still pick.
            var guaranteedDecade = _round == 10 || _round == 20 || IsRoundTwentyBoss;
            // First available pick of the run always drops; later bosses roll.
            var guaranteed = guaranteedDecade || stats.EpicPicksTaken + stats.PendingEpicChoices == 0;
            if (!guaranteed && Random.value > BossEpicCrystalDropChance) return;

            GameFactory.CreatePickup(pos + Vector2.up * 0.55f + Vector2.right * 0.2f, PickupType.EpicCrystal, 1);
        }

        float StackedJewelChance()
        {
            if (IsBoss) return 0.06f;
            if (IsElite) return 0.002f;
            return 0.0004f;
        }

        void Die()
        {
            if (!IsAlive) return;
            IsAlive = false;
            if (SpecialRole == EnemySpecialRole.Volatile)
                BurstOnDeath();
            EnemyRegistry.Unregister(this);
            _rb.linearVelocity = Vector2.zero;
            if (_fireBreathFx != null) _fireBreathFx.SetActive(false);

            var xp = 4 + _round + (IsBoss ? 25 : 0) + (IsElite ? 8 + _round / 2 : 0);
            // Gold coin yield halved from previous values; elites pay a bit more.
            var gold = Mathf.Max(1, (2 + _round / 2 + (IsBoss ? 15 : 0) + (IsElite ? 6 : 0)) / 2);
            var pos = (Vector2)transform.position;
            GameFactory.CreatePickup(pos + Vector2.left * 0.2f, PickupType.Xp, xp);
            GameFactory.CreatePickup(pos + Vector2.right * 0.2f, PickupType.Gold, gold);

            var potionChance = IsBoss ? BossHpPotionDropChance : HpPotionDropChance;
            if (Random.value < potionChance)
            {
                var healAmount = Mathf.Max(8, Mathf.RoundToInt(MaxHpForPotionDrop() * 0.25f));
                GameFactory.CreatePickup(pos + Vector2.up * 0.25f, PickupType.HpPotion, healAmount);
            }

            // Rare pink crystal: vacuum every loot pile currently on the map.
            if (Random.value < MapLootDropChance)
                GameFactory.CreatePickup(pos + Vector2.down * 0.3f, PickupType.MapLoot, 1);

            // Trash drops commons. Elites can drop rares. Bosses can drop relics.
            // Owned pieces are excluded. An empty rarity pool falls back to any unowned piece.
            var equipmentChance = IsBoss
                ? BossEquipmentDropChance
                : IsElite ? EliteEquipmentDropChance : EquipmentDropChance;
            if (Random.value < equipmentChance)
            {
                var equipId = EquipmentCatalog.RollDrop(IsBoss, IsElite);
                if (equipId != EquipmentId.None)
                    GameFactory.CreateEquipmentPickup(pos + Vector2.up * 0.45f + Vector2.left * 0.15f, equipId);
            }

            if (IsStackedFront && Random.value < StackedJewelChance())
                GameFactory.CreatePickup(pos + Vector2.up * 0.8f, PickupType.AshJewel, 1);

            // Breach Visor is not in the weighted roll. Bosses on the two chapter maps only.
            if (IsBoss
                && (GameSessionContext.SurvivalMap == SurvivalMapKind.Cinderfen
                    || GameSessionContext.SurvivalMap == SurvivalMapKind.HollowChoir)
                && !GameSave.OwnsEquipment(EquipmentId.BreachVisor)
                && Random.value < 0.05f)
            {
                GameFactory.CreateEquipmentPickup(pos + Vector2.up * 0.9f, EquipmentId.BreachVisor);
            }

            // Boss epic crystal → talent pick (capped per run on the player side).
            if (IsBoss && !SuppressEpicCrystal)
                TryDropEpicCrystal(pos);

            // Thalor's Pendant: Emberwilds R10 boss drops the Twin Lightning Pendant.
            if (QuestCatalog.ShouldDropTwinLightningPendant(
                    IsBoss && _round == 10
                    && GameSessionContext.SurvivalMap == SurvivalMapKind.Outside))
            {
                GameFactory.CreatePickup(
                    pos + Vector2.up * 0.7f + Vector2.left * 0.35f,
                    PickupType.TwinLightningPendant,
                    1);
            }

            // Aldric's Greatsword: Ironvault R40 boss drops the lost blade.
            if (QuestCatalog.ShouldDropKnightsGreatsword(
                    IsRoundFortyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Dungeon))
            {
                GameFactory.CreatePickup(
                    pos + Vector2.up * 0.75f + Vector2.right * 0.4f,
                    PickupType.KnightsGreatsword,
                    1);
            }

            var killer = _player != null ? _player.GetComponent<PlayerStats>() : null;
            killer?.OnEnemyDefeated();

            if (IsStackedFront)
            {
                CancelStackedDeathEffects();
                StackedFrontKilled?.Invoke(this);
            }
            else
            {
                var session = UnityEngine.Object.FindAnyObjectByType<SurvivalSession>();
                session?.NotifyEnemyKilled(this);
            }

            if (IsRoundTwentyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Outside)
            {
                QuestCatalog.NotifyOutsideRoundTwentyCleared();
                GameSave.SpearmanUnlocked = true;
                GameSave.InsideMapUnlocked = true;
                var talentGranted = GameSave.TryGrantStageOneHeroTalent();
                ArenaDoor.Spawn(pos + Vector2.up * 0.5f);
                GameHud.Instance?.ShowBanner(
                    talentGranted
                        ? "Spearman unlocked! Halls are open. A hero talent waits at camp."
                        : "Spearman unlocked! Path to the Warded Halls is open.",
                    3.5f);
            }

            if (IsRoundThirtyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Inside)
            {
                GameSave.DungeonMapUnlocked = true;
                ArenaGateway.Spawn(pos + Vector2.up * 0.5f);
            }

            if (IsRoundFortyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Dungeon)
            {
                GameSave.SamuraiUnlocked = true;
                ArenaCryptPortal.Spawn(pos + Vector2.up * 0.5f);
                GameHud.Instance?.ShowBanner("Samurai unlocked!", 3.5f);
            }

            if (IsRoundFiftyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Crypt)
            {
                QuestCatalog.NotifyCryptRoundFiftyCleared();
                ArenaVictoryGate.Spawn(pos + Vector2.up * 0.5f);
            }

            if (IsRoundSixtyBoss && GameSessionContext.SurvivalMap == SurvivalMapKind.Cinderfen)
            {
                QuestCatalog.NotifyCinderfenRoundSixtyCleared();
                ArenaCinderfenPortal.Spawn(pos + Vector2.up * 0.5f);
            }

            if (IsRoundSeventyBoss
                && GameSessionContext.SurvivalMap == SurvivalMapKind.HollowChoir
                && GameSave.HasPrestiged)
            {
                QuestCatalog.NotifyHollowChoirRoundSeventyCleared();
                ArenaChoirGate.Spawn(pos + Vector2.up * 0.5f);
            }

            // Every death counts, including shadowbolts. The body is still intact here.
            HeroTalentController.NotifyEnemyKilled();
            NecromancerRoster.NotifyKill(this);
            Destroy(gameObject);
        }

        void CancelStackedDeathEffects()
        {
            _heraldPulsing = false;
            if (_choirMark != null)
                _choirMark.CancelWithoutDamage();
        }

        static bool TryFloorOf(StairBoss bossId, out StackedFrontFloor floor)
        {
            floor = default;
            if (bossId == StairBoss.None) return false;
            for (var level = 1; level <= StackedFrontCatalog.FloorCount; level++)
            {
                if (!StackedFrontCatalog.TryGetFloor(level, out var candidate) || candidate.Bosses == null)
                    continue;
                for (var i = 0; i < candidate.Bosses.Length; i++)
                {
                    if (candidate.Bosses[i].Id != bossId) continue;
                    floor = candidate;
                    return true;
                }
            }

            return false;
        }

        bool HoldStackedStill()
        {
            if (!_cinderTelegraphing && _choirMark == null) return false;
            if (IsBoss && !_stackedBossHunting && PlayerWithin(StackedFrontCatalog.BossAggroRadius))
                _stackedBossHunting = true;
            _rb.linearVelocity = Vector2.zero;
            UpdateFacingTowardPlayer();
            return true;
        }

        bool HoldForStackedIdle()
        {
            if (!IsStackedFront) return false;
            if (_stackedPack != null && !_stackedPack.Hunting)
            {
                TickStackedRoam();
                if (!_stackedPack.Hunting)
                    return true;
            }

            if (IsBoss && !_stackedBossHunting)
            {
                if (PlayerWithin(StackedFrontCatalog.BossAggroRadius))
                    _stackedBossHunting = true;
                else
                {
                    TickBossPatrol();
                    return true;
                }
            }

            return false;
        }

        void TickStackedRoam()
        {
            if (_stackedPack != null && _stackedPack.AllowRoam && PlayerWithin(StackedFrontCatalog.HuntRadius))
                _stackedPack.CommitHunt();
            if (_stackedPack == null || _stackedPack.Hunting) return;

            if (!_stackedPack.AllowRoam)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            _roamTimer -= Time.fixedDeltaTime;
            if (!_roamPointValid || _roamTimer <= 0f || Vector2.Distance(_rb.position, _roamPoint) < 0.35f)
            {
                if (!_stackedPack.Roam(out _roamPoint))
                {
                    _rb.linearVelocity = Vector2.zero;
                    return;
                }

                _roamPointValid = true;
                _roamTimer = Random.Range(2.5f, 4.5f);
            }

            StepToward(_roamPoint, _stackedPack.Anchor, StackedFrontCatalog.RoamRadius);
        }

        void TickBossPatrol()
        {
            _roamTimer -= Time.fixedDeltaTime;
            if (!_roamPointValid || _roamTimer <= 0f || Vector2.Distance(_rb.position, _roamPoint) < 0.35f)
            {
                _roamPoint = _stackedHome + Random.insideUnitCircle * StackedBossPatrolRadius;
                _roamPointValid = true;
                _roamTimer = Random.Range(2.5f, 4.5f);
            }

            StepToward(_roamPoint, _stackedHome, StackedBossPatrolRadius);
        }

        void StepToward(Vector2 target, Vector2 anchor, float radius)
        {
            var fromAnchor = _rb.position - anchor;
            if (fromAnchor.sqrMagnitude > radius * radius)
                target = anchor + fromAnchor.normalized * radius;

            var to = target - _rb.position;
            if (to.sqrMagnitude < 0.0001f)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            MoveByDelta(to.normalized * (GetMoveSpeed() * Time.fixedDeltaTime));
            UpdateFacingToward(target);
        }

        bool PlayerWithin(float radius)
        {
            if (_player == null) return false;
            return Vector2.Distance(transform.position, _player.position) <= radius;
        }

        void ResolveAshMaulImpact()
        {
            if (!_ashMaulImpactPending) return;
            _ashMaulImpactPending = false;
            if (_player == null) return;
            if (Vector2.Distance(transform.position, _player.position) > AshMaulImpactRadius) return;
            var stats = ResolvePlayerStats();
            if (stats == null || stats.IsDead) return;
            stats.TakeDamage(Mathf.RoundToInt(_attack * AshMaulImpactScale), this);
            var crater = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.45f));
            StackedDetonationMark.Place(transform.position, crater, this);
        }

        void ResolveWyrmImpact()
        {
            if (!_wyrmImpactPending) return;
            _wyrmImpactPending = false;
            var side = new Vector2(-_chargeDir.y, _chargeDir.x);
            if (side.sqrMagnitude < 0.01f) side = Vector2.up;
            side.Normalize();
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.55f));
            StackedDetonationMark.Place((Vector2)transform.position + side * 2.4f, damage, this);
            StackedDetonationMark.Place((Vector2)transform.position - side * 2.4f, damage, this);
        }

        void UpdateStackedBoss()
        {
            if (StackedBossId == StairBoss.None) return;
            if (!AllowStackedTicks || IsHardFrozen) return;

            switch (StackedBossId)
            {
                case StairBoss.KilnWarden:
                    UpdateKilnWarden();
                    break;
                case StairBoss.AshMaul:
                    UpdateAshMaul();
                    break;
                case StairBoss.AshHerald:
                    UpdateAshHerald();
                    break;
                case StairBoss.CinderMaul:
                    UpdateCinderMaul();
                    break;
                case StairBoss.ChoirOfCinders:
                    UpdateChoir();
                    break;
                case StairBoss.IronOssuary:
                    UpdateIronOssuary();
                    break;
                case StairBoss.GraveBell:
                    UpdateGraveBell();
                    break;
                case StairBoss.AshRevenant:
                    UpdateAshRevenant();
                    break;
                case StairBoss.CinderWyrm:
                    UpdateCinderWyrm();
                    break;
                case StairBoss.CrownWarden:
                    UpdateCrownWarden();
                    break;
                case StairBoss.LastEmber:
                    UpdateLastEmber();
                    break;
            }
        }

        void UpdateKilnWarden()
        {
            if (!_kilnHeat && _hp > 0 && HpRatio <= 0.5f)
            {
                _kilnHeat = true;
                _fireBreathCooldownDuration = KilnEnragedBreathCooldown;
                if (_fireBreathCooldown > KilnEnragedBreathCooldown)
                    _fireBreathCooldown = KilnEnragedBreathCooldown;
                GameHud.Instance?.ShowBanner("Kiln Warden draws the kiln-heat.", 3.5f);
            }

            UpdateFireBreath();
        }

        void UpdateAshMaul()
        {
            if (_ashMaulEnraged || _hp <= 0 || HpRatio > 0.5f) return;
            _ashMaulEnraged = true;
            _chargeCooldownDuration = AshMaulEnragedChargeCooldown;
            if (_chargeCooldown > AshMaulEnragedChargeCooldown)
                _chargeCooldown = AshMaulEnragedChargeCooldown;
            GameHud.Instance?.ShowBanner("Ash Maul breaks into a charge.", 3.5f);
        }

        void UpdateAshHerald()
        {
            if (_heraldPulsing)
            {
                StepHeraldPulse();
                return;
            }

            _heraldTimer -= Time.deltaTime;
            if (_heraldTimer > 0f) return;
            _heraldTimer = StackedFrontCatalog.HeraldIntervalSeconds;
            BeginHeraldPulse();
            StepHeraldPulse();
        }

        void BeginHeraldPulse()
        {
            _heraldPlaced ??= new List<Vector2>(StackedFrontCatalog.HeraldPulseCount);
            _heraldPlaced.Clear();
            _heraldCentroidSum = Vector2.zero;
            _heraldPack = null;
            _heraldNextIndex = 0;
            _heraldCapBlocked = false;
            _heraldPulsing = true;
        }

        void StepHeraldPulse()
        {
            if (_heraldNextIndex >= StackedFrontCatalog.HeraldPulseCount)
            {
                FinishHeraldPulse();
                return;
            }

            var living = CountLivingNonBosses();
            if (_livingNonBossCap <= 0 || living >= _livingNonBossCap)
            {
                _heraldCapBlocked = true;
                FinishHeraldPulse();
                return;
            }

            if (!TryHeraldPoint(_heraldNextIndex, out var point))
            {
                _heraldNextIndex++;
                if (_heraldNextIndex >= StackedFrontCatalog.HeraldPulseCount)
                    FinishHeraldPulse();
                return;
            }

            var go = GameFactory.CreateStackedEnemy(point, _heraldRegular, _heraldLootRound, false);
            var actor = go != null ? go.GetComponent<EnemyActor>() : null;
            _heraldPlaced.Add(point);
            _heraldCentroidSum += point;
            _heraldPack ??= new StackedPack(point);
            _heraldPack.Anchor = _heraldCentroidSum / _heraldPlaced.Count;
            if (actor != null)
                _heraldPack.Add(actor);
            if (_player != null && Vector2.Distance(point, _player.position) <= StackedFrontCatalog.HuntRadius)
                _heraldPack.CommitHunt();

            _heraldNextIndex++;
            if (_heraldNextIndex >= StackedFrontCatalog.HeraldPulseCount)
                FinishHeraldPulse();
        }

        bool TryHeraldPoint(int index, out Vector2 point)
        {
            point = transform.position;
            var slots = Mathf.Max(1, StackedFrontCatalog.HeraldPulseCount);
            var baseAngle = index * (Mathf.PI * 2f / slots);
            for (var attempt = 0; attempt < HeraldPlaceRadii.Length; attempt++)
            {
                var angle = baseAngle;
                if (attempt > 0)
                    angle += Random.Range(-0.9f, 0.9f);
                var candidate = (Vector2)transform.position
                    + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * HeraldPlaceRadii[attempt]
                    + Random.insideUnitCircle * HeraldJitter;
                if (RejectHeraldPoint(candidate)) continue;
                point = candidate;
                return true;
            }

            return false;
        }

        bool RejectHeraldPoint(Vector2 candidate)
        {
            if (Vector2.Distance(candidate, transform.position) < 0.5f) return true;
            if (_player != null && Vector2.Distance(candidate, _player.position) < HeraldPlayerClearance)
                return true;
            if (_heraldPlaced != null)
            {
                for (var i = 0; i < _heraldPlaced.Count; i++)
                {
                    if (Vector2.Distance(candidate, _heraldPlaced[i]) < HeraldAddSeparation)
                        return true;
                }
            }

            if (!ArenaBounds.IsInsidePlayable(candidate)) return true;
            return PointInSolid(candidate);
        }

        static bool PointInSolid(Vector2 point)
        {
            var filter = new ContactFilter2D();
            filter.useTriggers = false;
            filter.useLayerMask = false;
            var count = Physics2D.OverlapPoint(point, filter, SolidHits);
            var solid = false;
            for (var i = 0; i < count; i++)
            {
                var col = SolidHits[i];
                SolidHits[i] = null;
                if (solid || col == null) continue;
                if (col.GetComponent<EnemyActor>() != null) continue;
                if (col.CompareTag("Player")) continue;
                solid = true;
            }

            return solid;
        }

        void FinishHeraldPulse()
        {
            var spawned = _heraldPlaced != null ? _heraldPlaced.Count : 0;
            if (spawned == 0 && _heraldCapBlocked)
                GameHud.Instance?.ShowBanner("The ash is thick — nothing else rises.", 3.5f);
            else if (spawned > 0)
                SpawnSpreadShots(3, 28f, 0.42f);
            _heraldPulsing = false;
            _heraldCapBlocked = false;
        }

        static int CountLivingNonBosses()
        {
            var count = 0;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy != null && enemy.IsAlive && !enemy.IsBoss)
                    count++;
            }

            return count;
        }

        void UpdateCinderMaul()
        {
            if (!_cinderEnraged && _hp > 0 && HpRatio <= 0.4f)
            {
                _cinderEnraged = true;
                _cinderInterval = CinderEnragedInterval;
                _cinderRadius = CinderEnragedRadius;
                if (_cinderTimer > _cinderInterval)
                    _cinderTimer = _cinderInterval;
                GameHud.Instance?.ShowBanner("Cinder Maul breaks the gallery floor.", 3.5f);
            }

            if (_cinderTelegraphing)
            {
                _cinderTelegraph -= Time.deltaTime;
                if (_renderer != null)
                    _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.45f, 0.2f, 1f), 0.85f);
                if (_cinderTelegraph <= 0f)
                {
                    _cinderTelegraphing = false;
                    RefreshStatusTint();
                    ShockCinderMaul();
                }
            }

            // The stated interval includes the telegraph, so this keeps ticking during the windup.
            _cinderTimer -= Time.deltaTime;
            if (_cinderTimer > 0f || _cinderTelegraphing) return;
            _cinderTimer = _cinderInterval;
            _cinderTelegraphing = true;
            _cinderTelegraph = CinderTelegraphSeconds;
        }

        void ShockCinderMaul()
        {
            if (_player == null) return;
            if (Vector2.Distance(transform.position, _player.position) > _cinderRadius + 4f) return;
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.7f));
            var origin = (Vector2)_player.position;
            var side = Vector2.Perpendicular(((Vector2)transform.position - origin).sqrMagnitude > 0.01f
                ? ((Vector2)transform.position - origin).normalized
                : Vector2.right);
            StackedDetonationMark.Place(origin, damage, this);
            StackedDetonationMark.Place(origin + side * 2.6f, damage, this);
            StackedDetonationMark.Place(origin - side * 2.6f, damage, this);
        }

        void UpdateChoir()
        {
            // The 7s clock waits while a mark is live. It still advances before aggro; the mark itself does not.
            if (_choirMark != null) return;
            _choirTimer -= Time.deltaTime;
            if (_choirTimer > 0f || !_stackedBossHunting) return;
            _choirTimer = ChoirInterval;
            if (_player == null) return;
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * ChoirDamageScale));
            _choirMark = StackedDetonationMark.Place(_player.position, damage, this);
            if (HpRatio > 0.5f) return;
            var side = Vector2.Perpendicular(((Vector2)(_player.position - transform.position)).normalized);
            if (side.sqrMagnitude < 0.01f) side = Vector2.right;
            StackedDetonationMark.Place((Vector2)_player.position + side * 3.2f, damage, this);
        }

        void UpdateIronOssuary()
        {
            if (_ossuaryOpenTimer > 0f)
                _ossuaryOpenTimer -= Time.deltaTime;
            if (_ossuaryFollowup > 0f)
            {
                _ossuaryFollowup -= Time.deltaTime;
                if (_ossuaryFollowup <= 0f)
                    FireOssuaryCleave();
            }

            if (_ossuaryWinding)
            {
                _ossuaryWindup -= Time.deltaTime;
                if (_ossuaryWindup <= 0f)
                {
                    _ossuaryWinding = false;
                    _ossuaryOpenTimer = OssuaryOpenSeconds;
                    if (!_ossuaryAnnounced)
                    {
                        _ossuaryAnnounced = true;
                        GameHud.Instance?.ShowBanner("The ossuary's guard is open.", 3.5f);
                    }

                    FireOssuaryCleave();
                    if (HpRatio <= 0.45f)
                        _ossuaryFollowup = 0.45f;
                }
            }

            // The stated interval includes the windup, so this keeps ticking during it.
            _ossuaryTimer -= Time.deltaTime;
            if (_ossuaryTimer > 0f || _ossuaryWinding) return;
            _ossuaryTimer = OssuaryInterval;
            _ossuaryWinding = true;
            _ossuaryWindup = OssuaryWindupSeconds;
        }

        void FireOssuaryCleave()
        {
            if (_player == null || !PlayerInOssuaryArc()) return;
            var stats = ResolvePlayerStats();
            if (stats == null || stats.IsDead) return;
            stats.TakeDamage(_attack, this);
            HitFlash.FlashSprite(_player.gameObject);
        }

        bool PlayerInOssuaryArc()
        {
            var to = (Vector2)(_player.position - transform.position);
            var dist = to.magnitude;
            if (dist > OssuaryCleaveRange) return false;
            if (dist < 0.05f) return true;
            var facingRight = _renderer == null || (_facesRightByDefault ? !_renderer.flipX : _renderer.flipX);
            var facing = facingRight ? Vector2.right : Vector2.left;
            return Vector2.Dot(to / dist, facing) >= 0f;
        }

        int ApplyIronOssuaryFront(int amount)
        {
            if (StackedBossId != StairBoss.IronOssuary) return amount;
            if (_ossuaryOpenTimer > 0f) return amount;
            if (!PlayerIsInFront()) return amount;
            return Mathf.Max(1, Mathf.RoundToInt(amount * OssuaryFrontScale));
        }

        void UpdateGraveBell()
        {
            if (_bellShotsLeft > 0)
            {
                _bellShotGap -= Time.deltaTime;
                if (_bellShotGap <= 0f)
                {
                    FireGraveBellShot();
                    _bellShotsLeft--;
                    _bellShotGap = BellShotGap;
                }
            }

            _bellTimer -= Time.deltaTime;
            if (_bellTimer > 0f) return;
            _bellTimer = BellInterval;
            TollGraveBell();
        }

        void TollGraveBell()
        {
            var anyRegular = false;
            var origin = (Vector2)transform.position;
            var playerNear = _player != null && Vector2.Distance(origin, _player.position) <= BellCommitRadius;

            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive || enemy.IsBoss || !enemy.IsStackedFront) continue;
                anyRegular = true;
                var distance = Vector2.Distance(origin, enemy.transform.position);
                var pack = enemy.StackedPack;
                if (pack != null && pack.Hunting && distance <= BellHasteRadius)
                    enemy.ApplyStackedHaste(BellHasteScale, BellHasteSeconds);
                if (!playerNear || pack == null || distance > BellCommitRadius) continue;
                pack.CommitHunt();
            }

            if (_player != null && Vector2.Distance(origin, _player.position) <= 6.5f)
            {
                var brand = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.4f));
                StackedDetonationMark.Place(_player.position, brand, this);
            }

            if (anyRegular) return;
            FireGraveBellShot();
            _bellShotsLeft = BellShotCount + 1;
            _bellShotGap = BellShotGap;
        }

        void UpdateAshRevenant()
        {
            if (!_stackedBossHunting) return;
            _revenantTimer -= Time.deltaTime;
            if (_revenantTimer > 0f) return;
            _revenantTimer = HpRatio <= 0.5f ? 1.25f : 2.2f;
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.35f));
            StackedDetonationMark.Place(transform.position, damage, this);
        }

        void UpdateCinderWyrm()
        {
            if (_hp <= 0 || HpRatio > 0.45f) return;
            _chargeCooldownDuration = AshMaulEnragedChargeCooldown;
        }

        void UpdateCrownWarden()
        {
            if (!_stackedBossHunting || _player == null) return;
            _crownTimer -= Time.deltaTime;
            if (_crownTimer > 0f) return;
            _crownTimer = 8f;
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * 0.5f));
            var origin = (Vector2)_player.position;
            for (var i = 0; i < 5; i++)
            {
                var angle = i * Mathf.PI * 2f / 5f;
                var point = origin + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 4.2f;
                StackedDetonationMark.Place(point, damage, this);
            }

            GameHud.Instance?.ShowBanner("The crown closes. Stand in the heart.", 2.6f);
        }

        void UpdateLastEmber()
        {
            if (_emberPhase < 1 && _hp > 0 && HpRatio <= 0.5f)
            {
                _emberPhase = 1;
                GameHud.Instance?.ShowBanner("The last ember splits.", 3.2f);
            }
            else if (_emberPhase < 2 && _hp > 0 && HpRatio <= 0.25f)
            {
                _emberPhase = 2;
                GameHud.Instance?.ShowBanner("The last ember bursts.", 3.2f);
            }

            if (!_stackedBossHunting) return;
            _emberTimer -= Time.deltaTime;
            if (_emberTimer > 0f) return;
            _emberTimer = _emberPhase >= 1 ? 6.5f : 9f;
            var shots = _emberPhase >= 1 ? 12 : 8;
            SpawnSpreadShots(shots, 360f, 0.38f);
            if (_emberPhase >= 2)
                StackedDetonationMark.Place(transform.position, Mathf.Max(1, Mathf.RoundToInt(_attack * 0.45f)), this);
        }

        void SpawnSpreadShots(int count, float spreadDegrees, float attackScale)
        {
            if (_player == null || count <= 0) return;
            var aim = (Vector2)(_player.position - transform.position);
            if (aim.sqrMagnitude < 0.01f) aim = Vector2.down;
            aim.Normalize();
            var baseAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            var damage = Mathf.Max(1, Mathf.RoundToInt(_attack * attackScale));
            var origin = (Vector2)transform.position;
            if (spreadDegrees >= 359f)
            {
                for (var i = 0; i < count; i++)
                {
                    var angle = (baseAngle + i * (360f / count)) * Mathf.Deg2Rad;
                    BossFireProjectile.Spawn(origin, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), damage, 4.6f, BossProjectileLifetime, this);
                }

                return;
            }

            var start = -spreadDegrees * 0.5f;
            var step = count == 1 ? 0f : spreadDegrees / (count - 1);
            for (var i = 0; i < count; i++)
            {
                var angle = (baseAngle + start + step * i) * Mathf.Deg2Rad;
                BossFireProjectile.Spawn(origin, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), damage, 4.6f, BossProjectileLifetime, this);
            }
        }

        void FireGraveBellShot() => SpawnBossHandShot();
    }
}