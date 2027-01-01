using System.Collections.Generic;
using UnityEngine;

namespace ProjectZx.Core
{
    /// <summary>
    /// Persistent camp progression. Only gold and permanent upgrades are saved between runs.
    /// Run XP never touches this class.
    /// </summary>
    public static class GameSave
    {
        const string GoldKey = "zx_gold";
        const string HpLevelKey = "zx_up_hp";
        const string DmgLevelKey = "zx_up_dmg";
        const string SpdLevelKey = "zx_up_spd";
        const string RangeLevelKey = "zx_up_range";
        const string InsideUnlockedKey = "zx_inside_unlocked";
        const string EmberwildsDoorEnteredKey = "zx_emberwilds_door_entered";
        const string DungeonUnlockedKey = "zx_dungeon_unlocked";
        const string CryptUnlockedKey = "zx_crypt_unlocked";
        const string WhirlwindKey = "zx_whirlwind";
        const string PiercingShotKey = "zx_piercing_shot";
        const string FrostTipKey = "zx_frost_tip";
        const string ShatteringKey = "zx_shattering";
        const string GoldMagnetKey = "zx_gold_magnet";
        const string ThickHideKey = "zx_thick_hide";
        const string SecondWindKey = "zx_second_wind";
        const string CampfireBlessingKey = "zx_campfire_blessing";
        const string InsideClearedKey = "zx_inside_cleared";
        const string DungeonClearedKey = "zx_dungeon_cleared";
        const string CryptClearedKey = "zx_crypt_cleared";
        const string FlameEnchantKey = "zx_flame_enchant";
        const string UnlimitedUnlockedKey = "zx_unlimited_unlocked";
        const string SpearmanUnlockedKey = "zx_spearman_unlocked";
        const string BowmanUnlockedKey = "zx_bowman_unlocked";
        const string MagicianUnlockedKey = "zx_magician_unlocked";
        const string SamuraiUnlockedKey = "zx_samurai_unlocked";
        const string SelectedClassKey = "zx_selected_class";
        const string ClassRollZyKey = "zx_class_rollzy";
        const string ClassRowZiKey = "zx_class_rowzi";
        const string SelectedHeroKey = "zx_selected_hero";
        const string MovementControlKey = "zx_movement_control";
        const string JoystickPosXKey = "zx_joystick_pos_x";
        const string JoystickPosYKey = "zx_joystick_pos_y";
        const string BgmVolumeKey = "zx_bgm_volume";
        const string SfxVolumeKey = "zx_sfx_volume";
        const string BgmGenreKey = "zx_bgm_genre";
        public const string BgmGenreDnB = "DnB";
        public const string BgmGenreMetal = "Metal";
        const string RowZiUnlockedKey = "zx_rowzi_unlocked";
        const string AttackModeBatterKey = "zx_attack_batter";
        const string AttackModeSpearmanKey = "zx_attack_spearman";
        const string AttackModeBowmanKey = "zx_attack_bowman";
        const string AttackModeMagicianKey = "zx_attack_magician";
        const string AttackModeSamuraiKey = "zx_attack_samurai";
        const string AttackModePaladinKey = "zx_attack_paladin";
        const string AttackModeNecromancerKey = "zx_attack_necromancer";
        const string ZombieKillsKey = "zx_lifetime_zombie_kills";
        const string BossKillsKey = "zx_lifetime_boss_kills";
        const string DeathsKey = "zx_lifetime_deaths";
        const string GoldEarnedKey = "zx_lifetime_gold_earned";
        const string HighestRoundKey = "zx_highest_round";
        const string UnlimitedHighestRoundKey = "zx_unlimited_highest_round";
        const string DungeonHighestRoundKey = "zx_dungeon_highest_round";
        const string CryptHighestRoundKey = "zx_crypt_highest_round";
        const string OwnedEquipmentKey = "zx_owned_equipment";
        const string OwnedEquipmentListKey = "zx_owned_equipment_list";
        const string EquippedRingKey = "zx_equipped_ring";
        const string EquippedNecklaceKey = "zx_equipped_necklace";
        const string EquippedCapeKey = "zx_equipped_cape";
        const string EquippedHelmKey = "zx_equipped_helm";
        const string QuestGwpAcceptedKey = "zx_quest_gwp_accepted";
        const string QuestGwpCompletedKey = "zx_quest_gwp_completed";
        const string QuestWardensPathAcceptedKey = "zx_quest_wardens_path_accepted";
        const string QuestWardensPathBossKey = "zx_quest_wardens_path_boss";
        const string QuestWardensPathCompletedKey = "zx_quest_wardens_path_completed";
        const string QuestLyraAcceptedKey = "zx_quest_lyra_accepted";
        const string QuestLyraBossKey = "zx_quest_lyra_boss";
        const string QuestLyraCompletedKey = "zx_quest_lyra_completed";
        const string QuestBrenAcceptedKey = "zx_quest_bren_accepted";
        const string QuestBrenMilestoneKey = "zx_quest_bren_milestone";
        const string QuestBrenCompletedKey = "zx_quest_bren_completed";
        const string QuestCorvinOmenAcceptedKey = "zx_quest_corvin_omen_accepted";
        const string QuestCorvinOmenMilestoneKey = "zx_quest_corvin_omen_milestone";
        const string QuestCorvinOmenCompletedKey = "zx_quest_corvin_omen_completed";
        const string QuestCorvinShadeAcceptedKey = "zx_quest_corvin_shade_accepted";
        const string QuestCorvinShadeBanishedKey = "zx_quest_corvin_shade_banished";
        const string QuestCorvinShadeCompletedKey = "zx_quest_corvin_shade_completed";
        const string QuestAshCrownAcceptedKey = "zx_quest_ash_crown_accepted";
        const string QuestAshCrownBanishedKey = "zx_quest_ash_crown_banished";
        const string QuestAshCrownCompletedKey = "zx_quest_ash_crown_completed";
        const string AltairUnlockedKey = "zx_weapon_altair_unlocked";
        const string QuestKaelAcceptedKey = "zx_quest_kael_accepted";
        const string QuestKaelMilestoneKey = "zx_quest_kael_milestone";
        const string QuestKaelCompletedKey = "zx_quest_kael_completed";
        const string QuestKaelFlankAcceptedKey = "zx_quest_kael_flank_accepted";
        const string QuestKaelFlankMilestoneKey = "zx_quest_kael_flank_milestone";
        const string QuestKaelFlankCompletedKey = "zx_quest_kael_flank_completed";
        const string QuestEmberTitheAcceptedKey = "zx_quest_ember_tithe_accepted";
        const string QuestEmberTitheCompletedKey = "zx_quest_ember_tithe_completed";
        const string ElementalistUnlockedKey = "zx_elementalist_unlocked";
        const string QuestMiraStockAcceptedKey = "zx_quest_mira_stock_accepted";
        const string QuestMiraStockMilestoneKey = "zx_quest_mira_stock_milestone";
        const string QuestMiraStockCompletedKey = "zx_quest_mira_stock_completed";
        const string QuestNessaAcceptedKey = "zx_quest_nessa_accepted";
        const string QuestNessaMilestoneKey = "zx_quest_nessa_milestone";
        const string QuestNessaCompletedKey = "zx_quest_nessa_completed";
        const string QuestGarrickAcceptedKey = "zx_quest_garrick_accepted";
        const string QuestGarrickMilestoneKey = "zx_quest_garrick_milestone";
        const string QuestGarrickCompletedKey = "zx_quest_garrick_completed";
        const string QuestToveAcceptedKey = "zx_quest_tove_accepted";
        const string QuestToveMilestoneKey = "zx_quest_tove_milestone";
        const string QuestToveCompletedKey = "zx_quest_tove_completed";
        const string QuestCrowAcceptedKey = "zx_quest_crow_accepted";
        const string QuestCrowRescuedKey = "zx_quest_crow_rescued";
        const string QuestCrowCompletedKey = "zx_quest_crow_completed";
        const string TwinLightningPendantKey = "zx_item_twin_lightning_pendant";
        const string DungeonKnightReturnedKey = "zx_dungeon_knight_returned";
        const string QuestKnightAcceptedKey = "zx_quest_knight_accepted";
        const string QuestKnightCompletedKey = "zx_quest_knight_completed";
        const string KnightsGreatswordKey = "zx_item_knights_greatsword";
        const string WeaponProgressMigratedKey = "zx_weapon_progress_migrated_v1";
        const string RollZySkinKey = "zx_rollzy_skin";
        const string OnboardingDoneKey = "zx_onboarding_done";
        const string LargeDamageNumbersKey = "zx_large_damage_numbers";
        const string DoubleSurvivalSpeedKey = "zx_survival_double_speed";
        const string SettingsOpenedKey = "zx_settings_opened";
        const string CharacterCreatedKey = "zx_character_created";
        const string CharacterAppearanceKey = "zx_character_appearance";
        const string CharacterGenderKey = "zx_character_gender";
        public const string CharacterGenderMale = "Male";
        public const string CharacterGenderFemale = "Female";
        const string CharacterMigratedKey = "zx_character_migrated_v1";
        const string HeroTalentPointsKey = "zx_hero_talent_points";
        const string ChosenHeroTalentKey = "zx_hero_talent";
        const string ChosenHeroTalentTier2Key = "zx_hero_talent_tier2";
        const string ChosenHeroTalentTier3Key = "zx_hero_talent_tier3";
        const string ChosenHeroTalentTier4Key = "zx_hero_talent_tier4";
        const string StageOneTalentGrantedKey = "zx_stage_one_talent_granted";
        const string StageTwoTalentGrantedKey = "zx_stage_two_talent_granted";
        const string StageThreeTalentGrantedKey = "zx_stage_three_talent_granted";
        const string StageFourTalentGrantedKey = "zx_stage_four_talent_granted";
        const string StormBurstKey = "zx_storm_burst";
        const string HeroTalentResetsKey = "zx_hero_talent_resets";
        const string CinderfenUnlockedKey = "zx_cinderfen_unlocked";
        const string CinderfenClearedKey = "zx_cinderfen_cleared";
        const string CinderfenHighestRoundKey = "zx_cinderfen_best";
        const string HollowChoirUnlockedKey = "zx_choir_unlocked";
        const string HollowChoirClearedKey = "zx_choir_cleared";
        const string HollowChoirHighestRoundKey = "zx_choir_best";
        const string AshstairBestLevelKey = "zx_ashstair_best_level";
        const string AshstairClearsKey = "zx_ashstair_clears";
        const string AshJewelKey = "zx_ash_jewels";
        const string AshJewelSocketsKey = "zx_ash_jewel_sockets";
        const string GamepadEnabledKey = "zx_gamepad_enabled";
        const string PrestigeCountKey = "zx_prestige_count";
        const string PrestigeKillBaselineKey = "zx_prestige_kill_baseline";
        const string PrestigeAnnounceKey = "zx_prestige_announce";

        /// <summary>Gold banked from the most recent survival exit (death, retreat, or portal).</summary>
        public static int LastRunGoldBanked { get; set; }

        /// <summary>Round reached on the most recent survival exit (for camp toast / recap).</summary>
        public static int LastRunRound { get; set; }

        /// <summary>Kills during the most recent survival run.</summary>
        public static int LastRunKills { get; set; }

        /// <summary>True if the last survival exit was a death (vs retreat / clear).</summary>
        public static bool LastRunWasDeath { get; set; }

        /// <summary>Camp toast text for a non-round run. In memory only; null or empty keeps the survival toast.</summary>
        public static string LastRunMapLabel { get; set; }

        public static bool OnboardingCompleted
        {
            get => PlayerPrefs.GetInt(OnboardingDoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(OnboardingDoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// True after the player finished (or was migrated through) the HeroEditor creator.
        /// RollZy-only cosmetics; RowZi stays sheet-based.
        /// </summary>
        public static bool CharacterCreated
        {
            get => PlayerPrefs.GetInt(CharacterCreatedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CharacterCreatedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>JsonUtility dump of HeroEditor CharacterAppearance for RollZy.</summary>
        public static string CharacterAppearanceJson
        {
            get => PlayerPrefs.GetString(CharacterAppearanceKey, string.Empty);
            set
            {
                PlayerPrefs.SetString(CharacterAppearanceKey, value ?? string.Empty);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Creator gender preset for RollZy (Male default). Cosmetics only — same Human body.</summary>
        public static string CharacterGender
        {
            get
            {
                var raw = PlayerPrefs.GetString(CharacterGenderKey, CharacterGenderMale);
                if (string.Equals(raw, CharacterGenderFemale, System.StringComparison.OrdinalIgnoreCase))
                    return CharacterGenderFemale;
                return CharacterGenderMale;
            }
            set
            {
                var next = string.Equals(value, CharacterGenderFemale, System.StringComparison.OrdinalIgnoreCase)
                    ? CharacterGenderFemale
                    : CharacterGenderMale;
                PlayerPrefs.SetString(CharacterGenderKey, next);
                PlayerPrefs.Save();
            }
        }

        public static bool IsFemaleCharacter =>
            string.Equals(CharacterGender, CharacterGenderFemale, System.StringComparison.OrdinalIgnoreCase);

        /// <summary>Default HeroEditor look for a gender preset (same Human body; face/hair differ).</summary>
        public static string CreateAppearanceJsonForGender(string gender)
        {
            return string.Equals(gender, CharacterGenderFemale, System.StringComparison.OrdinalIgnoreCase)
                ? CreateFemaleAppearanceJson()
                : CreateDefaultAppearanceJson();
        }

        public static string CreateFemaleAppearanceJson()
        {
            return "{\"Hair\":\"Common.Basic.Hair.LongHair\",\"Beard\":null,\"Ears\":\"Common.Basic.Ears.HumanEars\",\"Eyebrows\":\"Common.Basic.Eyebrows.Eyebrows1\",\"Eyes\":\"Common.Basic.Eyes.Female\",\"Mouth\":\"Common.Basic.Mouth.Normal\",\"Head\":\"Common.Basic.Head.Human\",\"HairColor\":{\"r\":90,\"g\":55,\"b\":30,\"a\":255},\"BeardColor\":{\"r\":90,\"g\":55,\"b\":30,\"a\":255},\"EyesColor\":{\"r\":0,\"g\":200,\"b\":255,\"a\":255},\"BodyColor\":{\"r\":255,\"g\":210,\"b\":170,\"a\":255}}";
        }

        /// <summary>
        /// Veterans with existing progress skip the creator and get a default appearance.
        /// Brand-new installs keep CharacterCreated false until the maker completes.
        /// </summary>
        public static void EnsureCharacterAppearanceMigrated()
        {
            if (PlayerPrefs.GetInt(CharacterMigratedKey, 0) == 1) return;

            PlayerPrefs.SetInt(CharacterMigratedKey, 1);

            if (CharacterCreated)
            {
                PlayerPrefs.Save();
                return;
            }

            var isVeteran = OnboardingCompleted
                            || Gold > 0
                            || LifetimeZombieKills > 0
                            || HighestRoundReached > 0
                            || UnlimitedHighestRoundReached > 0
                            || DungeonHighestRoundReached > 0
                            || CryptHighestRoundReached > 0
                            || PlayerPrefs.GetInt(OwnedEquipmentKey, 0) != 0;

            if (isVeteran)
            {
                if (string.IsNullOrEmpty(CharacterAppearanceJson))
                    CharacterAppearanceJson = CreateDefaultAppearanceJson();
                CharacterCreated = true;
            }

            PlayerPrefs.Save();
        }

        public static string CreateDefaultAppearanceJson()
        {
            // Male preset — HeroEditor defaults (BuzzCut + Male eyes + warm body).
            return "{\"Hair\":\"Common.Basic.Hair.BuzzCut\",\"Beard\":null,\"Ears\":\"Common.Basic.Ears.HumanEars\",\"Eyebrows\":\"Common.Basic.Eyebrows.Eyebrows1\",\"Eyes\":\"Common.Basic.Eyes.Male\",\"Mouth\":\"Common.Basic.Mouth.Normal\",\"Head\":\"Common.Basic.Head.Human\",\"HairColor\":{\"r\":150,\"g\":50,\"b\":0,\"a\":255},\"BeardColor\":{\"r\":150,\"g\":50,\"b\":0,\"a\":255},\"EyesColor\":{\"r\":0,\"g\":200,\"b\":255,\"a\":255},\"BodyColor\":{\"r\":255,\"g\":200,\"b\":120,\"a\":255}}";
        }

        /// <summary>
        /// Fixed HeroEditor look for RowZi — same Human rig as RollZy, clearly different hair/face/colors
        /// so she is never the pink robot sheet and never a clone of the player's saved appearance.
        /// </summary>
        public static string CreateRowZiAppearanceJson()
        {
            return "{\"Hair\":\"Common.Basic.Hair.LongHair\",\"Beard\":null,\"Ears\":\"Common.Basic.Ears.HumanEars\",\"Eyebrows\":\"Common.Basic.Eyebrows.Eyebrows1\",\"Eyes\":\"Common.Basic.Eyes.Female\",\"Mouth\":\"Common.Basic.Mouth.Smirk\",\"Head\":\"Common.Basic.Head.Human\",\"HairColor\":{\"r\":45,\"g\":35,\"b\":90,\"a\":255},\"BeardColor\":{\"r\":45,\"g\":35,\"b\":90,\"a\":255},\"EyesColor\":{\"r\":90,\"g\":210,\"b\":140,\"a\":255},\"BodyColor\":{\"r\":255,\"g\":215,\"b\":175,\"a\":255}}";
        }

        /// <summary>Survival runs play at double speed when this is on. Camp stays at normal speed.</summary>
        public static bool DoubleSurvivalSpeed
        {
            get => PlayerPrefs.GetInt(DoubleSurvivalSpeedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(DoubleSurvivalSpeedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static float SurvivalTimeScale => DoubleSurvivalSpeed ? 2f : 1f;

        public static void ApplySurvivalTimeScale() => Time.timeScale = SurvivalTimeScale;

        public static void ResetTimeScale() => Time.timeScale = 1f;

        /// <summary>Accessibility: larger combat damage floaters.</summary>
        public static bool LargeDamageNumbers
        {
            get => PlayerPrefs.GetInt(LargeDamageNumbersKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(LargeDamageNumbersKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>True after the player has opened Settings at least once (hides joystick tip).</summary>
        public static bool HasOpenedSettings
        {
            get => PlayerPrefs.GetInt(SettingsOpenedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(SettingsOpenedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static void RecordLastRunSummary(int goldBanked, int round, int kills, bool died, string mapLabel = null)
        {
            LastRunGoldBanked = Mathf.Max(0, goldBanked);
            LastRunRound = Mathf.Max(0, round);
            LastRunKills = Mathf.Max(0, kills);
            LastRunWasDeath = died;
            // Null clears so a survival exit cannot keep a previous stair toast.
            LastRunMapLabel = mapLabel;
        }

        static string WeaponKillsKey(PlayerClass c) => $"zx_weapon_kills_{(int)c}";
        static string WeaponDungeonKey(PlayerClass c) => $"zx_weapon_dungeon_{(int)c}";
        static string WeaponUnlimitedKey(PlayerClass c) => $"zx_weapon_unlimited_{(int)c}";
        static string WeaponEquippedKey(PlayerClass c) => $"zx_weapon_equipped_{(int)c}";

        /// <summary>
        /// One-time: copy legacy global Dungeon/Unlimited bests onto every class so existing
        /// players keep their weapon tiers. Gold (now kill-based) is seeded if they had R50+.
        /// New progress is always recorded only for the class that earned it.
        /// </summary>
        public static void EnsureWeaponProgressMigrated()
        {
            if (PlayerPrefs.GetInt(WeaponProgressMigratedKey, 0) == 1) return;

            var globalDungeon = DungeonHighestRoundReached;
            var globalUnlimited = UnlimitedHighestRoundReached;
            var seedGoldKills = globalUnlimited >= 50 ? WeaponCatalog.GoldUnlockKills : 0;

            foreach (PlayerClass c in System.Enum.GetValues(typeof(PlayerClass)))
            {
                if (!PlayerPrefs.HasKey(WeaponDungeonKey(c)))
                    PlayerPrefs.SetInt(WeaponDungeonKey(c), globalDungeon);
                if (!PlayerPrefs.HasKey(WeaponUnlimitedKey(c)))
                    PlayerPrefs.SetInt(WeaponUnlimitedKey(c), globalUnlimited);
                if (!PlayerPrefs.HasKey(WeaponKillsKey(c)))
                    PlayerPrefs.SetInt(WeaponKillsKey(c), seedGoldKills);
            }

            PlayerPrefs.SetInt(WeaponProgressMigratedKey, 1);
            PlayerPrefs.Save();
        }

        public static int GetWeaponKillCount(PlayerClass playerClass)
        {
            EnsureWeaponProgressMigrated();
            return Mathf.Max(0, PlayerPrefs.GetInt(WeaponKillsKey(playerClass), 0));
        }

        /// <summary>Returns previous kill count before the increment (for unlock banners).</summary>
        public static int AddWeaponKill(PlayerClass playerClass)
        {
            EnsureWeaponProgressMigrated();
            var prev = GetWeaponKillCount(playerClass);
            PlayerPrefs.SetInt(WeaponKillsKey(playerClass), prev + 1);
            PlayerPrefs.Save();
            return prev;
        }

        public static int GetWeaponDungeonBest(PlayerClass playerClass)
        {
            EnsureWeaponProgressMigrated();
            return Mathf.Max(0, PlayerPrefs.GetInt(WeaponDungeonKey(playerClass), 0));
        }

        public static bool RecordWeaponDungeonRound(PlayerClass playerClass, int round)
        {
            EnsureWeaponProgressMigrated();
            if (round <= GetWeaponDungeonBest(playerClass)) return false;
            PlayerPrefs.SetInt(WeaponDungeonKey(playerClass), round);
            PlayerPrefs.Save();
            return true;
        }

        public static int GetWeaponUnlimitedBest(PlayerClass playerClass)
        {
            EnsureWeaponProgressMigrated();
            return Mathf.Max(0, PlayerPrefs.GetInt(WeaponUnlimitedKey(playerClass), 0));
        }

        public static bool RecordWeaponUnlimitedRound(PlayerClass playerClass, int round)
        {
            EnsureWeaponProgressMigrated();
            if (round <= GetWeaponUnlimitedBest(playerClass)) return false;
            PlayerPrefs.SetInt(WeaponUnlimitedKey(playerClass), round);
            PlayerPrefs.Save();
            return true;
        }

        public static int Gold
        {
            get => PlayerPrefs.GetInt(GoldKey, 0);
            set
            {
                PlayerPrefs.SetInt(GoldKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int HpUpgradeLevel
        {
            get => PlayerPrefs.GetInt(HpLevelKey, 0);
            set { PlayerPrefs.SetInt(HpLevelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int DamageUpgradeLevel
        {
            get => PlayerPrefs.GetInt(DmgLevelKey, 0);
            set { PlayerPrefs.SetInt(DmgLevelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int SpeedUpgradeLevel
        {
            get => PlayerPrefs.GetInt(SpdLevelKey, 0);
            set { PlayerPrefs.SetInt(SpdLevelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int RangeUpgradeLevel
        {
            get => PlayerPrefs.GetInt(RangeLevelKey, 0);
            set { PlayerPrefs.SetInt(RangeLevelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static bool InsideMapUnlocked
        {
            get => PlayerPrefs.GetInt(InsideUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(InsideUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// Player talked to RowZi and entered the Emberwilds R20 door.
        /// Later Emberwilds runs continue through round 18 for side quests.
        /// </summary>
        public static bool EmberwildsDoorEntered
        {
            get => PlayerPrefs.GetInt(EmberwildsDoorEnteredKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(EmberwildsDoorEnteredKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static int HeroTalentPoints
        {
            get => PlayerPrefs.GetInt(HeroTalentPointsKey, 0);
            set
            {
                PlayerPrefs.SetInt(HeroTalentPointsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static HeroTalentId ChosenHeroTalent
        {
            get => (HeroTalentId)PlayerPrefs.GetInt(ChosenHeroTalentKey, (int)HeroTalentId.None);
            set
            {
                PlayerPrefs.SetInt(ChosenHeroTalentKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool StageOneTalentGranted
        {
            get => PlayerPrefs.GetInt(StageOneTalentGrantedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(StageOneTalentGrantedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static HeroTalentId ChosenHeroTalentTier2
        {
            get => (HeroTalentId)PlayerPrefs.GetInt(ChosenHeroTalentTier2Key, (int)HeroTalentId.None);
            set
            {
                PlayerPrefs.SetInt(ChosenHeroTalentTier2Key, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool StageTwoTalentGranted
        {
            get => PlayerPrefs.GetInt(StageTwoTalentGrantedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(StageTwoTalentGrantedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static HeroTalentId ChosenHeroTalentTier3
        {
            get => (HeroTalentId)PlayerPrefs.GetInt(ChosenHeroTalentTier3Key, (int)HeroTalentId.None);
            set
            {
                PlayerPrefs.SetInt(ChosenHeroTalentTier3Key, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool StageThreeTalentGranted
        {
            get => PlayerPrefs.GetInt(StageThreeTalentGrantedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(StageThreeTalentGrantedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static HeroTalentId ChosenHeroTalentTier4
        {
            get => (HeroTalentId)PlayerPrefs.GetInt(ChosenHeroTalentTier4Key, (int)HeroTalentId.None);
            set
            {
                PlayerPrefs.SetInt(ChosenHeroTalentTier4Key, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool StageFourTalentGranted
        {
            get => PlayerPrefs.GetInt(StageFourTalentGrantedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(StageFourTalentGrantedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool HasUnspentHeroTalent =>
            HeroTalentPoints > 0
            && (ChosenHeroTalent == HeroTalentId.None
                || (StageTwoTalentGranted && ChosenHeroTalentTier2 == HeroTalentId.None)
                || (StageThreeTalentGranted
                    && ChosenHeroTalent != HeroTalentId.None
                    && ChosenHeroTalentTier2 != HeroTalentId.None
                    && ChosenHeroTalentTier3 == HeroTalentId.None)
                || (StageFourTalentGranted
                    && ChosenHeroTalent != HeroTalentId.None
                    && ChosenHeroTalentTier2 != HeroTalentId.None
                    && ChosenHeroTalentTier3 != HeroTalentId.None
                    && ChosenHeroTalentTier4 == HeroTalentId.None));

        /// <summary>
        /// Emberwilds stage 1 pays one talent point instead of a companion.
        /// Older saves that already opened the halls receive it once.
        /// </summary>
        public static bool TryGrantStageOneHeroTalent()
        {
            if (!InsideMapUnlocked || StageOneTalentGranted) return false;
            StageOneTalentGranted = true;
            if (ChosenHeroTalent != HeroTalentId.None) return false;
            HeroTalentPoints = Mathf.Max(1, HeroTalentPoints);
            return true;
        }

        /// <summary>
        /// Clearing Warded Halls pays the tier 2 point. Saves that already cleared it
        /// receive the point the next time camp loads.
        /// </summary>
        public static bool TryGrantStageTwoHeroTalent()
        {
            if (!InsideSurvivalCleared || StageTwoTalentGranted) return false;
            StageTwoTalentGranted = true;
            HeroTalentPoints += 1;
            return true;
        }

        /// <summary>
        /// Clearing Ironvault pays the tier 3 point. Saves that already cleared it
        /// receive the point the next time camp loads.
        /// </summary>
        public static bool TryGrantStageThreeHeroTalent()
        {
            if (!DungeonSurvivalCleared || StageThreeTalentGranted) return false;
            StageThreeTalentGranted = true;
            HeroTalentPoints += 1;
            return true;
        }

        /// <summary>
        /// Clearing the Silent Ossuary pays the tier 4 point, the same moment the Endless Front opens.
        /// Saves that already cleared it receive the point the next time camp loads.
        /// </summary>
        public static bool TryGrantStageFourHeroTalent()
        {
            if (!CryptSurvivalCleared || StageFourTalentGranted) return false;
            StageFourTalentGranted = true;
            HeroTalentPoints += 1;
            return true;
        }

        public static bool TryChooseHeroTalent(HeroTalentId id)
        {
            if (HeroTalentPoints <= 0) return false;

            if (HeroTalentCatalog.IsTierOne(id))
            {
                if (ChosenHeroTalent != HeroTalentId.None) return false;
                ChosenHeroTalent = id;
                HeroTalentPoints = Mathf.Max(0, HeroTalentPoints - 1);
                return true;
            }

            if (HeroTalentCatalog.IsTierTwo(id))
            {
                if (!StageTwoTalentGranted) return false;
                if (ChosenHeroTalent == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier2 != HeroTalentId.None) return false;
                ChosenHeroTalentTier2 = id;
                HeroTalentPoints = Mathf.Max(0, HeroTalentPoints - 1);
                return true;
            }

            if (HeroTalentCatalog.IsTierThree(id))
            {
                if (!StageThreeTalentGranted) return false;
                if (ChosenHeroTalent == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier2 == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier3 != HeroTalentId.None) return false;
                ChosenHeroTalentTier3 = id;
                HeroTalentPoints = Mathf.Max(0, HeroTalentPoints - 1);
                return true;
            }

            if (HeroTalentCatalog.IsTierFour(id))
            {
                if (!StageFourTalentGranted) return false;
                if (ChosenHeroTalent == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier2 == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier3 == HeroTalentId.None) return false;
                if (ChosenHeroTalentTier4 != HeroTalentId.None) return false;
                ChosenHeroTalentTier4 = id;
                HeroTalentPoints = Mathf.Max(0, HeroTalentPoints - 1);
                return true;
            }

            return false;
        }

        public static int HeroTalentResetCount
        {
            get => PlayerPrefs.GetInt(HeroTalentResetsKey, 0);
            set
            {
                PlayerPrefs.SetInt(HeroTalentResetsKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public const int HeroTalentResetBaseCost = 5000;
        public const int HeroTalentResetCostCap = 200000;

        /// <summary>5000, then double each refund, never above 200,000.</summary>
        public static int HeroTalentResetCost
        {
            get
            {
                var cost = (long)HeroTalentResetBaseCost;
                var resets = HeroTalentResetCount;
                for (var i = 0; i < resets && cost < HeroTalentResetCostCap; i++)
                    cost *= 2L;
                if (cost > HeroTalentResetCostCap)
                    cost = HeroTalentResetCostCap;
                return (int)cost;
            }
        }

        public static bool TryRefundHeroTalent()
        {
            var points = 0;
            if (ChosenHeroTalent != HeroTalentId.None) points++;
            if (ChosenHeroTalentTier2 != HeroTalentId.None) points++;
            if (ChosenHeroTalentTier3 != HeroTalentId.None) points++;
            if (ChosenHeroTalentTier4 != HeroTalentId.None) points++;
            if (points == 0) return false;
            var cost = HeroTalentResetCost;
            if (!TrySpendGold(cost)) return false;
            ChosenHeroTalent = HeroTalentId.None;
            ChosenHeroTalentTier2 = HeroTalentId.None;
            ChosenHeroTalentTier3 = HeroTalentId.None;
            ChosenHeroTalentTier4 = HeroTalentId.None;
            HeroTalentPoints += points;
            HeroTalentResetCount++;
            return true;
        }

        /// <summary>
        /// Older builds unlocked the halls on the R20 kill, before the door was entered.
        /// Only skip the R20 hold for saves that already reached a later map.
        /// </summary>
        public static void MigrateEmberwildsDoorEntered()
        {
            if (PlayerPrefs.HasKey(EmberwildsDoorEnteredKey)) return;
            if (DungeonMapUnlocked || InsideSurvivalCleared || CryptMapUnlocked)
                EmberwildsDoorEntered = true;
        }

        public static bool DungeonMapUnlocked
        {
            get => PlayerPrefs.GetInt(DungeonUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(DungeonUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CryptMapUnlocked
        {
            get => PlayerPrefs.GetInt(CryptUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CryptUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool WhirlwindUnlocked
        {
            get => PlayerPrefs.GetInt(WhirlwindKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(WhirlwindKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool SpearmanUnlocked
        {
            get => PlayerPrefs.GetInt(SpearmanUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(SpearmanUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool BowmanUnlocked
        {
            get => PlayerPrefs.GetInt(BowmanUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(BowmanUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool MagicianUnlocked
        {
            get => PlayerPrefs.GetInt(MagicianUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(MagicianUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool SamuraiUnlocked
        {
            get => PlayerPrefs.GetInt(SamuraiUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(SamuraiUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool PiercingShotUnlocked
        {
            get => PlayerPrefs.GetInt(PiercingShotKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(PiercingShotKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool StormBurstUnlocked
        {
            get => PlayerPrefs.GetInt(StormBurstKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(StormBurstKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool FrostTipUnlocked
        {
            get => PlayerPrefs.GetInt(FrostTipKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(FrostTipKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>One-time shop upgrade: +40% damage to chilled (slowed) enemies. Requires an Ironvault clear.</summary>
        public static bool ShatteringUnlocked
        {
            get => PlayerPrefs.GetInt(ShatteringKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(ShatteringKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool GoldMagnetUnlocked
        {
            get => PlayerPrefs.GetInt(GoldMagnetKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(GoldMagnetKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>0 = none, 1 = −15%, 2 = −30%, 3 = −45%. Migrates old bool save (0/1).</summary>
        public static int ThickHideLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(ThickHideKey, 0), 0, 3);
            set
            {
                PlayerPrefs.SetInt(ThickHideKey, Mathf.Clamp(value, 0, 3));
                PlayerPrefs.Save();
            }
        }

        public static bool ThickHideUnlocked => ThickHideLevel >= 1;

        /// <summary>0 = none, 1 = one charge/run, 2 = two charges/run.</summary>
        public static int SecondWindLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(SecondWindKey, 0), 0, 2);
            set
            {
                PlayerPrefs.SetInt(SecondWindKey, Mathf.Clamp(value, 0, 2));
                PlayerPrefs.Save();
            }
        }

        public static bool SecondWindUnlocked => SecondWindLevel >= 1;

        public static int SecondWindMaxCharges =>
            SecondWindLevel >= 2 ? 2 : SecondWindLevel >= 1 ? 1 : 0;

        /// <summary>Damage taken multiplier after Thick Hide (1, 0.85, 0.70, 0.55).</summary>
        public static float ThickHideDamageTakenMultiplier =>
            ThickHideLevel <= 0 ? 1f : Mathf.Max(0.1f, 1f - 0.15f * ThickHideLevel);

        public static bool InsideSurvivalCleared
        {
            get => PlayerPrefs.GetInt(InsideClearedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(InsideClearedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool DungeonSurvivalCleared
        {
            get => PlayerPrefs.GetInt(DungeonClearedKey, 0) == 1;
            set
            {
                var wasCleared = PlayerPrefs.GetInt(DungeonClearedKey, 0) == 1;
                PlayerPrefs.SetInt(DungeonClearedKey, value ? 1 : 0);
                // First clear auto-selects the upgraded RollZy skin (player can change in Settings).
                if (value && !wasCleared)
                    PlayerPrefs.SetInt(RollZySkinKey, 1);
                PlayerPrefs.Save();
            }
        }

        /// <summary>True when the Dungeon-clear RollZy_two skin is available.</summary>
        public static bool RollZyUpgradedSkinUnlocked => DungeonSurvivalCleared;

        /// <summary>
        /// When true, RollZy uses the upgraded sheet. Only valid after Dungeon clear;
        /// defaults to upgraded on first unlock.
        /// </summary>
        public static bool UseUpgradedRollZySkin
        {
            get
            {
                if (!RollZyUpgradedSkinUnlocked) return false;
                if (!PlayerPrefs.HasKey(RollZySkinKey)) return true;
                return PlayerPrefs.GetInt(RollZySkinKey, 1) == 1;
            }
            set
            {
                if (value && !RollZyUpgradedSkinUnlocked) return;
                PlayerPrefs.SetInt(RollZySkinKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CryptSurvivalCleared
        {
            get => PlayerPrefs.GetInt(CryptClearedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CryptClearedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool FlameEnchantUnlocked
        {
            get => PlayerPrefs.GetInt(FlameEnchantKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(FlameEnchantKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool UnlimitedMapUnlocked
        {
            get => PlayerPrefs.GetInt(UnlimitedUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(UnlimitedUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CinderfenMapUnlocked
        {
            get => PlayerPrefs.GetInt(CinderfenUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CinderfenUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CinderfenSurvivalCleared
        {
            get => PlayerPrefs.GetInt(CinderfenClearedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CinderfenClearedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool HollowChoirMapUnlocked
        {
            get => PlayerPrefs.GetInt(HollowChoirUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(HollowChoirUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool HollowChoirSurvivalCleared
        {
            get => PlayerPrefs.GetInt(HollowChoirClearedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(HollowChoirClearedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool CampfireBlessingUnlocked
        {
            get => PlayerPrefs.GetInt(CampfireBlessingKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(CampfireBlessingKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Permanent pickup radius bonus from Gold Magnet.</summary>
        public static float LootRangeMultiplier => GoldMagnetUnlocked ? 1.25f : 1f;

        /// <summary>Permanent gold pickup bonus from Gold Magnet + equipped ring/necklace.</summary>
        public static float GoldFindMultiplier =>
            (GoldMagnetUnlocked ? 1.25f : 1f) * EquipmentCatalog.CombinedGoldFindMultiplier();

        public static EquipmentId EquippedRing
        {
            get => SanitizeEquipped((EquipmentId)PlayerPrefs.GetInt(EquippedRingKey, 0), EquipmentSlot.Ring);
            set
            {
                var id = SanitizeEquipped(value, EquipmentSlot.Ring);
                PlayerPrefs.SetInt(EquippedRingKey, (int)id);
                PlayerPrefs.Save();
            }
        }

        public static EquipmentId EquippedNecklace
        {
            get => SanitizeEquipped((EquipmentId)PlayerPrefs.GetInt(EquippedNecklaceKey, 0), EquipmentSlot.Necklace);
            set
            {
                var id = SanitizeEquipped(value, EquipmentSlot.Necklace);
                PlayerPrefs.SetInt(EquippedNecklaceKey, (int)id);
                PlayerPrefs.Save();
            }
        }

        public static EquipmentId EquippedCape
        {
            get => SanitizeEquipped((EquipmentId)PlayerPrefs.GetInt(EquippedCapeKey, 0), EquipmentSlot.Cape);
            set
            {
                var id = SanitizeEquipped(value, EquipmentSlot.Cape);
                PlayerPrefs.SetInt(EquippedCapeKey, (int)id);
                PlayerPrefs.Save();
            }
        }

        public static EquipmentId EquippedHelm
        {
            get => SanitizeEquipped((EquipmentId)PlayerPrefs.GetInt(EquippedHelmKey, 0), EquipmentSlot.Helm);
            set
            {
                var id = SanitizeEquipped(value, EquipmentSlot.Helm);
                PlayerPrefs.SetInt(EquippedHelmKey, (int)id);
                PlayerPrefs.Save();
            }
        }

        static HashSet<int> _ownedEquipment;
        static bool _ownedEquipmentReady;

        static void EnsureOwnedEquipment()
        {
            if (_ownedEquipmentReady) return;
            _ownedEquipment = new HashSet<int>();
            var list = PlayerPrefs.GetString(OwnedEquipmentListKey, string.Empty);
            if (!string.IsNullOrEmpty(list))
            {
                var parts = list.Split(',');
                for (var i = 0; i < parts.Length; i++)
                {
                    if (int.TryParse(parts[i], out var parsed) && parsed > 0)
                        _ownedEquipment.Add(parsed);
                }
            }

            // The old save is a 32-bit mask. Bits above 30 alias, so only 1–30 are migrated.
            var mask = PlayerPrefs.GetInt(OwnedEquipmentKey, 0);
            var migrated = false;
            for (var bit = 1; bit <= 30; bit++)
            {
                if ((mask & (1 << bit)) == 0) continue;
                if (_ownedEquipment.Add(bit))
                    migrated = true;
            }

            _ownedEquipmentReady = true;
            if (migrated || (mask != 0 && string.IsNullOrEmpty(list)))
                SaveOwnedEquipment();
        }

        static void SaveOwnedEquipment()
        {
            if (_ownedEquipment == null) return;
            var ids = new List<int>(_ownedEquipment);
            ids.Sort();
            var text = ids.Count == 0 ? string.Empty : string.Join(",", ids);
            PlayerPrefs.SetString(OwnedEquipmentListKey, text);
            PlayerPrefs.Save();
        }

        public static bool OwnsEquipment(EquipmentId id)
        {
            if (id == EquipmentId.None || !EquipmentCatalog.IsValid(id)) return false;
            EnsureOwnedEquipment();
            return _ownedEquipment.Contains((int)id);
        }

        public static bool UnlockEquipment(EquipmentId id)
        {
            if (id == EquipmentId.None || !EquipmentCatalog.IsValid(id)) return false;
            EnsureOwnedEquipment();
            if (!_ownedEquipment.Add((int)id)) return false;
            SaveOwnedEquipment();
            Achievements.EvaluateCollectionAchievements();
            return true;
        }

        public static void Equip(EquipmentId id)
        {
            if (id == EquipmentId.None)
                return;

            var def = EquipmentCatalog.Get(id);
            if (def.Id == EquipmentId.None || !OwnsEquipment(id)) return;

            switch (def.Slot)
            {
                case EquipmentSlot.Ring:
                    EquippedRing = id;
                    break;
                case EquipmentSlot.Necklace:
                    EquippedNecklace = id;
                    break;
                case EquipmentSlot.Cape:
                    EquippedCape = id;
                    break;
                case EquipmentSlot.Helm:
                    EquippedHelm = id;
                    break;
            }
        }

        public static void UnequipSlot(EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.Ring:
                    EquippedRing = EquipmentId.None;
                    break;
                case EquipmentSlot.Necklace:
                    EquippedNecklace = EquipmentId.None;
                    break;
                case EquipmentSlot.Cape:
                    EquippedCape = EquipmentId.None;
                    break;
                case EquipmentSlot.Helm:
                    EquippedHelm = EquipmentId.None;
                    break;
            }
        }

        static EquipmentId SanitizeEquipped(EquipmentId id, EquipmentSlot slot)
        {
            if (id == EquipmentId.None) return EquipmentId.None;
            var def = EquipmentCatalog.Get(id);
            if (def.Id == EquipmentId.None || def.Slot != slot || !OwnsEquipment(id))
                return EquipmentId.None;
            return id;
        }

        /// <summary>Class loadout for the currently selected hero (edits that hero's build).</summary>
        public static PlayerClass SelectedClass
        {
            get => GetHeroClass(SelectedHero);
            set => SetHeroClass(SelectedHero, value);
        }

        /// <summary>Per-hero class loadout used by the active player and companion.</summary>
        public static PlayerClass GetHeroClass(PlayableHero hero)
        {
            EnsureHeroClassMigrated();
            var key = HeroClassKey(hero);
            var stored = (PlayerClass)PlayerPrefs.GetInt(key, (int)PlayerClass.Batter);
            return SanitizeClass(stored);
        }

        public static void SetHeroClass(PlayableHero hero, PlayerClass playerClass)
        {
            EnsureHeroClassMigrated();
            PlayerPrefs.SetInt(HeroClassKey(hero), (int)SanitizeClass(playerClass));
            PlayerPrefs.Save();
        }

        static string HeroClassKey(PlayableHero hero) =>
            hero == PlayableHero.RowZi ? ClassRowZiKey : ClassRollZyKey;

        static void EnsureHeroClassMigrated()
        {
            if (PlayerPrefs.HasKey(ClassRollZyKey) || PlayerPrefs.HasKey(ClassRowZiKey)) return;
            // One-time migrate from the old global class key into both heroes.
            var legacy = SanitizeClass((PlayerClass)PlayerPrefs.GetInt(SelectedClassKey, (int)PlayerClass.Batter));
            PlayerPrefs.SetInt(ClassRollZyKey, (int)legacy);
            PlayerPrefs.SetInt(ClassRowZiKey, (int)legacy);
            PlayerPrefs.Save();
        }

        public static PlayableHero SelectedHero
        {
            get
            {
                var stored = (PlayableHero)PlayerPrefs.GetInt(SelectedHeroKey, (int)PlayableHero.RollZy);
                return SanitizeHero(stored);
            }
            set
            {
                PlayerPrefs.SetInt(SelectedHeroKey, (int)SanitizeHero(value));
                PlayerPrefs.Save();
            }
        }

        public static bool RowZiUnlocked
        {
            get => PlayerPrefs.GetInt(RowZiUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(RowZiUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>No second hero. Stage clears do not unlock a companion.</summary>
        public static PlayableHero? GetStandbyHero() => null;

        public static string GetHeroDisplayName(PlayableHero hero)
        {
            return hero == PlayableHero.RowZi ? "RowZi" : "RollZy";
        }

        /// <summary>Player is always RollZy; RowZi is companion-only and mirrors the player loadout.</summary>
        public static PlayableHero SanitizeHero(PlayableHero hero)
        {
            return PlayableHero.RollZy;
        }

        public static MovementControlType SelectedMovementControl
        {
            get
            {
                var stored = PlayerPrefs.GetInt(MovementControlKey, (int)MovementControlType.Joystick);
                return stored == (int)MovementControlType.TapHold
                    ? MovementControlType.TapHold
                    : MovementControlType.Joystick;
            }
            set
            {
                PlayerPrefs.SetInt(MovementControlKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        public static bool UsesJoystickMovement => SelectedMovementControl == MovementControlType.Joystick;
        public static bool UsesTapHoldMovement => SelectedMovementControl == MovementControlType.TapHold;

        /// <summary>Additive pad. Default off. Not a third movement mode, and prestige does not clear it.</summary>
        public static bool GamepadEnabled
        {
            get => PlayerPrefs.GetInt(GamepadEnabledKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(GamepadEnabledKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// Saved joystick anchored position (bottom-right anchor space). Missing keys mean default placement.
        /// </summary>
        public static bool HasCustomJoystickPosition =>
            PlayerPrefs.HasKey(JoystickPosXKey) && PlayerPrefs.HasKey(JoystickPosYKey);

        public static Vector2 JoystickAnchoredPosition
        {
            get => new(
                PlayerPrefs.GetFloat(JoystickPosXKey, 0f),
                PlayerPrefs.GetFloat(JoystickPosYKey, 0f));
            set
            {
                PlayerPrefs.SetFloat(JoystickPosXKey, value.x);
                PlayerPrefs.SetFloat(JoystickPosYKey, value.y);
                PlayerPrefs.Save();
            }
        }

        /// <summary>0–1 master BGM volume (camp settings).</summary>
        public static float BgmVolume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(BgmVolumeKey, 0.7f));
            set
            {
                PlayerPrefs.SetFloat(BgmVolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        /// <summary>0–1 master SFX volume (camp settings).</summary>
        public static float SfxVolume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 0.85f));
            set
            {
                PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        /// <summary>Survival BGM pack folder name under Resources/Music. Default DnB.</summary>
        public static string BgmGenre
        {
            get
            {
                var raw = PlayerPrefs.GetString(BgmGenreKey, BgmGenreDnB);
                if (string.Equals(raw, BgmGenreMetal, System.StringComparison.OrdinalIgnoreCase))
                    return BgmGenreMetal;
                return BgmGenreDnB;
            }
            set
            {
                var next = string.Equals(value, BgmGenreMetal, System.StringComparison.OrdinalIgnoreCase)
                    ? BgmGenreMetal
                    : BgmGenreDnB;
                PlayerPrefs.SetString(BgmGenreKey, next);
                PlayerPrefs.Save();
            }
        }

        public static PlayerClass SanitizeClass(PlayerClass playerClass)
        {
            if (playerClass == PlayerClass.Spearman && !SpearmanUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Bowman && !BowmanUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Magician && !MagicianUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Samurai && !SamuraiUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Paladin && !PaladinUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Elementalist && !ElementalistUnlocked) return PlayerClass.Batter;
            if (playerClass == PlayerClass.Necromancer && !NecromancerUnlocked) return PlayerClass.Batter;
            return playerClass;
        }

        public static AttackMode GetSelectedAttackMode(PlayerClass playerClass)
        {
            return SanitizeAttackMode(playerClass, (AttackMode)PlayerPrefs.GetInt(GetAttackModeKey(playerClass), (int)AttackMode.Standard));
        }

        public static void SetSelectedAttackMode(PlayerClass playerClass, AttackMode mode)
        {
            PlayerPrefs.SetInt(GetAttackModeKey(playerClass), (int)SanitizeAttackMode(playerClass, mode));
            PlayerPrefs.Save();
        }

        public static AttackMode SanitizeAttackMode(PlayerClass playerClass, AttackMode mode)
        {
            if (!AttackModeCatalog.IsAvailableForClass(playerClass, mode)) return AttackMode.Standard;
            if (!AttackModeCatalog.IsUnlocked(mode)) return AttackMode.Standard;
            return mode;
        }

        static string GetAttackModeKey(PlayerClass playerClass)
        {
            return playerClass switch
            {
                PlayerClass.Spearman => AttackModeSpearmanKey,
                PlayerClass.Bowman => AttackModeBowmanKey,
                PlayerClass.Magician => AttackModeMagicianKey,
                PlayerClass.Samurai => AttackModeSamuraiKey,
                PlayerClass.Paladin => AttackModePaladinKey,
                PlayerClass.Necromancer => AttackModeNecromancerKey,
                _ => AttackModeBatterKey
            };
        }

        public static int MaxHp => Mathf.Min(StatCaps.PermanentMaxHp, 100 + HpUpgradeLevel * 15);
        public static float DamageMultiplier => Mathf.Min(StatCaps.PermanentMaxDamageMultiplier, 1f + DamageUpgradeLevel * 0.08f);
        public static float SpeedMultiplier => Mathf.Min(StatCaps.PermanentMaxSpeedMultiplier, 1f + SpeedUpgradeLevel * 0.06f);
        /// <summary>Permanent shop attack range: +5% per upgrade level.</summary>
        public static float AttackRangeMultiplier => Mathf.Min(StatCaps.PermanentMaxAttackRangeMultiplier, 1f + RangeUpgradeLevel * 0.05f);

        public static bool IsHpUpgradeMaxed => MaxHp >= StatCaps.PermanentMaxHp;
        public static bool IsDamageUpgradeMaxed => DamageMultiplier >= StatCaps.PermanentMaxDamageMultiplier - 0.001f;
        public static bool IsSpeedUpgradeMaxed => SpeedMultiplier >= StatCaps.PermanentMaxSpeedMultiplier - 0.001f;
        public static bool IsRangeUpgradeMaxed => AttackRangeMultiplier >= StatCaps.PermanentMaxAttackRangeMultiplier - 0.001f;

        public static int LifetimeZombieKills
        {
            get => PlayerPrefs.GetInt(ZombieKillsKey, 0);
            set { PlayerPrefs.SetInt(ZombieKillsKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int LifetimeBossKills
        {
            get => PlayerPrefs.GetInt(BossKillsKey, 0);
            set { PlayerPrefs.SetInt(BossKillsKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Zombies and bosses combined. Paladin unlocks at <see cref="PaladinUnlockKills"/>.</summary>
        public const int PaladinUnlockKills = 50000;

        public static int LifetimeEnemiesDefeated => Mathf.Max(0, LifetimeZombieKills) + Mathf.Max(0, LifetimeBossKills);

        public static bool PaladinUnlocked => EnemiesSincePrestige >= PaladinUnlockKills;

        /// <summary>Kills counted toward Paladin after the latest prestige.</summary>
        public static int EnemiesSincePrestige =>
            Mathf.Max(0, LifetimeEnemiesDefeated - PrestigeKillBaseline);

        /// <summary>Gold turned in to Thalor to unlock Elementalist.</summary>
        public const int ElementalistUnlockGold = 300000;

        public static bool ElementalistUnlocked
        {
            get => PlayerPrefs.GetInt(ElementalistUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(ElementalistUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Gold turned in to Vesper to unlock Necromancer.</summary>
        public const int NecromancerUnlockGold = 450000;

        public static bool NecromancerUnlocked
        {
            get => ReadFlag("zx_necromancer_unlocked");
            set => WriteFlag("zx_necromancer_unlocked", value);
        }

        public static int LifetimeDeaths
        {
            get => PlayerPrefs.GetInt(DeathsKey, 0);
            set { PlayerPrefs.SetInt(DeathsKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int LifetimeGoldEarned
        {
            get => PlayerPrefs.GetInt(GoldEarnedKey, 0);
            set { PlayerPrefs.SetInt(GoldEarnedKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int HighestRoundReached
        {
            get => PlayerPrefs.GetInt(HighestRoundKey, 0);
            set { PlayerPrefs.SetInt(HighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Best Unlimited Survival round reached (drives Steel+ weapon unlocks).</summary>
        public static int UnlimitedHighestRoundReached
        {
            get => PlayerPrefs.GetInt(UnlimitedHighestRoundKey, 0);
            set { PlayerPrefs.SetInt(UnlimitedHighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Best Dungeon Survival round reached (Iron weapons at R30).</summary>
        public static int DungeonHighestRoundReached
        {
            get => PlayerPrefs.GetInt(DungeonHighestRoundKey, 0);
            set { PlayerPrefs.SetInt(DungeonHighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Best Crypt Survival round reached.</summary>
        public static int CryptHighestRoundReached
        {
            get => PlayerPrefs.GetInt(CryptHighestRoundKey, 0);
            set { PlayerPrefs.SetInt(CryptHighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Best Cinderfen round reached. Does not feed weapon materials.</summary>
        public static int CinderfenHighestRoundReached
        {
            get => PlayerPrefs.GetInt(CinderfenHighestRoundKey, 0);
            set { PlayerPrefs.SetInt(CinderfenHighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Best Hollow Choir round reached. Does not feed weapon materials.</summary>
        public static int HollowChoirHighestRoundReached
        {
            get => PlayerPrefs.GetInt(HollowChoirHighestRoundKey, 0);
            set { PlayerPrefs.SetInt(HollowChoirHighestRoundKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Highest Ashstair floor exited (1–5). Trophy only; does not gate entry and prestige keeps it.</summary>
        public static int AshstairBestLevel
        {
            get => PlayerPrefs.GetInt(AshstairBestLevelKey, 0);
            set { PlayerPrefs.SetInt(AshstairBestLevelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        /// <summary>Floor-5 Ashstair clears. Trophy only; does not gate entry and prestige keeps it.</summary>
        public static int AshstairClears
        {
            get => PlayerPrefs.GetInt(AshstairClearsKey, 0);
            set { PlayerPrefs.SetInt(AshstairClearsKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public const int AshJewelMaxPerItem = 5;

        /// <summary>Unspent Ashstair jewels. Prestige keeps them, same as owned gear.</summary>
        public static int AshJewels
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(AshJewelKey, 0));
            set { PlayerPrefs.SetInt(AshJewelKey, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }

        public static int JewelsOn(EquipmentId id)
        {
            if (!EquipmentCatalog.IsValid(id)) return 0;
            return ReadJewelSockets().TryGetValue((int)id, out var count)
                ? Mathf.Clamp(count, 0, AshJewelMaxPerItem)
                : 0;
        }

        /// <summary>Spend one jewel on an owned piece. False when none are left or the piece already holds five.</summary>
        public static bool TrySocketJewel(EquipmentId id)
        {
            if (!OwnsEquipment(id) || AshJewels <= 0) return false;
            var count = JewelsOn(id);
            if (count >= AshJewelMaxPerItem) return false;

            var sockets = ReadJewelSockets();
            sockets[(int)id] = count + 1;
            WriteJewelSockets(sockets);
            AshJewels--;
            return true;
        }

        static string _jewelSocketRaw = "\0";
        static Dictionary<int, int> _jewelSockets;

        static Dictionary<int, int> ReadJewelSockets()
        {
            var raw = PlayerPrefs.GetString(AshJewelSocketsKey, string.Empty);
            if (_jewelSockets != null && raw == _jewelSocketRaw)
                return _jewelSockets;

            var parsed = new Dictionary<int, int>();
            if (!string.IsNullOrEmpty(raw))
            {
                var parts = raw.Split(',');
                for (var i = 0; i < parts.Length; i++)
                {
                    var pair = parts[i].Split(':');
                    if (pair.Length != 2) continue;
                    if (!int.TryParse(pair[0], out var id)) continue;
                    if (!int.TryParse(pair[1], out var count)) continue;
                    if (count <= 0) continue;
                    parsed[id] = Mathf.Min(count, AshJewelMaxPerItem);
                }
            }

            _jewelSocketRaw = raw;
            _jewelSockets = parsed;
            return parsed;
        }

        static void WriteJewelSockets(Dictionary<int, int> sockets)
        {
            var parts = new List<string>(sockets.Count);
            foreach (var pair in sockets)
            {
                if (pair.Value <= 0) continue;
                parts.Add(pair.Key + ":" + Mathf.Clamp(pair.Value, 0, AshJewelMaxPerItem));
            }

            var raw = string.Join(",", parts);
            PlayerPrefs.SetString(AshJewelSocketsKey, raw);
            PlayerPrefs.Save();
            _jewelSocketRaw = raw;
            _jewelSockets = sockets;
        }

        public static void RecordEnemyKill(bool isBoss)
        {
            if (isBoss)
                LifetimeBossKills++;
            else
                LifetimeZombieKills++;

            Achievements.EvaluateKillAchievements();
        }

        /// <summary>
        /// Lifetime kill + per-weapon kill for material unlocks. Returns gold-unlock banner if any.
        /// </summary>
        public static string RecordEnemyKillForWeapon(PlayerClass playerClass, bool isBoss)
        {
            RecordEnemyKill(isBoss);
            var prev = AddWeaponKill(playerClass);
            var now = prev + 1;
            var banner = WeaponCatalog.TryNotifyGoldUnlock(playerClass, prev, now);
            Achievements.EvaluateWeaponTierAchievements();
            return banner;
        }

        public static void RecordDeath() => LifetimeDeaths++;

        public static void RecordHighestRound(int round)
        {
            if (round > HighestRoundReached)
                HighestRoundReached = round;

            Achievements.EvaluateRoundAchievements(round);
        }

        /// <summary>
        /// Records Unlimited Survival depth. Returns true if a new personal best was set.
        /// </summary>
        public static bool RecordUnlimitedRound(int round)
        {
            if (round <= UnlimitedHighestRoundReached) return false;
            UnlimitedHighestRoundReached = round;
            return true;
        }

        /// <summary>
        /// Records Dungeon Survival depth. Returns true if a new personal best was set.
        /// </summary>
        public static bool RecordDungeonRound(int round)
        {
            if (round <= DungeonHighestRoundReached) return false;
            DungeonHighestRoundReached = round;
            return true;
        }

        /// <summary>
        /// Records Crypt Survival depth. Returns true if a new personal best was set.
        /// </summary>
        public static bool RecordCryptRound(int round)
        {
            if (round <= CryptHighestRoundReached) return false;
            CryptHighestRoundReached = round;
            return true;
        }

        /// <summary>Records Cinderfen depth. Returns true if a new personal best was set.</summary>
        public static bool RecordCinderfenRound(int round)
        {
            if (round <= CinderfenHighestRoundReached) return false;
            CinderfenHighestRoundReached = round;
            return true;
        }

        /// <summary>Records Hollow Choir depth. Returns true if a new personal best was set.</summary>
        public static bool RecordHollowChoirRound(int round)
        {
            if (round <= HollowChoirHighestRoundReached) return false;
            HollowChoirHighestRoundReached = round;
            return true;
        }

        /// <summary>
        /// After the gift, the Front stays shut until both new portals have been entered.
        /// Re-opens Cinderfen when the Ossuary gate was already taken. Does not touch the Front best.
        /// Call from camp load only, and only once the Choir gate can set the Front flag again.
        /// </summary>
        public static void EnforcePrestigedFrontLock()
        {
            if (!HasPrestiged) return;
            if (CryptSurvivalCleared)
                CinderfenMapUnlocked = true;
            if (CinderfenSurvivalCleared && HollowChoirSurvivalCleared) return;
            var wasUnlocked = UnlimitedMapUnlocked;
            UnlimitedMapUnlocked = false;
            if (wasUnlocked)
                Debug.Log("[ProjectZx] Endless Front locked until Cinderfen and Hollow Choir are cleared.");
        }

        public static void BankFromRun(int amount)
        {
            if (amount <= 0) return;
            Gold += amount;
            LifetimeGoldEarned += amount;
            LastRunGoldBanked = amount;
        }

        /// <summary>Consume camp-return toast data after it is shown once.</summary>
        public static void ClearLastRunToast()
        {
            LastRunGoldBanked = 0;
            LastRunRound = 0;
            LastRunKills = 0;
            LastRunWasDeath = false;
            LastRunMapLabel = null;
        }

        public static bool TrySpendGold(int cost)
        {
            if (Gold < cost) return false;
            Gold -= cost;
            return true;
        }

        /// <summary>Grand Wizard's Peril — accepted from the camp quest wizard.</summary>
        public static bool QuestGrandWizardsPerilAccepted
        {
            get => PlayerPrefs.GetInt(QuestGwpAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestGwpAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Grand Wizard's Peril — turned in for gold.</summary>
        public static bool QuestGrandWizardsPerilCompleted
        {
            get => PlayerPrefs.GetInt(QuestGwpCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestGwpCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Quest item recovered from Emberwilds R10 boss (not equippable gear).</summary>
        public static bool HasTwinLightningPendant
        {
            get => PlayerPrefs.GetInt(TwinLightningPendantKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(TwinLightningPendantKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>The Warded Path — accepted from Archmage Thalor after the pendant.</summary>
        public static bool QuestWardensPathAccepted
        {
            get => PlayerPrefs.GetInt(QuestWardensPathAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestWardensPathAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Emberwilds R20 boss defeated (door / Warded Halls path opened).</summary>
        public static bool QuestWardensPathBossDefeated
        {
            get => PlayerPrefs.GetInt(QuestWardensPathBossKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestWardensPathBossKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestWardensPathCompleted
        {
            get => PlayerPrefs.GetInt(QuestWardensPathCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestWardensPathCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Lyra's Vigil — accepted from Sister Lyra after Silent Ossuary unlocks.</summary>
        public static bool QuestLyraVigilAccepted
        {
            get => PlayerPrefs.GetInt(QuestLyraAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestLyraAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestLyraVigilBossDefeated
        {
            get => PlayerPrefs.GetInt(QuestLyraBossKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestLyraBossKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestLyraVigilCompleted
        {
            get => PlayerPrefs.GetInt(QuestLyraCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestLyraCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Bren's Watch — accepted from Captain Bren after Endless Front unlocks.</summary>
        public static bool QuestBrensWatchAccepted
        {
            get => PlayerPrefs.GetInt(QuestBrenAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestBrenAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestBrensWatchMilestone
        {
            get => PlayerPrefs.GetInt(QuestBrenMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestBrenMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestBrensWatchCompleted
        {
            get => PlayerPrefs.GetInt(QuestBrenCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestBrenCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Corvin's Omen — Endless Front R75 after Bren's Watch.</summary>
        public static bool QuestCorvinsOmenAccepted
        {
            get => PlayerPrefs.GetInt(QuestCorvinOmenAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinOmenAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestCorvinsOmenMilestone
        {
            get => PlayerPrefs.GetInt(QuestCorvinOmenMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinOmenMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestCorvinsOmenCompleted
        {
            get => PlayerPrefs.GetInt(QuestCorvinOmenCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinOmenCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Corvin's Shade — banish the Front shade after Omen.</summary>
        public static bool QuestCorvinsShadeAccepted
        {
            get => PlayerPrefs.GetInt(QuestCorvinShadeAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinShadeAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestCorvinsShadeBanished
        {
            get => PlayerPrefs.GetInt(QuestCorvinShadeBanishedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinShadeBanishedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestCorvinsShadeCompleted
        {
            get => PlayerPrefs.GetInt(QuestCorvinShadeCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCorvinShadeCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Ash Crown Rising — Front R55 Ash Wraith after Corvin's Shade.</summary>
        public static bool QuestAshCrownAccepted
        {
            get => PlayerPrefs.GetInt(QuestAshCrownAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestAshCrownAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestAshCrownBanished
        {
            get => PlayerPrefs.GetInt(QuestAshCrownBanishedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestAshCrownBanishedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestAshCrownCompleted
        {
            get => PlayerPrefs.GetInt(QuestAshCrownCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestAshCrownCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Account-wide Altair weapon tier (Ash Crown Rising reward).</summary>
        public static bool AltairUnlocked
        {
            get => PlayerPrefs.GetInt(AltairUnlockedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(AltairUnlockedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Kael's Recon — Emberwilds R8 side quest.</summary>
        public static bool QuestKaelsReconAccepted
        {
            get => PlayerPrefs.GetInt(QuestKaelAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKaelsReconMilestone
        {
            get => PlayerPrefs.GetInt(QuestKaelMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKaelsReconCompleted
        {
            get => PlayerPrefs.GetInt(QuestKaelCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Kael's Flank — Emberwilds R18 side quest.</summary>
        public static bool QuestKaelsFlankAccepted
        {
            get => PlayerPrefs.GetInt(QuestKaelFlankAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelFlankAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKaelsFlankMilestone
        {
            get => PlayerPrefs.GetInt(QuestKaelFlankMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelFlankMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKaelsFlankCompleted
        {
            get => PlayerPrefs.GetInt(QuestKaelFlankCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKaelFlankCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>The Ember Tithe — 300,000 gold turned in to Thalor unlocks Elementalist.</summary>
        public static bool QuestEmberTitheAccepted
        {
            get => PlayerPrefs.GetInt(QuestEmberTitheAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestEmberTitheAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestEmberTitheCompleted
        {
            get => PlayerPrefs.GetInt(QuestEmberTitheCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestEmberTitheCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestMirasWardrobeAccepted
        {
            get => ReadFlag("zx_quest_mira_wardrobe_accepted");
            set => WriteFlag("zx_quest_mira_wardrobe_accepted", value);
        }

        public static bool QuestMirasWardrobeCompleted
        {
            get => ReadFlag("zx_quest_mira_wardrobe_completed");
            set => WriteFlag("zx_quest_mira_wardrobe_completed", value);
        }

        public static bool QuestNessasLongBrewAccepted
        {
            get => ReadFlag("zx_quest_nessa_brew_accepted");
            set => WriteFlag("zx_quest_nessa_brew_accepted", value);
        }

        public static bool QuestNessasLongBrewMilestone
        {
            get => ReadFlag("zx_quest_nessa_brew_milestone");
            set => WriteFlag("zx_quest_nessa_brew_milestone", value);
        }

        public static bool QuestNessasLongBrewCompleted
        {
            get => ReadFlag("zx_quest_nessa_brew_completed");
            set => WriteFlag("zx_quest_nessa_brew_completed", value);
        }

        public static bool QuestGarricksEdgeAccepted
        {
            get => ReadFlag("zx_quest_garrick_edge_accepted");
            set => WriteFlag("zx_quest_garrick_edge_accepted", value);
        }

        public static bool QuestGarricksEdgeMilestone
        {
            get => ReadFlag("zx_quest_garrick_edge_milestone");
            set => WriteFlag("zx_quest_garrick_edge_milestone", value);
        }

        public static bool QuestGarricksEdgeCompleted
        {
            get => ReadFlag("zx_quest_garrick_edge_completed");
            set => WriteFlag("zx_quest_garrick_edge_completed", value);
        }

        public static bool QuestTovesDepthsAccepted
        {
            get => ReadFlag("zx_quest_tove_depths_accepted");
            set => WriteFlag("zx_quest_tove_depths_accepted", value);
        }

        public static bool QuestTovesDepthsMilestone
        {
            get => ReadFlag("zx_quest_tove_depths_milestone");
            set => WriteFlag("zx_quest_tove_depths_milestone", value);
        }

        public static bool QuestTovesDepthsCompleted
        {
            get => ReadFlag("zx_quest_tove_depths_completed");
            set => WriteFlag("zx_quest_tove_depths_completed", value);
        }

        public static bool QuestBrensLongWatchAccepted
        {
            get => ReadFlag("zx_quest_bren_long_accepted");
            set => WriteFlag("zx_quest_bren_long_accepted", value);
        }

        public static bool QuestBrensLongWatchMilestone
        {
            get => ReadFlag("zx_quest_bren_long_milestone");
            set => WriteFlag("zx_quest_bren_long_milestone", value);
        }

        public static bool QuestBrensLongWatchCompleted
        {
            get => ReadFlag("zx_quest_bren_long_completed");
            set => WriteFlag("zx_quest_bren_long_completed", value);
        }

        public static bool QuestVespersPriceAccepted
        {
            get => ReadFlag("zx_quest_vesper_price_accepted");
            set => WriteFlag("zx_quest_vesper_price_accepted", value);
        }

        public static bool QuestVespersPriceCompleted
        {
            get => ReadFlag("zx_quest_vesper_price_completed");
            set => WriteFlag("zx_quest_vesper_price_completed", value);
        }

        static bool ReadFlag(string key) => PlayerPrefs.GetInt(key, 0) == 1;

        static void WriteFlag(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>Mira's Stock — Emberwilds R12 side quest.</summary>
        public static bool QuestMirasStockAccepted
        {
            get => PlayerPrefs.GetInt(QuestMiraStockAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestMiraStockAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestMirasStockMilestone
        {
            get => PlayerPrefs.GetInt(QuestMiraStockMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestMiraStockMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestMirasStockCompleted
        {
            get => PlayerPrefs.GetInt(QuestMiraStockCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestMiraStockCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Nessa's Salve — Warded Halls R15 side quest.</summary>
        public static bool QuestNessasSalveAccepted
        {
            get => PlayerPrefs.GetInt(QuestNessaAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestNessaAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestNessasSalveMilestone
        {
            get => PlayerPrefs.GetInt(QuestNessaMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestNessaMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestNessasSalveCompleted
        {
            get => PlayerPrefs.GetInt(QuestNessaCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestNessaCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Garrick's Anvil — Ironvault R20 side quest.</summary>
        public static bool QuestGarricksAnvilAccepted
        {
            get => PlayerPrefs.GetInt(QuestGarrickAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestGarrickAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestGarricksAnvilMilestone
        {
            get => PlayerPrefs.GetInt(QuestGarrickMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestGarrickMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestGarricksAnvilCompleted
        {
            get => PlayerPrefs.GetInt(QuestGarrickCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestGarrickCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Tove's Chart — Silent Ossuary R25 side quest.</summary>
        public static bool QuestTovesChartAccepted
        {
            get => PlayerPrefs.GetInt(QuestToveAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestToveAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestTovesChartMilestone
        {
            get => PlayerPrefs.GetInt(QuestToveMilestoneKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestToveMilestoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestTovesChartCompleted
        {
            get => PlayerPrefs.GetInt(QuestToveCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestToveCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Grey Wizard's Crow — accepted from the Grand Wizard.</summary>
        public static bool QuestGreyWizardAccepted
        {
            get => PlayerPrefs.GetInt(QuestCrowAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCrowAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Crow freed on Inside Survival; Grey Wizard returns to camp.</summary>
        public static bool QuestGreyWizardRescued
        {
            get => PlayerPrefs.GetInt(QuestCrowRescuedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCrowRescuedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestGreyWizardCompleted
        {
            get => PlayerPrefs.GetInt(QuestCrowCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestCrowCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Dungeon Survival knight used the door home; appears at camp for his quest.</summary>
        public static bool DungeonKnightReturnedToCamp
        {
            get => PlayerPrefs.GetInt(DungeonKnightReturnedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(DungeonKnightReturnedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKnightsBestFriendAccepted
        {
            get => PlayerPrefs.GetInt(QuestKnightAcceptedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKnightAcceptedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static bool QuestKnightsBestFriendCompleted
        {
            get => PlayerPrefs.GetInt(QuestKnightCompletedKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(QuestKnightCompletedKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Quest item recovered from Dungeon Survival R40 boss (not equippable gear).</summary>
        public static bool HasKnightsGreatsword
        {
            get => PlayerPrefs.GetInt(KnightsGreatswordKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(KnightsGreatswordKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// Equipped material for a class weapon. Defaults to the highest unlocked tier.
        /// Always clamped so saved values cannot exceed current unlocks.
        /// </summary>
        public static WeaponMaterialTier GetEquippedWeaponTier(PlayerClass playerClass)
        {
            EnsureWeaponProgressMigrated();
            var max = WeaponCatalog.GetUnlockedTier(playerClass);
            if (!PlayerPrefs.HasKey(WeaponEquippedKey(playerClass)))
                return max;

            var stored = (WeaponMaterialTier)PlayerPrefs.GetInt(
                WeaponEquippedKey(playerClass), (int)WeaponMaterialTier.Wooden);
            if (!WeaponCatalog.IsTierUnlocked(playerClass, stored))
                return max;
            return stored;
        }

        public static void SetEquippedWeaponTier(PlayerClass playerClass, WeaponMaterialTier tier)
        {
            if (!WeaponCatalog.IsTierUnlocked(playerClass, tier)) return;
            PlayerPrefs.SetInt(WeaponEquippedKey(playerClass), (int)tier);
            PlayerPrefs.Save();
        }

        public const int PrestigeUnlockRound = 100;

        public static int PrestigeCount
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(PrestigeCountKey, 0));
            private set
            {
                PlayerPrefs.SetInt(PrestigeCountKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static bool HasPrestiged => PrestigeCount > 0;

        public static bool HellboundUnlocked => HasPrestiged;

        public static bool CanOfferPrestige => UnlimitedHighestRoundReached >= PrestigeUnlockRound;

        public static int PrestigeKillBaseline
        {
            get => Mathf.Max(0, PlayerPrefs.GetInt(PrestigeKillBaselineKey, 0));
            private set
            {
                PlayerPrefs.SetInt(PrestigeKillBaselineKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static bool PrestigeAnnouncementPending
        {
            get => PlayerPrefs.GetInt(PrestigeAnnounceKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(PrestigeAnnounceKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>
        /// Clears story progress, gold, purchased upgrades, and unlocked classes.
        /// Keeps the character, settings, equipment, achievements, and the Hellbound gift.
        /// </summary>
        public static bool TryPrestige()
        {
            if (!CanOfferPrestige) return false;

            PrestigeKillBaseline = LifetimeEnemiesDefeated;
            PrestigeCount++;
            ClearLastRunToast();

            Gold = 0;
            HpUpgradeLevel = 0;
            DamageUpgradeLevel = 0;
            SpeedUpgradeLevel = 0;
            RangeUpgradeLevel = 0;
            WhirlwindUnlocked = false;
            PiercingShotUnlocked = false;
            StormBurstUnlocked = false;
            FrostTipUnlocked = false;
            ShatteringUnlocked = false;
            GoldMagnetUnlocked = false;
            ThickHideLevel = 0;
            SecondWindLevel = 0;
            CampfireBlessingUnlocked = false;
            FlameEnchantUnlocked = false;

            InsideMapUnlocked = false;
            EmberwildsDoorEntered = false;
            DungeonMapUnlocked = false;
            CryptMapUnlocked = false;
            UnlimitedMapUnlocked = false;
            CinderfenMapUnlocked = false;
            HollowChoirMapUnlocked = false;
            InsideSurvivalCleared = false;
            DungeonSurvivalCleared = false;
            CryptSurvivalCleared = false;
            CinderfenSurvivalCleared = false;
            HollowChoirSurvivalCleared = false;
            HighestRoundReached = 0;
            UnlimitedHighestRoundReached = 0;
            DungeonHighestRoundReached = 0;
            CryptHighestRoundReached = 0;
            CinderfenHighestRoundReached = 0;
            HollowChoirHighestRoundReached = 0;
            RowZiUnlocked = false;

            SpearmanUnlocked = false;
            BowmanUnlocked = false;
            MagicianUnlocked = false;
            SamuraiUnlocked = false;
            ElementalistUnlocked = false;
            NecromancerUnlocked = false;
            SetHeroClass(PlayableHero.RollZy, PlayerClass.Batter);
            SetHeroClass(PlayableHero.RowZi, PlayerClass.Batter);

            HeroTalentPoints = 0;
            ChosenHeroTalent = HeroTalentId.None;
            ChosenHeroTalentTier2 = HeroTalentId.None;
            ChosenHeroTalentTier3 = HeroTalentId.None;
            ChosenHeroTalentTier4 = HeroTalentId.None;
            StageOneTalentGranted = false;
            StageTwoTalentGranted = false;
            StageThreeTalentGranted = false;
            StageFourTalentGranted = false;
            HeroTalentResetCount = 0;

            AltairUnlocked = false;
            HasTwinLightningPendant = false;
            HasKnightsGreatsword = false;
            DungeonKnightReturnedToCamp = false;
            ResetQuestProgress();

            foreach (PlayerClass playerClass in System.Enum.GetValues(typeof(PlayerClass)))
            {
                PlayerPrefs.SetInt(WeaponKillsKey(playerClass), 0);
                PlayerPrefs.SetInt(WeaponDungeonKey(playerClass), 0);
                PlayerPrefs.SetInt(WeaponUnlimitedKey(playerClass), 0);
                SetSelectedAttackMode(playerClass, AttackMode.Standard);
                SetEquippedWeaponTier(playerClass, WeaponMaterialTier.Hellbound);
            }

            PrestigeAnnouncementPending = true;
            PlayerPrefs.Save();
            return true;
        }

        static void ResetQuestProgress()
        {
            QuestGrandWizardsPerilAccepted = false;
            QuestGrandWizardsPerilCompleted = false;
            QuestWardensPathAccepted = false;
            QuestWardensPathBossDefeated = false;
            QuestWardensPathCompleted = false;
            QuestLyraVigilAccepted = false;
            QuestLyraVigilBossDefeated = false;
            QuestLyraVigilCompleted = false;
            QuestBrensWatchAccepted = false;
            QuestBrensWatchMilestone = false;
            QuestBrensWatchCompleted = false;
            QuestCorvinsOmenAccepted = false;
            QuestCorvinsOmenMilestone = false;
            QuestCorvinsOmenCompleted = false;
            QuestCorvinsShadeAccepted = false;
            QuestCorvinsShadeBanished = false;
            QuestCorvinsShadeCompleted = false;
            QuestAshCrownAccepted = false;
            QuestAshCrownBanished = false;
            QuestAshCrownCompleted = false;
            QuestKaelsReconAccepted = false;
            QuestKaelsReconMilestone = false;
            QuestKaelsReconCompleted = false;
            QuestKaelsFlankAccepted = false;
            QuestKaelsFlankMilestone = false;
            QuestKaelsFlankCompleted = false;
            QuestEmberTitheAccepted = false;
            QuestEmberTitheCompleted = false;
            QuestMirasWardrobeAccepted = false;
            QuestMirasWardrobeCompleted = false;
            QuestNessasLongBrewAccepted = false;
            QuestNessasLongBrewMilestone = false;
            QuestNessasLongBrewCompleted = false;
            QuestGarricksEdgeAccepted = false;
            QuestGarricksEdgeMilestone = false;
            QuestGarricksEdgeCompleted = false;
            QuestTovesDepthsAccepted = false;
            QuestTovesDepthsMilestone = false;
            QuestTovesDepthsCompleted = false;
            QuestBrensLongWatchAccepted = false;
            QuestBrensLongWatchMilestone = false;
            QuestBrensLongWatchCompleted = false;
            QuestVespersPriceAccepted = false;
            QuestVespersPriceCompleted = false;
            QuestMirasStockAccepted = false;
            QuestMirasStockMilestone = false;
            QuestMirasStockCompleted = false;
            QuestNessasSalveAccepted = false;
            QuestNessasSalveMilestone = false;
            QuestNessasSalveCompleted = false;
            QuestGarricksAnvilAccepted = false;
            QuestGarricksAnvilMilestone = false;
            QuestGarricksAnvilCompleted = false;
            QuestTovesChartAccepted = false;
            QuestTovesChartMilestone = false;
            QuestTovesChartCompleted = false;
            QuestGreyWizardAccepted = false;
            QuestGreyWizardRescued = false;
            QuestGreyWizardCompleted = false;
            QuestKnightsBestFriendAccepted = false;
            QuestKnightsBestFriendCompleted = false;
            QuestBramsRoadAccepted = false;
            QuestBramsRoadBossDefeated = false;
            QuestBramsRoadCompleted = false;
            QuestSablesFenAccepted = false;
            QuestSablesFenMilestone = false;
            QuestSablesFenCompleted = false;
            QuestSablesGateAccepted = false;
            QuestSablesGateBossDefeated = false;
            QuestSablesGateCompleted = false;
            QuestIseultsVerseAccepted = false;
            QuestIseultsVerseMilestone = false;
            QuestIseultsVerseCompleted = false;
            QuestIseultsSilenceAccepted = false;
            QuestIseultsSilenceBossDefeated = false;
            QuestIseultsSilenceCompleted = false;
        }

        public static bool QuestBramsRoadAccepted
        {
            get => ReadFlag("zx_quest_bram_accepted");
            set => WriteFlag("zx_quest_bram_accepted", value);
        }

        public static bool QuestBramsRoadBossDefeated
        {
            get => ReadFlag("zx_quest_bram_milestone");
            set => WriteFlag("zx_quest_bram_milestone", value);
        }

        public static bool QuestBramsRoadCompleted
        {
            get => ReadFlag("zx_quest_bram_completed");
            set => WriteFlag("zx_quest_bram_completed", value);
        }

        public static bool QuestSablesFenAccepted
        {
            get => ReadFlag("zx_quest_sable_fen_accepted");
            set => WriteFlag("zx_quest_sable_fen_accepted", value);
        }

        public static bool QuestSablesFenMilestone
        {
            get => ReadFlag("zx_quest_sable_fen_milestone");
            set => WriteFlag("zx_quest_sable_fen_milestone", value);
        }

        public static bool QuestSablesFenCompleted
        {
            get => ReadFlag("zx_quest_sable_fen_completed");
            set => WriteFlag("zx_quest_sable_fen_completed", value);
        }

        public static bool QuestSablesGateAccepted
        {
            get => ReadFlag("zx_quest_sable_gate_accepted");
            set => WriteFlag("zx_quest_sable_gate_accepted", value);
        }

        public static bool QuestSablesGateBossDefeated
        {
            get => ReadFlag("zx_quest_sable_gate_milestone");
            set => WriteFlag("zx_quest_sable_gate_milestone", value);
        }

        public static bool QuestSablesGateCompleted
        {
            get => ReadFlag("zx_quest_sable_gate_completed");
            set => WriteFlag("zx_quest_sable_gate_completed", value);
        }

        public static bool QuestIseultsVerseAccepted
        {
            get => ReadFlag("zx_quest_iseult_verse_accepted");
            set => WriteFlag("zx_quest_iseult_verse_accepted", value);
        }

        public static bool QuestIseultsVerseMilestone
        {
            get => ReadFlag("zx_quest_iseult_verse_milestone");
            set => WriteFlag("zx_quest_iseult_verse_milestone", value);
        }

        public static bool QuestIseultsVerseCompleted
        {
            get => ReadFlag("zx_quest_iseult_verse_completed");
            set => WriteFlag("zx_quest_iseult_verse_completed", value);
        }

        public static bool QuestIseultsSilenceAccepted
        {
            get => ReadFlag("zx_quest_iseult_silence_accepted");
            set => WriteFlag("zx_quest_iseult_silence_accepted", value);
        }

        public static bool QuestIseultsSilenceBossDefeated
        {
            get => ReadFlag("zx_quest_iseult_silence_milestone");
            set => WriteFlag("zx_quest_iseult_silence_milestone", value);
        }

        public static bool QuestIseultsSilenceCompleted
        {
            get => ReadFlag("zx_quest_iseult_silence_completed");
            set => WriteFlag("zx_quest_iseult_silence_completed", value);
        }
    }
}