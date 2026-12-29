using System;
using System.Collections.Generic;
using ProjectZx.Combat;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.UI;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.Player
{
    public enum RunLevelChoice
    {
        Speed,
        Hp,
        Attack,
        AttackSpeed,
        AttackRange,
        LootRange,
        CritChance,
        CritDamage,
        Lifesteal,
        BossHunter,
        Execute,
        GoldFind,
        Regen,
        Shield,
        Berserk,
        XpBoost,
        /// <summary>Defense category: reduce damage taken.</summary>
        Defense,
        /// <summary>Defense category: chance to fully block a hit.</summary>
        Block,
        /// <summary>Bowman only: chance to fire a second arrow.</summary>
        Multishot,
        /// <summary>Bowman only: +2 pierce hits per pick on arrows.</summary>
        Pierce,
        /// <summary>Paladin only: +10% damage while standing still. Up to 3 stacks.</summary>
        StandYourGround,
        /// <summary>Bowman only: +10% damage and attack speed while standing still. Up to 3 stacks.</summary>
        StandingFirm,
        /// <summary>Fireball level-up: two extra fireballs.</summary>
        FireVolley,
        /// <summary>Fireball level-up: larger, harder blast.</summary>
        FireInferno,
        /// <summary>Ice Boomerang level-up: a second blade.</summary>
        IceTwin,
        /// <summary>Ice Boomerang level-up: hits splash nearby.</summary>
        IceShatter,
        /// <summary>Thunder level-up: the bolt jumps twice.</summary>
        ThunderChain,
        /// <summary>Thunder level-up: wider, harder splash.</summary>
        ThunderOverload,
        /// <summary>Elementalist fire level-up: the blast leaves burning ground.</summary>
        FirePyre,
        /// <summary>Elementalist ice level-up: a longer, harder chill.</summary>
        IceHoarfrost,
        /// <summary>Elementalist thunder level-up: the bolt strikes again.</summary>
        ThunderAftershock,
        /// <summary>Necromancer: three shadowbolts, each at 65% damage.</summary>
        ShadowVolley,
        /// <summary>Necromancer: shadowbolt explodes for splash damage.</summary>
        ShadowBurst,
        /// <summary>Necromancer: shadowbolt hits two extra enemies.</summary>
        ShadowPierce,
        /// <summary>Magician: the focused bolt pierces and chain chance starts 40 points higher.</summary>
        MageChain,
        /// <summary>Magician: +20% chain chance. Three picks. Does not change Storm Burst range.</summary>
        MageChainPower,
        /// <summary>Necromancer: +10 max minions, up to 50.</summary>
        MinionCap,
        /// <summary>Magician: +8% lightning bolt damage per pick, max +40%.</summary>
        LightningPower,
        /// <summary>Melee: +8% fire damage per pick, max +40%.</summary>
        FirePower,
        /// <summary>Bowman: +8% cold damage per pick, max +40%.</summary>
        ColdPower,
        /// <summary>Magician, Elementalist, and Necromancer: +20% chance a spell hit echoes for half damage. Three picks.</summary>
        SpellEcho
    }

    public class PlayerStats : MonoBehaviour
    {
        const float ShieldCooldownSeconds = 10f;
        const float TalentSpeedMul = 1.10f;
        const float TalentAttackMul = 1.12f;
        const float TalentAttackSpeedMul = 1.12f;
        const float TalentRangeMul = 1.10f;
        const float TalentLootMul = 1.15f;
        const int TalentHpBase = 20;
        const int TalentHpPerLevel = 2;
        const float TalentCritChanceStep = 0.10f;
        const float TalentCritChanceCap = 0.90f;
        const float TalentCritDamageStep = 0.30f;
        const float TalentCritDamageCap = 4f;
        const float TalentLifestealStep = 0.04f;
        const float TalentLifestealCap = 0.20f;
        const float TalentBossStep = 0.25f;
        const float TalentBossCap = 0.80f;
        const float TalentExecuteStep = 0.50f;
        const float TalentExecuteCap = 1.5f;
        const float TalentGoldMul = 1.15f;
        const float TalentGoldCap = 2f;
        const float TalentRegenStep = 3f;
        const float TalentRegenCap = 8f;
        const float TalentBerserkStep = 0.25f;
        const float TalentBerserkCap = 0.50f;
        const float TalentXpMul = 1.15f;
        const float TalentXpCap = 2f;
        const float TalentDefenseStep = 0.10f;
        const float TalentDefenseCap = 0.60f;
        const float TalentBlockStep = 0.08f;
        const float TalentBlockCap = 0.50f;
        const float TalentMultishotStep = 0.33f;
        const float TalentMultishotCap = 0.99f;
        const int TalentPierceStep = 2;
        /// <summary>Three base picks (+6) plus two extra Bowman stacks (+4).</summary>
        const int TalentPierceCap = 10;
        const int StandFirmMaxStacks = 3;
        const int StandingFirmMaxStacks = 3;
        const int SpellEchoMaxStacks = 3;
        const float SpellEchoChancePerStack = 0.20f;
        const float StandFirmDamageMultiplier = 1.10f;
        const float StandingFirmMultiplier = 1.10f;
        /// <summary>A step above the shared 60% cap. High enough to feel like a tank, low enough that a pack still hurts.</summary>
        const float PaladinDefenseCap = 0.65f;
        const float SamuraiBonusCritDamageCap = 1f;
        const float SamuraiBaseCritMultiplier = 2.25f;
        const float TalentElementStep = 0.08f;
        const float TalentElementCap = 0.40f;
        const float PaladinBlockReflectFraction = 0.25f;
        const float ShatteringDamageMultiplier = 1.40f;
        const float RegenOutOfCombatDelay = 2f;

        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public int RunXp { get; private set; }
        public int RunGold { get; private set; }
        public int Level { get; private set; } = 1;
        public int XpToNext { get; private set; }
        public bool IsDead { get; private set; }
        public bool SurvivalMode { get; private set; }
        /// <summary>Standby hero companion — invulnerable assist unit at reduced damage.</summary>
        public bool IsCompanion { get; private set; }
        /// <summary>Leader stats when this is a companion (loot / lifesteal credit).</summary>
        public PlayerStats CompanionLeader { get; private set; }
        /// <summary>1 for player, 0.2 for companion (80% damage reduction).</summary>
        public float DamageOutputScale { get; private set; } = 1f;
        public int PendingLevelUpChoices { get; private set; }
        public float RunSpeedMultiplier { get; private set; } = 1f;
        public float RunDamageMultiplier { get; private set; } = 1f;
        public float RunAttackSpeedMultiplier { get; private set; } = 1f;
        public float RunAttackRangeMultiplier { get; private set; } = 1f;
        /// <summary>Permanent shop range × run talent range (weapon materials do not add range).</summary>
        public float AttackRangeMultiplier =>
            GameSave.AttackRangeMultiplier * RunAttackRangeMultiplier;
        public float RunLootRangeMultiplier { get; private set; } = 1f;
        public float RunCritChance { get; private set; }
        public float RunCritMultiplier { get; private set; } = 1.5f;
        public float RunLifesteal { get; private set; }
        public float RunBossDamageBonus { get; private set; }
        public float RunExecuteBonus { get; private set; }
        public float RunGoldFindMultiplier { get; private set; } = 1f;
        public float RunXpMultiplier { get; private set; } = 1f;
        public float RunRegenPerSecond { get; private set; }
        public bool RunShieldUnlocked { get; private set; }
        public float RunBerserkBonus { get; private set; }
        /// <summary>Run talent additive damage reduction (0.10 per pick, max 0.60 from talents).</summary>
        public float RunDamageTakenReduction { get; private set; }
        /// <summary>Run talent block chance (0.08 per pick, max 0.50 from talents).</summary>
        public float RunBlockChance { get; private set; }
        /// <summary>Bowman Multishot: dual-arrow chance (0.33 per pick, max 0.99).</summary>
        public float RunMultishotChance { get; private set; }
        /// <summary>Bowman Pierce talent: extra enemies one arrow can pass through.</summary>
        public int RunPierceBonus { get; private set; }
        /// <summary>Paladin Stand Firm stacks (0–3). Bonuses apply while the player is not moving.</summary>
        public int RunStandFirmStacks { get; private set; }
        /// <summary>Bowman Standing Firm stacks (0–3). Bonuses apply while the player is not moving.</summary>
        public int RunStandingFirmStacks { get; private set; }
        /// <summary>Level-up: Fireball fires two extra shots.</summary>
        public bool RunFireVolley { get; private set; }
        /// <summary>Level-up: Fireball blast is larger and harder.</summary>
        public bool RunFireInferno { get; private set; }
        /// <summary>Level-up: a second ice boomerang flies beside the first.</summary>
        public bool RunIceTwin { get; private set; }
        /// <summary>Level-up: ice boomerang hits splash to nearby enemies.</summary>
        public bool RunIceShatter { get; private set; }
        /// <summary>Level-up: thunder jumps to two more enemies.</summary>
        public bool RunThunderChain { get; private set; }
        /// <summary>Level-up: thunder splash is wider and stronger.</summary>
        public bool RunThunderOverload { get; private set; }
        /// <summary>Elementalist: fireball leaves a burning patch.</summary>
        public bool RunFirePyre { get; private set; }
        /// <summary>Elementalist: ice chill lasts longer and hits harder.</summary>
        public bool RunIceHoarfrost { get; private set; }
        /// <summary>Elementalist: thunder strikes the same target again.</summary>
        public bool RunThunderAftershock { get; private set; }
        /// <summary>Necromancer: each cast fires three shadowbolts at 65% damage.</summary>
        public bool RunShadowVolley { get; private set; }
        /// <summary>Necromancer: shadowbolts explode on impact.</summary>
        public bool RunShadowBurst { get; private set; }
        /// <summary>Necromancer: a shadowbolt hits two enemies after the first.</summary>
        public bool RunShadowPierce { get; private set; }
        /// <summary>Magician: the focused bolt pierces, and chain chance starts 40 points higher.</summary>
        public bool RunMageChain { get; private set; }
        /// <summary>Extra +10% chain picks after the first. Three max. Storm Burst reach is unchanged.</summary>
        public int RunMageChainStacks { get; private set; }
        /// <summary>Extra regular minions above 20. Steps of 10, ceiling 50.</summary>
        public int RunMinionCapBonus { get; private set; }
        /// <summary>Magician lightning bolts only. +0.08 per pick, max 0.40.</summary>
        public float RunLightningDamageBonus { get; private set; }
        /// <summary>Melee hits only. +0.08 per pick, max 0.40.</summary>
        public float RunFireDamageBonus { get; private set; }
        /// <summary>Bow shots only. +0.08 per pick, max 0.40.</summary>
        public float RunColdDamageBonus { get; private set; }
        /// <summary>Caster spells only. +20% echo chance per pick, max 60%. The echo is half damage and does not proc again.</summary>
        public int RunSpellEchoStacks { get; private set; }

        public float SpellEchoChance => RunSpellEchoStacks * SpellEchoChancePerStack;

        public float FireDamageMultiplier => 1f + RunFireDamageBonus;
        public float ColdDamageMultiplier => 1f + RunColdDamageBonus;

        // --- Boss epic crystal talents (run-scoped) ---
        public int EpicOwnedMask { get; private set; }
        public int PendingEpicChoices { get; private set; }
        public int EpicPicksTaken { get; private set; }
        public float RunDamageTakenMultiplier { get; private set; } = 1f;
        public float RunEpicBossDamageBonus { get; private set; }
        public float RunEpicNormalDamageBonus { get; private set; }
        public float RunExecutionEdgeBonus { get; private set; }
        public bool RunArcaneEcho { get; private set; }
        public bool RunBloodletting { get; private set; }
        public bool RunPhoenixHeart { get; private set; }
        public bool PhoenixHeartUsed { get; private set; }
        /// <summary>Unused Phoenix revive charges this run (0 or 1).</summary>
        public int PhoenixChargesRemaining => _phoenixChargesRemaining;
        public bool RunIronVeil { get; private set; }

        public event Action<int> LevelUpChoiceRequired;
        public event Action<int> EpicChoiceRequired;

        const float IronVeilCooldownSeconds = 20f;
        const float IronVeilAbsorbFraction = 0.3f;
        /// <summary>Long enough to walk out of multi-enemy contact after revive.</summary>
        const float PhoenixInvulnSeconds = 3.5f;
        const int SelfBleedTickCount = 2;

        bool _goldBanked;
        int _secondWindChargesUsed;
        bool _shieldReady;
        float _shieldCooldown;
        float _timeSinceDamaged = 99f;
        float _regenAccumulator;
        float _ironVeilAbsorb;
        float _ironVeilCooldown;
        float _invulnTimer;
        float _hexTimer;
        float _tempestTimer;
        int _phoenixChargesRemaining;
        int _selfBleedDamageRemaining;
        int _selfBleedTicksRemaining;
        float _selfBleedTickTimer;

        public void ConfigureForRun(bool survivalMode)
        {
            SurvivalMode = survivalMode;
            IsCompanion = false;
            CompanionLeader = null;
            DamageOutputScale = 1f;
            MaxHp = GameSave.MaxHp + EquipmentCatalog.CombinedBonusMaxHp();
            if (GameSave.ChosenHeroTalentTier4 == HeroTalentId.IronOath)
                MaxHp += Mathf.RoundToInt(HeroTalentCatalog.IronOathMaxHp);
            CurrentHp = MaxHp;
            RunXp = 0;
            RunGold = 0;
            Level = 1;
            IsDead = false;
            _goldBanked = false;
            _secondWindChargesUsed = 0;
            _shieldReady = false;
            _shieldCooldown = 0f;
            _timeSinceDamaged = 99f;
            XpToNext = GetXpRequiredForLevel(1);
            var startingPicks = 0;
            if (survivalMode && GameSave.CampfireBlessingUnlocked) startingPicks++;
            if (survivalMode && GameSave.HasPrestiged) startingPicks++;
            PendingLevelUpChoices = startingPicks;
            RunSpeedMultiplier = 1f;
            RunDamageMultiplier = 1f;
            RunAttackSpeedMultiplier = 1f;
            RunAttackRangeMultiplier = 1f;
            RunLootRangeMultiplier = 1f;
            // Bowman identity: +40% base crit chance, +40% base crit damage (1.5× → 2.1×).
            // Samurai identity: +50% base crit damage (1.5× → 2.25×).
            if (GameSessionContext.SelectedClass == PlayerClass.Bowman)
            {
                RunCritChance = 0.40f;
                RunCritMultiplier = 1.5f * 1.4f;
            }
            else if (GameSessionContext.SelectedClass == PlayerClass.Samurai)
            {
                RunCritChance = 0f;
                RunCritMultiplier = SamuraiBaseCritMultiplier;
            }
            else
            {
                RunCritChance = 0f;
                RunCritMultiplier = 1.5f;
            }
            RunLifesteal = 0f;
            RunBossDamageBonus = 0f;
            RunExecuteBonus = 0f;
            RunGoldFindMultiplier = 1f;
            RunXpMultiplier = 1f;
            RunRegenPerSecond = 0f;
            RunShieldUnlocked = false;
            RunBerserkBonus = 0f;
            var meleeClass = GameSessionContext.SelectedClass;
            RunDamageTakenReduction = StatCaps.BaseDamageReduction(meleeClass);
            RunBlockChance = StatCaps.BaseBlockChance(meleeClass);
            RunMultishotChance = 0f;
            RunPierceBonus = 0;
            RunStandFirmStacks = 0;
            RunStandingFirmStacks = 0;
            RunFireVolley = false;
            RunFireInferno = false;
            RunIceTwin = false;
            RunIceShatter = false;
            RunThunderChain = false;
            RunThunderOverload = false;
            RunFirePyre = false;
            RunIceHoarfrost = false;
            RunThunderAftershock = false;
            RunShadowVolley = false;
            RunShadowBurst = false;
            RunShadowPierce = false;
            RunMageChain = false;
            RunMageChainStacks = 0;
            RunMinionCapBonus = 0;
            NecromancerRoster.SetMinionCapBonus(0);
            RunLightningDamageBonus = 0f;
            RunFireDamageBonus = 0f;
            RunColdDamageBonus = 0f;
            RunSpellEchoStacks = 0;
            EpicOwnedMask = 0;
            PendingEpicChoices = 0;
            EpicPicksTaken = 0;
            RunDamageTakenMultiplier = 1f;
            RunEpicBossDamageBonus = 0f;
            RunEpicNormalDamageBonus = 0f;
            RunExecutionEdgeBonus = 0f;
            RunArcaneEcho = false;
            RunBloodletting = false;
            RunPhoenixHeart = false;
            PhoenixHeartUsed = false;
            _phoenixChargesRemaining = 0;
            if (GameSave.ChosenHeroTalentTier2 == HeroTalentId.PhoenixHeart)
                ArmPhoenixHeart();
            RunIronVeil = false;
            _ironVeilAbsorb = 0f;
            _ironVeilCooldown = 0f;
            _invulnTimer = 0f;
            _hexTimer = 0f;
            _selfBleedDamageRemaining = 0;
            _selfBleedTicksRemaining = 0;
            _selfBleedTickTimer = 0f;
        }

        /// <summary>
        /// Standby hero assist unit: mirrors the leader's run buffs, deals 20% damage, never dies.
        /// </summary>
        public void ConfigureAsCompanion(PlayerStats leader)
        {
            ConfigureForRun(true);
            IsCompanion = true;
            RunPhoenixHeart = false;
            PhoenixHeartUsed = false;
            _phoenixChargesRemaining = 0;
            EpicOwnedMask = 0;
            CompanionLeader = leader;
            DamageOutputScale = 0.2f;
            PendingLevelUpChoices = 0;
            PendingEpicChoices = 0;
            if (leader != null)
                NecromancerRoster.SetMinionCapBonus(leader.RunMinionCapBonus);
            MaxHp = 9999;
            CurrentHp = MaxHp;
            SyncRunBuffsFromLeader();
        }

        public void SyncRunBuffsFromLeader()
        {
            if (!IsCompanion || CompanionLeader == null) return;
            var leader = CompanionLeader;
            RunSpeedMultiplier = leader.RunSpeedMultiplier;
            RunDamageMultiplier = leader.RunDamageMultiplier;
            RunAttackSpeedMultiplier = leader.RunAttackSpeedMultiplier;
            RunAttackRangeMultiplier = leader.RunAttackRangeMultiplier;
            RunLootRangeMultiplier = leader.RunLootRangeMultiplier;
            RunCritChance = leader.RunCritChance;
            RunCritMultiplier = leader.RunCritMultiplier;
            RunLifesteal = leader.RunLifesteal;
            RunBossDamageBonus = leader.RunBossDamageBonus;
            RunExecuteBonus = leader.RunExecuteBonus;
            RunGoldFindMultiplier = leader.RunGoldFindMultiplier;
            RunXpMultiplier = leader.RunXpMultiplier;
            RunRegenPerSecond = 0f;
            RunShieldUnlocked = false;
            RunBerserkBonus = leader.RunBerserkBonus;
            RunDamageTakenReduction = leader.RunDamageTakenReduction;
            RunBlockChance = leader.RunBlockChance;
            RunMultishotChance = leader.RunMultishotChance;
            RunPierceBonus = leader.RunPierceBonus;
            RunStandFirmStacks = leader.RunStandFirmStacks;
            RunStandingFirmStacks = leader.RunStandingFirmStacks;
            RunLightningDamageBonus = leader.RunLightningDamageBonus;
            RunFireDamageBonus = leader.RunFireDamageBonus;
            RunColdDamageBonus = leader.RunColdDamageBonus;
            RunSpellEchoStacks = leader.RunSpellEchoStacks;
            RunDamageTakenMultiplier = leader.RunDamageTakenMultiplier;
            RunEpicBossDamageBonus = leader.RunEpicBossDamageBonus;
            RunEpicNormalDamageBonus = leader.RunEpicNormalDamageBonus;
            RunExecutionEdgeBonus = leader.RunExecutionEdgeBonus;
            RunArcaneEcho = leader.RunArcaneEcho;
            RunBloodletting = leader.RunBloodletting;
            Level = leader.Level;
        }

        public bool CanAcceptEpicCrystal
        {
            get
            {
                // Companion never owns the pick — evaluate the leader instead.
                if (IsCompanion)
                    return CompanionLeader != null && CompanionLeader.CanAcceptEpicCrystal;

                return SurvivalMode
                       && !IsDead
                       && EpicPicksTaken + PendingEpicChoices < EpicTalentCatalog.MaxPicksPerRun;
            }
        }

        public bool HasEpicTalent(EpicTalentId id) =>
            EpicTalentCatalog.HasTalent(EpicOwnedMask, id);

        /// <summary>Boss crystal pickup — queues an epic talent choice panel on the run leader.</summary>
        public void OfferEpicTalentChoice()
        {
            if (IsCompanion)
            {
                CompanionLeader?.OfferEpicTalentChoice();
                return;
            }

            if (!CanAcceptEpicCrystal) return;
            PendingEpicChoices++;
            EpicChoiceRequired?.Invoke(PendingEpicChoices);
        }

        void Update()
        {
            if (!SurvivalMode || IsDead) return;

            if (IsCompanion)
            {
                SyncRunBuffsFromLeader();
                return;
            }

            if (_invulnTimer > 0f)
                _invulnTimer -= Time.deltaTime;
            if (_hexTimer > 0f)
                _hexTimer = Mathf.Max(0f, _hexTimer - Time.deltaTime);
            if (_tempestTimer > 0f)
                _tempestTimer = Mathf.Max(0f, _tempestTimer - Time.deltaTime);

            _timeSinceDamaged += Time.deltaTime;

            if (RunShieldUnlocked)
            {
                if (!_shieldReady)
                {
                    _shieldCooldown -= Time.deltaTime;
                    if (_shieldCooldown <= 0f)
                        _shieldReady = true;
                }
            }

            if (RunIronVeil)
            {
                if (_ironVeilAbsorb <= 0f)
                {
                    _ironVeilCooldown -= Time.deltaTime;
                    if (_ironVeilCooldown <= 0f)
                        RefreshIronVeilAbsorb();
                }
            }

            UpdateSelfBleed();

            if (RunRegenPerSecond > 0f && _timeSinceDamaged >= RegenOutOfCombatDelay && CurrentHp < MaxHp)
            {
                _regenAccumulator += RunRegenPerSecond * Time.deltaTime;
                if (_regenAccumulator >= 1f)
                {
                    var heal = Mathf.FloorToInt(_regenAccumulator);
                    _regenAccumulator -= heal;
                    Heal(heal);
                }
            }
            else
            {
                _regenAccumulator = 0f;
            }
        }

        void RefreshIronVeilAbsorb()
        {
            _ironVeilAbsorb = Mathf.Max(1f, MaxHp * IronVeilAbsorbFraction);
            _ironVeilCooldown = IronVeilCooldownSeconds;
        }

        void UpdateSelfBleed()
        {
            if (_selfBleedTicksRemaining <= 0) return;

            _selfBleedTickTimer -= Time.deltaTime;
            if (_selfBleedTickTimer > 0f) return;

            _selfBleedTickTimer = 1f;
            var ticksLeft = _selfBleedTicksRemaining;
            var tickDamage = ticksLeft <= 1
                ? _selfBleedDamageRemaining
                : Mathf.Max(1, _selfBleedDamageRemaining / ticksLeft);
            _selfBleedDamageRemaining = Mathf.Max(0, _selfBleedDamageRemaining - tickDamage);
            _selfBleedTicksRemaining--;
            ApplyDirectHpLoss(tickDamage, isBleed: true, out _);
        }

        /// <summary>Bloodletting: 20% of a hit as self-bleed over 2 seconds (2 ticks).</summary>
        void ApplySelfBleedFromHit(int hitAmount)
        {
            if (!RunBloodletting || hitAmount <= 0 || IsDead) return;
            var total = Mathf.Max(1, Mathf.RoundToInt(hitAmount * 0.2f));
            _selfBleedDamageRemaining = total;
            _selfBleedTicksRemaining = SelfBleedTickCount;
            _selfBleedTickTimer = 1f;
        }

        bool IsPaladin => GetComponent<PlayerCombat>() is { BoundClass: PlayerClass.Paladin };

        bool IsPlayerStandingStill
        {
            get
            {
                var body = IsCompanion && CompanionLeader != null ? CompanionLeader : this;
                var mover = body.GetComponent<TapMovement>();
                return mover != null && !mover.IsMoving;
            }
        }

        public bool IsStandFirmActive => RunStandFirmStacks > 0 && IsPlayerStandingStill;

        public bool IsStandingFirmActive => RunStandingFirmStacks > 0 && IsPlayerStandingStill;

        int RunHpCeiling =>
            Mathf.RoundToInt(StatCaps.RunMaxHp * StatCaps.HpCapMultiplier(GameSessionContext.SelectedClass));

        float DefenseReductionCap =>
            GameSessionContext.SelectedClass == PlayerClass.Paladin ? PaladinDefenseCap : TalentDefenseCap;

        float CritDamageCap =>
            GameSessionContext.SelectedClass == PlayerClass.Samurai
                ? TalentCritDamageCap + SamuraiBonusCritDamageCap
                : TalentCritDamageCap;

        /// <summary>Paladin: send 25% of a blocked hit back to its source, or the nearest living enemy.</summary>
        void ReflectPaladinBlock(int incoming, EnemyActor source)
        {
            if (!IsPaladin || incoming <= 0) return;
            var fraction = PaladinBlockReflectFraction;
            if (EquipmentCatalog.ProjectileThornsFraction() > 0f)
                fraction *= 3f;
            var reflected = Mathf.Max(1, Mathf.RoundToInt(incoming * fraction));
            var target = source != null && source.IsAlive ? source : FindNearestLivingEnemy();
            if (target == null) return;
            HolyLightBurst.Spawn(target.transform.position);
            target.TakeDamage(reflected);
        }

        static EnemyActor FindNearestLivingEnemy()
        {
            EnemyActor best = null;
            var bestDist = float.MaxValue;
            var player = GameObject.FindGameObjectWithTag("Player");
            var origin = player != null ? (Vector2)player.transform.position : Vector2.zero;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var dist = Vector2.Distance(origin, enemy.transform.position);
                if (dist >= bestDist) continue;
                bestDist = dist;
                best = enemy;
            }

            return best;
        }

        public void ApplyHex(float seconds)
        {
            if (seconds <= 0f || IsDead) return;
            _hexTimer = Mathf.Max(_hexTimer, seconds);
        }

        /// <summary>
        /// Enemy bolts. Melee heroes take 30% less. Aegis and Thorn Loop apply here.
        /// </summary>
        public void TakeProjectileDamage(int amount, EnemyActor source)
        {
            if (amount <= 0 || IsDead) return;
            if (!IsCompanion && IsMeleeClass)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * 0.7f));
            var reduction = EquipmentCatalog.CombinedProjectileReduction();
            if (reduction > 0f)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * (1f - Mathf.Clamp01(reduction))));
            var thorns = EquipmentCatalog.ProjectileThornsFraction();
            if (IsPaladin && thorns > 0f)
                thorns *= 3f;
            var landed = TakeDamage(amount, source);
            if (landed && thorns > 0f && source != null && source.IsAlive)
                source.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(amount * thorns)));
        }

        public void OnEnemyDefeated()
        {
            if (IsDead || IsCompanion) return;
            var heal = EquipmentCatalog.HealOnKillAmount();
            if (heal > 0)
                Heal(heal);
        }

        public bool TakeDamage(int amount, EnemyActor source = null)
        {
            if (StackedFrontSession.Instance != null && StackedFrontSession.Instance.IsSpawnLocked)
                return false;
            if (IsDead || amount <= 0 || IsCompanion) return false;
            if (_invulnTimer > 0f) return false;
            if (HeroTalentController.IsAbsorbing)
            {
                FloatingDamageNumber.SpawnBlock(transform.position);
                return false;
            }

            if (RunShieldUnlocked && _shieldReady)
            {
                _shieldReady = false;
                _shieldCooldown = ShieldCooldownSeconds;
                FloatingDamageNumber.SpawnBlock(transform.position);
                ReflectPaladinBlock(amount, source);
                return false;
            }

            // Chance block: run talents + equipped capes (hard cap 50% total).
            var blockChance = Mathf.Min(0.50f, RunBlockChance + EquipmentCatalog.CombinedBlockChance());
            if (blockChance > 0f && UnityEngine.Random.value < blockChance)
            {
                _timeSinceDamaged = 0f;
                FloatingDamageNumber.SpawnBlock(transform.position);
                ReflectPaladinBlock(amount, source);
                return false;
            }

            if (GameSave.ThickHideLevel > 0)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * GameSave.ThickHideDamageTakenMultiplier));

            // Additive DR from level-up Defense talent + equipment (cap 60%, Paladin 80%).
            // Adamantine adds after that cap so the talent ceiling does not erase it.
            var reduction = Mathf.Min(DefenseReductionCap, RunDamageTakenReduction + EquipmentCatalog.CombinedDamageReduction());
            if (GameSave.ChosenHeroTalentTier4 == HeroTalentId.IronOath)
                reduction = Mathf.Min(0.95f, reduction + HeroTalentCatalog.IronOathDamageReduction);
            if (!IsCompanion)
            {
                var adamantine = WeaponCatalog.MasteryPostCapDamageReduction(GameSessionContext.SelectedClass);
                if (adamantine > 0f)
                    reduction = Mathf.Min(0.95f, reduction + adamantine);
            }

            if (reduction > 0f)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * (1f - reduction)));

            if (RunDamageTakenMultiplier > 1.001f || RunDamageTakenMultiplier < 0.999f)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * RunDamageTakenMultiplier));

            if (_hexTimer > 0f)
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * 1.25f));

            if (RunIronVeil && _ironVeilAbsorb > 0f)
            {
                var absorbed = Mathf.Min(_ironVeilAbsorb, amount);
                _ironVeilAbsorb -= absorbed;
                amount -= Mathf.RoundToInt(absorbed);
                if (_ironVeilAbsorb <= 0f)
                    _ironVeilCooldown = IronVeilCooldownSeconds;
                if (amount <= 0)
                {
                    _timeSinceDamaged = 0f;
                    return false;
                }
            }

            // If Phoenix consumed the lethal hit, do not re-apply Bloodletting from that blow.
            var landed = ApplyDirectHpLoss(amount, isBleed: false, out var revived);
            if (landed && !revived && !IsDead)
                ApplySelfBleedFromHit(amount);
            return landed;
        }

        /// <summary>
        /// Applies HP loss. Returns true when the hit actually reduced HP, killed, or was caught by Phoenix.
        /// </summary>
        bool ApplyDirectHpLoss(int amount, bool isBleed, out bool revived)
        {
            revived = false;
            if (IsDead || amount <= 0 || IsCompanion) return false;
            if (_invulnTimer > 0f) return false;
            if (HeroTalentController.IsAbsorbing)
            {
                FloatingDamageNumber.SpawnBlock(transform.position);
                return false;
            }

            if (isBleed)
                FloatingDamageNumber.SpawnBleed(transform.position, amount);
            else
                FloatingDamageNumber.Spawn(transform.position, amount, isHeroHit: true);

            var nextHp = CurrentHp - amount;
            _timeSinceDamaged = 0f;

            // Lethal hit: spend Phoenix Heart before ever marking the player dead.
            if (nextHp <= 0)
            {
                if (TryTriggerPhoenixHeart())
                {
                    revived = true;
                    return true;
                }

                CurrentHp = 0;
                Die();
                return true;
            }

            CurrentHp = nextHp;
            if (!IsCompanion && EquipmentCatalog.HasTempestBand())
                _tempestTimer = 4f;

            var maxCharges = GameSave.SecondWindMaxCharges;
            if (maxCharges > 0
                && _secondWindChargesUsed < maxCharges
                && CurrentHp <= MaxHp * 0.2f)
            {
                _secondWindChargesUsed++;
                Heal(Mathf.Max(1, Mathf.RoundToInt(MaxHp * 0.3f)));
            }

            return true;
        }

        /// <summary>
        /// True if the run still has an unused Phoenix revive (charges, flag, or owned mask).
        /// </summary>
        bool CanUsePhoenixHeart()
        {
            if (IsCompanion) return false;
            if (_phoenixChargesRemaining > 0) return true;
            // Recover from flag/mask desync (e.g. snapshot or partial apply).
            if (!PhoenixHeartUsed && (RunPhoenixHeart || HasEpicTalent(EpicTalentId.PhoenixHeart)))
            {
                _phoenixChargesRemaining = 1;
                RunPhoenixHeart = true;
                return true;
            }

            return false;
        }

        void ArmPhoenixHeart()
        {
            RunPhoenixHeart = true;
            PhoenixHeartUsed = false;
            _phoenixChargesRemaining = 1;
            EpicOwnedMask = EpicTalentCatalog.WithTalent(EpicOwnedMask, EpicTalentId.PhoenixHeart);
        }

        /// <summary>
        /// Revive once at 40% HP with brief i-frames. Returns true if the death was prevented.
        /// </summary>
        bool TryTriggerPhoenixHeart()
        {
            if (!CanUsePhoenixHeart()) return false;

            // I-frames first so same-frame multi-hits cannot re-kill after revive.
            _invulnTimer = PhoenixInvulnSeconds;
            _phoenixChargesRemaining = 0;
            RunPhoenixHeart = true;
            PhoenixHeartUsed = true;
            IsDead = false;
            CurrentHp = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(1, MaxHp) * 0.4f));
            _selfBleedDamageRemaining = 0;
            _selfBleedTicksRemaining = 0;
            _selfBleedTickTimer = 0f;
            GameHud.Instance?.ShowBanner("Phoenix Heart! Revived!", 3f);
            return true;
        }

        public void Heal(int amount)
        {
            if (IsCompanion)
            {
                CompanionLeader?.Heal(amount);
                return;
            }

            if (!SurvivalMode || IsDead || amount <= 0) return;
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
        }

        public static int GetXpRequiredForLevel(int level) =>
            50 + level * 35 + level * level * 8;

        public void AddXp(int amount)
        {
            // Companion kills / vacuum must never level a silent companion unit.
            if (IsCompanion)
            {
                CompanionLeader?.AddXp(amount);
                return;
            }

            if (!SurvivalMode || IsDead || amount <= 0) return;
            if (Level >= StatCaps.MaxRunLevel) return;

            amount = Mathf.Max(1, Mathf.RoundToInt(
                amount * RunXpMultiplier * Achievements.AchievementXpMultiplier));
            RunXp += amount;

            var leveled = false;
            while (Level < StatCaps.MaxRunLevel && RunXp >= XpToNext)
            {
                RunXp -= XpToNext;
                Level++;
                if (Level >= StatCaps.MaxRunLevel)
                {
                    RunXp = 0;
                    XpToNext = GetXpRequiredForLevel(StatCaps.MaxRunLevel);
                    PendingLevelUpChoices++;
                    leveled = true;
                    break;
                }

                XpToNext = GetXpRequiredForLevel(Level);
                PendingLevelUpChoices++;
                leveled = true;
            }

            if (leveled)
                LevelUpChoiceRequired?.Invoke(PendingLevelUpChoices);
        }

        static bool RoomBelow(float current, float cap) => current < cap - 0.001f;

        public static int HpGrantForLevel(int level)
        {
            var grant = TalentHpBase + TalentHpPerLevel * Mathf.Max(1, level);
            return Mathf.RoundToInt(grant * StatCaps.HpLevelUpMultiplier(GameSessionContext.SelectedClass));
        }

        static int HpButtonAmount(PlayerStats stats)
        {
            var grant = HpGrantForLevel(stats != null ? stats.Level : 1);
            if (stats == null) return grant;
            return Mathf.Max(1, Mathf.Min(grant, stats.RunHpCeiling - stats.MaxHp));
        }

        public bool CanOfferSpeedTalent => RoomBelow(RunSpeedMultiplier, StatCaps.RunMaxSpeedMultiplier);
        public bool CanOfferAttackTalent => RoomBelow(RunDamageMultiplier, StatCaps.RunMaxDamageMultiplier);
        public bool CanOfferAttackRangeTalent =>
            RoomBelow(AttackRangeMultiplier, StatCaps.RunMaxAttackRangeMultiplier);
        public bool CanOfferHpTalent => MaxHp < RunHpCeiling;
        // Higher caps so Bowman (starts 40% / 2.1×) still gains from crit talent picks.
        public bool CanOfferCritChance => RoomBelow(RunCritChance, TalentCritChanceCap);
        public bool CanOfferCritDamage => RoomBelow(RunCritMultiplier, CritDamageCap);
        public bool CanOfferLifesteal => RoomBelow(RunLifesteal, TalentLifestealCap);
        public bool CanOfferBossHunter => RoomBelow(RunBossDamageBonus, TalentBossCap);
        public bool CanOfferExecute => RoomBelow(RunExecuteBonus, TalentExecuteCap);
        public bool CanOfferGoldFind => RoomBelow(RunGoldFindMultiplier, TalentGoldCap);
        public bool CanOfferRegen => RoomBelow(RunRegenPerSecond, TalentRegenCap);
        public bool CanOfferShield => !RunShieldUnlocked;
        public bool CanOfferBerserk => RoomBelow(RunBerserkBonus, TalentBerserkCap);
        public bool CanOfferXpBoost => RoomBelow(RunXpMultiplier, TalentXpCap);
        /// <summary>Defense talent: −10% damage taken per pick, max −60% from this talent and armor combined.</summary>
        public bool CanOfferDefenseTalent =>
            RoomBelow(RunDamageTakenReduction, DefenseReductionCap)
            && RoomBelow(RunDamageTakenReduction + EquipmentCatalog.CombinedDamageReduction(), DefenseReductionCap);
        /// <summary>Block talent: +8% block per pick, max 50% from this talent and armor combined.</summary>
        public bool CanOfferBlockTalent =>
            RoomBelow(RunBlockChance, TalentBlockCap)
            && RoomBelow(RunBlockChance + EquipmentCatalog.CombinedBlockChance(), TalentBlockCap);
        /// <summary>Bowman Multishot: +33% dual-shot chance per pick, max 99% (3 stacks).</summary>
        public bool CanOfferMultishotTalent =>
            GameSessionContext.SelectedClass == PlayerClass.Bowman
            && RoomBelow(RunMultishotChance, TalentMultishotCap);
        /// <summary>Bowman Pierce: +2 pierce hits per pick, max +10 (five picks).</summary>
        public bool CanOfferPierceTalent =>
            GameSessionContext.SelectedClass == PlayerClass.Bowman
            && RunPierceBonus < TalentPierceCap;
        /// <summary>Paladin Stand Firm: up to 3 picks per run.</summary>
        public bool CanOfferStandYourGround =>
            GameSessionContext.SelectedClass == PlayerClass.Paladin
            && RunStandFirmStacks < StandFirmMaxStacks;
        /// <summary>Bowman Standing Firm: up to 3 picks per run.</summary>
        public bool CanOfferStandingFirm =>
            GameSessionContext.SelectedClass == PlayerClass.Bowman
            && RunStandingFirmStacks < StandingFirmMaxStacks;
        static bool OwnsElement(HeroTalentId id) =>
            GameSessionContext.SelectedClass == PlayerClass.Elementalist
            || GameSave.ChosenHeroTalentTier3 == id;
        public bool CanOfferFireVolley => OwnsElement(HeroTalentId.Fireball) && !RunFireVolley;
        public bool CanOfferFireInferno => OwnsElement(HeroTalentId.Fireball) && !RunFireInferno;
        public bool CanOfferIceTwin => OwnsElement(HeroTalentId.IceBoomerang) && !RunIceTwin;
        public bool CanOfferIceShatter => OwnsElement(HeroTalentId.IceBoomerang) && !RunIceShatter;
        public bool CanOfferThunderChain => OwnsElement(HeroTalentId.ThunderStrike) && !RunThunderChain;
        public bool CanOfferThunderOverload => OwnsElement(HeroTalentId.ThunderStrike) && !RunThunderOverload;
        public bool CanOfferFirePyre =>
            GameSessionContext.SelectedClass == PlayerClass.Elementalist
            && OwnsElement(HeroTalentId.Fireball) && !RunFirePyre;
        public bool CanOfferIceHoarfrost =>
            GameSessionContext.SelectedClass == PlayerClass.Elementalist
            && OwnsElement(HeroTalentId.IceBoomerang) && !RunIceHoarfrost;
        public bool CanOfferThunderAftershock =>
            GameSessionContext.SelectedClass == PlayerClass.Elementalist
            && OwnsElement(HeroTalentId.ThunderStrike) && !RunThunderAftershock;
        public bool CanOfferShadowVolley =>
            GameSessionContext.SelectedClass == PlayerClass.Necromancer && !RunShadowVolley;
        public bool CanOfferShadowBurst =>
            GameSessionContext.SelectedClass == PlayerClass.Necromancer && !RunShadowBurst;
        public bool CanOfferShadowPierce =>
            GameSessionContext.SelectedClass == PlayerClass.Necromancer && !RunShadowPierce;
        public bool CanOfferMageChain =>
            GameSessionContext.SelectedClass == PlayerClass.Magician && !RunMageChain;
        public bool CanOfferMageChainPower =>
            GameSessionContext.SelectedClass == PlayerClass.Magician && RunMageChainStacks < 3;
        public bool CanOfferMinionCap =>
            GameSessionContext.SelectedClass == PlayerClass.Necromancer
            && NecromancerRoster.BaseMaxRegulars + RunMinionCapBonus < NecromancerRoster.MaxMinionCap;
        public bool CanOfferLightningPower =>
            GameSessionContext.SelectedClass == PlayerClass.Magician
            && RoomBelow(RunLightningDamageBonus, TalentElementCap);
        public bool CanOfferFirePower =>
            IsMeleeClass
            && RoomBelow(RunFireDamageBonus, TalentElementCap);
        public bool CanOfferColdPower =>
            GameSessionContext.SelectedClass == PlayerClass.Bowman
            && RoomBelow(RunColdDamageBonus, TalentElementCap);
        /// <summary>Magician, Elementalist, and Necromancer: +20% spell echo, three picks.</summary>
        public bool CanOfferSpellEcho =>
            IsSpellCasterClass && RunSpellEchoStacks < SpellEchoMaxStacks;

        public static bool IsSpellCaster(PlayerClass playerClass) =>
            playerClass == PlayerClass.Magician
            || playerClass == PlayerClass.Elementalist
            || playerClass == PlayerClass.Necromancer;

        static bool IsSpellCasterClass => IsSpellCaster(GameSessionContext.SelectedClass);

        static bool IsMeleeClass => StatCaps.IsMelee(GameSessionContext.SelectedClass);

        public static List<RunLevelChoice> RollLevelUpChoices(PlayerStats stats, int count = 4)
        {
            var pool = new List<RunLevelChoice>();
            if (stats == null)
            {
                pool.AddRange(new[]
                {
                    RunLevelChoice.Speed,
                    RunLevelChoice.Hp,
                    RunLevelChoice.Attack,
                    RunLevelChoice.AttackSpeed,
                    RunLevelChoice.AttackRange,
                    RunLevelChoice.LootRange,
                    RunLevelChoice.CritChance,
                    RunLevelChoice.Lifesteal,
                    RunLevelChoice.BossHunter
                });
            }
            else
            {
                var isBowman = GameSessionContext.SelectedClass == PlayerClass.Bowman;
                if (stats.CanOfferSpeedTalent) pool.Add(RunLevelChoice.Speed);
                if (stats.CanOfferHpTalent) pool.Add(RunLevelChoice.Hp);
                if (stats.CanOfferAttackTalent) pool.Add(RunLevelChoice.Attack);
                pool.Add(RunLevelChoice.AttackSpeed);
                // Bowman swaps Attack Range for Multishot; other classes keep range.
                if (isBowman)
                {
                    if (stats.CanOfferMultishotTalent) pool.Add(RunLevelChoice.Multishot);
                    if (stats.CanOfferPierceTalent) pool.Add(RunLevelChoice.Pierce);
                    if (stats.CanOfferStandingFirm) pool.Add(RunLevelChoice.StandingFirm);
                }
                else if (stats.CanOfferAttackRangeTalent)
                {
                    pool.Add(RunLevelChoice.AttackRange);
                }

                pool.Add(RunLevelChoice.LootRange);
                if (stats.CanOfferCritChance) pool.Add(RunLevelChoice.CritChance);
                if (stats.CanOfferCritDamage) pool.Add(RunLevelChoice.CritDamage);
                if (stats.CanOfferLifesteal) pool.Add(RunLevelChoice.Lifesteal);
                if (stats.CanOfferBossHunter) pool.Add(RunLevelChoice.BossHunter);
                if (stats.CanOfferExecute) pool.Add(RunLevelChoice.Execute);
                if (stats.CanOfferGoldFind) pool.Add(RunLevelChoice.GoldFind);
                if (stats.CanOfferRegen) pool.Add(RunLevelChoice.Regen);
                if (stats.CanOfferShield) pool.Add(RunLevelChoice.Shield);
                if (stats.CanOfferBerserk) pool.Add(RunLevelChoice.Berserk);
                if (stats.CanOfferXpBoost) pool.Add(RunLevelChoice.XpBoost);
                if (stats.CanOfferDefenseTalent) pool.Add(RunLevelChoice.Defense);
                if (stats.CanOfferBlockTalent) pool.Add(RunLevelChoice.Block);
                if (stats.CanOfferStandYourGround) pool.Add(RunLevelChoice.StandYourGround);
                if (stats.CanOfferFireVolley) pool.Add(RunLevelChoice.FireVolley);
                if (stats.CanOfferFireInferno) pool.Add(RunLevelChoice.FireInferno);
                if (stats.CanOfferIceTwin) pool.Add(RunLevelChoice.IceTwin);
                if (stats.CanOfferIceShatter) pool.Add(RunLevelChoice.IceShatter);
                if (stats.CanOfferThunderChain) pool.Add(RunLevelChoice.ThunderChain);
                if (stats.CanOfferThunderOverload) pool.Add(RunLevelChoice.ThunderOverload);
                if (stats.CanOfferFirePyre) pool.Add(RunLevelChoice.FirePyre);
                if (stats.CanOfferIceHoarfrost) pool.Add(RunLevelChoice.IceHoarfrost);
                if (stats.CanOfferThunderAftershock) pool.Add(RunLevelChoice.ThunderAftershock);
                if (stats.CanOfferShadowVolley) pool.Add(RunLevelChoice.ShadowVolley);
                if (stats.CanOfferShadowBurst) pool.Add(RunLevelChoice.ShadowBurst);
                if (stats.CanOfferShadowPierce) pool.Add(RunLevelChoice.ShadowPierce);
                if (stats.CanOfferMageChain) pool.Add(RunLevelChoice.MageChain);
                if (stats.CanOfferMageChainPower) pool.Add(RunLevelChoice.MageChainPower);
                if (stats.CanOfferMinionCap) pool.Add(RunLevelChoice.MinionCap);
                if (stats.CanOfferLightningPower) pool.Add(RunLevelChoice.LightningPower);
                if (stats.CanOfferFirePower) pool.Add(RunLevelChoice.FirePower);
                if (stats.CanOfferColdPower) pool.Add(RunLevelChoice.ColdPower);
                if (stats.CanOfferSpellEcho) pool.Add(RunLevelChoice.SpellEcho);
            }

            for (var i = pool.Count - 1; i > 0; i--)
            {
                var j = UnityEngine.Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            return pool.GetRange(0, Mathf.Min(count, pool.Count));
        }

        public static string GetChoiceLabel(RunLevelChoice choice, PlayerStats stats = null)
        {
            return choice switch
            {
                RunLevelChoice.Speed => "+10% Move Speed",
                RunLevelChoice.Hp => $"+{HpButtonAmount(stats)} Max HP",
                RunLevelChoice.Attack => "+12% Attack Damage",
                RunLevelChoice.AttackSpeed => "+12% Attack Speed",
                RunLevelChoice.AttackRange => GameSessionContext.SelectedClass == PlayerClass.Elementalist
                    ? "+10% Spell Range"
                    : StatCaps.UsesFullRangeUpgrades(GameSessionContext.SelectedClass)
                        ? "+10% Attack Range"
                        : "+2.5% Attack Range",
                RunLevelChoice.LootRange => "+15% Loot Range",
                RunLevelChoice.CritChance => "+10% Crit Chance",
                RunLevelChoice.CritDamage => "+30% Crit Damage",
                RunLevelChoice.Lifesteal => "+4% Lifesteal",
                RunLevelChoice.BossHunter => "+25% Damage vs Bosses",
                RunLevelChoice.Execute => "+50% Damage under 25% HP (yours)",
                RunLevelChoice.GoldFind => "+15% Gold Find",
                RunLevelChoice.Regen => "+3 HP/sec out of combat",
                RunLevelChoice.Shield => $"Block 1 hit every {ShieldCooldownSeconds:0}s",
                RunLevelChoice.Berserk => "+25% Damage over 90% HP",
                RunLevelChoice.XpBoost => "+15% XP Gain",
                RunLevelChoice.Defense => "−10% Damage Taken",
                RunLevelChoice.Block => "+8% Block Chance",
                RunLevelChoice.Multishot => "+33% Multishot Chance",
                RunLevelChoice.Pierce => "+2 Pierce",
                RunLevelChoice.StandYourGround => "Stand Firm +10% dmg while still",
                RunLevelChoice.StandingFirm => "Standing Firm +10% dmg/spd",
                RunLevelChoice.FireVolley => "Volley: 3 Fireballs",
                RunLevelChoice.FireInferno => "Inferno: bigger blast",
                RunLevelChoice.IceTwin => "Twin Ice Boomerangs",
                RunLevelChoice.IceShatter => "Ice Shatter nearby",
                RunLevelChoice.ThunderChain => "Chain Lightning x3",
                RunLevelChoice.ThunderOverload => "Thunder: wider splash",
                RunLevelChoice.FirePyre => "Pyre: burning ground",
                RunLevelChoice.IceHoarfrost => "Hoarfrost: longer chill",
                RunLevelChoice.ThunderAftershock => "Aftershock: second bolt",
                RunLevelChoice.ShadowVolley => "3 Shadowbolts, -35% dmg",
                RunLevelChoice.ShadowBurst => "Shadowbolt explodes",
                RunLevelChoice.ShadowPierce => "Shadowbolt pierces 2",
                RunLevelChoice.MageChain => "Pierce / +40% Chain",
                RunLevelChoice.MageChainPower => "+20% Chain Chance",
                RunLevelChoice.MinionCap => "+10 Max Minions",
                RunLevelChoice.LightningPower => "+8% Lightning Damage",
                RunLevelChoice.FirePower => "+8% Fire Damage",
                RunLevelChoice.ColdPower => "+8% Cold Damage",
                RunLevelChoice.SpellEcho => "+20% Spell Echo",
                _ => choice.ToString()
            };
        }

        public void ApplyRunLevelChoice(RunLevelChoice choice)
        {
            if (PendingLevelUpChoices <= 0) return;

            switch (choice)
            {
                case RunLevelChoice.Speed:
                    if (!CanOfferSpeedTalent) break;
                    RunSpeedMultiplier = Mathf.Min(StatCaps.RunMaxSpeedMultiplier, RunSpeedMultiplier * TalentSpeedMul);
                    break;
                case RunLevelChoice.Hp:
                    if (!CanOfferHpTalent) break;
                    var hpGrant = Mathf.Min(HpGrantForLevel(Level), RunHpCeiling - MaxHp);
                    MaxHp += hpGrant;
                    CurrentHp = Mathf.Min(MaxHp, CurrentHp + hpGrant);
                    break;
                case RunLevelChoice.Attack:
                    if (!CanOfferAttackTalent) break;
                    RunDamageMultiplier = Mathf.Min(StatCaps.RunMaxDamageMultiplier, RunDamageMultiplier * TalentAttackMul);
                    break;
                case RunLevelChoice.AttackSpeed:
                    RunAttackSpeedMultiplier *= TalentAttackSpeedMul;
                    break;
                case RunLevelChoice.AttackRange:
                    if (!CanOfferAttackRangeTalent) break;
                    RunAttackRangeMultiplier = Mathf.Min(
                        StatCaps.RunMaxAttackRangeMultiplier / Mathf.Max(0.01f, GameSave.AttackRangeMultiplier),
                        RunAttackRangeMultiplier * TalentRangeMul);
                    break;
                case RunLevelChoice.LootRange:
                    RunLootRangeMultiplier *= TalentLootMul;
                    break;
                case RunLevelChoice.CritChance:
                    if (!CanOfferCritChance) break;
                    RunCritChance = Mathf.Min(TalentCritChanceCap, RunCritChance + TalentCritChanceStep);
                    break;
                case RunLevelChoice.CritDamage:
                    if (!CanOfferCritDamage) break;
                    RunCritMultiplier = Mathf.Min(CritDamageCap, RunCritMultiplier + TalentCritDamageStep);
                    break;
                case RunLevelChoice.Lifesteal:
                    if (!CanOfferLifesteal) break;
                    RunLifesteal = Mathf.Min(TalentLifestealCap, RunLifesteal + TalentLifestealStep);
                    break;
                case RunLevelChoice.BossHunter:
                    if (!CanOfferBossHunter) break;
                    RunBossDamageBonus = Mathf.Min(TalentBossCap, RunBossDamageBonus + TalentBossStep);
                    break;
                case RunLevelChoice.Execute:
                    if (!CanOfferExecute) break;
                    RunExecuteBonus = Mathf.Min(TalentExecuteCap, RunExecuteBonus + TalentExecuteStep);
                    break;
                case RunLevelChoice.GoldFind:
                    if (!CanOfferGoldFind) break;
                    RunGoldFindMultiplier = Mathf.Min(TalentGoldCap, RunGoldFindMultiplier * TalentGoldMul);
                    break;
                case RunLevelChoice.Regen:
                    if (!CanOfferRegen) break;
                    RunRegenPerSecond = Mathf.Min(TalentRegenCap, RunRegenPerSecond + TalentRegenStep);
                    break;
                case RunLevelChoice.Shield:
                    if (!CanOfferShield) break;
                    RunShieldUnlocked = true;
                    _shieldReady = true;
                    _shieldCooldown = 0f;
                    break;
                case RunLevelChoice.Berserk:
                    if (!CanOfferBerserk) break;
                    RunBerserkBonus = Mathf.Min(TalentBerserkCap, RunBerserkBonus + TalentBerserkStep);
                    break;
                case RunLevelChoice.XpBoost:
                    if (!CanOfferXpBoost) break;
                    RunXpMultiplier = Mathf.Min(TalentXpCap, RunXpMultiplier * TalentXpMul);
                    break;
                case RunLevelChoice.Defense:
                    if (!CanOfferDefenseTalent) break;
                    RunDamageTakenReduction = Mathf.Min(DefenseReductionCap, RunDamageTakenReduction + TalentDefenseStep);
                    break;
                case RunLevelChoice.Block:
                    if (!CanOfferBlockTalent) break;
                    RunBlockChance = Mathf.Min(TalentBlockCap, RunBlockChance + TalentBlockStep);
                    break;
                case RunLevelChoice.Multishot:
                    if (!CanOfferMultishotTalent) break;
                    RunMultishotChance = Mathf.Min(TalentMultishotCap, RunMultishotChance + TalentMultishotStep);
                    break;
                case RunLevelChoice.Pierce:
                    if (!CanOfferPierceTalent) break;
                    RunPierceBonus = Mathf.Min(TalentPierceCap, RunPierceBonus + TalentPierceStep);
                    break;
                case RunLevelChoice.StandYourGround:
                    if (!CanOfferStandYourGround) break;
                    RunStandFirmStacks = Mathf.Min(StandFirmMaxStacks, RunStandFirmStacks + 1);
                    break;
                case RunLevelChoice.StandingFirm:
                    if (!CanOfferStandingFirm) break;
                    RunStandingFirmStacks = Mathf.Min(StandingFirmMaxStacks, RunStandingFirmStacks + 1);
                    break;
                case RunLevelChoice.FireVolley:
                    if (!CanOfferFireVolley) break;
                    RunFireVolley = true;
                    break;
                case RunLevelChoice.FireInferno:
                    if (!CanOfferFireInferno) break;
                    RunFireInferno = true;
                    break;
                case RunLevelChoice.IceTwin:
                    if (!CanOfferIceTwin) break;
                    RunIceTwin = true;
                    break;
                case RunLevelChoice.IceShatter:
                    if (!CanOfferIceShatter) break;
                    RunIceShatter = true;
                    break;
                case RunLevelChoice.ThunderChain:
                    if (!CanOfferThunderChain) break;
                    RunThunderChain = true;
                    break;
                case RunLevelChoice.ThunderOverload:
                    if (!CanOfferThunderOverload) break;
                    RunThunderOverload = true;
                    break;
                case RunLevelChoice.FirePyre:
                    if (!CanOfferFirePyre) break;
                    RunFirePyre = true;
                    break;
                case RunLevelChoice.IceHoarfrost:
                    if (!CanOfferIceHoarfrost) break;
                    RunIceHoarfrost = true;
                    break;
                case RunLevelChoice.ThunderAftershock:
                    if (!CanOfferThunderAftershock) break;
                    RunThunderAftershock = true;
                    break;
                case RunLevelChoice.ShadowVolley:
                    if (!CanOfferShadowVolley) break;
                    RunShadowVolley = true;
                    break;
                case RunLevelChoice.ShadowBurst:
                    if (!CanOfferShadowBurst) break;
                    RunShadowBurst = true;
                    break;
                case RunLevelChoice.ShadowPierce:
                    if (!CanOfferShadowPierce) break;
                    RunShadowPierce = true;
                    break;
                case RunLevelChoice.MageChain:
                    if (!CanOfferMageChain) break;
                    RunMageChain = true;
                    break;
                case RunLevelChoice.MageChainPower:
                    if (!CanOfferMageChainPower) break;
                    RunMageChainStacks++;
                    break;
                case RunLevelChoice.MinionCap:
                    if (!CanOfferMinionCap) break;
                    RunMinionCapBonus = Mathf.Min(
                        NecromancerRoster.MaxMinionCap - NecromancerRoster.BaseMaxRegulars,
                        RunMinionCapBonus + NecromancerRoster.MinionCapStep);
                    NecromancerRoster.SetMinionCapBonus(RunMinionCapBonus);
                    break;
                case RunLevelChoice.LightningPower:
                    if (!CanOfferLightningPower) break;
                    RunLightningDamageBonus = Mathf.Min(TalentElementCap, RunLightningDamageBonus + TalentElementStep);
                    break;
                case RunLevelChoice.FirePower:
                    if (!CanOfferFirePower) break;
                    RunFireDamageBonus = Mathf.Min(TalentElementCap, RunFireDamageBonus + TalentElementStep);
                    break;
                case RunLevelChoice.ColdPower:
                    if (!CanOfferColdPower) break;
                    RunColdDamageBonus = Mathf.Min(TalentElementCap, RunColdDamageBonus + TalentElementStep);
                    break;
                case RunLevelChoice.SpellEcho:
                    if (!CanOfferSpellEcho) break;
                    RunSpellEchoStacks = Mathf.Min(SpellEchoMaxStacks, RunSpellEchoStacks + 1);
                    break;
            }

            PendingLevelUpChoices--;
            if (PendingLevelUpChoices > 0)
                LevelUpChoiceRequired?.Invoke(PendingLevelUpChoices);
        }

        /// <summary>Apply a boss-crystal talent. Returns false if the pick was ignored.</summary>
        public bool ApplyEpicTalent(EpicTalentId id)
        {
            if (PendingEpicChoices <= 0 || id == EpicTalentId.None) return false;
            if (EpicTalentCatalog.IsUnique(id) && HasEpicTalent(id))
            {
                // Already owned: still consume the crystal pick so the UI can close.
                PendingEpicChoices--;
                if (PendingEpicChoices > 0)
                    EpicChoiceRequired?.Invoke(PendingEpicChoices);
                // Re-arm Phoenix if the mask says we own it but the charge was lost.
                if (id == EpicTalentId.PhoenixHeart && !PhoenixHeartUsed)
                    ArmPhoenixHeart();
                return true;
            }

            EpicOwnedMask = EpicTalentCatalog.WithTalent(EpicOwnedMask, id);
            EpicPicksTaken++;

            switch (id)
            {
                case EpicTalentId.Bloodforged:
                    RunDamageMultiplier *= 1.25f;
                    RunDamageTakenMultiplier *= 1.1f;
                    break;
                case EpicTalentId.IronVeil:
                    RunIronVeil = true;
                    RefreshIronVeilAbsorb();
                    break;
                case EpicTalentId.ExecutionersEdge:
                    RunExecutionEdgeBonus = Mathf.Max(RunExecutionEdgeBonus, 0.4f);
                    break;
                case EpicTalentId.GildedGreed:
                    RunGoldFindMultiplier *= 1.4f;
                    RunXpMultiplier *= 1.2f;
                    break;
                case EpicTalentId.TempestStrikes:
                    RunAttackSpeedMultiplier *= 1.25f;
                    RunSpeedMultiplier *= 1.15f;
                    break;
                case EpicTalentId.SoulDrain:
                    RunLifesteal = Mathf.Min(0.25f, RunLifesteal + 0.08f);
                    MaxHp = Mathf.Min(StatCaps.RunMaxHp, MaxHp + 10);
                    CurrentHp = Mathf.Min(MaxHp, CurrentHp + 10);
                    break;
                case EpicTalentId.BossBreaker:
                    RunEpicBossDamageBonus = Mathf.Max(RunEpicBossDamageBonus, 0.35f);
                    RunEpicNormalDamageBonus = Mathf.Max(RunEpicNormalDamageBonus, 0.1f);
                    break;
                case EpicTalentId.ArcaneEcho:
                    RunArcaneEcho = true;
                    break;
                case EpicTalentId.PhoenixHeart:
                    ArmPhoenixHeart();
                    break;
                case EpicTalentId.TreasureMagnet:
                    RunLootRangeMultiplier *= 1.5f;
                    break;
                case EpicTalentId.Bloodletting:
                    RunBloodletting = true;
                    break;
            }

            PendingEpicChoices--;
            if (PendingEpicChoices > 0)
                EpicChoiceRequired?.Invoke(PendingEpicChoices);
            return true;
        }

        public void AddRunGold(int amount)
        {
            if (IsCompanion)
            {
                CompanionLeader?.AddRunGold(amount);
                return;
            }

            if (!SurvivalMode || IsDead || amount <= 0 || _goldBanked) return;
            // GameSave.GoldFindMultiplier already includes equipped jewelry.
            var mult = GameSave.GoldFindMultiplier * RunGoldFindMultiplier;
            if (!IsCompanion)
                mult *= WeaponCatalog.MasteryGoldFindMultiplier(GameSessionContext.SelectedClass);
            RunGold += Mathf.Max(1, Mathf.RoundToInt(amount * mult));
        }

        /// <summary>Retreat / debug summary of live run stats and owned epic talents.</summary>
        public string BuildRunStatusSummary()
        {
            var sb = new System.Text.StringBuilder(512);
            sb.AppendLine($"Lv {Level}  ·  HP {CurrentHp}/{MaxHp}  ·  Gold {RunGold}");
            sb.AppendLine(
                $"DMG x{RunDamageMultiplier:0.##}  ·  SPD x{RunSpeedMultiplier:0.##}  ·  AS x{RunAttackSpeedMultiplier:0.##}");
            sb.AppendLine(
                $"Range x{StatCaps.ScaleAttackRangeMultiplier(GameSessionContext.SelectedClass, AttackRangeMultiplier):0.##}  ·  Loot x{EffectiveLootRangeMultiplier:0.##}");
            sb.AppendLine(
                $"Crit {RunCritChance * 100f:0}% / x{RunCritMultiplier:0.##}  ·  LS {RunLifesteal * 100f:0}%");
            sb.AppendLine(
                $"DR {RunDamageTakenReduction * 100f:0}%  ·  Block {RunBlockChance * 100f:0}%");

            if (RunBossDamageBonus > 0f || RunEpicBossDamageBonus > 0f)
                sb.AppendLine(
                    $"Boss dmg +{(RunBossDamageBonus + RunEpicBossDamageBonus) * 100f:0}%");
            if (RunExecuteBonus > 0f || RunExecutionEdgeBonus > 0f)
                sb.AppendLine(
                    $"Execute +{RunExecuteBonus * 100f:0}% / Edge +{RunExecutionEdgeBonus * 100f:0}%");
            if (RunBerserkBonus > 0f)
                sb.AppendLine($"Berserk +{RunBerserkBonus * 100f:0}% over 90% HP");
            if (RunRegenPerSecond > 0f)
                sb.AppendLine($"Regen {RunRegenPerSecond:0.#}/s OOC");
            if (RunShieldUnlocked)
                sb.AppendLine($"Shield: armed every {ShieldCooldownSeconds:0}s");
            if (RunStandFirmStacks > 0)
                sb.AppendLine($"Stand Firm x{RunStandFirmStacks}: +10% dmg while still");
            if (RunStandingFirmStacks > 0)
                sb.AppendLine($"Standing Firm x{RunStandingFirmStacks}: +10% dmg/spd while still");
            if (RunMultishotChance > 0f)
                sb.AppendLine($"Multishot {RunMultishotChance * 100f:0}%");
            if (RunPierceBonus > 0)
                sb.AppendLine($"Pierce +{RunPierceBonus}");
            if (RunFireVolley) sb.AppendLine("Fireball Volley");
            if (RunFireInferno) sb.AppendLine("Fireball Inferno");
            if (RunIceTwin) sb.AppendLine("Twin Ice Boomerangs");
            if (RunIceShatter) sb.AppendLine("Ice Shatter");
            if (RunThunderChain) sb.AppendLine("Chain Lightning");
            if (RunThunderOverload) sb.AppendLine("Thunder Overload");
            if (RunFirePyre) sb.AppendLine("Fire Pyre");
            if (RunIceHoarfrost) sb.AppendLine("Hoarfrost");
            if (RunThunderAftershock) sb.AppendLine("Thunder Aftershock");
            if (RunShadowVolley) sb.AppendLine("Shadow Volley");
            if (RunShadowBurst) sb.AppendLine("Shadow Burst");
            if (RunShadowPierce) sb.AppendLine("Shadow Pierce");
            if (RunMageChain) sb.AppendLine("Pierce / +40% chain chance");
            if (RunMageChainStacks > 0)
                sb.AppendLine($"Chain +{RunMageChainStacks * 20}%");
            if (RunMinionCapBonus > 0)
                sb.AppendLine($"Minions {NecromancerRoster.BaseMaxRegulars + RunMinionCapBonus}");
            if (RunLightningDamageBonus > 0f)
                sb.AppendLine($"Lightning +{RunLightningDamageBonus * 100f:0}%");
            if (RunFireDamageBonus > 0f)
                sb.AppendLine($"Fire +{RunFireDamageBonus * 100f:0}%");
            if (RunColdDamageBonus > 0f)
                sb.AppendLine($"Cold +{RunColdDamageBonus * 100f:0}%");
            if (RunSpellEchoStacks > 0)
                sb.AppendLine($"Spell Echo {RunSpellEchoStacks * 20}%");
            if (RunArcaneEcho)
                sb.AppendLine("Arcane Echo");
            if (RunBloodletting)
                sb.AppendLine("Bloodletting");
            if (RunIronVeil)
                sb.AppendLine("Iron Veil");
            if (RunPhoenixHeart || HasEpicTalent(EpicTalentId.PhoenixHeart))
                sb.AppendLine(PhoenixHeartUsed || _phoenixChargesRemaining <= 0
                    ? "Phoenix Heart: spent"
                    : "Phoenix Heart: ready");

            sb.AppendLine();
            sb.Append("Epic talents: ");
            var anyEpic = false;
            foreach (var id in EpicTalentCatalog.All)
            {
                if (!HasEpicTalent(id)) continue;
                if (anyEpic) sb.Append(", ");
                sb.Append(EpicTalentCatalog.GetTitle(id));
                anyEpic = true;
            }

            if (!anyEpic)
                sb.Append("none");

            var pending = PendingLevelUpChoices + PendingEpicChoices;
            if (pending > 0)
                sb.Append($"\nPending picks: {pending}");

            return sb.ToString().TrimEnd();
        }

        public void BankRunGoldToSave()
        {
            if (_goldBanked || RunGold <= 0) return;
            GameSave.BankFromRun(RunGold);
            RunGold = 0;
            _goldBanked = true;
        }

        void Die()
        {
            if (IsDead) return;

            // Safety net: any death path still respects an unused Phoenix Heart.
            if (TryTriggerPhoenixHeart())
                return;

            // Last resort: mask says Phoenix is owned and unused — force arm + revive.
            if (!IsCompanion
                && !PhoenixHeartUsed
                && HasEpicTalent(EpicTalentId.PhoenixHeart))
            {
                ArmPhoenixHeart();
                if (TryTriggerPhoenixHeart())
                    return;
            }

            IsDead = true;
            CurrentHp = 0;
            _phoenixChargesRemaining = 0;
            HeroTalentController.Instance?.EndActiveEffects();

            if (SurvivalMode)
            {
                GameSave.RecordDeath();
                var session = UnityEngine.Object.FindAnyObjectByType<SurvivalSession>();
                if (session != null)
                {
                    GameSave.RecordHighestRound(session.CurrentRound);
                    var weaponClass = GameSessionContext.SelectedClass;
                    if (session.MapKind == SurvivalMapKind.Unlimited)
                    {
                        GameSave.RecordUnlimitedRound(session.CurrentRound);
                        // Depth credit on death (even mid-round) — matches prior Bren milestone behavior.
                        QuestCatalog.NotifyUnlimitedRound(session.CurrentRound);
                        GameSave.RecordWeaponUnlimitedRound(weaponClass, session.CurrentRound);
                    }
                    else if (session.MapKind == SurvivalMapKind.Dungeon)
                    {
                        GameSave.RecordDungeonRound(session.CurrentRound);
                        GameSave.RecordWeaponDungeonRound(weaponClass, session.CurrentRound);
                    }
                    else if (session.MapKind == SurvivalMapKind.Crypt)
                        GameSave.RecordCryptRound(session.CurrentRound);
                    Achievements.EvaluateWeaponTierAchievements();
                }
            }

            BankRunGoldToSave();
        }

        /// <summary>
        /// Player world move speed matching <see cref="TapMovement"/> (base × permanent × run).
        /// Used to cap flying enemies so they cannot outrun the hero.
        /// </summary>
        public float EffectiveMoveSpeed
        {
            get
            {
                var tap = GetComponent<TapMovement>();
                if (tap != null) return tap.CurrentMoveSpeed;
                return TapMovement.DefaultBaseSpeed * GameSave.SpeedMultiplier * RunSpeedMultiplier
                       * EquipmentCatalog.CombinedMoveSpeedMultiplier();
            }
        }

        public float Damage =>
            10f * GameSave.DamageMultiplier * EquipmentCatalog.CombinedDamageMultiplier()
            * WeaponCatalog.DamageMultiplier() * RunDamageMultiplier * DamageOutputScale;

        public float EffectiveAttackSpeed =>
            RunAttackSpeedMultiplier * EquipmentCatalog.CombinedAttackSpeedMultiplier()
            * WeaponCatalog.AttackSpeedMultiplier()
            * (IsBerserkActive ? 1f + RunBerserkBonus : 1f)
            * (IsStandingFirmActive ? Mathf.Pow(StandingFirmMultiplier, RunStandingFirmStacks) : 1f)
            * HeroTalentController.AttackSpeedMultiplier
            * (_tempestTimer > 0f && EquipmentCatalog.HasTempestBand() ? EquipmentCatalog.TempestAttackSpeed : 1f);

        /// <summary>Brief i-frames after talent/epic picks so the player can reposition safely.</summary>
        public void GrantTalentSelectionIFrames(float seconds = 1f)
        {
            if (seconds > 0f)
                _invulnTimer = Mathf.Max(_invulnTimer, seconds);
        }

        /// <summary>Berserk: bonus while the hero is healthy (over 90% HP).</summary>
        public bool IsBerserkActive =>
            RunBerserkBonus > 0f && MaxHp > 0 && CurrentHp >= MaxHp * 0.9f;

        /// <summary>Execute: bonus while the hero is under 25% HP (not enemy HP).</summary>
        public bool IsExecuteActive =>
            MaxHp > 0 && CurrentHp <= MaxHp * 0.25f
            && (RunExecuteBonus > 0f || (!IsCompanion && EquipmentCatalog.CombinedExecuteBonus() > 0f));

        public int RollDamage(EnemyActor target, float weaponMultiplier = 1f)
            => RollDamage(target, weaponMultiplier, out _);

        public int RollDamage(EnemyActor target, float weaponMultiplier, out bool isCrit)
        {
            isCrit = false;
            var dmg = Damage * weaponMultiplier;

            if (IsBerserkActive)
                dmg *= 1f + RunBerserkBonus;

            // Execute uses the hero's HP ratio, not the target's.
            if (IsExecuteActive)
            {
                var execute = RunExecuteBonus;
                if (!IsCompanion)
                    execute += EquipmentCatalog.CombinedExecuteBonus();
                dmg *= 1f + execute;
            }

            if (GameSave.ChosenHeroTalentTier4 == HeroTalentId.Warpath)
                dmg *= 1f + HeroTalentCatalog.WarpathDamageBonus;

            if (IsStandFirmActive)
                dmg *= Mathf.Pow(StandFirmDamageMultiplier, RunStandFirmStacks);

            if (IsStandingFirmActive)
                dmg *= Mathf.Pow(StandingFirmMultiplier, RunStandingFirmStacks);

            if (GameSave.ShatteringUnlocked && target != null && target.IsChilled)
                dmg *= ShatteringDamageMultiplier;

            if (target != null && target.IsChilled && !IsCompanion)
            {
                var chillBonus = WeaponCatalog.MasteryChillDamageBonus(GameSessionContext.SelectedClass)
                    + EquipmentCatalog.CombinedChillDamageBonus();
                if (chillBonus > 0f)
                    dmg *= 1f + chillBonus;
            }

            if (target != null)
            {
                if (target.IsBoss)
                {
                    var bossBonus = RunBossDamageBonus;
                    if (!IsCompanion)
                    {
                        bossBonus += WeaponCatalog.MasteryBossDamageBonus(GameSessionContext.SelectedClass);
                        bossBonus += EquipmentCatalog.CombinedBossDamageBonus();
                    }

                    if (bossBonus > 0f)
                        dmg *= 1f + bossBonus;
                    if (RunEpicBossDamageBonus > 0f)
                        dmg *= 1f + RunEpicBossDamageBonus;
                }
                else
                {
                    if (RunEpicNormalDamageBonus > 0f)
                        dmg *= 1f + RunEpicNormalDamageBonus;
                }

                // Executioner's Edge epic still keys off enemy HP.
                if (RunExecutionEdgeBonus > 0f && target.HpRatio <= 0.3f)
                    dmg *= 1f + RunExecutionEdgeBonus;
            }

            var critChance = RunCritChance;
            var critMultiplier = RunCritMultiplier;
            if (!IsCompanion)
            {
                critChance += WeaponCatalog.MasteryCritChance(GameSessionContext.SelectedClass);
                critChance += EquipmentCatalog.CombinedCritChance();
                critMultiplier *= 1f + EquipmentCatalog.CombinedCritDamageAdd();
            }

            if (critChance > 0f && UnityEngine.Random.value < Mathf.Min(1f, critChance))
            {
                dmg *= critMultiplier;
                isCrit = true;
            }

            return Mathf.Max(1, Mathf.RoundToInt(dmg));
        }

        public void OnDamageDealt(int damageDealt)
        {
            if (damageDealt <= 0) return;
            var heal = 0;
            var lifesteal = RunLifesteal;
            if (!IsCompanion)
            {
                lifesteal += WeaponCatalog.MasteryLifesteal(GameSessionContext.SelectedClass);
                lifesteal += EquipmentCatalog.CombinedLifesteal();
            }

            if (lifesteal > 0f)
                heal += Mathf.Max(1, Mathf.RoundToInt(damageDealt * lifesteal));
            if (!IsCompanion && HeroTalentController.LifestealBonus > 0f)
                heal += Mathf.RoundToInt(damageDealt * HeroTalentController.LifestealBonus);
            if (heal <= 0) return;
            var healTarget = IsCompanion && CompanionLeader != null ? CompanionLeader : this;
            healTarget.Heal(heal);
        }

        /// <summary>Credit loot rewards to the real player (companions never bank their own run gold/xp).</summary>
        public PlayerStats LootCreditTarget =>
            IsCompanion && CompanionLeader != null ? CompanionLeader : this;

        public float EffectiveLootRangeMultiplier =>
            RunLootRangeMultiplier * GameSave.LootRangeMultiplier * EquipmentCatalog.CombinedLootRangeMultiplier();

        public void CaptureSnapshot(out SurvivalRunSnapshot snapshot)
        {
            snapshot = new SurvivalRunSnapshot
            {
                HasData = true,
                MaxHp = MaxHp,
                CurrentHp = CurrentHp,
                RunXp = RunXp,
                RunGold = RunGold,
                Level = Level,
                XpToNext = XpToNext,
                PendingLevelUpChoices = PendingLevelUpChoices,
                RunSpeedMultiplier = RunSpeedMultiplier,
                RunDamageMultiplier = RunDamageMultiplier,
                RunAttackSpeedMultiplier = RunAttackSpeedMultiplier,
                RunAttackRangeMultiplier = RunAttackRangeMultiplier,
                RunLootRangeMultiplier = RunLootRangeMultiplier,
                RunCritChance = RunCritChance,
                RunCritMultiplier = RunCritMultiplier,
                RunLifesteal = RunLifesteal,
                RunBossDamageBonus = RunBossDamageBonus,
                RunExecuteBonus = RunExecuteBonus,
                RunGoldFindMultiplier = RunGoldFindMultiplier,
                RunXpMultiplier = RunXpMultiplier,
                RunRegenPerSecond = RunRegenPerSecond,
                RunShieldUnlocked = RunShieldUnlocked,
                RunBerserkBonus = RunBerserkBonus,
                RunDamageTakenReduction = RunDamageTakenReduction,
                RunBlockChance = RunBlockChance,
                RunMultishotChance = RunMultishotChance,
                RunPierceBonus = RunPierceBonus,
                RunStandFirmStacks = RunStandFirmStacks,
                RunStandingFirmStacks = RunStandingFirmStacks,
                RunFireVolley = RunFireVolley,
                RunFireInferno = RunFireInferno,
                RunIceTwin = RunIceTwin,
                RunIceShatter = RunIceShatter,
                RunThunderChain = RunThunderChain,
                RunThunderOverload = RunThunderOverload,
                RunFirePyre = RunFirePyre,
                RunIceHoarfrost = RunIceHoarfrost,
                RunThunderAftershock = RunThunderAftershock,
                RunShadowVolley = RunShadowVolley,
                RunShadowBurst = RunShadowBurst,
                RunShadowPierce = RunShadowPierce,
                RunMageChain = RunMageChain,
                RunMageChainStacks = RunMageChainStacks,
                RunMinionCapBonus = RunMinionCapBonus,
                RunLightningDamageBonus = RunLightningDamageBonus,
                RunFireDamageBonus = RunFireDamageBonus,
                RunColdDamageBonus = RunColdDamageBonus,
                RunSpellEchoStacks = RunSpellEchoStacks,
                SecondWindChargesUsed = _secondWindChargesUsed,
                SecondWindUsed = _secondWindChargesUsed > 0,
                EpicOwnedMask = EpicOwnedMask,
                PendingEpicChoices = PendingEpicChoices,
                EpicPicksTaken = EpicPicksTaken,
                PhoenixHeartUsed = PhoenixHeartUsed,
                RunIronVeil = RunIronVeil,
                IronVeilAbsorb = _ironVeilAbsorb,
                IronVeilCooldown = _ironVeilCooldown,
                RunDamageTakenMultiplier = RunDamageTakenMultiplier,
                RunEpicBossDamageBonus = RunEpicBossDamageBonus,
                RunEpicNormalDamageBonus = RunEpicNormalDamageBonus,
                RunExecutionEdgeBonus = RunExecutionEdgeBonus,
                RunArcaneEcho = RunArcaneEcho,
                RunBloodletting = RunBloodletting,
                RunPhoenixHeart = RunPhoenixHeart,
                InvulnTimer = _invulnTimer
            };
        }

        public void RestoreSnapshot(SurvivalRunSnapshot snapshot)
        {
            if (!snapshot.HasData) return;

            MaxHp = snapshot.MaxHp;
            CurrentHp = snapshot.CurrentHp;
            RunXp = snapshot.RunXp;
            RunGold = snapshot.RunGold;
            Level = Mathf.Min(StatCaps.MaxRunLevel, snapshot.Level);
            XpToNext = Level >= StatCaps.MaxRunLevel
                ? GetXpRequiredForLevel(StatCaps.MaxRunLevel)
                : snapshot.XpToNext > 0 ? snapshot.XpToNext : GetXpRequiredForLevel(Level);
            PendingLevelUpChoices = snapshot.PendingLevelUpChoices;
            RunSpeedMultiplier = snapshot.RunSpeedMultiplier;
            RunDamageMultiplier = snapshot.RunDamageMultiplier;
            RunAttackSpeedMultiplier = snapshot.RunAttackSpeedMultiplier > 0f
                ? snapshot.RunAttackSpeedMultiplier
                : 1f;
            RunAttackRangeMultiplier = snapshot.RunAttackRangeMultiplier > 0f
                ? snapshot.RunAttackRangeMultiplier
                : 1f;
            RunLootRangeMultiplier = snapshot.RunLootRangeMultiplier > 0f
                ? snapshot.RunLootRangeMultiplier
                : 1f;
            RunCritChance = snapshot.RunCritChance;
            RunCritMultiplier = snapshot.RunCritMultiplier > 0f ? snapshot.RunCritMultiplier : 1.5f;
            RunLifesteal = snapshot.RunLifesteal;
            RunBossDamageBonus = snapshot.RunBossDamageBonus;
            RunExecuteBonus = snapshot.RunExecuteBonus;
            RunGoldFindMultiplier = snapshot.RunGoldFindMultiplier > 0f ? snapshot.RunGoldFindMultiplier : 1f;
            RunXpMultiplier = snapshot.RunXpMultiplier > 0f ? snapshot.RunXpMultiplier : 1f;
            RunRegenPerSecond = snapshot.RunRegenPerSecond;
            RunShieldUnlocked = snapshot.RunShieldUnlocked;
            RunBerserkBonus = snapshot.RunBerserkBonus;
            var carriedClass = GameSessionContext.SelectedClass;
            RunDamageTakenReduction = Mathf.Max(
                StatCaps.BaseDamageReduction(carriedClass),
                Mathf.Clamp01(snapshot.RunDamageTakenReduction));
            RunBlockChance = Mathf.Max(
                StatCaps.BaseBlockChance(carriedClass),
                Mathf.Clamp01(snapshot.RunBlockChance));
            RunMultishotChance = Mathf.Clamp(snapshot.RunMultishotChance, 0f, 0.99f);
            RunPierceBonus = Mathf.Clamp(snapshot.RunPierceBonus, 0, 10);
            RunStandFirmStacks = Mathf.Clamp(snapshot.RunStandFirmStacks, 0, 3);
            RunStandingFirmStacks = Mathf.Clamp(snapshot.RunStandingFirmStacks, 0, 3);
            RunFireVolley = snapshot.RunFireVolley;
            RunFireInferno = snapshot.RunFireInferno;
            RunIceTwin = snapshot.RunIceTwin;
            RunIceShatter = snapshot.RunIceShatter;
            RunThunderChain = snapshot.RunThunderChain;
            RunThunderOverload = snapshot.RunThunderOverload;
            RunFirePyre = snapshot.RunFirePyre;
            RunIceHoarfrost = snapshot.RunIceHoarfrost;
            RunThunderAftershock = snapshot.RunThunderAftershock;
            RunShadowVolley = snapshot.RunShadowVolley;
            RunShadowBurst = snapshot.RunShadowBurst;
            RunShadowPierce = snapshot.RunShadowPierce;
            RunMageChain = snapshot.RunMageChain;
            RunMageChainStacks = Mathf.Clamp(snapshot.RunMageChainStacks, 0, 3);
            RunMinionCapBonus = Mathf.Clamp(
                snapshot.RunMinionCapBonus,
                0,
                NecromancerRoster.MaxMinionCap - NecromancerRoster.BaseMaxRegulars);
            NecromancerRoster.SetMinionCapBonus(RunMinionCapBonus);
            RunLightningDamageBonus = Mathf.Clamp(snapshot.RunLightningDamageBonus, 0f, TalentElementCap);
            RunFireDamageBonus = Mathf.Clamp(snapshot.RunFireDamageBonus, 0f, TalentElementCap);
            RunColdDamageBonus = Mathf.Clamp(snapshot.RunColdDamageBonus, 0f, TalentElementCap);
            RunSpellEchoStacks = Mathf.Clamp(snapshot.RunSpellEchoStacks, 0, SpellEchoMaxStacks);
            _secondWindChargesUsed = snapshot.SecondWindChargesUsed > 0
                ? snapshot.SecondWindChargesUsed
                : snapshot.SecondWindUsed ? 1 : 0;
            if (RunShieldUnlocked)
            {
                _shieldReady = true;
                _shieldCooldown = 0f;
            }

            EpicOwnedMask = snapshot.EpicOwnedMask;
            PendingEpicChoices = snapshot.PendingEpicChoices;
            EpicPicksTaken = snapshot.EpicPicksTaken;
            PhoenixHeartUsed = snapshot.PhoenixHeartUsed;
            RunIronVeil = snapshot.RunIronVeil;
            _ironVeilAbsorb = snapshot.IronVeilAbsorb;
            _ironVeilCooldown = snapshot.IronVeilCooldown;
            RunDamageTakenMultiplier = snapshot.RunDamageTakenMultiplier > 0f
                ? snapshot.RunDamageTakenMultiplier
                : 1f;
            RunEpicBossDamageBonus = snapshot.RunEpicBossDamageBonus;
            RunEpicNormalDamageBonus = snapshot.RunEpicNormalDamageBonus;
            RunExecutionEdgeBonus = snapshot.RunExecutionEdgeBonus;
            RunArcaneEcho = snapshot.RunArcaneEcho;
            RunBloodletting = snapshot.RunBloodletting;
            RunPhoenixHeart = snapshot.RunPhoenixHeart;
            _invulnTimer = snapshot.InvulnTimer;

            // Rebuild Phoenix charge from snapshot flags / mask (never leave a silent desync).
            if (!PhoenixHeartUsed
                && (RunPhoenixHeart || HasEpicTalent(EpicTalentId.PhoenixHeart)))
            {
                RunPhoenixHeart = true;
                _phoenixChargesRemaining = 1;
            }
            else
            {
                _phoenixChargesRemaining = 0;
            }

            // Do not mark dead if an unused Phoenix charge can still save this snapshot.
            if (CurrentHp <= 0)
            {
                if (TryTriggerPhoenixHeart())
                    return;
                IsDead = true;
            }
            else
            {
                IsDead = false;
            }
        }
    }
}
