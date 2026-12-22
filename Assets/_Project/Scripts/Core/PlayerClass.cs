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
        /// <summary>No weapon attack. Casts fireball, ice boomerang, and thunder together.</summary>
        Elementalist = 6,
        /// <summary>Staff curses in Storm Burst range. Every 10 kills raises a minion.</summary>
        Necromancer = 7
    }
}