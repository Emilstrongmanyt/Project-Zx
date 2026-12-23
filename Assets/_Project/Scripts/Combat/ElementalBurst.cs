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
            if (GameSessionContext.SelectedClass == PlayerClass.Elementalist)
            {
                range *= Mathf.Max(
                    0.25f,
                    StatCaps.ScaleAttackRangeMultiplier(PlayerClass.Elementalist, source.AttackRangeMultiplier));
            }

            var target = FindNearest(source.transform.position, range);
            if (target == null) return false;

            switch (id)
            {
                case HeroTalentId.Fireball:
                    var fireDamage = source.RunFireInferno ? 1.4f : 1f;
                    var fireRadius = source.RunFireInferno ? 1.45f : 1f;
                    FireballShot.Spawn(source, target, 0f, fireDamage, fireRadius);
                    if (source.RunFireVolley)
                    {
                        FireballShot.Spawn(source, target, -18f, fireDamage, fireRadius);
                        FireballShot.Spawn(source, target, 18f, fireDamage, fireRadius);
                    }
                    return true;
                case HeroTalentId.IceBoomerang:
                    IceBoomerangShot.Spawn(source, target, 0f);
                    if (source.RunIceTwin)
                        IceBoomerangShot.Spawn(source, target, 26f);
                    return true;
                case HeroTalentId.ThunderStrike:
                    var splashMul = HeroTalentCatalog.ThunderSplash * (source.RunThunderOverload ? 1.45f : 1f);
                    var splashRadius = HeroTalentCatalog.ThunderSplashRadius * (source.RunThunderOverload ? 1.6f : 1f);
                    LightningBoltProjectile.Spawn(
                        source.transform.position + Vector3.up * 0.4f,
                        target,
                        source,
                        HeroTalentCatalog.ThunderDamage,
                        splashMul,
                        splashRadius,
                        chainBudget: source.RunMageChain ? 2 : 1);
                    if (source.RunThunderChain)
                        ChainFrom(source, target, 2);
                    if (source.RunThunderAftershock)
                        ThunderAftershock.Schedule(source, target);
                    return true;
                default:
                    return false;
            }
        }

        static void ChainFrom(PlayerStats source, EnemyActor from, int jumps)
        {
            var previous = from;
            var skipped = new HashSet<EnemyActor> { from };
            var multiplier = HeroTalentCatalog.ThunderDamage * 0.7f;
            for (var n = 0; n < jumps; n++)
            {
                var next = FindNearestExcept(previous.transform.position, 3.4f, skipped);
                if (next == null) return;
                skipped.Add(next);
                LightningBoltProjectile.Spawn(
                    previous.transform.position + Vector3.up * 0.4f,
                    next,
                    source,
                    multiplier,
                    0f,
                    0f,
                    chainChance: 0f,
                    chainBudget: 0);
                previous = next;
                multiplier *= 0.75f;
            }
        }

        static EnemyActor FindNearestExcept(Vector3 origin, float range, HashSet<EnemyActor> skipped)
        {
            EnemyActor best = null;
            var bestDist = range;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive || skipped.Contains(enemy)) continue;
                var dist = Vector2.Distance(origin, enemy.transform.position);
                if (dist > bestDist) continue;
                bestDist = dist;
                best = enemy;
            }

            return best;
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
        float _damageScale = 1f;
        float _radiusScale = 1f;
        SpriteRenderer _renderer;

        public static void Spawn(PlayerStats source, EnemyActor target, float spreadDegrees, float damageScale, float radiusScale)
        {
            if (source == null || target == null) return;
            var origin = (Vector2)source.transform.position + Vector2.up * 0.35f;
            var aim = (Vector2)target.transform.position + Vector2.up * 0.28f;
            var dir = aim - origin;
            if (dir.sqrMagnitude < 0.04f)
                dir = Vector2.right;
            else
                dir.Normalize();
            if (Mathf.Abs(spreadDegrees) > 0.01f)
            {
                var rad = spreadDegrees * Mathf.Deg2Rad;
                var cos = Mathf.Cos(rad);
                var sin = Mathf.Sin(rad);
                dir = new Vector2(dir.x * cos - dir.y * sin, dir.x * sin + dir.y * cos);
            }

            var travel = Mathf.Max(3.2f, Vector2.Distance(origin, aim));
            var start = origin + dir * (Mathf.Abs(spreadDegrees) > 0.01f ? 0.45f : 0f);
            var go = new GameObject("Fireball");
            go.transform.position = start;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.GetFireballFrame(0);
            renderer.sortingOrder = 28;
            renderer.color = Color.white;
            go.transform.localScale = Vector3.one * (1.15f * Mathf.Max(1f, radiusScale));
            go.AddComponent<YSortRenderer>().Configure(8);

            var shot = go.AddComponent<FireballShot>();
            shot._source = source;
            shot._renderer = renderer;
            shot._aim = origin + dir * travel;
            shot._damageScale = Mathf.Max(0.1f, damageScale);
            shot._radiusScale = Mathf.Max(0.1f, radiusScale);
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
                    _renderer.sprite = ArtLibrary.GetFireballFrame(_frame);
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
                    var splashReach = HeroTalentCatalog.FireballSplashRadius * _radiusScale;
                    if (away > splashReach && enemy != direct) continue;
                    var multiplier = enemy == direct || away <= HitRadius
                        ? HeroTalentCatalog.FireballDamage
                        : HeroTalentCatalog.FireballSplash;
                    CombatDamage.Apply(_source, enemy, multiplier * _damageScale);
                }

                if (_source.RunFirePyre)
                    PyrePatch.Spawn(pos, _source, HeroTalentCatalog.FireballSplashRadius * _radiusScale);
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
                child.transform.localScale = Vector3.one * 0.72f;
                var renderer = child.AddComponent<SpriteRenderer>();
                renderer.sprite = ArtLibrary.GetFireballFrame(i);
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
                bit.sprite = ArtLibrary.GetFireballFrame(i + Mathf.FloorToInt(_age * 16f));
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
        const float HitRadius = 0.78f;

        PlayerStats _source;
        Vector2 _direction;
        float _outLeft;
        bool _returning;
        bool _shatters;
        float _hitScale = 1f;
        float _chillDuration = HeroTalentCatalog.BoomerangChill;
        float _shatterRadius = 1.35f;
        float _life = 2.6f;
        float _trailTimer;
        float _frameTimer;
        int _frame;
        SpriteRenderer _renderer;
        readonly HashSet<EnemyActor> _hit = new();

        public static void Spawn(PlayerStats source, EnemyActor target, float spreadDegrees)
        {
            if (source == null || target == null) return;
            var origin = (Vector2)source.transform.position + Vector2.up * 0.32f;
            var aim = (Vector2)target.transform.position + Vector2.up * 0.28f;
            var dir = aim - origin;
            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.right;
            else
                dir.Normalize();
            if (Mathf.Abs(spreadDegrees) > 0.01f)
            {
                var rad = spreadDegrees * Mathf.Deg2Rad;
                var cos = Mathf.Cos(rad);
                var sin = Mathf.Sin(rad);
                dir = new Vector2(dir.x * cos - dir.y * sin, dir.x * sin + dir.y * cos);
            }

            var go = new GameObject("IceBoomerang");
            go.transform.position = origin;
            go.transform.localScale = Vector3.one * 1.15f;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.GetIceBoomerangFrame(0);
            renderer.color = Color.white;
            renderer.sortingOrder = 36;
            go.AddComponent<YSortRenderer>().Configure(12);

            if (source.RunIceHoarfrost)
            {
                go.transform.localScale = Vector3.one * 1.32f;
                renderer.color = new Color(0.72f, 0.94f, 1f);
            }

            var shot = go.AddComponent<IceBoomerangShot>();
            shot._source = source;
            shot._renderer = renderer;
            shot._direction = dir;
            shot._outLeft = HeroTalentCatalog.BoomerangTravel;
            shot._shatters = source.RunIceShatter;
            shot._hitScale = source.RunIceHoarfrost ? 1.2f : 1f;
            shot._chillDuration = HeroTalentCatalog.BoomerangChill * (source.RunIceHoarfrost ? 1.8f : 1f);
            shot._shatterRadius = source.RunIceHoarfrost ? 1.9f : 1.35f;
            shot.Aim();
        }

        void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f || _source == null)
            {
                Destroy(gameObject);
                return;
            }

            _frameTimer += Time.deltaTime;
            if (_frameTimer >= 0.08f)
            {
                _frameTimer = 0f;
                _frame++;
                if (_renderer != null)
                    _renderer.sprite = ArtLibrary.GetIceBoomerangFrame(_frame);
            }

            _trailTimer -= Time.deltaTime;
            if (_trailTimer <= 0f)
            {
                _trailTimer = 0.045f;
                IceTrail.Spawn(transform.position);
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
                    IcePuff.Spawn(transform.position);
                }
            }
            else
            {
                var home = (Vector2)_source.transform.position + Vector2.up * 0.32f;
                var to = home - (Vector2)transform.position;
                if (to.sqrMagnitude < 0.2f)
                {
                    IcePuff.Spawn(transform.position);
                    Destroy(gameObject);
                    return;
                }

                _direction = to.normalized;
                transform.position += (Vector3)(_direction * Mathf.Min(step, to.magnitude));
            }

            Aim();
            DamageAlongPath();
        }

        void Aim()
        {
            var angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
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
                CombatDamage.Apply(_source, enemy, HeroTalentCatalog.BoomerangDamage * _hitScale);
                enemy.ApplyChill(_chillDuration);
                if (_shatters)
                    ShatterAround(pos, enemy);
            }
        }

        void ShatterAround(Vector2 pos, EnemyActor primary)
        {
            IcePuff.Spawn(pos);
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == primary || !enemy.IsAlive || _hit.Contains(enemy)) continue;
                if (Vector2.Distance(pos, enemy.transform.position) > _shatterRadius) continue;
                _hit.Add(enemy);
                CombatDamage.Apply(_source, enemy, HeroTalentCatalog.BoomerangDamage * 0.55f * _hitScale);
                enemy.ApplyChill(_chillDuration);
            }
        }
    }

    public class IceTrail : MonoBehaviour
    {
        const float Duration = 0.28f;
        SpriteRenderer _renderer;
        float _age;

        public static void Spawn(Vector3 position)
        {
            var go = new GameObject("IceTrail");
            go.transform.position = position;
            go.transform.localScale = Vector3.one * 0.42f;
            go.AddComponent<IceTrail>();
        }

        void Awake()
        {
            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = ArtLibrary.GetIceBoomerangFrame(0);
            _renderer.color = new Color(0.7f, 0.92f, 1f, 0.7f);
            _renderer.sortingOrder = 30;
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            if (_renderer != null)
            {
                var color = _renderer.color;
                color.a = (1f - u) * 0.7f;
                _renderer.color = color;
            }

            if (_age >= Duration)
                Destroy(gameObject);
        }
    }

    public class IcePuff : MonoBehaviour
    {
        const int Count = 6;
        const float Duration = 0.26f;
        SpriteRenderer[] _bits;
        float _age;

        public static void Spawn(Vector3 position)
        {
            var go = new GameObject("IcePuff");
            go.transform.position = position;
            go.AddComponent<IcePuff>();
        }

        void Awake()
        {
            _bits = new SpriteRenderer[Count];
            for (var i = 0; i < Count; i++)
            {
                var child = new GameObject("Shard");
                child.transform.SetParent(transform, false);
                child.transform.localScale = Vector3.one * 0.38f;
                var renderer = child.AddComponent<SpriteRenderer>();
                renderer.sprite = ArtLibrary.GetIceBoomerangFrame(i);
                renderer.sortingOrder = 34;
                renderer.color = new Color(0.75f, 0.95f, 1f, 0.9f);
                _bits[i] = renderer;
            }
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            var radius = Mathf.Lerp(0.1f, 0.9f, u);
            for (var i = 0; i < _bits.Length; i++)
            {
                var bit = _bits[i];
                if (bit == null) continue;
                var angle = i / (float)_bits.Length * Mathf.PI * 2f;
                bit.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
                var color = bit.color;
                color.a = (1f - u) * 0.9f;
                bit.color = color;
            }

            if (_age >= Duration)
                Destroy(gameObject);
        }
    }

    /// <summary>Pyre: a short burning patch left where a fireball bursts.</summary>
    public class PyrePatch : MonoBehaviour
    {
        const float Duration = 1.6f;
        const float TickInterval = 0.4f;

        PlayerStats _source;
        float _radius;
        float _age;
        float _tickIn;
        SpriteRenderer _renderer;

        public static void Spawn(Vector2 origin, PlayerStats source, float radius)
        {
            if (source == null) return;
            var go = new GameObject("Pyre");
            go.transform.position = origin;
            var patch = go.AddComponent<PyrePatch>();
            patch._source = source;
            patch._radius = Mathf.Max(0.6f, radius);
            patch._tickIn = TickInterval;
        }

        void Awake()
        {
            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = ArtLibrary.GetFireballFrame(2);
            _renderer.sortingOrder = 18;
            _renderer.color = new Color(1f, 0.45f, 0.12f, 0.72f);
            transform.localScale = Vector3.one * 1.6f;
        }

        void Update()
        {
            _age += Time.deltaTime;
            _tickIn -= Time.deltaTime;
            if (_renderer != null)
            {
                var fade = 1f - Mathf.Clamp01(_age / Duration);
                _renderer.color = new Color(1f, 0.42f + 0.2f * Mathf.Sin(_age * 14f), 0.1f, 0.35f + 0.4f * fade);
                _renderer.sprite = ArtLibrary.GetFireballFrame(Mathf.FloorToInt(_age * 12f));
                transform.localScale = Vector3.one * (_radius * (1.15f + 0.08f * Mathf.Sin(_age * 9f)));
            }

            if (_tickIn <= 0f)
            {
                _tickIn += TickInterval;
                Tick();
            }

            if (_age >= Duration)
                Destroy(gameObject);
        }

        void Tick()
        {
            if (_source == null || _source.IsDead) return;
            var pos = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (Vector2.Distance(pos, enemy.transform.position) > _radius) continue;
                CombatDamage.Apply(_source, enemy, HeroTalentCatalog.FireballDamage * 0.35f);
            }
        }
    }

    /// <summary>Aftershock: a second, smaller bolt on the same target. No chain and no splash.</summary>
    public class ThunderAftershock : MonoBehaviour
    {
        const float Delay = 0.45f;

        PlayerStats _source;
        EnemyActor _target;
        float _left = Delay;

        public static void Schedule(PlayerStats source, EnemyActor target)
        {
            if (source == null || target == null) return;
            var go = new GameObject("ThunderAftershock");
            var shock = go.AddComponent<ThunderAftershock>();
            shock._source = source;
            shock._target = target;
        }

        void Update()
        {
            _left -= Time.deltaTime;
            if (_left > 0f) return;
            if (_source != null && !_source.IsDead && _target != null && _target.IsAlive)
            {
                LightningBoltProjectile.Spawn(
                    _source.transform.position + Vector3.up * 0.55f,
                    _target,
                    _source,
                    HeroTalentCatalog.ThunderDamage * 0.55f,
                    0f,
                    0f,
                    chainChance: 0f,
                    chainBudget: 0);
            }

            Destroy(gameObject);
        }
    }
}
