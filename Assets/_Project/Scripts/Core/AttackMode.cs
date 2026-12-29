namespace ProjectZx.Core
{
    public enum AttackMode
    {
        Standard = 0,
        Whirlwind = 1,
        PiercingShot = 2,
        StormBurst = 3
    }

    public static class AttackModeCatalog
    {
        public static bool IsUnlocked(AttackMode mode)
        {
            return mode switch
            {
                AttackMode.Standard => true,
                AttackMode.Whirlwind => GameSave.WhirlwindUnlocked,
                AttackMode.PiercingShot => GameSave.PiercingShotUnlocked,
                AttackMode.StormBurst => GameSave.StormBurstUnlocked,
                _ => false
            };
        }

        public static bool IsAvailableForClass(PlayerClass playerClass, AttackMode mode)
        {
            if (mode == AttackMode.Standard) return true;
            if (mode == AttackMode.Whirlwind)
                return playerClass == PlayerClass.Batter
                       || playerClass == PlayerClass.Spearman
                       || playerClass == PlayerClass.Samurai
                       || playerClass == PlayerClass.Paladin;
            if (mode == AttackMode.PiercingShot)
                return playerClass == PlayerClass.Bowman;
            if (mode == AttackMode.StormBurst)
                return playerClass == PlayerClass.Magician;
            return false;
        }

        public static AttackMode GetSpecialModeForClass(PlayerClass playerClass)
        {
            return playerClass switch
            {
                PlayerClass.Bowman => AttackMode.PiercingShot,
                PlayerClass.Magician => AttackMode.StormBurst,
                PlayerClass.Batter or PlayerClass.Spearman or PlayerClass.Samurai or PlayerClass.Paladin => AttackMode.Whirlwind,
                _ => AttackMode.Standard
            };
        }

        public static string GetLabel(AttackMode mode, PlayerClass playerClass)
        {
            return mode switch
            {
                AttackMode.Whirlwind when playerClass == PlayerClass.Samurai => "Triple Slash",
                AttackMode.Whirlwind => "Whirlwind",
                AttackMode.PiercingShot => "Piercing Shot",
                AttackMode.StormBurst => "Storm Burst",
                _ => "Standard"
            };
        }

        public static string GetDescription(PlayerClass playerClass, AttackMode mode)
        {
            return mode switch
            {
                AttackMode.Whirlwind when playerClass == PlayerClass.Samurai =>
                    "Three katana cuts, one after another.",
                AttackMode.Whirlwind when playerClass == PlayerClass.Spearman =>
                    "A wide spear sweep in front of you.",
                AttackMode.Whirlwind =>
                    "The weapon swings all the way around you.",
                AttackMode.PiercingShot =>
                    "One arrow that keeps going through the line.",
                AttackMode.StormBurst =>
                    "Bolts scatter out in every direction.",
                AttackMode.Standard when playerClass == PlayerClass.Bowman =>
                    "One aimed shot.",
                AttackMode.Standard when playerClass == PlayerClass.Spearman =>
                    "One straight spear jab.",
                AttackMode.Standard when playerClass == PlayerClass.Samurai =>
                    "Two quick cuts with the katana.",
                AttackMode.Standard when playerClass == PlayerClass.Magician =>
                    "A bolt that hits the group and jumps to the next.",
                AttackMode.Standard when playerClass == PlayerClass.Necromancer =>
                    "One shadowbolt. Kills raise the dead.",
                AttackMode.Standard when playerClass == PlayerClass.Paladin =>
                    "A short mace swing. Blocked hits hit back.",
                AttackMode.Standard when playerClass == PlayerClass.Elementalist =>
                    "A staff. Fire, ice, and thunder cast together.",
                _ => "One swing of the bat."
            };
        }

        public static string GetLockedHint(AttackMode mode)
        {
            return mode switch
            {
                AttackMode.Whirlwind => $"Buy Whirlwind in shop ({ShopCosts.Whirlwind}g)",
                AttackMode.PiercingShot => $"Buy Piercing Shot in shop ({ShopCosts.PiercingShot}g)",
                AttackMode.StormBurst => $"Buy Storm Burst in shop ({ShopCosts.StormBurst}g)",
                _ => string.Empty
            };
        }
    }
}
