using System;
using System.Collections.Generic;
using System.Text;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.Core
{
    public enum AchievementId
    {
        ZombieStomper25,
        ZombieStomper100,
        ZombieStomper500,
        ZombieStomper1000,
        ZombieStomper5000,
        ZombieStomper10000,
        ZombieStomper50000,
        ZombieStomper100000,
        BossSlayer1,
        BossSlayer5,
        BossSlayer10,
        BossSlayer25,
        BossSlayer50,
        BossSlayer100,
        RoundPioneer10,
        RoundPioneer20,
        RoundPioneer30,
        RoundPioneer40,
        RoundPioneer50,
        RoundPioneer60,
        RoundPioneer70,
        RoundPioneer80,
        DungeonDelver,
        InsideArcher,
        TogetherAgain,
        DungeonClearer,
        CryptClearer,
        EndlessHorizon,
        // Weapon material tier unlocks (matches WeaponCatalog progression).
        IronArsenal,
        SteelArsenal,
        CopperArsenal,
        SilverArsenal,
        GoldArsenal,
        CobaltArsenal,
        PlatinumArsenal,
        AdamantineArsenal,
        CrimsonArsenal,
        FatefulArsenal,
        AngelicArsenal,
        RoundPioneer100,
        GearSixteen,
        RelicThree,
        Ashstair
    }

    public readonly struct AchievementDef
    {
        public readonly AchievementId Id;
        public readonly string Title;
        public readonly string Description;

        public AchievementDef(AchievementId id, string title, string description)
        {
            Id = id;
            Title = title;
            Description = description;
        }
    }

    public static class Achievements
    {
        const string UnlockPrefix = "zx_ach_";
        public const int CompletionGoldReward = 250;

        static readonly AchievementDef[] Catalog =
        {
            new(AchievementId.ZombieStomper25, "Zombie Stomper I", "Defeat 25 zombies."),
            new(AchievementId.ZombieStomper100, "Zombie Stomper II", "Defeat 100 zombies."),
            new(AchievementId.ZombieStomper500, "Zombie Stomper III", "Defeat 500 zombies."),
            new(AchievementId.ZombieStomper1000, "Zombie Stomper IV", "Defeat 1,000 zombies."),
            new(AchievementId.ZombieStomper5000, "Zombie Stomper V", "Defeat 5,000 zombies."),
            new(AchievementId.ZombieStomper10000, "Zombie Stomper VI", "Defeat 10,000 zombies."),
            new(AchievementId.ZombieStomper50000, "Zombie Stomper VII", "Defeat 50,000 enemies. Unlocks the Paladin class."),
            new(AchievementId.ZombieStomper100000, "Zombie Stomper VIII", "Defeat 100,000 enemies. Reward: Focus Pendant."),
            new(AchievementId.BossSlayer1, "Boss Slayer I", "Defeat 1 boss."),
            new(AchievementId.BossSlayer5, "Boss Slayer II", "Defeat 5 bosses."),
            new(AchievementId.BossSlayer10, "Boss Slayer III", "Defeat 10 bosses."),
            new(AchievementId.BossSlayer25, "Boss Slayer IV", "Defeat 25 bosses."),
            new(AchievementId.BossSlayer50, "Boss Slayer V", "Defeat 50 bosses. Reward: Eye Ring."),
            new(AchievementId.BossSlayer100, "Boss Slayer VI", "Defeat 100 bosses. Reward: Bastion Helm."),
            new(AchievementId.RoundPioneer10, "Round Pioneer X", "Reach round 10."),
            new(AchievementId.RoundPioneer20, "Round Pioneer XX", "Reach round 20."),
            new(AchievementId.RoundPioneer30, "Round Pioneer XXX", "Reach round 30."),
            new(AchievementId.RoundPioneer40, "Round Pioneer XL", "Reach round 40."),
            new(AchievementId.RoundPioneer50, "Round Pioneer L", "Reach round 50."),
            new(AchievementId.RoundPioneer60, "Round Pioneer LX", "Reach round 60."),
            new(AchievementId.RoundPioneer70, "Round Pioneer LXX", "Reach round 70."),
            new(AchievementId.RoundPioneer80, "Round Pioneer LXXX", "Reach round 80."),
            new(AchievementId.DungeonDelver, "Dungeon Delver", "Clear Emberwilds round 20 and enter the door to the Warded Halls."),
            new(AchievementId.InsideArcher, "Inside Archer", "Clear round 30 in the Warded Halls."),
            new(AchievementId.TogetherAgain, "Together Again", "Meet RowZi at the Emberwilds round 20 door."),
            new(AchievementId.DungeonClearer, "Dungeon Clearer", "Defeat the Ironvault round 40 boss and enter the Silent Ossuary portal."),
            new(AchievementId.CryptClearer, "Crypt Clearer", "Clear the Silent Ossuary. Reward: Vampire Cape."),
            new(AchievementId.EndlessHorizon, "Endless Horizon", "Unlock The Endless Front after clearing Silent Ossuary round 50."),
            new(AchievementId.IronArsenal, "Iron Arsenal", "Unlock Iron for a weapon type (Ironvault R30 with that class)."),
            new(AchievementId.SteelArsenal, "Steel Arsenal", "Unlock Steel for a weapon type (Endless Front R20 with that class)."),
            new(AchievementId.CopperArsenal, "Copper Arsenal", "Unlock Copper for a weapon type (Endless Front R30 with that class)."),
            new(AchievementId.SilverArsenal, "Silver Arsenal", "Unlock Silver for a weapon type (Endless Front R40 with that class)."),
            new(AchievementId.GoldArsenal, "Gold Arsenal", "Unlock Gold (50,000 kills with one class). Reward: Gold Chain."),
            new(AchievementId.CobaltArsenal, "Cobalt Arsenal", "Unlock Cobalt for a weapon type (Endless Front R60 with that class)."),
            new(AchievementId.PlatinumArsenal, "Platinum Arsenal", "Unlock Platinum for a weapon type (Endless Front R70 with that class)."),
            new(AchievementId.AdamantineArsenal, "Adamantine Arsenal", "Unlock Adamantine for a weapon type (Endless Front R80 with that class)."),
            new(AchievementId.CrimsonArsenal, "Crimson Arsenal", "Unlock Crimson (Endless Front R90). Reward: Ash Amulet."),
            new(AchievementId.FatefulArsenal, "Fateful Arsenal", "Unlock Fateful (Endless Front R100). Reward: Grave Hood."),
            new(AchievementId.AngelicArsenal, "Angelic Arsenal", "Unlock Angelic (Endless Front R50). Reward: Royal Loop."),
            new(AchievementId.RoundPioneer100, "Round Pioneer C", "Reach round 100. Reward: Fire Hood."),
            new(AchievementId.GearSixteen, "Full Armory", "Own 16 equipment pieces. Reward: Ember Ring."),
            new(AchievementId.RelicThree, "Relic Keeper", "Own 3 relics. Reward: War Beads."),
            new(AchievementId.Ashstair, "Ashstair", "Clear all five floors of the Ashstair.")
        };

        static readonly int[] ZombieThresholds = { 25, 100, 500, 1000, 5000, 10000 };
        static readonly AchievementId[] ZombieTiers =
        {
            AchievementId.ZombieStomper25,
            AchievementId.ZombieStomper100,
            AchievementId.ZombieStomper500,
            AchievementId.ZombieStomper1000,
            AchievementId.ZombieStomper5000,
            AchievementId.ZombieStomper10000
        };

        static readonly int[] BossThresholds = { 1, 5, 10, 25, 50, 100 };
        static readonly AchievementId[] BossTiers =
        {
            AchievementId.BossSlayer1,
            AchievementId.BossSlayer5,
            AchievementId.BossSlayer10,
            AchievementId.BossSlayer25,
            AchievementId.BossSlayer50,
            AchievementId.BossSlayer100
        };

        static readonly int[] RoundThresholds = { 10, 20, 30, 40, 50, 60, 70, 80 };
        static readonly AchievementId[] RoundTiers =
        {
            AchievementId.RoundPioneer10,
            AchievementId.RoundPioneer20,
            AchievementId.RoundPioneer30,
            AchievementId.RoundPioneer40,
            AchievementId.RoundPioneer50,
            AchievementId.RoundPioneer60,
            AchievementId.RoundPioneer70,
            AchievementId.RoundPioneer80
        };

        public static IReadOnlyList<AchievementDef> All => Catalog;

        public static event Action<AchievementDef> OnUnlocked;

        public static AchievementDef GetDef(AchievementId id)
        {
            foreach (var def in Catalog)
            {
                if (def.Id == id) return def;
            }

            return Catalog[0];
        }

        public static bool IsUnlocked(AchievementId id) =>
            PlayerPrefs.GetInt(UnlockPrefix + id, 0) == 1;

        public static int UnlockedCount
        {
            get
            {
                var count = 0;
                foreach (var def in Catalog)
                {
                    if (IsUnlocked(def.Id)) count++;
                }

                return count;
            }
        }

        /// <summary>+5% run XP permanently per completed achievement.</summary>
        public static float AchievementXpMultiplier => 1f + UnlockedCount * 0.05f;

        public static bool TryUnlock(AchievementId id)
        {
            if (IsUnlocked(id)) return false;
            PlayerPrefs.SetInt(UnlockPrefix + id, 1);
            PlayerPrefs.Save();
            // Permanent bank gold — available in camp even if unlocked mid-run.
            GameSave.Gold += CompletionGoldReward;
            GameSave.LifetimeGoldEarned += CompletionGoldReward;
            var reward = EquipmentReward(id);
            if (reward != EquipmentId.None)
                GameSave.UnlockEquipment(reward);
            OnUnlocked?.Invoke(GetDef(id));
            return true;
        }

        public static void GrantEarnedEquipment()
        {
            foreach (var def in Catalog)
            {
                if (!IsUnlocked(def.Id)) continue;
                var reward = EquipmentReward(def.Id);
                if (reward != EquipmentId.None)
                    GameSave.UnlockEquipment(reward);
            }
        }

        static EquipmentId EquipmentReward(AchievementId id) => id switch
        {
            AchievementId.BossSlayer50 => EquipmentId.EyeRing,
            AchievementId.BossSlayer100 => EquipmentId.BastionHelm,
            AchievementId.ZombieStomper100000 => EquipmentId.FocusPendant,
            AchievementId.GoldArsenal => EquipmentId.GoldChain,
            AchievementId.AngelicArsenal => EquipmentId.RoyalLoop,
            AchievementId.CrimsonArsenal => EquipmentId.AshAmulet,
            AchievementId.FatefulArsenal => EquipmentId.GraveHood,
            AchievementId.CryptClearer => EquipmentId.VampireCape,
            AchievementId.RoundPioneer100 => EquipmentId.FireHood,
            AchievementId.RelicThree => EquipmentId.WarBeads,
            AchievementId.GearSixteen => EquipmentId.EmberRing,
            _ => EquipmentId.None
        };

        public static void Unlock(AchievementId id) => TryUnlock(id);

        public static void EvaluateKillAchievements()
        {
            for (var i = 0; i < ZombieThresholds.Length; i++)
            {
                if (GameSave.LifetimeZombieKills >= ZombieThresholds[i])
                    TryUnlock(ZombieTiers[i]);
            }

            for (var i = 0; i < BossThresholds.Length; i++)
            {
                if (GameSave.LifetimeBossKills >= BossThresholds[i])
                    TryUnlock(BossTiers[i]);
            }

            var defeated = GameSave.LifetimeEnemiesDefeated;
            if (defeated >= 50000)
                TryUnlock(AchievementId.ZombieStomper50000);
            if (defeated >= 100000)
                TryUnlock(AchievementId.ZombieStomper100000);
        }

        /// <summary>
        /// Progress line shown while the player holds an unfinished achievement.
        /// Counts match the stat that actually unlocks that tier.
        /// </summary>
        public static string GetHoldProgressText(AchievementId id)
        {
            switch (id)
            {
                case AchievementId.ZombieStomper25: return Count(GameSave.LifetimeZombieKills, 25, "zombies");
                case AchievementId.ZombieStomper100: return Count(GameSave.LifetimeZombieKills, 100, "zombies");
                case AchievementId.ZombieStomper500: return Count(GameSave.LifetimeZombieKills, 500, "zombies");
                case AchievementId.ZombieStomper1000: return Count(GameSave.LifetimeZombieKills, 1000, "zombies");
                case AchievementId.ZombieStomper5000: return Count(GameSave.LifetimeZombieKills, 5000, "zombies");
                case AchievementId.ZombieStomper10000: return Count(GameSave.LifetimeZombieKills, 10000, "zombies");
                case AchievementId.ZombieStomper50000: return Count(GameSave.LifetimeEnemiesDefeated, 50000, "enemies");
                case AchievementId.ZombieStomper100000: return Count(GameSave.LifetimeEnemiesDefeated, 100000, "enemies");
                case AchievementId.BossSlayer1: return Count(GameSave.LifetimeBossKills, 1, "bosses");
                case AchievementId.BossSlayer5: return Count(GameSave.LifetimeBossKills, 5, "bosses");
                case AchievementId.BossSlayer10: return Count(GameSave.LifetimeBossKills, 10, "bosses");
                case AchievementId.BossSlayer25: return Count(GameSave.LifetimeBossKills, 25, "bosses");
                case AchievementId.BossSlayer50: return Count(GameSave.LifetimeBossKills, 50, "bosses");
                case AchievementId.BossSlayer100: return Count(GameSave.LifetimeBossKills, 100, "bosses");
                case AchievementId.RoundPioneer10: return Count(GameSave.HighestRoundReached, 10, "best round");
                case AchievementId.RoundPioneer20: return Count(GameSave.HighestRoundReached, 20, "best round");
                case AchievementId.RoundPioneer30: return Count(GameSave.HighestRoundReached, 30, "best round");
                case AchievementId.RoundPioneer40: return Count(GameSave.HighestRoundReached, 40, "best round");
                case AchievementId.RoundPioneer50: return Count(GameSave.HighestRoundReached, 50, "best round");
                case AchievementId.RoundPioneer60: return Count(GameSave.HighestRoundReached, 60, "best round");
                case AchievementId.RoundPioneer70: return Count(GameSave.HighestRoundReached, 70, "best round");
                case AchievementId.RoundPioneer80: return Count(GameSave.HighestRoundReached, 80, "best round");
                case AchievementId.DungeonDelver:
                    return GameSave.HighestRoundReached < 20
                        ? Count(GameSave.HighestRoundReached, 20, "Emberwilds rounds")
                        : "Progress: enter the Warded Halls door";
                case AchievementId.InsideArcher:
                    return GameSave.InsideMapUnlocked
                        ? "Progress: clear Warded Halls round 30"
                        : "Progress: Warded Halls is locked";
                case AchievementId.TogetherAgain:
                    return "Progress: meet RowZi at the Emberwilds door";
                case AchievementId.DungeonClearer:
                    return GameSave.DungeonHighestRoundReached < 40
                        ? Count(GameSave.DungeonHighestRoundReached, 40, "Ironvault rounds")
                        : "Progress: enter the Ossuary portal";
                case AchievementId.CryptClearer:
                    return GameSave.CryptHighestRoundReached < 50
                        ? Count(GameSave.CryptHighestRoundReached, 50, "Ossuary rounds")
                        : "Progress: enter the victory portal";
                case AchievementId.EndlessHorizon:
                    return GameSave.CryptHighestRoundReached < 50
                        ? Count(GameSave.CryptHighestRoundReached, 50, "Ossuary rounds")
                        : "Progress: clear Silent Ossuary round 50";
                case AchievementId.IronArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponDungeonBest), 30, "Ironvault rounds");
                case AchievementId.SteelArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 20, "Endless Front rounds");
                case AchievementId.CopperArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 30, "Endless Front rounds");
                case AchievementId.SilverArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 40, "Endless Front rounds");
                case AchievementId.GoldArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponKillCount), WeaponCatalog.GoldUnlockKills, "weapon kills");
                case AchievementId.CobaltArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 60, "Endless Front rounds");
                case AchievementId.PlatinumArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 70, "Endless Front rounds");
                case AchievementId.AdamantineArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 80, "Endless Front rounds");
                case AchievementId.CrimsonArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 90, "Endless Front rounds");
                case AchievementId.FatefulArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 100, "Endless Front rounds");
                case AchievementId.AngelicArsenal:
                    return Count(BestWeaponStat(GameSave.GetWeaponUnlimitedBest), 50, "Endless Front rounds");
                case AchievementId.RoundPioneer100:
                    return Count(Mathf.Max(GameSave.HighestRoundReached, GameSave.UnlimitedHighestRoundReached), 100, "best round");
                case AchievementId.GearSixteen:
                    return Count(EquipmentCatalog.OwnedCount(), 16, "pieces");
                case AchievementId.RelicThree:
                    EquipmentCatalog.CountOwned(out _, out _, out var relics);
                    return Count(relics, 3, "relics");
                case AchievementId.Ashstair:
                    return $"Progress: floor {Mathf.Clamp(GameSave.AshstairBestLevel, 0, StackedFrontCatalog.FloorCount)} / {StackedFrontCatalog.FloorCount}";
                default:
                    return GetDef(id).Description;
            }
        }

        static string Count(int current, int target, string noun)
        {
            var shown = Mathf.Clamp(current, 0, Mathf.Max(1, target));
            return $"Progress: {shown:N0} / {target:N0} {noun}";
        }

        static int BestWeaponStat(Func<PlayerClass, int> read)
        {
            var best = 0;
            foreach (PlayerClass playerClass in Enum.GetValues(typeof(PlayerClass)))
                best = Mathf.Max(best, read(playerClass));
            return best;
        }

        public static void EvaluateRoundAchievements(int round)
        {
            for (var i = 0; i < RoundThresholds.Length; i++)
            {
                if (round >= RoundThresholds[i])
                    TryUnlock(RoundTiers[i]);
            }

            if (round >= 100 || GameSave.UnlimitedHighestRoundReached >= 100)
                TryUnlock(AchievementId.RoundPioneer100);
        }

        public static void EvaluateCollectionAchievements()
        {
            if (EquipmentCatalog.OwnedCount() >= 16)
                TryUnlock(AchievementId.GearSixteen);
            EquipmentCatalog.CountOwned(out _, out _, out var relics);
            if (relics >= 3)
                TryUnlock(AchievementId.RelicThree);
        }

        public static void UnlockDungeonDelver() => TryUnlock(AchievementId.DungeonDelver);

        public static void UnlockInsideArcher() => TryUnlock(AchievementId.InsideArcher);

        public static void UnlockTogetherAgain() => TryUnlock(AchievementId.TogetherAgain);

        public static void UnlockDungeonClearer() => TryUnlock(AchievementId.DungeonClearer);

        public static void UnlockCryptClearer() => TryUnlock(AchievementId.CryptClearer);

        public static void UnlockEndlessHorizon() => TryUnlock(AchievementId.EndlessHorizon);

        /// <summary>
        /// Unlocks arsenal achievements for any weapon tier the player has already earned.
        /// Safe to call repeatedly (TryUnlock is idempotent).
        /// </summary>
        public static void EvaluateWeaponTierAchievements()
        {
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Iron))
                TryUnlock(AchievementId.IronArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Steel))
                TryUnlock(AchievementId.SteelArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Copper))
                TryUnlock(AchievementId.CopperArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Silver))
                TryUnlock(AchievementId.SilverArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Gold))
                TryUnlock(AchievementId.GoldArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Cobalt))
                TryUnlock(AchievementId.CobaltArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Platinum))
                TryUnlock(AchievementId.PlatinumArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Adamantine))
                TryUnlock(AchievementId.AdamantineArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Crimson))
                TryUnlock(AchievementId.CrimsonArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Fateful))
                TryUnlock(AchievementId.FatefulArsenal);
            if (WeaponCatalog.AnyClassHasTier(WeaponMaterialTier.Angelic))
                TryUnlock(AchievementId.AngelicArsenal);
        }

        public static string BuildPanelText()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Unlocked {UnlockedCount}/{Catalog.Length}");
            sb.AppendLine($"Each unlock rewards {CompletionGoldReward} gold.");
            sb.AppendLine($"+5% run XP per achievement (now x{AchievementXpMultiplier:0.##}).");
            sb.AppendLine();

            foreach (var def in Catalog)
            {
                var status = IsUnlocked(def.Id) ? "[X]" : "[ ]";
                sb.AppendLine($"{status} {def.Title}");
                sb.AppendLine($"    {def.Description}");
            }

            return sb.ToString();
        }
    }
}