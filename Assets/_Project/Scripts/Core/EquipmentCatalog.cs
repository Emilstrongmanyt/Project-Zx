using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectZx.Core
{
    public enum EquipmentSlot
    {
        Ring,
        Necklace,
        Cape,
        Helm
    }

    public enum EquipmentRarity
    {
        Common,
        Rare,
        Relic
    }

    public enum EquipmentId
    {
        None = 0,
        /// <summary>Admurin fortitude ring — +gold find.</summary>
        FortuneRing = 1,
        /// <summary>Admurin triple gem ring — +damage.</summary>
        PrismRing = 2,
        /// <summary>Admurin hearty necklace — +max HP.</summary>
        JadeNecklace = 3,
        /// <summary>Admurin skull charm necklace — +attack speed.</summary>
        SkullNecklace = 4,
        /// <summary>Admurin nimble ring — +move speed.</summary>
        NimbleRing = 5,
        /// <summary>Admurin protector necklace — +lifesteal.</summary>
        ProtectorNecklace = 6,
        /// <summary>HeroEditor Cotton Cape — damage reduction. Save id kept as WoolCape.</summary>
        WoolCape = 7,
        /// <summary>HeroEditor Heroic Cape — block chance. Save id kept as SentinelCape.</summary>
        SentinelCape = 8,
        /// <summary>HeroEditor Royal Cape — damage. Save id kept as IronweaveCape.</summary>
        IronweaveCape = 9,
        /// <summary>HeroEditor Leather Helm — damage.</summary>
        LeatherHelm = 10,
        /// <summary>HeroEditor Guard Helm — block chance.</summary>
        GuardHelm = 11,
        /// <summary>HeroEditor Falcon Iron Helm — attack speed.</summary>
        IronHelm = 12,
        /// <summary>HeroEditor Heroic Cape 2 — attack speed.</summary>
        GuardianCape = 13,
        /// <summary>Ember-forged ring — crit damage.</summary>
        EmberRing = 14,
        /// <summary>Tide-carved necklace — move speed.</summary>
        TideNecklace = 15,
        /// <summary>Ash-charm amulet — ignite.</summary>
        AshAmulet = 16,
        /// <summary>Hunter helm — light damage reduction.</summary>
        OutriderHelm = 17,
        /// <summary>Elite knight helm — boss damage.</summary>
        BastionHelm = 18,
        BronzeBand = 19,
        SilverSignet = 20,
        EyeRing = 21,
        RoyalLoop = 22,
        GoldChain = 23,
        WarBeads = 24,
        FocusPendant = 25,
        RoadCape = 26,
        WandererCape = 27,
        BatCape = 28,
        VampireCape = 29,
        PathfinderHelm = 30,
        FireHood = 31,
        GraveHood = 32,
        ThornLoop = 33,
        TempestBand = 34,
        MenderLocket = 35,
        HexCharm = 36,
        AegisCape = 37,
        GaleCape = 38,
        WyrmCrown = 39,
        OracleVisor = 40,
        BreachVisor = 41
    }

    public readonly struct EquipmentDef
    {
        public readonly EquipmentId Id;
        public readonly EquipmentSlot Slot;
        public readonly EquipmentRarity Rarity;
        public readonly string DisplayName;
        public readonly string Description;
        public readonly float DamageMultiplier;
        public readonly float GoldFindMultiplier;
        public readonly float AttackSpeedMultiplier;
        public readonly float MoveSpeedMultiplier;
        /// <summary>Additive fraction of damage ignored (0.08 = −8% damage taken).</summary>
        public readonly float DamageReduction;
        /// <summary>Chance 0–1 to fully block an incoming hit.</summary>
        public readonly float BlockChance;
        public readonly int BonusMaxHp;
        public readonly float CritChance;
        /// <summary>Added to the crit multiplier as a fraction (0.20 = +20% crit damage).</summary>
        public readonly float CritDamageAdd;
        public readonly float Lifesteal;
        public readonly float LootRangeMultiplier;
        public readonly float BossDamage;
        public readonly float ExecuteBonus;
        public readonly float ChillDamage;
        public readonly bool Ignites;

        public EquipmentDef(
            EquipmentId id,
            EquipmentSlot slot,
            string displayName,
            string description,
            EquipmentRarity rarity = EquipmentRarity.Common,
            float damageMultiplier = 1f,
            float goldFindMultiplier = 1f,
            float attackSpeedMultiplier = 1f,
            float moveSpeedMultiplier = 1f,
            float damageReduction = 0f,
            float blockChance = 0f,
            int bonusMaxHp = 0,
            float critChance = 0f,
            float critDamageAdd = 0f,
            float lifesteal = 0f,
            float lootRangeMultiplier = 1f,
            float bossDamage = 0f,
            float executeBonus = 0f,
            float chillDamage = 0f,
            bool ignites = false)
        {
            Id = id;
            Slot = slot;
            Rarity = rarity;
            DisplayName = displayName;
            Description = description;
            DamageMultiplier = damageMultiplier;
            GoldFindMultiplier = goldFindMultiplier;
            AttackSpeedMultiplier = attackSpeedMultiplier;
            MoveSpeedMultiplier = moveSpeedMultiplier;
            DamageReduction = damageReduction;
            BlockChance = blockChance;
            BonusMaxHp = bonusMaxHp;
            CritChance = critChance;
            CritDamageAdd = critDamageAdd;
            Lifesteal = lifesteal;
            LootRangeMultiplier = lootRangeMultiplier <= 0f ? 1f : lootRangeMultiplier;
            BossDamage = bossDamage;
            ExecuteBonus = executeBonus;
            ChillDamage = chillDamage;
            Ignites = ignites;
        }
    }

    public static class EquipmentCatalog
    {
        public static readonly EquipmentDef[] All =
        {
            new(EquipmentId.FortuneRing, EquipmentSlot.Ring, "Fortune Ring",
                "+15% gold from kills", EquipmentRarity.Common, goldFindMultiplier: 1.15f),
            new(EquipmentId.PrismRing, EquipmentSlot.Ring, "Prism Ring",
                "+8% damage", EquipmentRarity.Common, damageMultiplier: 1.08f),
            new(EquipmentId.NimbleRing, EquipmentSlot.Ring, "Nimble Ring",
                "+10% move speed", EquipmentRarity.Common, moveSpeedMultiplier: 1.1f),
            new(EquipmentId.BronzeBand, EquipmentSlot.Ring, "Bronze Band",
                "+15% loot range", EquipmentRarity.Common, lootRangeMultiplier: 1.15f),
            new(EquipmentId.SilverSignet, EquipmentSlot.Ring, "Silver Signet",
                "+6% crit chance", EquipmentRarity.Rare, critChance: 0.06f),
            new(EquipmentId.EyeRing, EquipmentSlot.Ring, "Eye Ring",
                "+12% boss damage", EquipmentRarity.Rare, bossDamage: 0.12f),
            new(EquipmentId.EmberRing, EquipmentSlot.Ring, "Ember Ring",
                "+20% crit damage", EquipmentRarity.Relic, critDamageAdd: 0.20f),
            new(EquipmentId.RoyalLoop, EquipmentSlot.Ring, "Royal Loop",
                "−6% damage taken", EquipmentRarity.Relic, damageReduction: 0.06f),

            new(EquipmentId.JadeNecklace, EquipmentSlot.Necklace, "Jade Necklace",
                "+25 Max HP", EquipmentRarity.Common, bonusMaxHp: 25),
            new(EquipmentId.SkullNecklace, EquipmentSlot.Necklace, "Skull Necklace",
                "+10% attack speed", EquipmentRarity.Rare, attackSpeedMultiplier: 1.1f),
            new(EquipmentId.TideNecklace, EquipmentSlot.Necklace, "Tide Necklace",
                "+8% move speed", EquipmentRarity.Rare, moveSpeedMultiplier: 1.08f),
            new(EquipmentId.GoldChain, EquipmentSlot.Necklace, "Gold Chain",
                "+18% gold from kills", EquipmentRarity.Rare, goldFindMultiplier: 1.18f),
            new(EquipmentId.ProtectorNecklace, EquipmentSlot.Necklace, "Protector Necklace",
                "+4% lifesteal", EquipmentRarity.Relic, lifesteal: 0.04f),
            new(EquipmentId.AshAmulet, EquipmentSlot.Necklace, "Ash Amulet",
                "Hits ignite", EquipmentRarity.Relic, ignites: true),
            new(EquipmentId.WarBeads, EquipmentSlot.Necklace, "War Beads",
                "+18% damage vs chilled", EquipmentRarity.Relic, chillDamage: 0.18f),
            new(EquipmentId.FocusPendant, EquipmentSlot.Necklace, "Focus Pendant",
                "+8% damage under 25% HP", EquipmentRarity.Relic, executeBonus: 0.08f),

            new(EquipmentId.WoolCape, EquipmentSlot.Cape, "Cotton Cape",
                "−8% damage taken", EquipmentRarity.Common, damageReduction: 0.08f),
            new(EquipmentId.RoadCape, EquipmentSlot.Cape, "Road Cape",
                "+30 Max HP", EquipmentRarity.Common, bonusMaxHp: 30),
            new(EquipmentId.SentinelCape, EquipmentSlot.Cape, "Heroic Cape",
                "+12% block chance", EquipmentRarity.Rare, blockChance: 0.12f),
            new(EquipmentId.GuardianCape, EquipmentSlot.Cape, "Guardian Cape",
                "+10% attack speed", EquipmentRarity.Rare, attackSpeedMultiplier: 1.10f),
            new(EquipmentId.WandererCape, EquipmentSlot.Cape, "Wanderer Cape",
                "+12% move speed", EquipmentRarity.Rare, moveSpeedMultiplier: 1.12f),
            new(EquipmentId.IronweaveCape, EquipmentSlot.Cape, "Royal Cape",
                "+12% damage", EquipmentRarity.Relic, damageMultiplier: 1.12f),
            new(EquipmentId.BatCape, EquipmentSlot.Cape, "Bat Cape",
                "+20% loot range", EquipmentRarity.Relic, lootRangeMultiplier: 1.20f),
            new(EquipmentId.VampireCape, EquipmentSlot.Cape, "Vampire Cape",
                "+5% lifesteal", EquipmentRarity.Relic, lifesteal: 0.05f),

            new(EquipmentId.LeatherHelm, EquipmentSlot.Helm, "Leather Helm",
                "+8% damage", EquipmentRarity.Common, damageMultiplier: 1.08f),
            new(EquipmentId.OutriderHelm, EquipmentSlot.Helm, "Outrider Helm",
                "−10% damage taken", EquipmentRarity.Common, damageReduction: 0.10f),
            new(EquipmentId.GuardHelm, EquipmentSlot.Helm, "Guard Helm",
                "+12% block chance", EquipmentRarity.Rare, blockChance: 0.12f),
            new(EquipmentId.IronHelm, EquipmentSlot.Helm, "Falcon Iron Helm",
                "+12% attack speed", EquipmentRarity.Rare, attackSpeedMultiplier: 1.12f),
            new(EquipmentId.PathfinderHelm, EquipmentSlot.Helm, "Pathfinder Hood",
                "+10% move speed", EquipmentRarity.Rare, moveSpeedMultiplier: 1.10f),
            new(EquipmentId.BastionHelm, EquipmentSlot.Helm, "Bastion Helm",
                "+15% boss damage", EquipmentRarity.Relic, bossDamage: 0.15f),
            new(EquipmentId.FireHood, EquipmentSlot.Helm, "Fire Hood",
                "+8% crit chance", EquipmentRarity.Relic, critChance: 0.08f),
            new(EquipmentId.GraveHood, EquipmentSlot.Helm, "Grave Hood",
                "+25% crit damage", EquipmentRarity.Relic, critDamageAdd: 0.25f),

            new(EquipmentId.ThornLoop, EquipmentSlot.Ring, "Thorn Loop",
                "Ranged bolts that hit you strike their shooter for 40%. On a Paladin that reflect is 120%, and a blocked hit returns 75% instead of 25%.", EquipmentRarity.Rare),
            new(EquipmentId.TempestBand, EquipmentSlot.Ring, "Tempest Band",
                "Taking damage grants +15% attack speed for 4 seconds", EquipmentRarity.Rare),
            new(EquipmentId.MenderLocket, EquipmentSlot.Necklace, "Mender Locket",
                "Heal 3 HP whenever you defeat an enemy", EquipmentRarity.Rare),
            new(EquipmentId.HexCharm, EquipmentSlot.Necklace, "Hex Charm",
                "25% chance on hit to chill for 1.2 seconds", EquipmentRarity.Rare),
            new(EquipmentId.AegisCape, EquipmentSlot.Cape, "Aegis Cape",
                "20% less damage from enemy projectiles", EquipmentRarity.Rare),
            new(EquipmentId.GaleCape, EquipmentSlot.Cape, "Gale Cape",
                "+16% move speed while under half health", EquipmentRarity.Rare),
            new(EquipmentId.WyrmCrown, EquipmentSlot.Helm, "Wyrm Crown",
                "+6% damage and hits ignite", EquipmentRarity.Rare, damageMultiplier: 1.06f, ignites: true),
            new(EquipmentId.OracleVisor, EquipmentSlot.Helm, "Oracle Visor",
                "+8% crit chance. Critical hits heal 2 HP", EquipmentRarity.Rare, critChance: 0.08f),
            new(EquipmentId.BreachVisor, EquipmentSlot.Helm, "Breach Visor",
                "+12% damage, +18% boss damage, +4% lifesteal", EquipmentRarity.Relic,
                damageMultiplier: 1.12f, bossDamage: 0.18f, lifesteal: 0.04f)
        };

        public static EquipmentDef Get(EquipmentId id)
        {
            for (var i = 0; i < All.Length; i++)
            {
                if (All[i].Id == id) return All[i];
            }

            return default;
        }

        public static bool IsValid(EquipmentId id) => id != EquipmentId.None && Get(id).Id == id;

        public static string RarityLabel(EquipmentRarity rarity) => rarity switch
        {
            EquipmentRarity.Rare => "Rare",
            EquipmentRarity.Relic => "Relic",
            _ => "Common"
        };

        public static Sprite GetIcon(EquipmentId id)
        {
            return id switch
            {
                EquipmentId.FortuneRing => ArtLibrary.FortuneRing,
                EquipmentId.PrismRing => ArtLibrary.PrismRing,
                EquipmentId.NimbleRing => ArtLibrary.NimbleRing,
                EquipmentId.BronzeBand => ArtLibrary.BronzeBand,
                EquipmentId.SilverSignet => ArtLibrary.SilverSignet,
                EquipmentId.EyeRing => ArtLibrary.EyeRing,
                EquipmentId.EmberRing => ArtLibrary.EmberRing,
                EquipmentId.RoyalLoop => ArtLibrary.RoyalLoop,
                EquipmentId.JadeNecklace => ArtLibrary.Necklace,
                EquipmentId.SkullNecklace => ArtLibrary.SkullNecklace,
                EquipmentId.TideNecklace => ArtLibrary.TideNecklace,
                EquipmentId.GoldChain => ArtLibrary.GoldChain,
                EquipmentId.ProtectorNecklace => ArtLibrary.ProtectorNecklace,
                EquipmentId.AshAmulet => ArtLibrary.AshAmulet,
                EquipmentId.WarBeads => ArtLibrary.WarBeads,
                EquipmentId.FocusPendant => ArtLibrary.FocusPendant,
                EquipmentId.WoolCape => ArtLibrary.WoolCape,
                EquipmentId.RoadCape => ArtLibrary.RoadCape,
                EquipmentId.SentinelCape => ArtLibrary.SentinelCape,
                EquipmentId.GuardianCape => ArtLibrary.GuardianCape,
                EquipmentId.WandererCape => ArtLibrary.WandererCape,
                EquipmentId.IronweaveCape => ArtLibrary.IronweaveCape,
                EquipmentId.BatCape => ArtLibrary.BatCape,
                EquipmentId.VampireCape => ArtLibrary.VampireCape,
                EquipmentId.LeatherHelm => ArtLibrary.LeatherHelm,
                EquipmentId.OutriderHelm => ArtLibrary.OutriderHelm,
                EquipmentId.GuardHelm => ArtLibrary.GuardHelm,
                EquipmentId.IronHelm => ArtLibrary.IronHelm,
                EquipmentId.PathfinderHelm => ArtLibrary.PathfinderHelm,
                EquipmentId.BastionHelm => ArtLibrary.BastionHelm,
                EquipmentId.FireHood => ArtLibrary.FireHood,
                EquipmentId.GraveHood => ArtLibrary.GraveHood,
                EquipmentId.ThornLoop => ArtLibrary.ThornLoop,
                EquipmentId.TempestBand => ArtLibrary.TempestBand,
                EquipmentId.MenderLocket => ArtLibrary.MenderLocket,
                EquipmentId.HexCharm => ArtLibrary.HexCharm,
                EquipmentId.AegisCape => ArtLibrary.AegisCape,
                EquipmentId.GaleCape => ArtLibrary.GaleCape,
                EquipmentId.WyrmCrown => ArtLibrary.WyrmCrown,
                EquipmentId.OracleVisor => ArtLibrary.OracleVisor,
                EquipmentId.BreachVisor => ArtLibrary.BreachVisor,
                _ => null
            };
        }

        /// <summary>Any unowned piece. Used when a rarity pool is empty.</summary>
        public static EquipmentId RollRandomDrop() =>
            RollWeighted(_ => 1);

        /// <summary>Trash drops commons. Elites add rares. Bosses can drop relics.</summary>
        public static EquipmentId RollDrop(bool boss, bool elite)
        {
            var rolled = RollWeighted(rarity =>
            {
                if (boss)
                    return rarity switch
                    {
                        EquipmentRarity.Common => 2,
                        EquipmentRarity.Rare => 3,
                        EquipmentRarity.Relic => 2,
                        _ => 0
                    };
                if (elite)
                    return rarity == EquipmentRarity.Relic ? 0 : rarity == EquipmentRarity.Rare ? 2 : 3;
                return rarity == EquipmentRarity.Common ? 1 : 0;
            });
            return rolled != EquipmentId.None ? rolled : RollRandomDrop();
        }

        /// <summary>Chest rummage: unowned common (weight 4) or rare (weight 2). Never a relic.</summary>
        public static EquipmentId RollRummage() =>
            RollWeighted(rarity => rarity switch
            {
                EquipmentRarity.Common => 4,
                EquipmentRarity.Rare => 2,
                _ => 0
            });

        public static int RummageCost => 500 + OwnedCount() * 400;

        public static int OwnedCount()
        {
            var count = 0;
            for (var i = 0; i < All.Length; i++)
            {
                if (GameSave.OwnsEquipment(All[i].Id))
                    count++;
            }

            return count;
        }

        public static void CountOwned(out int common, out int rare, out int relic)
        {
            common = rare = relic = 0;
            for (var i = 0; i < All.Length; i++)
            {
                if (!GameSave.OwnsEquipment(All[i].Id)) continue;
                switch (All[i].Rarity)
                {
                    case EquipmentRarity.Rare: rare++; break;
                    case EquipmentRarity.Relic: relic++; break;
                    default: common++; break;
                }
            }
        }

        /// <summary>Names the small sets currently worn. Empty pieces do not count.</summary>
        public static string GetActiveSetLine()
        {
            var parts = new List<string>(4);
            if (Wearing(EquipmentId.WoolCape) && Wearing(EquipmentId.OutriderHelm))
                parts.Add("Bulwark +3% DR");
            var warpath = PieceCount(EquipmentId.PrismRing, EquipmentId.IronweaveCape, EquipmentId.LeatherHelm);
            if (warpath >= 3) parts.Add("Warpath +8% damage");
            else if (warpath == 2) parts.Add("Warpath +4% damage");
            if (Wearing(EquipmentId.FortuneRing) && Wearing(EquipmentId.GoldChain))
                parts.Add("Fortune +10% gold");
            if (Wearing(EquipmentId.VampireCape) && Wearing(EquipmentId.GraveHood))
                parts.Add("Night +4% lifesteal");
            if (Wearing(EquipmentId.NimbleRing) && Wearing(EquipmentId.WandererCape))
                parts.Add("Swift +4% move");
            return parts.Count == 0 ? "No set bonus" : string.Join(" · ", parts);
        }

        static bool IsChapterBossOnly(EquipmentId id) => id == EquipmentId.BreachVisor;

        static EquipmentId RollWeighted(Func<EquipmentRarity, int> weightFor)
        {
            var total = 0;
            for (var i = 0; i < All.Length; i++)
            {
                if (GameSave.OwnsEquipment(All[i].Id)) continue;
                if (IsChapterBossOnly(All[i].Id)) continue;
                var weight = weightFor(All[i].Rarity) * Scarcity(All[i].Id);
                if (weight > 0) total += weight;
            }

            if (total <= 0) return EquipmentId.None;
            var roll = UnityEngine.Random.Range(0, total);
            for (var i = 0; i < All.Length; i++)
            {
                if (GameSave.OwnsEquipment(All[i].Id)) continue;
                if (IsChapterBossOnly(All[i].Id)) continue;
                var weight = weightFor(All[i].Rarity) * Scarcity(All[i].Id);
                if (weight <= 0) continue;
                if (roll < weight) return All[i].Id;
                roll -= weight;
            }

            return EquipmentId.None;
        }

        static void ForEachEquipped(Action<EquipmentDef> apply)
        {
            ApplyOne(GameSave.EquippedRing, apply);
            ApplyOne(GameSave.EquippedNecklace, apply);
            ApplyOne(GameSave.EquippedCape, apply);
            ApplyOne(GameSave.EquippedHelm, apply);

            static void ApplyOne(EquipmentId id, Action<EquipmentDef> action)
            {
                var def = Get(id);
                if (def.Id != EquipmentId.None)
                    action(ApplyJewelScale(ApplyQuestBoost(def)));
            }
        }

        public const float QuestGearBonusScale = 1.10f;

        public static bool HasQuestGearBoost(EquipmentId id) => id switch
        {
            EquipmentId.RoadCape => GameSave.QuestMirasWardrobeCompleted,
            EquipmentId.WandererCape => GameSave.QuestNessasLongBrewCompleted,
            EquipmentId.SilverSignet => GameSave.QuestGarricksEdgeCompleted,
            EquipmentId.PathfinderHelm => GameSave.QuestTovesDepthsCompleted,
            EquipmentId.BatCape => GameSave.QuestBrensLongWatchCompleted,
            _ => false
        };

        public static string Describe(EquipmentDef def)
        {
            if (def.Id == EquipmentId.None || !HasQuestGearBoost(def.Id))
                return def.Description;
            var boosted = ApplyQuestBoost(def);
            return boosted.Id switch
            {
                EquipmentId.RoadCape => $"+{boosted.BonusMaxHp} Max HP",
                EquipmentId.WandererCape => $"+{FormatPercent(boosted.MoveSpeedMultiplier - 1f)} move speed",
                EquipmentId.SilverSignet => $"+{FormatPercent(boosted.CritChance)} crit chance",
                EquipmentId.PathfinderHelm => $"+{FormatPercent(boosted.MoveSpeedMultiplier - 1f)} move speed",
                EquipmentId.BatCape => $"+{FormatPercent(boosted.LootRangeMultiplier - 1f)} loot range",
                _ => def.Description
            };
        }

        static string FormatPercent(float fraction)
        {
            var tenths = Mathf.Round(fraction * 1000f) / 10f;
            if (Mathf.Abs(tenths - Mathf.Round(tenths)) < 0.05f)
                return Mathf.RoundToInt(tenths).ToString();
            return tenths.ToString("0.0");
        }

        static float ScaleBonusMultiplier(float value, float scale = QuestGearBonusScale) =>
            value <= 1f ? value : 1f + (value - 1f) * scale;

        static float ScaleAdditive(float value, float scale = QuestGearBonusScale) =>
            value <= 0f ? value : value * scale;

        static int ScaleHp(int value, float scale = QuestGearBonusScale) =>
            value <= 0 ? value : Mathf.RoundToInt(value * scale);

        public const float JewelStatBonus = 0.10f;

        /// <summary>Each socket adds 10% of this piece's own bonuses. Five jewels is +50%.</summary>
        static EquipmentDef ApplyJewelScale(EquipmentDef def)
        {
            var count = GameSave.JewelsOn(def.Id);
            if (count <= 0) return def;
            var scale = 1f + JewelStatBonus * count;
            return new EquipmentDef(
                def.Id,
                def.Slot,
                def.DisplayName,
                def.Description,
                def.Rarity,
                ScaleBonusMultiplier(def.DamageMultiplier, scale),
                ScaleBonusMultiplier(def.GoldFindMultiplier, scale),
                ScaleBonusMultiplier(def.AttackSpeedMultiplier, scale),
                ScaleBonusMultiplier(def.MoveSpeedMultiplier, scale),
                ScaleAdditive(def.DamageReduction, scale),
                ScaleAdditive(def.BlockChance, scale),
                ScaleHp(def.BonusMaxHp, scale),
                ScaleAdditive(def.CritChance, scale),
                ScaleAdditive(def.CritDamageAdd, scale),
                ScaleAdditive(def.Lifesteal, scale),
                ScaleBonusMultiplier(def.LootRangeMultiplier, scale),
                ScaleAdditive(def.BossDamage, scale),
                ScaleAdditive(def.ExecuteBonus, scale),
                ScaleAdditive(def.ChillDamage, scale),
                def.Ignites);
        }

        static EquipmentDef ApplyQuestBoost(EquipmentDef def)
        {
            if (!HasQuestGearBoost(def.Id)) return def;
            return new EquipmentDef(
                def.Id,
                def.Slot,
                def.DisplayName,
                def.Description,
                def.Rarity,
                ScaleBonusMultiplier(def.DamageMultiplier),
                ScaleBonusMultiplier(def.GoldFindMultiplier),
                ScaleBonusMultiplier(def.AttackSpeedMultiplier),
                ScaleBonusMultiplier(def.MoveSpeedMultiplier),
                ScaleAdditive(def.DamageReduction),
                ScaleAdditive(def.BlockChance),
                ScaleHp(def.BonusMaxHp),
                ScaleAdditive(def.CritChance),
                ScaleAdditive(def.CritDamageAdd),
                ScaleAdditive(def.Lifesteal),
                ScaleBonusMultiplier(def.LootRangeMultiplier),
                ScaleAdditive(def.BossDamage),
                ScaleAdditive(def.ExecuteBonus),
                ScaleAdditive(def.ChillDamage),
                def.Ignites);
        }

        static bool Wearing(EquipmentId id) =>
            GameSave.EquippedRing == id
            || GameSave.EquippedNecklace == id
            || GameSave.EquippedCape == id
            || GameSave.EquippedHelm == id;

        static int PieceCount(params EquipmentId[] ids)
        {
            var count = 0;
            for (var i = 0; i < ids.Length; i++)
            {
                if (Wearing(ids[i])) count++;
            }

            return count;
        }

        public static float CombinedDamageMultiplier()
        {
            var m = 1f;
            ForEachEquipped(d => m *= d.DamageMultiplier);
            var warpath = PieceCount(EquipmentId.PrismRing, EquipmentId.IronweaveCape, EquipmentId.LeatherHelm);
            if (warpath >= 3) m *= 1.08f;
            else if (warpath == 2) m *= 1.04f;
            return m;
        }

        public static float CombinedGoldFindMultiplier()
        {
            var m = 1f;
            ForEachEquipped(d => m *= d.GoldFindMultiplier);
            if (Wearing(EquipmentId.FortuneRing) && Wearing(EquipmentId.GoldChain))
                m *= 1.10f;
            return m;
        }

        public static float CombinedAttackSpeedMultiplier()
        {
            var m = 1f;
            ForEachEquipped(d => m *= d.AttackSpeedMultiplier);
            return m;
        }

        public static float CombinedMoveSpeedMultiplier()
        {
            var m = 1f;
            ForEachEquipped(d => m *= d.MoveSpeedMultiplier);
            if (Wearing(EquipmentId.NimbleRing) && Wearing(EquipmentId.WandererCape))
                m *= 1.04f;
            return m;
        }

        /// <summary>Sum of equipped additive damage reduction, including Bulwark.</summary>
        public static float CombinedDamageReduction()
        {
            var r = 0f;
            ForEachEquipped(d => r += d.DamageReduction);
            if (Wearing(EquipmentId.WoolCape) && Wearing(EquipmentId.OutriderHelm))
                r += 0.03f;
            return r;
        }

        /// <summary>Sum of equipped block chance (capped elsewhere at combat time).</summary>
        public static float CombinedBlockChance()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.BlockChance);
            return c;
        }

        public static int CombinedBonusMaxHp()
        {
            var hp = 0;
            ForEachEquipped(d => hp += d.BonusMaxHp);
            return hp;
        }

        public static float CombinedCritChance()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.CritChance);
            return c;
        }

        public static float CombinedCritDamageAdd()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.CritDamageAdd);
            return c;
        }

        public static float CombinedLifesteal()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.Lifesteal);
            if (Wearing(EquipmentId.VampireCape) && Wearing(EquipmentId.GraveHood))
                c += 0.04f;
            return c;
        }

        public static float CombinedLootRangeMultiplier()
        {
            var m = 1f;
            ForEachEquipped(d => m *= d.LootRangeMultiplier);
            return m;
        }

        public static float CombinedBossDamageBonus()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.BossDamage);
            return c;
        }

        public static float CombinedExecuteBonus()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.ExecuteBonus);
            return c;
        }

        public static float CombinedChillDamageBonus()
        {
            var c = 0f;
            ForEachEquipped(d => c += d.ChillDamage);
            return c;
        }

        public static bool CombinedIgnites()
        {
            var ignites = false;
            ForEachEquipped(d => ignites |= d.Ignites);
            return ignites;
        }

        /// <summary>Newer named pieces are half as likely as other gear of the same rarity.</summary>
        public static int Scarcity(EquipmentId id) => id switch
        {
            EquipmentId.ThornLoop or EquipmentId.TempestBand
                or EquipmentId.MenderLocket or EquipmentId.HexCharm
                or EquipmentId.AegisCape or EquipmentId.GaleCape
                or EquipmentId.WyrmCrown or EquipmentId.OracleVisor => 1,
            _ => 2
        };

        public static float CombinedProjectileReduction() =>
            Wearing(EquipmentId.AegisCape) ? 0.20f : 0f;

        public static float ProjectileThornsFraction() =>
            Wearing(EquipmentId.ThornLoop) ? 0.40f : 0f;

        public static int HealOnKillAmount() =>
            Wearing(EquipmentId.MenderLocket) ? 3 : 0;

        public static bool HasTempestBand() => Wearing(EquipmentId.TempestBand);

        public const float TempestAttackSpeed = 1.15f;

        public static float LowHealthMoveMultiplier(float hpRatio) =>
            hpRatio <= 0.5f && Wearing(EquipmentId.GaleCape) ? 1.16f : 1f;

        public static float HexChillChance() =>
            Wearing(EquipmentId.HexCharm) ? 0.25f : 0f;

        public static int CritHealAmount() =>
            Wearing(EquipmentId.OracleVisor) ? 2 : 0;
    }
}
