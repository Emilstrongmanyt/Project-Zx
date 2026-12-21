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
        ThunderStrike = 9
    }

    /// <summary>
    /// Permanent hero talents chosen at camp. Tier 1 is one active talent.
    /// Tier 2 changes that talent's timing, or arms Phoenix Heart.
    /// Tier 3 is one elemental attack that fires on its own.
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
