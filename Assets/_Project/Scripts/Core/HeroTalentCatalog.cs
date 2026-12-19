namespace ProjectZx.Core
{
    public enum HeroTalentId
    {
        None = 0,
        Enrage = 1,
        IcyChill = 2,
        DesperatePrayer = 3
    }

    /// <summary>
    /// Permanent hero talents chosen at camp. Tier 1 is one choice. Later tiers stay closed.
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

        public static bool IsTierOne(HeroTalentId id) =>
            id == HeroTalentId.Enrage
            || id == HeroTalentId.IcyChill
            || id == HeroTalentId.DesperatePrayer;

        public static string Title(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage => "1.1  Enrage",
            HeroTalentId.IcyChill => "1.2  Icy Chill",
            HeroTalentId.DesperatePrayer => "1.3  Desperate Prayer",
            _ => "Hero Talent"
        };

        public static string ShortLabel(HeroTalentId id) => id switch
        {
            HeroTalentId.Enrage => "Enrage",
            HeroTalentId.IcyChill => "Icy Chill",
            HeroTalentId.DesperatePrayer => "Prayer",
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
