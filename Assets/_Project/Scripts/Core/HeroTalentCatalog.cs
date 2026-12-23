namespace ProjectZx.Core
{
    public enum HeroTalentId
    {
        None = 0,
        Enrage = 1,
        IcyChill = 2,
        DesperatePrayer = 3,
        Quickened = 4,
        DrawnOut = 5,
        PhoenixHeart = 6,
        Fireball = 7,
        IceBoomerang = 8,
        ThunderStrike = 9,
        Warpath = 10,
        IronOath = 11,
        KillingTempo = 12
    }

    /// <summary>
    /// Permanent hero talents chosen at camp. Tier 1 is one active talent.
    /// Tier 2 changes that talent's timing, or arms Phoenix Heart.
    /// Tier 3 is one elemental attack that fires on its own.
    /// Tier 4 is a late-game passive earned by clearing the Silent Ossuary.
    /// </summary>
    public static class HeroTalentCatalog
    {
        public const float EnrageAttackSpeedMultiplier = 1.25f;
        public const float EnrageMoveSpeedMultiplier = 1.25f;
        public const float EnrageLifesteal = 0.02f;
        public const float EnrageDuration = 30f;
        public const float EnrageCooldown = 60f;

        public const float IcyChillFreezeDuration = 5f;
        public const float IcyChillCooldown = 20f;

        public const float DesperatePrayerAbsorbDuration = 3f;
        public const float DesperatePrayerCooldown = 25f;

        public const float DoubleTapSeconds = 0.32f;

        public const float FireballCooldown = 4.5f;
        public const float FireballRange = 8.5f;
        public const float FireballDamage = 2.4f;
        public const float FireballSplash = 0.7f;
        public const float FireballSplashRadius = 1.7f;

        public const float BoomerangCooldown = 5.5f;
        public const float BoomerangRange = 7.2f;
        public const float BoomerangTravel = 6.2f;
        public const float BoomerangDamage = 1.35f;
        public const float BoomerangChill = 1.15f;

        public const float ThunderCooldown = 4f;
        public const float ThunderRange = 7.5f;
        public const float ThunderDamage = 2.6f;
        public const float ThunderSplash = 0.5f;
        public const float ThunderSplashRadius = 1.4f;

        public const float WarpathDamageBonus = 0.12f;
        public const float WarpathMoveSpeedMultiplier = 1.08f;
        public const float IronOathMaxHp = 80f;
        public const float IronOathDamageReduction = 0.08f;
        public const float KillingTempoAttackSpeed = 0.03f;
        public const float KillingTempoDuration = 6f;
        public const int KillingTempoMaxStacks = 5;

        public static bool IsTierOne(HeroTalentId id) =>
            id == HeroTalentId.Enrage
            || id == HeroTalentId.IcyChill
            || id == HeroTalentId.DesperatePrayer;

        public static bool IsTierTwo(HeroTalentId id) =>
            id == HeroTalentId.Quickened
            || id == HeroTalentId.DrawnOut
            || id == HeroTalentId.PhoenixHeart;

        public static bool IsTierThree(HeroTalentId id) =>
            id == HeroTalentId.Fireball
            || id == HeroTalentId.IceBoomerang
            || id == HeroTalentId.ThunderStrike;

        public static bool IsTierFour(HeroTalentId id) =>
            id == HeroTalentId.Warpath
            || id == HeroTalentId.IronOath
            || id == HeroTalentId.KillingTempo;

        public static float ElementalCooldown(HeroTalentId id) => id switch
        {
            HeroTalentId.Fireball => FireballCooldown,
            HeroTalentId.IceBoomerang => BoomerangCooldown,
            HeroTalentId.ThunderStrike => ThunderCooldown,
            _ => 0f
        };

        public static float ElementalRange(HeroTalentId id) => id switch
        {
            HeroTalentId.Fireball => FireballRange,
            HeroTalentId.IceBoomerang => BoomerangRange,
            HeroTalentId.ThunderStrike => ThunderRange,
            _ => 0f
        };

        /// <summary>2.1 halves both. 2.2 adds 30% to both. Phoenix Heart does not change timing.</summary>
        public static float DurationMultiplier(HeroTalentId tierTwo) => tierTwo switch
        {
            HeroTalentId.Quickened => 0.5f,
            HeroTalentId.DrawnOut => 1.3f,
            _ => 1f
        };

        public static float CooldownMultiplier(HeroTalentId tierTwo) => tierTwo switch
        {
            HeroTalentId.Quickened => 0.5f,
            HeroTalentId.DrawnOut => 1.3f,
            _ => 1f
        };

        public static string Title(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage => "1.1  Enrage",
            HeroTalentId.IcyChill => "1.2  Icy Chill",
            HeroTalentId.DesperatePrayer => "1.3  Desperate Prayer",
            HeroTalentId.Quickened => "2.1  Quickened",
            HeroTalentId.DrawnOut => "2.2  Drawn Out",
            HeroTalentId.PhoenixHeart => "2.3  Phoenix Heart",
            HeroTalentId.Fireball => "3.1  Fireball",
            HeroTalentId.IceBoomerang => "3.2  Ice Boomerang",
            HeroTalentId.ThunderStrike => "3.3  Thunder Strike",
            HeroTalentId.Warpath => "4.1  Warpath",
            HeroTalentId.IronOath => "4.2  Iron Oath",
            HeroTalentId.KillingTempo => "4.3  Killing Tempo",
            _ => "Hero Talent"
        };

        public static string ShortLabel(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage => "Enrage",
            HeroTalentId.IcyChill => "Icy Chill",
            HeroTalentId.DesperatePrayer => "Prayer",
            HeroTalentId.Quickened => "Quickened",
            HeroTalentId.DrawnOut => "Drawn Out",
            HeroTalentId.PhoenixHeart => "Phoenix",
            HeroTalentId.Fireball => "Fireball",
            HeroTalentId.IceBoomerang => "Boomerang",
            HeroTalentId.ThunderStrike => "Thunder",
            HeroTalentId.Warpath => "Warpath",
            HeroTalentId.IronOath => "Iron Oath",
            HeroTalentId.KillingTempo => "Tempo",
            _ => "Talent"
        };

        public static string Detail(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage =>
                "+25% attack speed, +25% move speed, and +2% lifesteal for 30 seconds. Cooldown 60 seconds.",
            HeroTalentId.IcyChill =>
                "Sends ice in every direction and freezes all enemies for 5 seconds. Cooldown 20 seconds.",
            HeroTalentId.DesperatePrayer =>
                "Fully heals you and absorbs all damage for 3 seconds. Cooldown 25 seconds.",
            HeroTalentId.Quickened =>
                "Your tier 1 talent's duration and cooldown are both 50% shorter.",
            HeroTalentId.DrawnOut =>
                "Your tier 1 talent's duration and cooldown are both 30% longer.",
            HeroTalentId.PhoenixHeart =>
                "Start every survival run with Phoenix Heart. The first death revives you at 40% HP.",
            HeroTalentId.Fireball =>
                $"Every {FireballCooldown:0.#}s, a fireball seeks the nearest enemy and explodes.",
            HeroTalentId.IceBoomerang =>
                $"Every {BoomerangCooldown:0.#}s, an ice blade flies out and back, cutting and chilling.",
            HeroTalentId.ThunderStrike =>
                $"Every {ThunderCooldown:0.#}s, lightning hits the nearest enemy and splashes nearby foes.",
            HeroTalentId.Warpath =>
                "+12% damage and +8% move speed.",
            HeroTalentId.IronOath =>
                "+80 max HP, and 8% less damage taken.",
            HeroTalentId.KillingTempo =>
                "Each enemy you defeat grants +3% attack speed for 6 seconds. Stacks up to 5.",
            _ => ""
        };

        public static float CooldownSeconds(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage => EnrageCooldown,
            HeroTalentId.IcyChill => IcyChillCooldown,
            HeroTalentId.DesperatePrayer => DesperatePrayerCooldown,
            _ => 0f
        };
    }
}
