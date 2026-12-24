using ProjectZx.Core;
using UnityEngine;

namespace ProjectZx.HeroEditor
{
    /// <summary>
    /// Maps Project Zx equipment ids to HeroEditor SpriteCollection entry ids
    /// for equipping cape/helm visuals on the FantasyHeroes Character.
    /// Save enum values stay stable; display names/icons use these pieces.
    /// </summary>
    public static class HeroEditorEquipmentMap
    {
        /// <summary>SpriteCollection cape id for an equipped cape, or null if unequipped/unknown.</summary>
        public static string GetCapeSpriteId(EquipmentId id) => id switch
        {
            EquipmentId.WoolCape => "FantasyHeroes.Basic.Cape.CotttonCape [Paint]",
            EquipmentId.RoadCape => "FantasyHeroes.Basic.Cape.OldCape [Paint]",
            EquipmentId.SentinelCape => "FantasyHeroes.Basic.Cape.HeroicCape [Paint]",
            EquipmentId.GuardianCape => "FantasyHeroes.Basic.Cape.HeroicCape2 [Paint]",
            EquipmentId.WandererCape => "FantasyHeroes.Basic.Cape.OldCape2 [Paint]",
            EquipmentId.IronweaveCape => "FantasyHeroes.Basic.Cape.RoyalCape [Paint]",
            EquipmentId.BatCape => "FantasyHeroes.Basic.Cape.BatCape [Paint]",
            EquipmentId.VampireCape => "FantasyHeroes.Basic.Cape.VampireCape [Paint]",
            EquipmentId.AegisCape => "FantasyHeroes.Basic.Cape.HeroicCape2 [Paint]",
            EquipmentId.GaleCape => "FantasyHeroes.Basic.Cape.GrandmaCape [Paint]",
            _ => null
        };

        /// <summary>SpriteCollection helmet id for an equipped helm, or null if unequipped/unknown.</summary>
        public static string GetHelmetSpriteId(EquipmentId id) => id switch
        {
            EquipmentId.LeatherHelm => "FantasyHeroes.Basic.Helmet.LeatherHelm",
            EquipmentId.OutriderHelm => "FantasyHeroes.Basic.Helmet.HunterHelm [Paint]",
            EquipmentId.GuardHelm => "FantasyHeroes.Knights.Helmet.GuardHelm [Paint]",
            EquipmentId.IronHelm => "FantasyHeroes.Knights.Helmet.FalconIronHelm",
            EquipmentId.PathfinderHelm => "FantasyHeroes.Basic.Helmet.PathfinderHood",
            EquipmentId.BastionHelm => "FantasyHeroes.Knights.Helmet.EliteKnightHelm",
            EquipmentId.FireHood => "FantasyHeroes.Basic.Helmet.FireAdeptHood",
            EquipmentId.GraveHood => "FantasyHeroes.Basic.Helmet.NecromancerHood",
            EquipmentId.WyrmCrown => "FantasyHeroes.Basic.Helmet.ManticoreHelmet",
            EquipmentId.OracleVisor => "FantasyHeroes.Basic.Helmet.VisorKnightHelm [Paint]",
            EquipmentId.BreachVisor => "FantasyHeroes.Basic.Helmet.VisorKnightHelm [Paint]",
            _ => null
        };

        /// <summary>Ember paint for Breach Visor. Other helms keep the collection default.</summary>
        public static Color? GetHelmetPaint(EquipmentId id) =>
            id == EquipmentId.BreachVisor ? new Color(0.95f, 0.32f, 0.14f, 1f) : null;
    }
}
