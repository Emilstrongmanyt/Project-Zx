using UnityEngine;

namespace ProjectZx.Waves
{
    /// <summary>Defaults to None so survival bosses stay on the old path when this is stored later.</summary>
    public enum StackedBossId
    {
        None = 0,
        KilnWarden = 1,
        AshMaul = 2,
        AshHerald = 3,
        CinderMaul = 4,
        ChoirOfCinders = 5,
        IronOssuary = 6,
        GraveBell = 7,
        AshRevenant = 8,
        CinderWyrm = 9,
        CrownWarden = 10,
        LastEmber = 11
    }

    /// <summary>HP, contact attack, and move speed before MovePaceScale. Assigned directly, not via Initialize.</summary>
    public readonly struct StackedFrontStatRow
    {
        public readonly int Hp;
        public readonly int Attack;
        public readonly float Speed;

        public StackedFrontStatRow(int hp, int attack, float speed)
        {
            Hp = hp;
            Attack = attack;
            Speed = speed;
        }
    }

    public readonly struct StackedBossHome
    {
        public readonly StackedBossId Id;
        public readonly Vector2 Home;
        public readonly StackedFrontStatRow Stats;

        public StackedBossHome(StackedBossId id, Vector2 home, StackedFrontStatRow stats)
        {
            Id = id;
            Home = home;
            Stats = stats;
        }
    }

    public readonly struct StackedFrontFloor
    {
        public readonly int Level;
        public readonly string Name;
        public readonly int RegularCount;
        public readonly int OuterWidth;
        public readonly int OuterHeight;
        public readonly Vector2 PlayableHalf;
        public readonly Vector2 Entry;
        public readonly Vector2 Exit;
        /// <summary>Round number fed to Die payouts only. Not a survival round and not a stat input.</summary>
        public readonly int LootAliasRound;
        public readonly int LivingNonBossCap;
        public readonly StackedFrontStatRow Regular;
        public readonly StackedBossHome[] Bosses;

        public StackedFrontFloor(
            int level,
            string name,
            int regularCount,
            int outerWidth,
            int outerHeight,
            Vector2 playableHalf,
            Vector2 entry,
            Vector2 exit,
            int lootAliasRound,
            int livingNonBossCap,
            StackedFrontStatRow regular,
            StackedBossHome[] bosses)
        {
            Level = level;
            Name = name;
            RegularCount = regularCount;
            OuterWidth = outerWidth;
            OuterHeight = outerHeight;
            PlayableHalf = playableHalf;
            Entry = entry;
            Exit = exit;
            LootAliasRound = lootAliasRound;
            LivingNonBossCap = livingNonBossCap;
            Regular = regular;
            Bosses = bosses;
        }
    }

    /// <summary>
    /// Authored Ashstair floors, stat rows, and caps.
    /// </summary>
    public static class StackedFrontCatalog
    {
        /// <summary>Camp must not spawn the stair while this is false.</summary>
        public const bool ContentReady = true;

        /// <summary>Props stay outside this radius of a boss home. Not the corner inset.</summary>
        public const float BossPropClearRadius = 6f;

        /// <summary>How far a boss home sits inside the playable edge. Not the prop clear.</summary>
        public const float BossCornerInset = 8f;

        public const int FloorCount = 5;
        public const int PackSizeMin = 6;
        public const int PackSizeMax = 10;
        public const float RoamRadius = 7f;
        public const float HuntRadius = 9f;
        public const float BossAggroRadius = 11f;
        public const float EntryAnchorExclusion = 19f;
        public const float BossAnchorExclusion = 14f;
        public const float ExitAnchorExclusion = 8f;
        public const int HeraldPulseCount = 8;
        public const float HeraldIntervalSeconds = 30f;

        /// <summary>One enemy created per frame while a floor is filling. Not a pack.</summary>
        public const int SpawnLockEnemiesPerFrame = 1;

        static readonly StackedFrontFloor[] Floors =
        {
            // NW / SE. OppositeCorners diagonal 0 with inset 8.
            new StackedFrontFloor(
                level: 1,
                name: "Cinder Court",
                regularCount: 100,
                outerWidth: 72,
                outerHeight: 56,
                playableHalf: new Vector2(34f, 26f),
                entry: new Vector2(0f, -22f),
                exit: new Vector2(0f, 20f),
                lootAliasRound: 12,
                livingNonBossCap: 100,
                regular: new StackedFrontStatRow(140, 28, 1.55f),
                bosses: new[]
                {
                    Boss(StackedBossId.KilnWarden, -26f, 18f, 18000, 200, 1.70f),
                    Boss(StackedBossId.AshMaul, 26f, -18f, 18000, 200, 1.70f)
                }),
            // NE / SW. OppositeCorners diagonal 1 with inset 8.
            new StackedFrontFloor(
                level: 2,
                name: "Hearthbreak Gallery",
                regularCount: 150,
                outerWidth: 88,
                outerHeight: 48,
                playableHalf: new Vector2(42f, 22f),
                entry: new Vector2(0f, -18f),
                exit: new Vector2(0f, 16f),
                lootAliasRound: 18,
                livingNonBossCap: 180,
                regular: new StackedFrontStatRow(210, 36, 1.60f),
                bosses: new[]
                {
                    Boss(StackedBossId.AshHerald, 34f, 14f, 32000, 280, 1.50f),
                    Boss(StackedBossId.CinderMaul, -34f, -14f, 32000, 280, 1.45f)
                }),
            // Choir / Iron Ossuary are diagonal 0. Grave Bell is the extra NE lord, not the partner.
            new StackedFrontFloor(
                level: 3,
                name: "Ossuary Stair",
                regularCount: 200,
                outerWidth: 80,
                outerHeight: 72,
                playableHalf: new Vector2(38f, 34f),
                entry: new Vector2(0f, -30f),
                exit: new Vector2(0f, 0f),
                lootAliasRound: 24,
                livingNonBossCap: 200,
                regular: new StackedFrontStatRow(280, 44, 1.65f),
                bosses: new[]
                {
                    Boss(StackedBossId.ChoirOfCinders, -30f, 26f, 48000, 360, 1.55f),
                    Boss(StackedBossId.IronOssuary, 30f, -26f, 48000, 360, 1.50f),
                    Boss(StackedBossId.GraveBell, 30f, 26f, 48000, 360, 1.35f)
                }),
            // Three lanes. North gap is west, south gap is east, so the walk zigzags.
            new StackedFrontFloor(
                level: 4,
                name: "Cinder Span",
                regularCount: 160,
                outerWidth: 96,
                outerHeight: 72,
                playableHalf: new Vector2(46f, 34f),
                entry: new Vector2(0f, -30f),
                exit: new Vector2(0f, 28f),
                lootAliasRound: 28,
                livingNonBossCap: 180,
                regular: new StackedFrontStatRow(340, 52, 1.62f),
                bosses: new[]
                {
                    Boss(StackedBossId.AshRevenant, -20f, 22f, 56000, 420, 1.45f),
                    Boss(StackedBossId.CinderWyrm, 20f, -4f, 56000, 420, 1.7f)
                }),
            // A crowned dais with four gates, and an outer walk.
            new StackedFrontFloor(
                level: 5,
                name: "Crown of Cinders",
                regularCount: 170,
                outerWidth: 90,
                outerHeight: 90,
                playableHalf: new Vector2(42f, 42f),
                entry: new Vector2(0f, -36f),
                exit: new Vector2(0f, 34f),
                lootAliasRound: 32,
                livingNonBossCap: 190,
                regular: new StackedFrontStatRow(400, 60, 1.6f),
                bosses: new[]
                {
                    Boss(StackedBossId.CrownWarden, 0f, 0f, 72000, 480, 1.35f),
                    Boss(StackedBossId.LastEmber, 0f, 28f, 72000, 480, 1.55f)
                })
        };

        /// <summary>
        /// Floors are 1–5. False leaves <paramref name="floor"/> default so a miss is not floor 1.
        /// </summary>
        public static bool TryGetFloor(int level, out StackedFrontFloor floor)
        {
            if (level < 1 || level > FloorCount || level > Floors.Length)
            {
                floor = default;
                return false;
            }

            floor = Floors[level - 1];
            return true;
        }

        public static void OppositeCorners(Vector2 half, float inset, int diagonal, out Vector2 a, out Vector2 b)
        {
            // diagonal 0: NW, partner SE. diagonal 1: NE, partner SW.
            var sx = diagonal == 0 ? -1f : 1f;
            a = new Vector2(sx * (half.x - inset), half.y - inset);
            b = -a; // exact opposite corner, not "the other end of the map"
        }

        /// <summary>How many members of a pack are elites. Floor 1 has none.</summary>
        public static int ElitesPerPack(int level) =>
            level >= 5 ? 4 : level >= 3 ? 3 : level == 2 ? 2 : 0;

        /// <summary>Later-floor elites. Not used for Herald adds.</summary>
        public static StackedFrontStatRow EliteStats(StackedFrontStatRow regular, int level)
        {
            var hpScale = level >= 5 ? 5.5f : level >= 4 ? 5f : level >= 3 ? 4.5f : 3.2f;
            var attackScale = level >= 5 ? 2.8f : level >= 4 ? 2.6f : level >= 3 ? 2.4f : 2f;
            return new StackedFrontStatRow(
                Mathf.Max(1, Mathf.RoundToInt(regular.Hp * hpScale)),
                Mathf.Max(1, Mathf.RoundToInt(regular.Attack * attackScale)),
                regular.Speed * 1.05f);
        }

        static StackedBossHome Boss(StackedBossId id, float x, float y, int hp, int attack, float speed)
        {
            return new StackedBossHome(id, new Vector2(x, y), new StackedFrontStatRow(hp, attack, speed));
        }
    }
}
