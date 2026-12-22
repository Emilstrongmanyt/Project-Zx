using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Run-only kill counter for Necromancer curses and minion blows.
    /// Every 10th kill raises one non-boss corpse, up to 40 living minions.
    /// </summary>
    public static class NecromancerRoster
    {
        public const int KillsPerMinion = 10;
        public const int MaxMinions = 40;
        public const float MinionLifetime = 30f;

        static int _kills;
        static int _alive;

        public static void Reset()
        {
            _kills = 0;
            _alive = 0;
        }

        public static void NotifyKill(EnemyActor victim)
        {
            if (GameSessionContext.SelectedClass != PlayerClass.Necromancer) return;
            if (victim == null) return;

            _kills++;
            if (_kills % KillsPerMinion != 0) return;
            if (victim.IsBoss || _alive >= MaxMinions) return;
            if (NecromancerMinion.TrySpawn(victim))
                _alive++;
        }

        public static void NotifyDespawn()
        {
            if (_alive > 0)
                _alive--;
        }
    }

    /// <summary>
    /// A raised corpse. Chases living enemies and swings for a fraction of the hero's hit.
    /// Not registered as an enemy, so the Necromancer does not curse it.
    /// </summary>
    public class NecromancerMinion : MonoBehaviour
    {
        const float MoveSpeed = 2.4f;
        const float AttackInterval = 1.05f;
        const float AttackReach = 1.05f;
        const float DamageMultiplier = 0.4f;

        SpriteRenderer _renderer;
        float _life;
        float _attackCooldown;
        bool _counted;
        Transform _player;
        PlayerStats _stats;

        public static bool TrySpawn(EnemyActor corpse)
        {
            if (corpse == null) return false;
            var go = new GameObject("NecromancerMinion");
            var minion = go.AddComponent<NecromancerMinion>();
            if (!minion.Bind(corpse))
            {
                Destroy(go);
                return false;
            }

            return true;
        }

        bool Bind(EnemyActor corpse)
        {
            var body = corpse.GetComponent<SpriteRenderer>();
            if (body == null || body.sprite == null) return false;

            var offset = Random.insideUnitCircle * 0.35f;
            transform.position = corpse.transform.position + (Vector3)offset;
            transform.localScale = corpse.transform.localScale;

            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = body.sprite;
            _renderer.flipX = body.flipX;
            // Slight green wash so a raised minion stays distinct from the living horde.
            _renderer.color = new Color(0.64f, 1f, 0.68f, 1f);
            _renderer.sortingOrder = 6;
            gameObject.AddComponent<YSortRenderer>().Configure(2);

            _life = NecromancerRoster.MinionLifetime;
            _attackCooldown = 0.55f;
            _counted = true;
            return true;
        }

        void OnDestroy()
        {
            if (!_counted) return;
            _counted = false;
            NecromancerRoster.NotifyDespawn();
        }

        void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            var target = FindClosestEnemy();
            if (target == null) return;

            var delta = (Vector2)target.transform.position - (Vector2)transform.position;
            var dist = delta.magnitude;
            if (_renderer != null && Mathf.Abs(delta.x) > 0.05f)
                _renderer.flipX = delta.x < 0f;

            if (dist > AttackReach)
            {
                var step = MoveSpeed * Time.deltaTime;
                if (step > dist) step = dist;
                transform.position += (Vector3)(delta / dist * step);
                return;
            }

            _attackCooldown -= Time.deltaTime;
            if (_attackCooldown > 0f) return;
            _attackCooldown = AttackInterval;
            Strike(target);
        }

        void Strike(EnemyActor target)
        {
            if (target == null || !target.IsAlive) return;
            var stats = ResolveStats();
            var crit = false;
            var amount = stats != null ? stats.RollDamage(target, DamageMultiplier, out crit) : 1;
            target.TakeMinionDamage(amount, crit);
            HitFlash.FlashSprite(target.gameObject);
        }

        PlayerStats ResolveStats()
        {
            if (_stats != null && !_stats.IsDead) return _stats;
            if (_player == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _player = player.transform;
            }

            if (_player == null) return null;
            _stats = _player.GetComponent<PlayerStats>();
            return _stats;
        }

        EnemyActor FindClosestEnemy()
        {
            EnemyActor best = null;
            var bestDist = float.MaxValue;
            var origin = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var d = ((Vector2)enemy.transform.position - origin).sqrMagnitude;
                if (d >= bestDist) continue;
                bestDist = d;
                best = enemy;
            }

            return best;
        }
    }
}
