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
                    "Three 180° katana cuts, the drill that held Ironvault's gate. Buy Whirlwind in the shop, then equip it here.",
                AttackMode.Whirlwind when playerClass == PlayerClass.Spearman =>
                    "A 240° spear sweep across the trail in front of you. Buy it in the shop, then equip it here.",
                AttackMode.Whirlwind =>
                    "The bat comes full circle, clearing every side of the fire. Buy Whirlwind in the shop, then equip it here.",
                AttackMode.PiercingShot =>
                    "One arrow for the packs beyond the trees. It pierces up to 5 enemies: full damage on the first, 50% after.",
                AttackMode.StormBurst =>
                    "Thalor's storm, shortened. Eight bolts in every direction, each a quarter of the focused spell and without the +40% bonus. Each enemy is hit once. A bolt chains at 20%, and every chain rolls again at half the chance.",
                AttackMode.Standard when playerClass == PlayerClass.Bowman =>
                    "One aimed arrow before they reach the fire (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Spearman =>
                    "One spear jab down the Emberwilds trail (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Samurai =>
                    "Two katana arcs, 180° each — Aldric's first lesson (+40% damage).",
                AttackMode.Standard when playerClass == PlayerClass.Magician =>
                    "A focused bolt that splashes the pack (+40% on the main target). It chains at 40%, and every chain rolls again at half the chance. A level-up adds pierce and +20% starting chain chance.",
                AttackMode.Standard when playerClass == PlayerClass.Necromancer =>
                    "A shadowbolt every 1.5s, the price Vesper named. Level-up can fire three at -35% damage, make them explode, or let a bolt pierce.",
                AttackMode.Standard when playerClass == PlayerClass.Paladin =>
                    "A short mace kept for the oath, about 30% less damage than the bat. Blocked hits throw 25% back.",
                AttackMode.Standard when playerClass == PlayerClass.Elementalist =>
                    "No weapon. Fireball, Ice Boomerang, and Thunder Strike answer the tithe on their own.",
                _ => "One bat swing for whatever has reached the fire (+40% damage)."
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
