using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Shared hit pipeline for crits, execute, boss hunter, lifesteal, frost tip, flame enchant,
    /// and Fateful weapon AOE splash.
    /// </summary>
    public static class CombatDamage
    {
        public static void Apply(PlayerStats attacker, EnemyActor target, float weaponMultiplier = 1f, bool canApplyFrost = false, bool kindle = false)
        {
            if (attacker == null || target == null || !target.IsAlive || attacker.IsDead) return;

            var damage = attacker.RollDamage(target, weaponMultiplier, out var isCrit);
            target.TakeDamage(damage, isCrit);
            attacker.OnDamageDealt(damage);

            // Companion assists with plain hits only — no slows, burns, or status procs.
            if (attacker.IsCompanion)
                return;

            // Frost Tip: 1s chill (−60% move). Bosses + flying immune.
            if (canApplyFrost && GameSave.FrostTipUnlocked && !target.IsSlowImmune)
                target.ApplyChill(1f);

            // Flame Enchant: ignite for +40% of hit damage over 3s (1 tick/sec). Refreshes on new hits.
            // Crimson quality and the Ash Amulet use the same burn, at about 30% of the hit, and never stack with it.
            if (GameSave.FlameEnchantUnlocked && damage > 0)
                target.ApplyIgnite(damage);
            else if (damage > 0
                && !attacker.IsCompanion
                && (WeaponCatalog.MasteryIgnites(GameSessionContext.SelectedClass) || EquipmentCatalog.CombinedIgnites()))
                target.ApplyIgnite(Mathf.RoundToInt(damage * 0.75f));
            else if (kindle && damage > 0)
                target.ApplyIgnite(Mathf.Max(1, Mathf.RoundToInt(damage * 0.35f)));

            if (!attacker.IsCompanion && damage > 0 && !target.IsSlowImmune
                && UnityEngine.Random.value < EquipmentCatalog.HexChillChance())
                target.ApplyChill(1.2f);

            if (!attacker.IsCompanion && isCrit)
            {
                var critHeal = EquipmentCatalog.CritHealAmount();
                if (critHeal > 0)
                    attacker.Heal(critHeal);
            }

            // Bloodletting epic: 20% of hit as bleed over 2s.
            if (attacker.RunBloodletting && damage > 0)
                target.ApplyBleed(damage);

            // Arcane Echo epic: 25% chance to deal a half-damage echo (no further procs).
            if (attacker.RunArcaneEcho && damage > 0 && Random.value < 0.25f && target.IsAlive)
            {
                var echo = Mathf.Max(1, Mathf.RoundToInt(damage * 0.5f));
                target.TakeDamage(echo);
            }

            // Spell Echo: caster level-up. 20% per stack, max 60%. Half damage, no further procs.
            if (attacker.SpellEchoChance > 0f
                && PlayerStats.IsSpellCaster(GameSessionContext.SelectedClass)
                && damage > 0
                && Random.value < attacker.SpellEchoChance
                && target.IsAlive)
            {
                var echo = Mathf.Max(1, Mathf.RoundToInt(damage * 0.5f));
                target.TakeDamage(echo);
            }

            // Fateful (Unlimited R100) weapons: splash damage to nearby enemies (no recursive splash).
            if (WeaponCatalog.HasAoeSplash() && damage > 0)
                ApplyAoeSplash(attacker, target, damage);
        }

        static void ApplyAoeSplash(PlayerStats attacker, EnemyActor primary, int primaryDamage)
        {
            var splash = Mathf.Max(1, Mathf.RoundToInt(primaryDamage * WeaponCatalog.AoeSplashDamageFraction));
            var origin = primary.transform.position;
            var radius = WeaponCatalog.AoeSplashRadius;
            var radiusSq = radius * radius;

            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == primary || !enemy.IsAlive) continue;
                var delta = enemy.transform.position - origin;
                if (delta.sqrMagnitude > radiusSq) continue;
                enemy.TakeDamage(splash);
            }
        }
    }
}
