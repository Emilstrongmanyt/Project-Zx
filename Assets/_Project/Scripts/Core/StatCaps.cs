namespace ProjectZx.Core
{
    public static class StatCaps
    {
        public const int BasePermanentMaxHp = 600;
        /// <summary>Extra shop HP ranks unlocked by clearing Ironvault (12 × +15 HP).</summary>
        public const int IronvaultBonusMaxHp = 180;
        /// <summary>Extra permanent damage ranks after Ironvault (+1.00, about 12 shop ranks).</summary>
        public const float IronvaultBonusDamageMultiplier = 1f;
        /// <summary>Extra permanent attack-range ranks after Ironvault (+0.50, 10 shop ranks).</summary>
        public const float IronvaultBonusAttackRangeMultiplier = 0.5f;

        public static int PermanentMaxHp =>
            IronvaultShopBand ? BasePermanentMaxHp + IronvaultBonusMaxHp : BasePermanentMaxHp;

        /// <summary>True once Ironvault is cleared, including players who have already moved on.</summary>
        public static bool IronvaultShopBand =>
            GameSave.DungeonSurvivalCleared || GameSave.CryptSurvivalCleared;

        /// <summary>Base permanent caps (before Inside / Dungeon clear progression).</summary>
        public const float BasePermanentMaxSpeedMultiplier = 1.6f;
        public const float BasePermanentMaxDamageMultiplier = 3f;
        public const float BasePermanentMaxAttackRangeMultiplier = 1.6f;

        public const float InsidePermanentMaxSpeedMultiplier = 2f;
        public const float InsidePermanentMaxDamageMultiplier = 4f;
        public const float InsidePermanentMaxAttackRangeMultiplier = 2f;

        public const float DungeonPermanentMaxSpeedMultiplier = 2.5f;
        public const float DungeonPermanentMaxDamageMultiplier = 5f;
        public const float DungeonPermanentMaxAttackRangeMultiplier = 2.5f;

        public const int MaxRunLevel = 100;
        public const int CryptMaxRound = 50;
        public const int UnlimitedMaxRound = 100;

        /// <summary>
        /// 0 = default, 1 = Inside survival cleared (gateway entered),
        /// 2 = Dungeon survival cleared (Crypt portal entered),
        /// 3 = Crypt survival cleared (victory gate entered).
        /// </summary>
        public static int ProgressionTier
        {
            get
            {
                if (GameSave.CryptSurvivalCleared) return 3;
                if (GameSave.DungeonSurvivalCleared) return 2;
                if (GameSave.InsideSurvivalCleared) return 1;
                return 0;
            }
        }

        public const float CryptPermanentMaxSpeedMultiplier = 2.75f;
        public const float CryptPermanentMaxDamageMultiplier = 5.5f;
        public const float CryptPermanentMaxAttackRangeMultiplier = 2.75f;

        public static float PermanentMaxSpeedMultiplier => ProgressionTier switch
        {
            3 => CryptPermanentMaxSpeedMultiplier,
            2 => DungeonPermanentMaxSpeedMultiplier,
            1 => InsidePermanentMaxSpeedMultiplier,
            _ => BasePermanentMaxSpeedMultiplier
        };

        public static float PermanentMaxDamageMultiplier
        {
            get
            {
                var cap = ProgressionTier switch
                {
                    3 => CryptPermanentMaxDamageMultiplier,
                    2 => DungeonPermanentMaxDamageMultiplier,
                    1 => InsidePermanentMaxDamageMultiplier,
                    _ => BasePermanentMaxDamageMultiplier
                };
                if (IronvaultShopBand)
                    cap += IronvaultBonusDamageMultiplier;
                return cap;
            }
        }

        public static float PermanentMaxAttackRangeMultiplier
        {
            get
            {
                var cap = ProgressionTier switch
                {
                    3 => CryptPermanentMaxAttackRangeMultiplier,
                    2 => DungeonPermanentMaxAttackRangeMultiplier,
                    1 => InsidePermanentMaxAttackRangeMultiplier,
                    _ => BasePermanentMaxAttackRangeMultiplier
                };
                if (IronvaultShopBand)
                    cap += IronvaultBonusAttackRangeMultiplier;
                return cap;
            }
        }

        public static int RunMaxHp => PermanentMaxHp * 2;
        public static float RunMaxSpeedMultiplier => PermanentMaxSpeedMultiplier * 2f;
        public static float RunMaxDamageMultiplier => PermanentMaxDamageMultiplier * 2f;
        public static float RunMaxAttackRangeMultiplier => PermanentMaxAttackRangeMultiplier * 2f;

        /// <summary>
        /// Melee keeps its base reach and only a quarter of shop and level-up range bonuses.
        /// Bowman, Magician, Elementalist, and Necromancer use the full multiplier. Elementalist spends it on spell seek range.
        /// </summary>
        public const float MeleeRangeUpgradeScale = 0.25f;

        public static bool UsesFullRangeUpgrades(PlayerClass playerClass) =>
            playerClass == PlayerClass.Bowman
            || playerClass == PlayerClass.Magician
            || playerClass == PlayerClass.Elementalist
            || playerClass == PlayerClass.Necromancer;

        public static float ScaleAttackRangeMultiplier(PlayerClass playerClass, float multiplier)
        {
            if (UsesFullRangeUpgrades(playerClass))
                return multiplier < 0.1f ? 0.1f : multiplier;
            if (multiplier <= 1f)
                return 1f;
            return 1f + (multiplier - 1f) * MeleeRangeUpgradeScale;
        }

        public static bool IsMelee(PlayerClass playerClass) =>
            playerClass == PlayerClass.Batter
            || playerClass == PlayerClass.Spearman
            || playerClass == PlayerClass.Samurai
            || playerClass == PlayerClass.Paladin;

        /// <summary>
        /// Run HP ceiling versus the shared cap. Melee caps are doubled.
        /// Paladin's old 1.2 ceiling is doubled with them, so it stays the highest.
        /// </summary>
        public static float HpCapMultiplier(PlayerClass playerClass) => playerClass switch
        {
            PlayerClass.Batter => 2f,
            PlayerClass.Spearman => 2f,
            PlayerClass.Samurai => 2f,
            PlayerClass.Paladin => 2.4f,
            _ => 1f
        };

        /// <summary>Level-up Max HP grants. Melee picks are twice as large.</summary>
        public static float HpLevelUpMultiplier(PlayerClass playerClass) =>
            IsMelee(playerClass) ? 2f : 1f;

        /// <summary>Block chance before talents, shop tiers, or equipment.</summary>
        public static float BaseBlockChance(PlayerClass playerClass) => playerClass switch
        {
            PlayerClass.Paladin => 0.15f,
            PlayerClass.Batter => 0.10f,
            PlayerClass.Spearman => 0.10f,
            PlayerClass.Samurai => 0.10f,
            _ => 0f
        };

        /// <summary>Damage reduction before talents, shop tiers, or equipment.</summary>
        public static float BaseDamageReduction(PlayerClass playerClass) => playerClass switch
        {
            PlayerClass.Paladin => 0.15f,
            PlayerClass.Batter => 0.10f,
            PlayerClass.Spearman => 0.10f,
            PlayerClass.Samurai => 0.10f,
            _ => 0f
        };

        /// <summary>Weapon damage before the standard-technique bonus. Each melee class has its own.</summary>
        public static float ClassDamageMultiplier(PlayerClass playerClass) => playerClass switch
        {
            PlayerClass.Batter => 1f,
            PlayerClass.Spearman => 1.15f,
            PlayerClass.Samurai => 0.7f,
            PlayerClass.Paladin => 0.7f,
            _ => 1f
        };

        /// <summary>Base reach before shop and level-up range. Paladin's mace is shorter.</summary>
        public static float ClassReachMultiplier(PlayerClass playerClass) =>
            playerClass == PlayerClass.Paladin ? 0.8f : 1f;
    }
}
