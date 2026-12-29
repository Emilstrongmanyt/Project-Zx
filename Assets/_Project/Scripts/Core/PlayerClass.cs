namespace ProjectZx.Core
{
    public enum PlayerClass
    {
        Batter = 0,
        Spearman = 1,
        Bowman = 2,
        Magician = 3,
        Samurai = 4,
        Paladin = 5,
        /// <summary>Staff, like the Magician. Casts fireball, ice boomerang, and thunder together.</summary>
        Elementalist = 6,
        /// <summary>Shadowbolt every 1.5s. Every 5 kills raises a minion, up to 20, and level-up can raise that cap to 50. A full pack is consumed by a grave champion. Two champions can stand.</summary>
        Necromancer = 7
    }
}