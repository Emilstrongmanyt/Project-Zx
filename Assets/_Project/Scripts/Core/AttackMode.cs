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
                AttackMode.Whirlwind when playerClass == PlayerClass.Spearman => "Whirlwind (240°)",
                AttackMode.Whirlwind => "Whirlwind (360°)",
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
                    "Three 180° katana swipes per attack — buy Whirlwind in shop, then equip here.",
                AttackMode.Whirlwind when playerClass == PlayerClass.Spearman =>
                    "240° front-arc spear sweep — buy in shop, then equip here.",
                AttackMode.Whirlwind =>
                    "Full 360° spin cleave — buy in shop, then equip here.",
                AttackMode.PiercingShot =>
                    "Arrow pierces up to 5 enemies (full damage on first, 50% on each after).",
                AttackMode.StormBurst =>
                    "Eight lightning bolts in every direction. Reach is 1/4 of the focused spell. Each enemy is hit once, without the +40% bonus. Each bolt has a 20% chance to chain, and every chain rolls again at half the chance.",
                AttackMode.Standard when playerClass == PlayerClass.Bowman =>
                    "Single focused arrow shot (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Spearman =>
                    "Single-target spear jab (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Samurai =>
                    "Double katana swipe — two 180° arc hits per attack (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Magician =>
                    "Focused bolt with splash (+40% damage on the main target). 40% chance to chain, and every chain rolls again at half the chance. A level-up adds pierce and +20% starting chain chance.",
                AttackMode.Standard when playerClass == PlayerClass.Necromancer =>
                    "Shadowbolt every 1.5s. Level-up can fire three at -35% damage, make them explode, or let a bolt pierce.",
                AttackMode.Standard when playerClass == PlayerClass.Paladin =>
                    "Short mace swing, about 30% less damage than the bat. Blocked hits reflect 25%.",
                AttackMode.Standard when playerClass == PlayerClass.Elementalist =>
                    "No weapon attack. Fireball, Ice Boomerang, and Thunder Strike cast on their own.",
                _ => "Single-target bat swing (+40% damage)."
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
