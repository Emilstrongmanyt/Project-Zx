using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.HeroEditor;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Staff shadowbolt. Base cast is every 1.5s before attack speed.
    /// Reach matches the magician's focused bolt.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class NecromancerCombat : MonoBehaviour
    {
        const float BaseReach = 3.6f;
        const float AttackInterval = 1.5f;
        const float CastDuration = 0.32f;
        const float StaffRestAngle = -28f;
        const float StaffCastAngle = 18f;
        const float VolleySpreadDegrees = 16f;

        float _cooldown;
        float _castTimer;
        bool _casting;
        SpriteRenderer _bodyRenderer;
        Transform _staffPivot;

        float AttackRange
        {
            get
            {
                var stats = GetComponent<PlayerStats>();
                var rangeMul = stats != null ? stats.AttackRangeMultiplier : GameSave.AttackRangeMultiplier;
                var scaled = StatCaps.ScaleAttackRangeMultiplier(PlayerClass.Necromancer, rangeMul);
                return BaseReach * scaled;
            }
        }

        void Awake()
        {
            _bodyRenderer = GetComponent<SpriteRenderer>();
            SetupStaff();
        }

        void Start() => HeroEditorCombatBridge.HideLegacyWeapons(this);

        void SetupStaff()
        {
            var pivotGo = new GameObject("StaffPivot");
            pivotGo.transform.SetParent(transform, false);
            pivotGo.transform.localPosition = new Vector3(0.08f, -0.22f, 0f);
            _staffPivot = pivotGo.transform;

            var staffGo = new GameObject("Staff");
            staffGo.transform.SetParent(_staffPivot, false);
            staffGo.transform.localPosition = new Vector3(0.28f, 0.04f, 0f);
            staffGo.transform.localScale = Vector3.one;

            var staffRenderer = staffGo.AddComponent<SpriteRenderer>();
            staffRenderer.sprite = ArtLibrary.GetClassWeaponSprite(PlayerClass.Necromancer);
            staffRenderer.color = new Color(0.62f, 0.38f, 0.92f, 1f);
            staffRenderer.sortingOrder = 20;
            staffGo.AddComponent<YSortRenderer>().Configure(3);

            _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffRestAngle);
        }

        void Update()
        {
            if (GetComponent<PlayerStats>().IsDead) return;

            _castTimer -= Time.deltaTime;
            if (_casting && _castTimer <= 0f)
            {
                _casting = false;
                if (_staffPivot != null)
                    _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffRestAngle);
            }

            if (_casting) return;

            var stats = GetComponent<PlayerStats>();
            var attackSpeed = stats != null ? stats.EffectiveAttackSpeed : 1f;
            _cooldown -= Time.deltaTime * attackSpeed;
            if (_cooldown > 0f) return;

            var range = AttackRange;
            var anchor = FindClosestEnemy(range);
            if (anchor == null) return;

            PerformCast(stats, anchor, range);
        }

        void PerformCast(PlayerStats stats, EnemyActor anchor, float range)
        {
            AudioManager.Instance?.PlaySwingSfx();
            _cooldown = AttackInterval;
            _casting = true;
            _castTimer = CastDuration;

            var faceRight = anchor.transform.position.x >= transform.position.x;
            HeroEditorCombatBridge.Slash(this, faceRight, _bodyRenderer);

            if (_staffPivot != null && !HeroEditorCombatBridge.IsActive(this))
                _staffPivot.localRotation = Quaternion.Euler(0f, 0f, StaffCastAngle);

            var origin = (Vector2)transform.position + Vector2.up * 0.36f;
            var aim = (Vector2)anchor.transform.position + Vector2.up * 0.28f;
            var dir = aim - origin;
            if (dir.sqrMagnitude < 0.04f)
                dir = Vector2.right;
            else
                dir.Normalize();

            var damageScale = stats != null && stats.RunShadowVolley ? 0.65f : 1f;
            var explode = stats != null && stats.RunShadowBurst;
            var extraHits = stats != null && stats.RunShadowPierce ? 2 : 0;
            if (stats != null && stats.RunShadowVolley)
            {
                var side = new Vector2(-dir.y, dir.x) * 0.32f;
                ShadowBolt.Spawn(stats, origin - side, Rotate(dir, -VolleySpreadDegrees), range, damageScale, explode, extraHits);
                ShadowBolt.Spawn(stats, origin, dir, range, damageScale, explode, extraHits);
                ShadowBolt.Spawn(stats, origin + side, Rotate(dir, VolleySpreadDegrees), range, damageScale, explode, extraHits);
                return;
            }

            ShadowBolt.Spawn(stats, origin, dir, range, damageScale, explode, extraHits);
        }

        static Vector2 Rotate(Vector2 dir, float degrees)
        {
            var rad = degrees * Mathf.Deg2Rad;
            var cos = Mathf.Cos(rad);
            var sin = Mathf.Sin(rad);
            return new Vector2(dir.x * cos - dir.y * sin, dir.x * sin + dir.y * cos);
        }

        EnemyActor FindClosestEnemy(float range)
        {
            EnemyActor best = null;
            var bestDist = range;
            var origin = (Vector2)transform.position;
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

    /// <summary>
    /// Fireball frames, scaled down and tinted dark purple. Direct hit, optional splash, optional pierce.
    /// </summary>
    public class ShadowBolt : MonoBehaviour
    {
        const float Speed = 11f;
        const float HitRadius = 0.42f;
        const float DirectDamage = 1.45f;
        const float SplashDamage = 0.5f;
        const float SplashRadius = 1.65f;
        static readonly Color Tint = new Color(0.48f, 0.2f, 0.78f, 1f);

        PlayerStats _source;
        Vector2 _dir;
        float _remaining;
        float _frameTimer;
        int _frame;
        float _damageScale = 1f;
        bool _explode;
        int _extraHits;
        int _pierceBudget;
        int _impacts;
        bool _spent;
        SpriteRenderer _renderer;
        EnemyActor[] _hit;
        int _hitCount;

        public static void Spawn(
            PlayerStats source,
            Vector2 origin,
            Vector2 dir,
            float travel,
            float damageScale,
            bool explode,
            int extraHits)
        {
            if (source == null) return;
            if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
            else dir.Normalize();

            var go = new GameObject("ShadowBolt");
            go.transform.position = origin + dir * 0.28f;
            go.transform.localScale = Vector3.one * 0.546f;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.GetFireballFrame(0);
            renderer.color = Tint;
            renderer.sortingOrder = 28;
            go.AddComponent<YSortRenderer>().Configure(8);

            var bolt = go.AddComponent<ShadowBolt>();
            bolt._source = source;
            bolt._renderer = renderer;
            bolt._dir = dir;
            bolt._remaining = Mathf.Max(1.6f, travel);
            bolt._damageScale = Mathf.Max(0.1f, damageScale);
            bolt._explode = explode;
            bolt._extraHits = Mathf.Max(0, extraHits);
            bolt._pierceBudget = bolt._extraHits;
            bolt._hit = new EnemyActor[8];
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }

        void Update()
        {
            if (_spent) return;
            _frameTimer += Time.deltaTime;
            if (_frameTimer >= 0.06f)
            {
                _frameTimer = 0f;
                _frame++;
                if (_renderer != null)
                    _renderer.sprite = ArtLibrary.GetFireballFrame(_frame);
            }

            var step = Mathf.Min(_remaining, Speed * Time.deltaTime);
            var next = (Vector2)transform.position + _dir * step;
            transform.position = next;
            _remaining -= step;

            var hit = Overlap(next, HitRadius);
            if (hit != null)
                Impact(next, hit);

            if (_spent || _remaining > 0.02f) return;
            Destroy(gameObject);
        }

        void Impact(Vector2 pos, EnemyActor direct)
        {
            if (_source == null || _source.IsDead)
            {
                Destroy(gameObject);
                return;
            }

            Remember(direct);
            CombatDamage.Apply(_source, direct, DirectDamage * _damageScale);
            HitFlash.FlashSprite(direct.gameObject);
            var pierceHit = _impacts > 0 && _pierceBudget > 0;
            _impacts++;
            if (_explode || pierceHit)
                Splash(pos, direct);

            if (_explode || pierceHit)
                ShadowBurst.Spawn(pos);

            if (_extraHits <= 0)
            {
                _spent = true;
                Destroy(gameObject);
                return;
            }

            _extraHits--;
        }

        void Splash(Vector2 pos, EnemyActor direct)
        {
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == direct || !enemy.IsAlive || AlreadyHit(enemy)) continue;
                var to = (Vector2)enemy.transform.position - pos;
                if (to.sqrMagnitude > SplashRadius * SplashRadius) continue;
                // Leave the enemy straight ahead for the next pierce impact.
                var along = Vector2.Dot(to, _dir);
                if (along > 0.2f && (to - _dir * along).sqrMagnitude < 0.2f) continue;
                CombatDamage.Apply(_source, enemy, SplashDamage * _damageScale);
            }
        }

        bool AlreadyHit(EnemyActor enemy)
        {
            for (var i = 0; i < _hitCount; i++)
            {
                if (_hit[i] == enemy) return true;
            }

            return false;
        }

        void Remember(EnemyActor enemy)
        {
            if (enemy == null || AlreadyHit(enemy) || _hitCount >= _hit.Length) return;
            _hit[_hitCount++] = enemy;
        }

        EnemyActor Overlap(Vector2 pos, float radius)
        {
            EnemyActor best = null;
            var bestDist = radius;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive || AlreadyHit(enemy)) continue;
                var dist = Vector2.Distance(pos, (Vector2)enemy.transform.position + Vector2.up * 0.2f);
                if (dist > bestDist) continue;
                bestDist = dist;
                best = enemy;
            }

            return best;
        }
    }

    /// <summary>Short purple pop when a shadowbolt bursts.</summary>
    public class ShadowBurst : MonoBehaviour
    {
        const float Duration = 0.22f;
        float _age;
        SpriteRenderer _renderer;

        public static void Spawn(Vector2 origin)
        {
            var go = new GameObject("ShadowBurst");
            go.transform.position = origin;
            go.AddComponent<ShadowBurst>();
        }

        void Awake()
        {
            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = ArtLibrary.GetFireballFrame(2);
            _renderer.color = new Color(0.55f, 0.22f, 0.9f, 0.85f);
            _renderer.sortingOrder = 30;
            transform.localScale = Vector3.one * 0.385f;
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            transform.localScale = Vector3.one * Mathf.Lerp(0.385f, 0.945f, u);
            if (_renderer != null)
            {
                var color = _renderer.color;
                color.a = (1f - u) * 0.85f;
                _renderer.color = color;
                _renderer.sprite = ArtLibrary.GetFireballFrame(Mathf.FloorToInt(_age * 16f));
            }

            if (u >= 1f)
                Destroy(gameObject);
        }
    }
}
