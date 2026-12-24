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
                    "Three katana cuts, the drill that held Ironvault's gate.",
                AttackMode.Whirlwind when playerClass == PlayerClass.Spearman =>
                    "A wide spear sweep across the trail in front of you.",
                AttackMode.Whirlwind =>
                    "The weapon comes full circle around the fire.",
                AttackMode.PiercingShot =>
                    "One arrow that keeps going through the pack beyond the trees.",
                AttackMode.StormBurst =>
                    "Thalor's storm, broken into bolts in every direction.",
                AttackMode.Standard when playerClass == PlayerClass.Bowman =>
                    "One aimed arrow before they reach the fire.",
                AttackMode.Standard when playerClass == PlayerClass.Spearman =>
                    "One spear jab down the Emberwilds trail.",
                AttackMode.Standard when playerClass == PlayerClass.Samurai =>
                    "Two katana arcs, Aldric's first lesson.",
                AttackMode.Standard when playerClass == PlayerClass.Magician =>
                    "A focused bolt that splashes the pack and hunts the next body.",
                AttackMode.Standard when playerClass == PlayerClass.Necromancer =>
                    "A shadowbolt, the price Vesper named.",
                AttackMode.Standard when playerClass == PlayerClass.Paladin =>
                    "A short mace kept for the oath. Blocked hits answer back.",
                AttackMode.Standard when playerClass == PlayerClass.Elementalist =>
                    "No weapon. The three elements answer the tithe on their own.",
                _ => "One bat swing for whatever has reached the fire."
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
