namespace ProjectZx.Core
{
    /// <summary>
    /// Weapon material tiers (Admurin armory sets). Higher tiers swap sprites and grant
    /// damage + attack-speed perks. Unlocks are per class; players equip any unlocked tier
    /// from Build Loadout (defaults to the highest unlocked).
    /// </summary>
    public enum WeaponMaterialTier
    {
        Wooden = 0,
        Iron = 1,
        Steel = 2,
        Copper = 3,
        Silver = 4,
        Gold = 5,
        Cobalt = 6,
        Platinum = 7,
        Adamantine = 8,
        Crimson = 9,
        /// <summary>Unlimited R100 capstone — AOE splash. Highest equipped tier.</summary>
        Fateful = 10,
        /// <summary>Shipped art set; reserved for a future intermediate unlock.</summary>
        Altair = 11,
        /// <summary>Endless Front round 50. Same damage and attack speed as Gold.</summary>
        Angelic = 12
    }

    /// <summary>
    /// Per-class weapon upgrades. Progress with a bat only upgrades Batter weapons, etc.
    /// Iron = Ironvault R30 with that class; Unlimited R20–R100 for most materials;
    /// Gold = 50,000 kills with that weapon type.
    /// </summary>
    public static class WeaponCatalog
    {
        public const int IronUnlockDungeonRound = 30;
        public const int SteelUnlockUnlimitedRound = 20;
        public const int GoldUnlockKills = 50000;

        /// <summary>
        /// Order players should chase. Angelic is the Endless Front step after Silver.
        /// Gold is a side path at the same power. Altair is a quest relic, not a step.
        /// </summary>
        static readonly WeaponMaterialTier[] ProgressionLadder =
        {
            WeaponMaterialTier.Wooden,
            WeaponMaterialTier.Iron,
            WeaponMaterialTier.Steel,
            WeaponMaterialTier.Copper,
            WeaponMaterialTier.Silver,
            WeaponMaterialTier.Angelic,
            WeaponMaterialTier.Gold,
            WeaponMaterialTier.Cobalt,
            WeaponMaterialTier.Platinum,
            WeaponMaterialTier.Adamantine,
            WeaponMaterialTier.Crimson,
            WeaponMaterialTier.Fateful
        };

        public const float AoeSplashRadius = 1.85f;
        public const float AoeSplashDamageFraction = 0.45f;

        /// <summary>+20% damage per tier step above Wooden (additive on base).</summary>
        public const float DamageBonusPerTier = 0.20f;
        /// <summary>+2.5% attack speed per tier step above Wooden.</summary>
        public const float AttackSpeedBonusPerTier = 0.025f;

        static PlayerClass ActiveClass =>
            GameSessionContext.SelectedClass;

        /// <summary>Highest material unlocked for the active run / selected class weapon.</summary>
        public static WeaponMaterialTier GetUnlockedTier() =>
            GetUnlockedTier(ActiveClass);

        public static WeaponMaterialTier GetUnlockedTier(PlayerClass playerClass)
        {
            GameSave.EnsureWeaponProgressMigrated();

            var best = WeaponMaterialTier.Wooden;
            var bestIndex = TierIndex(best);
            for (var i = 0; i < ProgressionLadder.Length; i++)
            {
                var tier = ProgressionLadder[i];
                if (!IsTierUnlocked(playerClass, tier)) continue;
                var index = TierIndex(tier);
                if (index < bestIndex) continue;
                bestIndex = index;
                best = tier;
            }

            return best;
        }

        public static bool IsIronUnlocked() => IsIronUnlocked(ActiveClass);

        public static bool IsIronUnlocked(PlayerClass playerClass) =>
            GameSave.GetWeaponDungeonBest(playerClass) >= IronUnlockDungeonRound;

        public static bool IsGoldUnlocked(PlayerClass playerClass) =>
            GameSave.GetWeaponKillCount(playerClass) >= GoldUnlockKills;

        /// <summary>Currently equipped material (clamped to unlocks).</summary>
        public static WeaponMaterialTier GetEquippedTier() =>
            GetEquippedTier(ActiveClass);

        public static WeaponMaterialTier GetEquippedTier(PlayerClass playerClass) =>
            GameSave.GetEquippedWeaponTier(playerClass);

        public static bool IsTierUnlocked(PlayerClass playerClass, WeaponMaterialTier tier)
        {
            if (playerClass == PlayerClass.Elementalist)
                return tier == WeaponMaterialTier.Wooden;
            if (tier == WeaponMaterialTier.Altair)
                return GameSave.AltairUnlocked;

            EnsureProgress(playerClass);
            return tier switch
            {
                WeaponMaterialTier.Wooden => true,
                WeaponMaterialTier.Iron => IsIronUnlocked(playerClass),
                WeaponMaterialTier.Gold => IsGoldUnlocked(playerClass),
                _ => MeetsUnlimitedRound(playerClass, tier)
            };
        }

        static void EnsureProgress(PlayerClass playerClass) =>
            GameSave.EnsureWeaponProgressMigrated();

        /// <summary>Unlocked tiers for the class, low → high (for loadout cycling).</summary>
        public static System.Collections.Generic.List<WeaponMaterialTier> GetSelectableTiers(
            PlayerClass playerClass)
        {
            var list = new System.Collections.Generic.List<WeaponMaterialTier>(12);
            foreach (WeaponMaterialTier t in System.Enum.GetValues(typeof(WeaponMaterialTier)))
            {
                if (IsTierUnlocked(playerClass, t))
                    list.Add(t);
            }

            list.Sort((a, b) =>
            {
                var byPower = TierIndex(a).CompareTo(TierIndex(b));
                return byPower != 0 ? byPower : ((int)a).CompareTo((int)b);
            });
            return list;
        }

        public static bool HasAoeSplash() => HasAoeSplash(ActiveClass);

        public static bool HasAoeSplash(PlayerClass playerClass) =>
            playerClass != PlayerClass.Elementalist
            && GetEquippedTier(playerClass) == WeaponMaterialTier.Fateful;

        /// <summary>True if any weapon class has this exact material unlocked.</summary>
        public static bool AnyClassHasTier(WeaponMaterialTier tier)
        {
            foreach (PlayerClass c in System.Enum.GetValues(typeof(PlayerClass)))
            {
                if (c == PlayerClass.Elementalist) continue;
                if (IsTierUnlocked(c, tier))
                    return true;
            }

            return false;
        }

        /// <summary>Power rank for damage and attack speed. Angelic matches Gold. Altair matches Fateful.</summary>
        public static int TierIndex(WeaponMaterialTier tier)
        {
            if (tier == WeaponMaterialTier.Altair)
                return (int)WeaponMaterialTier.Fateful;
            if (tier == WeaponMaterialTier.Angelic)
                return (int)WeaponMaterialTier.Gold;
            return (int)tier;
        }

        static bool MasteryUnlocked(PlayerClass playerClass, WeaponMaterialTier tier) =>
            playerClass != PlayerClass.Elementalist && IsTierUnlocked(playerClass, tier);

        /// <summary>Iron +8% boss damage. Angelic replaces it with +14%. Kept once unlocked.</summary>
        public static float MasteryBossDamageBonus(PlayerClass playerClass)
        {
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Angelic)) return 0.14f;
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Iron)) return 0.08f;
            return 0f;
        }

        /// <summary>Steel +4% crit chance. Silver replaces it with +6%.</summary>
        public static float MasteryCritChance(PlayerClass playerClass)
        {
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Silver)) return 0.06f;
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Steel)) return 0.04f;
            return 0f;
        }

        /// <summary>Copper +2% lifesteal. Platinum replaces it with +4%.</summary>
        public static float MasteryLifesteal(PlayerClass playerClass)
        {
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Platinum)) return 0.04f;
            if (MasteryUnlocked(playerClass, WeaponMaterialTier.Copper)) return 0.02f;
            return 0f;
        }

        /// <summary>Gold's +25% gold found stays on the class after a stronger weapon is equipped.</summary>
        public static float MasteryGoldFindMultiplier(PlayerClass playerClass) =>
            MasteryUnlocked(playerClass, WeaponMaterialTier.Gold) ? 1.25f : 1f;

        /// <summary>Cobalt: +12% damage against chilled enemies.</summary>
        public static float MasteryChillDamageBonus(PlayerClass playerClass) =>
            MasteryUnlocked(playerClass, WeaponMaterialTier.Cobalt) ? 0.12f : 0f;

        /// <summary>Adamantine: 5% damage reduction applied after the talent and armor cap.</summary>
        public static float MasteryPostCapDamageReduction(PlayerClass playerClass) =>
            MasteryUnlocked(playerClass, WeaponMaterialTier.Adamantine) ? 0.05f : 0f;

        /// <summary>Crimson ignites hits unless Flame Enchant is already burning them.</summary>
        public static bool MasteryIgnites(PlayerClass playerClass) =>
            MasteryUnlocked(playerClass, WeaponMaterialTier.Crimson);

        public static string GetTierName(WeaponMaterialTier tier) => tier switch
        {
            WeaponMaterialTier.Fateful => "Fateful",
            WeaponMaterialTier.Angelic => "Angelic",
            WeaponMaterialTier.Altair => "Altair",
            WeaponMaterialTier.Crimson => "Crimson",
            WeaponMaterialTier.Adamantine => "Adamantine",
            WeaponMaterialTier.Platinum => "Platinum",
            WeaponMaterialTier.Cobalt => "Cobalt",
            WeaponMaterialTier.Gold => "Gold",
            WeaponMaterialTier.Silver => "Silver",
            WeaponMaterialTier.Copper => "Copper",
            WeaponMaterialTier.Steel => "Steel",
            WeaponMaterialTier.Iron => "Iron",
            _ => "Wooden"
        };

        public static string GetPerkSummary(WeaponMaterialTier tier)
        {
            if (tier == WeaponMaterialTier.Wooden) return "Base weapons. No quality yet.";
            if (tier == WeaponMaterialTier.Altair)
            {
                var dmgA = RoundPct(DamageMultiplier(tier) - 1f);
                var aspdA = RoundPct(AttackSpeedMultiplier(tier) - 1f);
                return $"Ash Crown relic — Fateful power (+{dmgA}% dmg, +{aspdA}% AS), Altair look. No splash. Earlier qualities stay.";
            }

            var dmg = RoundPct(DamageMultiplier(tier) - 1f);
            var aspd = RoundPct(AttackSpeedMultiplier(tier) - 1f);
            // Combat AOE is HasAoeSplash only when equipped == Fateful (not Altair/Angelic).
            var aoe = tier == WeaponMaterialTier.Fateful ? ", AOE splash while equipped" : "";
            return $"+{dmg}% damage, +{aspd}% attack speed{aoe}. {QualityLine(tier)} Earlier qualities stay.";
        }

        static string QualityLine(WeaponMaterialTier tier) => tier switch
        {
            WeaponMaterialTier.Iron => "Quality: +8% boss damage.",
            WeaponMaterialTier.Steel => "Quality: +4% crit chance.",
            WeaponMaterialTier.Copper => "Quality: +2% lifesteal.",
            WeaponMaterialTier.Silver => "Quality: +6% crit chance (replaces Steel).",
            WeaponMaterialTier.Angelic => "Quality: +14% boss damage (replaces Iron).",
            WeaponMaterialTier.Gold => "Quality: +25% gold found.",
            WeaponMaterialTier.Cobalt => "Quality: +12% damage vs chilled.",
            WeaponMaterialTier.Platinum => "Quality: +4% lifesteal (replaces Copper).",
            WeaponMaterialTier.Adamantine => "Quality: 5% damage reduction after other defense.",
            WeaponMaterialTier.Crimson => "Quality: hits ignite.",
            WeaponMaterialTier.Fateful => "Quality: splash only while Fateful is equipped.",
            _ => "Quality: none."
        };

        static int RoundPct(float fraction) =>
            (int)System.Math.Round(fraction * 100f);

        public static float DamageMultiplier(WeaponMaterialTier tier) =>
            1f + TierIndex(tier) * DamageBonusPerTier;

        public static float AttackSpeedMultiplier(WeaponMaterialTier tier) =>
            1f + TierIndex(tier) * AttackSpeedBonusPerTier;

        /// <summary>Weapon materials do not modify attack range.</summary>
        public static float AttackRangeMultiplier(WeaponMaterialTier tier) => 1f;

        public static float DamageMultiplier() => DamageMultiplier(ActiveClass);
        public static float DamageMultiplier(PlayerClass playerClass) =>
            playerClass == PlayerClass.Elementalist ? 1f : DamageMultiplier(GetEquippedTier(playerClass));

        public static float AttackSpeedMultiplier() => AttackSpeedMultiplier(ActiveClass);
        public static float AttackSpeedMultiplier(PlayerClass playerClass) =>
            playerClass == PlayerClass.Elementalist ? 1f : AttackSpeedMultiplier(GetEquippedTier(playerClass));

        public static float AttackRangeMultiplier() => 1f;

        static string MaterialSuffix(WeaponMaterialTier tier) => tier switch
        {
            WeaponMaterialTier.Iron => "iron",
            WeaponMaterialTier.Steel => "steel",
            WeaponMaterialTier.Copper => "copper",
            WeaponMaterialTier.Silver => "silver",
            WeaponMaterialTier.Gold => "gold",
            WeaponMaterialTier.Cobalt => "cobalt",
            WeaponMaterialTier.Platinum => "platinum",
            WeaponMaterialTier.Adamantine => "adamantine",
            WeaponMaterialTier.Crimson => "crimson",
            WeaponMaterialTier.Altair => "altair",
            WeaponMaterialTier.Angelic => "angelic",
            WeaponMaterialTier.Fateful => "fateful",
            _ => null
        };

        public static string GetResourceName(PlayerClass playerClass, WeaponMaterialTier tier)
        {
            if (playerClass == PlayerClass.Elementalist) return string.Empty;
            var baseName = playerClass switch
            {
                PlayerClass.Batter => "weapon_bat",
                PlayerClass.Spearman => "weapon_spear",
                PlayerClass.Bowman => "weapon_bow",
                PlayerClass.Magician => "weapon_staff",
                PlayerClass.Samurai => "weapon_katana",
                _ => "weapon_bat"
            };

            // Samurai has no wooden set — Iron_Weapon22 is the base art through Iron tier.
            if (playerClass == PlayerClass.Samurai && tier <= WeaponMaterialTier.Iron)
                return "Items/Admurin/weapon_katana";

            var suffix = MaterialSuffix(tier);
            if (string.IsNullOrEmpty(suffix))
                return $"Items/Admurin/{baseName}";

            return $"Items/Admurin/{baseName}_{suffix}";
        }

        public static string GetResourceName(PlayerClass playerClass) =>
            GetResourceName(playerClass, GetEquippedTier(playerClass));

        public static string GetClassDisplayName(PlayerClass playerClass) => playerClass switch
        {
            PlayerClass.Spearman => "Spearman",
            PlayerClass.Bowman => "Bowman",
            PlayerClass.Magician => "Magician",
            PlayerClass.Samurai => "Samurai",
            PlayerClass.Paladin => "Paladin",
            PlayerClass.Elementalist => "Elementalist",
            _ => "Batter"
        };

        /// <summary>
        /// Banner when a new Unlimited material tier unlocks for the class that earned it.
        /// </summary>
        public static string TryNotifyUnlimitedTierUnlock(
            PlayerClass playerClass, int previousBest, int newBest)
        {
            string best = null;
            var bestRound = -1;
            var weapon = GetClassDisplayName(playerClass);

            void Consider(int round, string message)
            {
                if (previousBest < round && newBest >= round && round >= bestRound)
                {
                    bestRound = round;
                    best = message;
                }
            }

            if (playerClass == PlayerClass.Elementalist) return null;
            Consider(20, $"{weapon} Steel unlocked! (+40% damage, +5% attack speed)");
            Consider(30, $"{weapon} Copper unlocked!");
            Consider(40, $"{weapon} Silver unlocked!");
            Consider(50, $"{weapon} Angelic unlocked! (+100% damage, +12.5% attack speed)");
            // Gold is kill-based, at the same power as Angelic.
            Consider(60, $"{weapon} Cobalt unlocked!");
            Consider(70, $"{weapon} Platinum unlocked!");
            Consider(80, $"{weapon} Adamantine unlocked!");
            Consider(90, $"{weapon} Crimson unlocked!");
            Consider(100, $"{weapon} Fateful unlocked! (+AOE splash on hit)");
            return best;
        }

        public static string TryNotifyDungeonIronUnlock(
            PlayerClass playerClass, int previousBest, int newBest)
        {
            if (playerClass == PlayerClass.Elementalist) return null;
            if (previousBest < IronUnlockDungeonRound && newBest >= IronUnlockDungeonRound)
                return $"{GetClassDisplayName(playerClass)} Iron unlocked! (+20% damage, +2.5% attack speed)";
            return null;
        }

        public static string TryNotifyGoldUnlock(PlayerClass playerClass, int previousKills, int newKills)
        {
            if (playerClass == PlayerClass.Elementalist) return null;
            if (previousKills < GoldUnlockKills && newKills >= GoldUnlockKills)
                return $"{GetClassDisplayName(playerClass)} Gold unlocked! (+25% gold found, kept on stronger weapons)";
            return null;
        }

        /// <summary>Endless Front round that unlocks this material, or 0 when the tier uses another rule.</summary>
        public static int UnlimitedUnlockRound(WeaponMaterialTier tier) => tier switch
        {
            WeaponMaterialTier.Steel => SteelUnlockUnlimitedRound,
            WeaponMaterialTier.Copper => 30,
            WeaponMaterialTier.Silver => 40,
            WeaponMaterialTier.Angelic => 50,
            WeaponMaterialTier.Cobalt => 60,
            WeaponMaterialTier.Platinum => 70,
            WeaponMaterialTier.Adamantine => 80,
            WeaponMaterialTier.Crimson => 90,
            WeaponMaterialTier.Fateful => 100,
            _ => 0
        };

        static bool MeetsUnlimitedRound(PlayerClass playerClass, WeaponMaterialTier tier)
        {
            var round = UnlimitedUnlockRound(tier);
            return round > 0 && GameSave.GetWeaponUnlimitedBest(playerClass) >= round;
        }

        /// <summary>
        /// Next material that is stronger than the highest one already unlocked.
        /// A skipped Gold tier is reported separately so it is not presented as the upgrade.
        /// </summary>
        public static bool TryGetNextTier(PlayerClass playerClass, out WeaponMaterialTier tier)
        {
            if (playerClass == PlayerClass.Elementalist)
            {
                tier = WeaponMaterialTier.Wooden;
                return false;
            }

            GameSave.EnsureWeaponProgressMigrated();
            for (var i = 0; i < ProgressionLadder.Length; i++)
            {
                var step = ProgressionLadder[i];
                if (step == WeaponMaterialTier.Gold) continue;
                if (IsTierUnlocked(playerClass, step)) continue;
                tier = step;
                return true;
            }

            tier = WeaponMaterialTier.Fateful;
            return false;
        }

        /// <summary>Short in-run line for rounds 10, 20, and 30. Does not replace GetNextStepLine.</summary>
        public static string GetRunWeaponMilestone(PlayerClass playerClass)
        {
            if (playerClass == PlayerClass.Elementalist) return null;
            if (!TryGetNextTier(playerClass, out var next)) return null;
            return $"Next weapon: {GetTierName(next)} — {ShortRequirement(next)}.";
        }

        /// <summary>One sentence: the next stronger material and exactly how this class earns it.</summary>
        public static string GetNextStepLine(PlayerClass playerClass)
        {
            if (playerClass == PlayerClass.Elementalist)
                return "No weapon path. The three elements are the class.";
            if (!TryGetNextTier(playerClass, out var next))
                return "Weapon path complete — Fateful is the last material for this class.";

            return $"Next: {GetTierName(next)} — {GetUnlockInstruction(playerClass, next)}";
        }

        /// <summary>Loadout block: equipped perk, the next step, and the step after that.</summary>
        public static string GetLoadoutProgressText(PlayerClass playerClass)
        {
            if (playerClass == PlayerClass.Elementalist)
                return "No weapon. Fireball, Ice Boomerang, and Thunder Strike cast on their own.";
            var equipped = GetEquippedTier(playerClass);
            var text = $"Equipped: {GetTierName(equipped)} · {GetPerkSummary(equipped)}\n{GetNextStepLine(playerClass)}";
            if (TryGetNextTier(playerClass, out var next))
            {
                var after = GetStepAfter(next);
                if (after.HasValue)
                    text += $"\nAfter that: {GetTierName(after.Value)} — {ShortRequirement(after.Value)}.";
            }

            var goldNote = GetSkippedGoldNote(playerClass);
            if (!string.IsNullOrEmpty(goldNote))
                text += $"\n{goldNote}";
            return text;
        }

        public static string GetUnlockProgressSummary(PlayerClass playerClass) =>
            GetLoadoutProgressText(playerClass);

        static WeaponMaterialTier? GetStepAfter(WeaponMaterialTier tier)
        {
            var index = System.Array.IndexOf(ProgressionLadder, tier);
            for (var i = index + 1; i < ProgressionLadder.Length; i++)
            {
                if (ProgressionLadder[i] == WeaponMaterialTier.Gold) continue;
                return ProgressionLadder[i];
            }

            return null;
        }

        static string GetSkippedGoldNote(PlayerClass playerClass)
        {
            if (playerClass == PlayerClass.Elementalist || IsGoldUnlocked(playerClass)) return null;
            if (!IsTierUnlocked(playerClass, WeaponMaterialTier.Silver)
                && !IsTierUnlocked(playerClass, WeaponMaterialTier.Angelic))
                return null;

            var kills = GameSave.GetWeaponKillCount(playerClass);
            var progress = $"{kills:N0} / {GoldUnlockKills:N0}";
            if (TierIndex(GetUnlockedTier(playerClass)) <= TierIndex(WeaponMaterialTier.Gold))
                return $"Gold is a side path ({progress} kills) at Angelic power, and keeps +25% gold found.";

            return $"Gold is still open ({progress} kills). It matches Angelic power and keeps +25% gold found.";
        }

        static string ShortRequirement(WeaponMaterialTier tier)
        {
            if (tier == WeaponMaterialTier.Iron)
                return $"Ironvault round {IronUnlockDungeonRound} with this class";
            if (tier == WeaponMaterialTier.Gold)
                return $"{GoldUnlockKills:N0} kills with this class";
            var round = UnlimitedUnlockRound(tier);
            if (round > 0)
                return $"Endless Front round {round} with this class";
            return GetTierName(tier);
        }

        static string GetUnlockInstruction(PlayerClass playerClass, WeaponMaterialTier tier)
        {
            var who = GetClassDisplayName(playerClass);
            if (tier == WeaponMaterialTier.Iron)
            {
                if (!GameSave.DungeonMapUnlocked)
                    return $"Ironvault is locked. Clear the Warded Halls gateway, then reach round {IronUnlockDungeonRound} there as {who}.";

                var best = GameSave.GetWeaponDungeonBest(playerClass);
                return $"Reach Ironvault round {IronUnlockDungeonRound} as {who} (best R{best}). Other classes do not count.";
            }

            if (tier == WeaponMaterialTier.Gold)
            {
                var kills = GameSave.GetWeaponKillCount(playerClass);
                return $"Defeat {GoldUnlockKills:N0} enemies as {who} ({kills:N0} / {GoldUnlockKills:N0}).";
            }

            var round = UnlimitedUnlockRound(tier);
            if (round <= 0)
                return $"Unlock {GetTierName(tier)} as {who}.";

            if (!GameSave.UnlimitedMapUnlocked)
                return $"The Endless Front is locked. Clear Silent Ossuary round 50, then reach round {round} there as {who}.";

            var frontBest = GameSave.GetWeaponUnlimitedBest(playerClass);
            return $"Reach Endless Front round {round} as {who} (best R{frontBest}). Other classes do not count.";
        }

        public static string GetUnlockProgressSummary() =>
            GetUnlockProgressSummary(ActiveClass);
    }
}
