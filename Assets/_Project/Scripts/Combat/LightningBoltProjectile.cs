using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Magician lightning. A jagged bolt runs from the cast point to the target
    /// torso, flickers through a few frames, then deals the hit and splash.
    /// </summary>
    public class LightningBoltProjectile : MonoBehaviour
    {
        const float GrowTime = 0.08f;
        const float HoldTime = 0.12f;
        const float FrameTime = 0.04f;
        const float TorsoOffsetY = 0.28f;
        /// <summary>Matches CreateLightningBoltFrame (28px / 64px per unit).</summary>
        const float BoltThickness = 28f / 64f;

        Transform _caster;
        Vector3 _fallbackOrigin;
        EnemyActor _target;
        PlayerStats _source;
        float _primaryMultiplier;
        float _splashMultiplier;
        float _splashRadius;
        bool _ray;
        bool _allowPierce;
        /// <summary>Chance this bolt chains. Magician bolts halve it after each success.</summary>
        float _chainChance;
        int _chainBudget;
        bool _halveChain;
        Vector2 _direction;
        float _length;
        bool _fromPoint;
        Vector3 _from;
        HashSet<EnemyActor> _alreadyHit;
        float _age;
        float _frameTimer;
        int _frame;
        bool _resolved;
        SpriteRenderer _renderer;
        YSortRenderer _sort;

        public static void Spawn(
            Vector3 origin,
            EnemyActor target,
            PlayerStats source,
            float primaryMultiplier,
            float splashMultiplier,
            float splashRadius,
            float chainChance = 0.2f,
            int chainBudget = 1,
            bool halveChain = false)
        {
            if (target == null || source == null) return;
            var lightning = 1f + Mathf.Max(0f, source.RunLightningDamageBonus);

            var go = new GameObject("LightningBolt");
            go.transform.position = origin;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ArtLibrary.GetLightningBoltFrame(0);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(0.2f, BoltThickness);
            sr.sortingOrder = 30;

            var sort = go.AddComponent<YSortRenderer>();
            sort.Configure(8);

            var bolt = go.AddComponent<LightningBoltProjectile>();
            bolt._caster = source.transform;
            bolt._fallbackOrigin = origin;
            bolt._target = target;
            bolt._source = source;
            bolt._primaryMultiplier = primaryMultiplier * lightning;
            bolt._splashMultiplier = splashMultiplier * lightning;
            bolt._splashRadius = splashRadius;
            bolt._allowPierce = true;
            bolt._chainChance = Mathf.Clamp01(chainChance);
            bolt._chainBudget = chainBudget;
            bolt._halveChain = halveChain;
            bolt._renderer = sr;
            bolt._sort = sort;
            bolt.Aim(0.25f);
        }

        /// <summary>
        /// Fixed bolt along <paramref name="direction"/> for <paramref name="length"/> world units.
        /// Enemies already in <paramref name="alreadyHit"/> are skipped, then marked when hit.
        /// </summary>
        public static void SpawnRay(
            Vector3 origin,
            Vector2 direction,
            float length,
            PlayerStats source,
            float damageMultiplier,
            HashSet<EnemyActor> alreadyHit,
            float chainChance = 0.2f,
            int chainBudget = 1,
            bool halveChain = false)
        {
            if (source == null) return;
            var lightning = 1f + Mathf.Max(0f, source.RunLightningDamageBonus);
            var dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;

            var go = new GameObject("LightningBolt");
            go.transform.position = origin;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ArtLibrary.GetLightningBoltFrame(0);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(0.2f, BoltThickness);
            sr.sortingOrder = 30;

            var sort = go.AddComponent<YSortRenderer>();
            sort.Configure(8);

            var bolt = go.AddComponent<LightningBoltProjectile>();
            bolt._fallbackOrigin = origin;
            bolt._source = source;
            bolt._primaryMultiplier = damageMultiplier * lightning;
            bolt._ray = true;
            bolt._direction = dir;
            bolt._length = Mathf.Max(0.2f, length);
            bolt._alreadyHit = alreadyHit;
            bolt._chainChance = Mathf.Clamp01(chainChance);
            bolt._chainBudget = chainBudget;
            bolt._halveChain = halveChain;
            bolt._renderer = sr;
            bolt._sort = sort;
            bolt.Aim(0.25f);
        }

        void Update()
        {
            if (_resolved) return;

            _age += Time.deltaTime;
            _frameTimer -= Time.deltaTime;
            if (_frameTimer <= 0f)
            {
                _frameTimer = FrameTime;
                _frame++;
                if (_renderer != null)
                    _renderer.sprite = ArtLibrary.GetLightningBoltFrame(_frame);
            }

            Aim(Mathf.Clamp01(_age / GrowTime));
            if (_age < GrowTime + HoldTime) return;
            Resolve();
        }

        void Aim(float grow)
        {
            Vector3 origin;
            Vector3 aim;
            if (_ray)
            {
                origin = transform.position;
                aim = origin + (Vector3)(_direction * _length);
            }
            else
            {
                origin = _fromPoint
                    ? _from
                    : _caster != null
                        ? _caster.position + new Vector3(0f, 0.36f, 0f)
                        : _fallbackOrigin;
                if (!_fromPoint)
                    _fallbackOrigin = origin;
                aim = origin + Vector3.right * 0.6f;
                if (_target != null)
                    aim = _target.transform.position + Vector3.up * TorsoOffsetY;
                transform.position = origin;
            }

            var delta = (Vector2)(aim - origin);
            if (delta.sqrMagnitude < 0.0001f)
                delta = Vector2.right;

            var dist = delta.magnitude;
            var dir = delta / dist;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            if (_renderer != null)
            {
                var length = Mathf.Max(0.15f, dist * grow);
                _renderer.drawMode = SpriteDrawMode.Tiled;
                _renderer.size = new Vector2(length, BoltThickness);
            }

            // Sort with the lower end so the bolt draws in front of the target.
            _sort?.Configure(6, aim.y - origin.y - 0.15f);
        }

        void Resolve()
        {
            _resolved = true;
            if (_ray)
                HitAlongRay();
            else if (_source != null && _target != null)
            {
                var targetPos = _target.transform.position;
                CombatDamage.Apply(_source, _target, _primaryMultiplier);
                EnemyActor pierced = null;
                if (_allowPierce && _source.RunMageChain)
                    pierced = PiercePast(BoltOrigin(), targetPos);
                var chained = MaybeChain(targetPos, _target, pierced, _primaryMultiplier, _chainChance);
                Splash(targetPos, pierced, chained);
            }
            else if (!_ray)
            {
                var center = _target != null ? _target.transform.position : (Vector3)_fallbackOrigin;
                Splash(center, null, null);
            }

            Destroy(gameObject);
        }

        Vector3 BoltOrigin()
        {
            if (_fromPoint) return _from;
            if (_caster != null) return _caster.position + new Vector3(0f, 0.36f, 0f);
            return _fallbackOrigin;
        }

        void HitAlongRay()
        {
            if (_source == null) return;

            var origin = (Vector2)transform.position;
            var dir = _direction.sqrMagnitude > 0.0001f ? _direction.normalized : Vector2.right;
            Vector3 chainFrom = origin;
            EnemyActor chainIgnore = null;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                if (_alreadyHit != null && _alreadyHit.Contains(enemy)) continue;

                var to = (Vector2)enemy.transform.position + Vector2.up * TorsoOffsetY - origin;
                var along = Vector2.Dot(to, dir);
                if (along < -0.15f || along > _length + 0.35f) continue;
                if ((to - dir * along).sqrMagnitude > 0.42f * 0.42f) continue;

                _alreadyHit?.Add(enemy);
                CombatDamage.Apply(_source, enemy, _primaryMultiplier);
                if (chainIgnore == null)
                {
                    chainIgnore = enemy;
                    chainFrom = enemy.transform.position;
                }
            }

            if (chainIgnore != null)
                MaybeChain(chainFrom, chainIgnore, null, _primaryMultiplier, _chainChance);
        }

        EnemyActor PiercePast(Vector3 origin, Vector3 targetPos)
        {
            if (_source == null) return null;
            var dir = (Vector2)(targetPos - origin);
            if (dir.sqrMagnitude < 0.04f)
                dir = Vector2.right;
            else
                dir.Normalize();

            EnemyActor best = null;
            var bestAlong = 2.5f;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == _target || !enemy.IsAlive) continue;
                var to = (Vector2)enemy.transform.position - (Vector2)targetPos;
                var along = Vector2.Dot(to, dir);
                if (along < 0.35f || along > bestAlong) continue;
                if ((to - dir * along).sqrMagnitude > 0.55f * 0.55f) continue;
                bestAlong = along;
                best = enemy;
            }

            if (best != null)
                CombatDamage.Apply(_source, best, _primaryMultiplier * 0.65f);
            return best;
        }

        EnemyActor MaybeChain(Vector3 from, EnemyActor ignore, EnemyActor alsoIgnore, float multiplier, float chance)
        {
            // Each link rolls on its own. A success halves the chance for the next link.
            if (_source == null || _chainBudget <= 0 || chance < 0.025f) return null;
            if (Random.value > chance) return null;

            EnemyActor next = null;
            var best = 3.5f * 3.5f;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == ignore || enemy == alsoIgnore || !enemy.IsAlive) continue;
                var d = ((Vector2)enemy.transform.position - (Vector2)from).sqrMagnitude;
                if (d > best) continue;
                best = d;
                next = enemy;
            }

            if (next == null) return null;
            var nextChance = _halveChain ? chance * 0.5f : chance;
            SpawnChain(from + Vector3.up * TorsoOffsetY, next, _source, multiplier * 0.8f, nextChance, _chainBudget - 1, _halveChain);
            return next;
        }

        static void SpawnChain(Vector3 origin, EnemyActor target, PlayerStats source, float multiplier, float chance, int budget, bool halveChain)
        {
            if (target == null || source == null) return;
            var go = new GameObject("LightningChain");
            go.transform.position = origin;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ArtLibrary.GetLightningBoltFrame(0);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(0.2f, BoltThickness);
            sr.sortingOrder = 31;
            var sort = go.AddComponent<YSortRenderer>();
            sort.Configure(8);

            var bolt = go.AddComponent<LightningBoltProjectile>();
            bolt._fromPoint = true;
            bolt._from = origin;
            bolt._fallbackOrigin = origin;
            bolt._target = target;
            bolt._source = source;
            bolt._primaryMultiplier = multiplier;
            bolt._chainChance = Mathf.Clamp01(chance);
            bolt._chainBudget = budget;
            bolt._halveChain = halveChain;
            bolt._renderer = sr;
            bolt._sort = sort;
            bolt.Aim(0.25f);
        }

        void Splash(Vector3 center, EnemyActor extraIgnore, EnemyActor chainIgnore)
        {
            if (_source == null || _splashRadius <= 0f) return;

            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == _target || enemy == extraIgnore || enemy == chainIgnore || !enemy.IsAlive)
                    continue;
                if (Vector2.Distance(center, enemy.transform.position) > _splashRadius) continue;
                CombatDamage.Apply(_source, enemy, _splashMultiplier);
            }
        }
    }
}
