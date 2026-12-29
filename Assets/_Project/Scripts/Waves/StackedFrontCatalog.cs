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
        GraveBell = 7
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
    /// Authored Ashstair floors, stat rows, and caps. ContentReady stays false until the portal PR.
    /// </summary>
    public static class StackedFrontCatalog
    {
        /// <summary>False until the camp-portal PR. Camp must not spawn the stair while this is false.</summary>
        public const bool ContentReady = false;

        /// <summary>Props stay outside this radius of a boss home. Not the corner inset.</summary>
        public const float BossPropClearRadius = 6f;

        /// <summary>How far a boss home sits inside the playable edge. Not the prop clear.</summary>
        public const float BossCornerInset = 8f;

        public const int FloorCount = 3;
        public const int PackSizeMin = 6;
        public const int PackSizeMax = 10;
        public const float RoamRadius = 7f;
        public const float HuntRadius = 9f;
        public const float BossAggroRadius = 11f;
        public const float EntryAnchorExclusion = 19f;
        public const float BossAnchorExclusion = 14f;
        public const float ExitAnchorExclusion = 8f;
        public const int Floor2LivingNonBossCap = 180;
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
                    Boss(StackedBossId.KilnWarden, -26f, 18f, 4200, 90, 1.70f),
                    Boss(StackedBossId.AshMaul, 26f, -18f, 4200, 90, 1.70f)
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
                livingNonBossCap: Floor2LivingNonBossCap,
                regular: new StackedFrontStatRow(210, 36, 1.60f),
                bosses: new[]
                {
                    Boss(StackedBossId.AshHerald, 34f, 14f, 6400, 120, 1.50f),
                    Boss(StackedBossId.CinderMaul, -34f, -14f, 6400, 120, 1.45f)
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
                    Boss(StackedBossId.ChoirOfCinders, -30f, 26f, 8800, 150, 1.55f),
                    Boss(StackedBossId.IronOssuary, 30f, -26f, 8800, 150, 1.50f),
                    Boss(StackedBossId.GraveBell, 30f, 26f, 8800, 150, 1.35f)
                })
        };

        /// <summary>
        /// Floors are 1–3. False leaves <paramref name="floor"/> default so a miss is not floor 1.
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

        static StackedBossHome Boss(StackedBossId id, float x, float y, int hp, int attack, float speed)
        {
            return new StackedBossHome(id, new Vector2(x, y), new StackedFrontStatRow(hp, attack, speed));
        }
    }
}
