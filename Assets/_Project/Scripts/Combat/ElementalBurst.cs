using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Tier 3 hero talents. Each one fires on its own short cooldown at the nearest enemy.
    /// </summary>
    public static class ElementalBurst
    {
        public static bool TryCast(HeroTalentId id, PlayerStats source)
        {
            if (source == null || source.IsDead) return false;
            var range = HeroTalentCatalog.ElementalRange(id);
            var target = FindNearest(source.transform.position, range);
            if (target == null) return false;

            switch (id)
            {
                case HeroTalentId.Fireball:
                    FireballShot.Spawn(source, target);
                    return true;
                case HeroTalentId.IceBoomerang:
                    IceBoomerangShot.Spawn(source, target);
                    return true;
                case HeroTalentId.ThunderStrike:
                    LightningBoltProjectile.Spawn(
                        source.transform.position + Vector3.up * 0.4f,
                        target,
                        source,
                        HeroTalentCatalog.ThunderDamage,
                        HeroTalentCatalog.ThunderSplash,
                        HeroTalentCatalog.ThunderSplashRadius);
                    return true;
                default:
                    return false;
            }
        }

        static EnemyActor FindNearest(Vector3 origin, float range)
        {
            EnemyActor best = null;
            var bestDist = range;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var dist = Vector2.Distance(origin, enemy.transform.position);
                if (dist > bestDist) continue;
                bestDist = dist;
                best = enemy;
            }

            return best;
        }
    }

    public class FireballShot : MonoBehaviour
    {
        const float Speed = 9.5f;
        const float HitRadius = 0.62f;

        PlayerStats _source;
        Vector2 _aim;
        float _life = 1.5f;
        float _frameTimer;
        int _frame;
        bool _spent;
        SpriteRenderer _renderer;

        public static void Spawn(PlayerStats source, EnemyActor target)
        {
            if (source == null || target == null) return;
            var origin = source.transform.position + Vector3.up * 0.35f;
            var go = new GameObject("Fireball");
            go.transform.position = origin;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.GetBossFireBoltFrame(0);
            renderer.sortingOrder = 28;
            renderer.color = new Color(1f, 0.72f, 0.28f, 1f);
            go.transform.localScale = Vector3.one * 0.62f;
            go.AddComponent<YSortRenderer>().Configure(8);

            var shot = go.AddComponent<FireballShot>();
            shot._source = source;
            shot._renderer = renderer;
            shot._aim = (Vector2)target.transform.position + Vector2.up * 0.28f;
        }

        void Update()
        {
            if (_spent) return;
            _life -= Time.deltaTime;
            _frameTimer += Time.deltaTime;
            if (_frameTimer >= 0.06f)
            {
                _frameTimer = 0f;
                _frame++;
                if (_renderer != null)
                    _renderer.sprite = ArtLibrary.GetBossFireBoltFrame(_frame);
            }

            var pos = (Vector2)transform.position;
            var to = _aim - pos;
            var dist = to.magnitude;
            if (dist < 0.18f || _life <= 0f)
            {
                Explode(pos, null);
                return;
            }

            var dir = to / dist;
            var step = Mathf.Min(dist, Speed * Time.deltaTime);
            var next = pos + dir * step;
            transform.position = next;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            var hit = Overlap(next, HitRadius);
            if (hit != null)
                Explode(next, hit);
        }

        void Explode(Vector2 pos, EnemyActor direct)
        {
            if (_spent) return;
            _spent = true;
            FireBurst.Spawn(pos);
            if (_source != null && !_source.IsDead)
            {
                var enemies = EnemyRegistry.All;
                for (var i = 0; i < enemies.Count; i++)
                {
                    var enemy = enemies[i];
                    if (enemy == null || !enemy.IsAlive) continue;
                    var away = Vector2.Distance(pos, enemy.transform.position);
                    if (away > HeroTalentCatalog.FireballSplashRadius && enemy != direct) continue;
                    var multiplier = enemy == direct || away <= HitRadius
                        ? HeroTalentCatalog.FireballDamage
                        : HeroTalentCatalog.FireballSplash;
                    CombatDamage.Apply(_source, enemy, multiplier);
                }
            }

            Destroy(gameObject);
        }

        static EnemyActor Overlap(Vector2 pos, float radius)
        {
            EnemyActor best = null;
            var bestDist = radius;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var dist = Vector2.Distance(pos, (Vector2)enemy.transform.position + Vector2.up * 0.28f);
                if (dist > bestDist) continue;
                bestDist = dist;
                best = enemy;
            }

            return best;
        }
    }

    public class FireBurst : MonoBehaviour
    {
        const int Count = 8;
        const float Duration = 0.28f;

        SpriteRenderer[] _bits;
        float _age;

        public static void Spawn(Vector2 origin)
        {
            var go = new GameObject("FireBurst");
            go.transform.position = origin;
            go.AddComponent<FireBurst>();
        }

        void Awake()
        {
            _bits = new SpriteRenderer[Count];
            for (var i = 0; i < Count; i++)
            {
                var child = new GameObject("Flame");
                child.transform.SetParent(transform, false);
                child.transform.localScale = Vector3.one * 0.45f;
                var renderer = child.AddComponent<SpriteRenderer>();
                renderer.sprite = ArtLibrary.GetWeaponFireFrame(i);
                renderer.sortingOrder = 32;
                renderer.color = new Color(1f, 0.55f, 0.16f, 0.95f);
                _bits[i] = renderer;
            }
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            var radius = Mathf.Lerp(0.15f, 1.35f, u);
            for (var i = 0; i < _bits.Length; i++)
            {
                var bit = _bits[i];
                if (bit == null) continue;
                var angle = i / (float)_bits.Length * Mathf.PI * 2f;
                bit.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
                bit.sprite = ArtLibrary.GetWeaponFireFrame(i + Mathf.FloorToInt(_age * 16f));
                var color = bit.color;
                color.a = (1f - u) * 0.95f;
                bit.color = color;
            }

            if (_age >= Duration)
                Destroy(gameObject);
        }
    }

    public class IceBoomerangShot : MonoBehaviour
    {
        const float Speed = 12f;
        const float HitRadius = 0.72f;

        PlayerStats _source;
        Vector2 _direction;
        float _outLeft;
        bool _returning;
        float _life = 2.6f;
        SpriteRenderer _renderer;
        readonly HashSet<EnemyActor> _hit = new();

        public static void Spawn(PlayerStats source, EnemyActor target)
        {
            if (source == null || target == null) return;
            var origin = (Vector2)source.transform.position + Vector2.up * 0.32f;
            var aim = (Vector2)target.transform.position + Vector2.up * 0.28f;
            var dir = aim - origin;
            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.right;
            else
                dir.Normalize();

            var go = new GameObject("IceBoomerang");
            go.transform.position = origin;
            go.transform.localScale = new Vector3(0.85f, 0.28f, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.Sparkles2 != null ? ArtLibrary.Sparkles2 : ArtLibrary.Sparkles;
            renderer.color = new Color(0.62f, 0.9f, 1f, 0.95f);
            renderer.sortingOrder = 28;
            go.AddComponent<YSortRenderer>().Configure(8);

            var shot = go.AddComponent<IceBoomerangShot>();
            shot._source = source;
            shot._renderer = renderer;
            shot._direction = dir;
            shot._outLeft = HeroTalentCatalog.BoomerangTravel;
        }

        void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f || _source == null)
            {
                Destroy(gameObject);
                return;
            }

            var step = Speed * Time.deltaTime;
            if (!_returning)
            {
                transform.position += (Vector3)(_direction * step);
                _outLeft -= step;
                if (_outLeft <= 0f)
                {
                    _returning = true;
                    _hit.Clear();
                }
            }
            else
            {
                var home = (Vector2)_source.transform.position + Vector2.up * 0.32f;
                var to = home - (Vector2)transform.position;
                if (to.sqrMagnitude < 0.2f)
                {
                    Destroy(gameObject);
                    return;
                }

                _direction = to.normalized;
                transform.position += (Vector3)(_direction * Mathf.Min(step, to.magnitude));
            }

            transform.Rotate(0f, 0f, 640f * Time.deltaTime);
            if (_renderer != null)
                _renderer.flipX = _direction.x < 0f;
            DamageAlongPath();
        }

        void DamageAlongPath()
        {
            if (_source == null || _source.IsDead) return;
            var pos = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive || _hit.Contains(enemy)) continue;
                var torso = (Vector2)enemy.transform.position + Vector2.up * 0.28f;
                if (Vector2.Distance(pos, torso) > HitRadius) continue;
                _hit.Add(enemy);
                CombatDamage.Apply(_source, enemy, HeroTalentCatalog.BoomerangDamage);
                enemy.ApplyChill(HeroTalentCatalog.BoomerangChill);
            }
        }
    }
}
