using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Run-only kill counter for Necromancer kills.
    /// Every 5th kill raises one corpse, up to 20. Level-up can raise that cap to 50.
    /// The next summon after a full pack is a grave champion, and the pack is consumed.
    /// Two champions can stand.
    /// </summary>
    public static class NecromancerRoster
    {
        public const int KillsPerMinion = 5;
        public const int BaseMaxRegulars = 20;
        public const int MaxMinionCap = 50;
        public const int MinionCapStep = 10;
        public const int MaxBosses = 2;
        public const int BaseMaxFriendlies = 21;

        public static int MinionCapBonus { get; private set; }

        public static int MaxRegulars => Mathf.Min(MaxMinionCap, BaseMaxRegulars + MinionCapBonus);

        public static int MaxFriendlies => BaseMaxFriendlies + (MaxRegulars - BaseMaxRegulars);

        public static void SetMinionCapBonus(int bonus)
        {
            MinionCapBonus = Mathf.Clamp(bonus, 0, MaxMinionCap - BaseMaxRegulars);
        }
        public const float MinionLifetime = 30f;

        static int _kills;
        static int _regulars;
        static int _bosses;

        public static void Reset()
        {
            _kills = 0;
            _regulars = 0;
            _bosses = 0;
        }

        public static void NotifyKill(EnemyActor victim)
        {
            if (GameSessionContext.SelectedClass != PlayerClass.Necromancer) return;
            if (victim == null || victim.IsBoss) return;

            _kills++;
            if (_kills % KillsPerMinion != 0) return;

            // A full pack of 20 becomes one grave champion. The level-up cap can hold more
            // regulars afterwards. It does not delay the champion.
            if (_regulars >= BaseMaxRegulars && _bosses < MaxBosses)
            {
                if (!NecromancerBossMinion.TrySpawn(victim)) return;
                var removed = NecromancerMinion.DismissCount(BaseMaxRegulars);
                _regulars = Mathf.Max(0, _regulars - removed);
                _bosses++;
                return;
            }

            if (_regulars >= MaxRegulars) return;
            if (_regulars + _bosses >= MaxFriendlies) return;
            if (NecromancerMinion.TrySpawn(victim))
                _regulars++;
        }

        public static void NotifyRegularDespawn()
        {
            if (_regulars > 0)
                _regulars--;
        }

        public static void NotifyBossDespawn()
        {
            if (_bosses > 0)
                _bosses--;
        }
    }

    /// <summary>
    /// A raised corpse. Uses the victim's walk and attack sheets, seeks its own target,
    /// and swings a front arc. Not registered as an enemy.
    /// </summary>
    public class NecromancerMinion : MonoBehaviour
    {
        const float MoveSpeed = 2.75f;
        const float AttackInterval = 0.95f;
        const float AttackAnimSeconds = 0.42f;
        const float ArcReach = 2.05f;
        const float ArcHalfDegrees = 78f;
        const float DamageMultiplier = 0.7f;
        const float SeparateRadius = 0.95f;
        const float FrameSeconds = 0.1f;
        static readonly Color Tint = new Color(0.64f, 1f, 0.68f, 1f);
        static readonly List<NecromancerMinion> Alive = new();
        static readonly Dictionary<EnemyActor, int> Reserved = new();
        static int _reserveFrame = -1;

        SpriteRenderer _renderer;
        Sprite[] _stand = System.Array.Empty<Sprite>();
        Sprite[] _walk = System.Array.Empty<Sprite>();
        Sprite[] _attack = System.Array.Empty<Sprite>();
        bool _facesRight = true;
        int _frame;
        float _frameTimer;
        float _life;
        float _attackCooldown;
        float _attackAnim;
        float _retargetTimer;
        bool _moving;
        bool _counted;
        bool _listed;
        Vector2 _slotDir = Vector2.right;
        Vector2 _facing = Vector2.right;
        EnemyActor _target;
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
            corpse.CopyRaisedBody(out _stand, out _walk, out _attack, out _facesRight);
            if ((_stand == null || _stand.Length == 0) && (body == null || body.sprite == null))
                return false;
            if (_stand == null || _stand.Length == 0)
                _stand = new[] { body.sprite };
            if (_walk == null || _walk.Length == 0)
                _walk = _stand;
            if (_attack == null || _attack.Length == 0)
                _attack = _stand;

            var slot = Alive.Count * 137.508f * Mathf.Deg2Rad;
            _slotDir = new Vector2(Mathf.Cos(slot), Mathf.Sin(slot));
            var offset = _slotDir * 0.75f + Random.insideUnitCircle * 0.2f;
            transform.position = corpse.transform.position + (Vector3)offset;
            transform.localScale = corpse.transform.localScale;

            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = _stand[0];
            _renderer.color = Tint;
            _renderer.sortingOrder = 6;
            gameObject.AddComponent<YSortRenderer>().Configure(2);
            Face(_slotDir.x >= 0f);

            _life = NecromancerRoster.MinionLifetime;
            _frameTimer = FrameSeconds;
            _attackCooldown = Random.Range(0.15f, 0.55f);
            _counted = true;
            _listed = true;
            Alive.Add(this);
            return true;
        }

        public static void DismissAll() => DismissCount(Alive.Count);

        /// <summary>Removes up to <paramref name="count"/> living regulars. Their roster count is the caller's job.</summary>
        public static int DismissCount(int count)
        {
            var removed = 0;
            while (removed < count && Alive.Count > 0)
            {
                var minion = Alive[0];
                if (minion == null)
                {
                    Alive.RemoveAt(0);
                    continue;
                }

                minion.ReleaseFromRoster();
                Destroy(minion.gameObject);
                removed++;
            }

            return removed;
        }

        public void ReleaseFromRoster()
        {
            _counted = false;
            if (!_listed) return;
            _listed = false;
            Alive.Remove(this);
        }

        void OnDestroy()
        {
            if (_listed)
            {
                _listed = false;
                Alive.Remove(this);
            }

            if (!_counted) return;
            _counted = false;
            NecromancerRoster.NotifyRegularDespawn();
        }

        void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            _attackCooldown -= Time.deltaTime;
            if (_attackAnim > 0f)
            {
                _attackAnim -= Time.deltaTime;
                _moving = false;
                NudgeApart(0.45f);
                Present();
                return;
            }

            _retargetTimer -= Time.deltaTime;
            if (_target == null || !_target.IsAlive || _retargetTimer <= 0f)
            {
                _target = PickTarget();
                _retargetTimer = 0.4f;
            }

            if (_target == null)
            {
                _moving = false;
                NudgeApart(1f);
                Present();
                return;
            }

            var pos = (Vector2)transform.position;
            var targetPos = (Vector2)_target.transform.position;
            var toTarget = targetPos - pos;
            var dist = toTarget.magnitude;
            if (dist > 0.05f)
                _facing = toTarget / dist;

            var goal = targetPos + _slotDir * RingRadius(CountClaims(_target));
            var toGoal = goal - pos;
            var steer = Vector2.zero;
            if (toGoal.sqrMagnitude > 0.02f)
                steer += toGoal.normalized * MoveSpeed;
            steer += Separate(pos) * 3.1f;
            var speedSq = MoveSpeed * MoveSpeed;
            if (steer.sqrMagnitude > speedSq)
                steer = steer.normalized * MoveSpeed;

            _moving = steer.sqrMagnitude > 0.04f;
            if (_moving)
            {
                transform.position += (Vector3)(steer * Time.deltaTime);
                if (Mathf.Abs(steer.x) > 0.04f)
                    Face(steer.x > 0f);
            }
            else if (Mathf.Abs(_facing.x) > 0.04f)
            {
                Face(_facing.x > 0f);
            }

            var inArc = dist <= ArcReach && (dist < 0.2f || Vector2.Angle(_facing, toTarget) <= ArcHalfDegrees);
            if (inArc && _attackCooldown <= 0f)
            {
                _attackCooldown = AttackInterval;
                _attackAnim = AttackAnimSeconds;
                _frame = 0;
                _frameTimer = 0.07f;
                _moving = false;
                StrikeArc();
            }

            Present();
        }

        void NudgeApart(float scale)
        {
            var push = Separate((Vector2)transform.position) * scale;
            if (push.sqrMagnitude < 0.0001f) return;
            transform.position += (Vector3)(push * Time.deltaTime);
        }

        void Present()
        {
            if (_renderer == null) return;
            var frames = _attackAnim > 0f ? _attack : _moving ? _walk : _stand;
            if (frames == null || frames.Length == 0) return;
            _frameTimer -= Time.deltaTime;
            if (_frameTimer <= 0f)
            {
                _frameTimer = _attackAnim > 0f ? 0.07f : FrameSeconds;
                _frame = (_frame + 1) % frames.Length;
            }

            var sprite = frames[Mathf.Clamp(_frame, 0, frames.Length - 1)];
            if (sprite != null)
                _renderer.sprite = sprite;
        }

        void Face(bool faceRight)
        {
            if (_renderer == null) return;
            _renderer.flipX = _facesRight != faceRight;
        }

        void StrikeArc()
        {
            var origin = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var to = (Vector2)enemy.transform.position - origin;
                var dist = to.magnitude;
                if (dist > ArcReach) continue;
                if (dist >= 0.2f && Vector2.Angle(_facing, to) > ArcHalfDegrees) continue;
                var stats = ResolveStats();
                var crit = false;
                var amount = stats != null ? stats.RollDamage(enemy, DamageMultiplier, out crit) : 1;
                enemy.TakeMinionDamage(amount, crit);
                HitFlash.FlashSprite(enemy.gameObject);
            }
        }

        float RingRadius(int claims)
        {
            return Mathf.Lerp(1.05f, 1.7f, Mathf.Clamp01((claims - 1) / 6f));
        }

        int CountClaims(EnemyActor enemy)
        {
            var count = 0;
            for (var i = 0; i < Alive.Count; i++)
            {
                var minion = Alive[i];
                if (minion == null || minion._target != enemy) continue;
                count++;
            }

            return count;
        }

        EnemyActor PickTarget()
        {
            Prune();
            EnemyActor best = null;
            var bestScore = float.MaxValue;
            var origin = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var dist = Vector2.Distance(origin, enemy.transform.position);
                var claims = CountClaims(enemy) + ReservedCount(enemy);
                if (_target == enemy) claims = Mathf.Max(0, claims - 1);
                var score = dist + claims * 3.4f;
                if (score >= bestScore) continue;
                bestScore = score;
                best = enemy;
            }

            if (best != null)
                Reserve(best);
            return best;
        }

        static void BeginReserveFrame()
        {
            if (_reserveFrame == Time.frameCount) return;
            _reserveFrame = Time.frameCount;
            Reserved.Clear();
        }

        static int ReservedCount(EnemyActor enemy)
        {
            BeginReserveFrame();
            return enemy != null && Reserved.TryGetValue(enemy, out var count) ? count : 0;
        }

        static void Reserve(EnemyActor enemy)
        {
            if (enemy == null) return;
            BeginReserveFrame();
            Reserved.TryGetValue(enemy, out var count);
            Reserved[enemy] = count + 1;
        }

        Vector2 Separate(Vector2 origin)
        {
            var push = Vector2.zero;
            for (var i = 0; i < Alive.Count; i++)
            {
                var other = Alive[i];
                if (other == null || other == this) continue;
                var away = origin - (Vector2)other.transform.position;
                var dist = away.magnitude;
                if (dist >= SeparateRadius) continue;
                if (dist < 0.05f)
                    away = _slotDir.sqrMagnitude > 0.01f ? _slotDir : Vector2.right;
                else
                    away /= dist;
                push += away * (SeparateRadius - Mathf.Max(dist, 0.05f));
            }

            return push;
        }

        static void Prune()
        {
            for (var i = Alive.Count - 1; i >= 0; i--)
            {
                if (Alive[i] == null)
                    Alive.RemoveAt(i);
            }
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
    }

    /// <summary>
    /// A grave champion. Tanks nearby enemies, hits hard, and lasts a minute.
    /// Two can stand at once.
    /// </summary>
    public class NecromancerBossMinion : MonoBehaviour
    {
        public const float TauntRadius = 7.5f;
        const float Lifetime = 60f;
        const float MoveSpeed = 2.35f;
        const float AttackInterval = 0.72f;
        const float ArcReach = 2.75f;
        const float ArcHalfDegrees = 100f;
        const float DamageMultiplier = 2.6f;
        static readonly Color Tint = new Color(0.4f, 1f, 0.48f, 1f);
        static readonly List<NecromancerBossMinion> Alive = new();

        public bool IsLiving => _hp > 0 && _life > 0f;

        public static int LivingCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < Alive.Count; i++)
                {
                    var boss = Alive[i];
                    if (boss != null && boss.IsLiving) count++;
                }

                return count;
            }
        }

        public static NecromancerBossMinion Nearest(Vector2 point, float radius)
        {
            NecromancerBossMinion best = null;
            var bestDist = radius * radius;
            for (var i = 0; i < Alive.Count; i++)
            {
                var boss = Alive[i];
                if (boss == null || !boss.IsLiving) continue;
                var dist = ((Vector2)boss.transform.position - point).sqrMagnitude;
                if (dist > bestDist) continue;
                bestDist = dist;
                best = boss;
            }

            return best;
        }

        SpriteRenderer _renderer;
        Sprite[] _stand = System.Array.Empty<Sprite>();
        Sprite[] _walk = System.Array.Empty<Sprite>();
        Sprite[] _attack = System.Array.Empty<Sprite>();
        bool _facesRight = true;
        int _frame;
        float _frameTimer = 0.1f;
        float _life;
        float _attackCooldown;
        float _attackAnim;
        bool _moving;
        bool _counted;
        int _hp;
        int _maxHp;
        Vector2 _facing = Vector2.right;
        Transform _bar;
        Transform _player;
        PlayerStats _stats;

        public static bool TrySpawn(EnemyActor corpse)
        {
            if (corpse == null || LivingCount >= NecromancerRoster.MaxBosses) return false;
            var go = new GameObject("NecromancerBossMinion");
            var boss = go.AddComponent<NecromancerBossMinion>();
            if (!boss.Bind(corpse))
            {
                Destroy(go);
                return false;
            }

            return true;
        }

        public static bool TryAbsorbHit(Vector2 point, float radius, int damage)
        {
            if (damage <= 0) return false;
            NecromancerBossMinion best = null;
            var bestDist = float.MaxValue;
            for (var i = 0; i < Alive.Count; i++)
            {
                var boss = Alive[i];
                if (boss == null || !boss.IsLiving) continue;
                var reach = Mathf.Max(radius, boss.BodyRadius);
                var dist = Vector2.Distance(point, boss.transform.position);
                if (dist > reach || dist >= bestDist) continue;
                bestDist = dist;
                best = boss;
            }

            if (best == null) return false;
            best.TakeHit(damage);
            return true;
        }

        public float BodyRadius
        {
            get
            {
                var extent = _renderer != null && _renderer.sprite != null
                    ? _renderer.sprite.bounds.extents.x * Mathf.Abs(transform.lossyScale.x)
                    : 1.2f;
                return Mathf.Clamp(extent * 0.42f, 1.15f, 2.2f);
            }
        }

        public void TakeHit(int amount)
        {
            if (!IsLiving || amount <= 0) return;
            _hp -= amount;
            HitFlash.FlashSprite(gameObject);
            FloatingDamageNumber.Spawn(transform.position + Vector3.up * 0.8f, amount, isHeroHit: false);
            RefreshBar();
            if (_hp > 0) return;
            Destroy(gameObject);
        }

        bool Bind(EnemyActor corpse)
        {
            var body = corpse.GetComponent<SpriteRenderer>();
            corpse.CopyRaisedBody(out _stand, out _walk, out _attack, out _facesRight);
            if ((_stand == null || _stand.Length == 0) && (body == null || body.sprite == null))
                return false;
            if (_stand == null || _stand.Length == 0)
                _stand = new[] { body.sprite };
            if (_walk == null || _walk.Length == 0) _walk = _stand;
            if (_attack == null || _attack.Length == 0) _attack = _stand;

            transform.position = corpse.transform.position;
            transform.localScale = corpse.transform.localScale * 1.9f;

            _renderer = gameObject.AddComponent<SpriteRenderer>();
            _renderer.sprite = _stand[0];
            _renderer.color = Tint;
            _renderer.sortingOrder = 8;
            gameObject.AddComponent<HitFlash>().SetBaseColor(Tint);
            gameObject.AddComponent<YSortRenderer>().Configure(4);

            var stats = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerStats>();
            _maxHp = Mathf.Max(6000, stats != null ? stats.MaxHp * 25 : 6000);
            _hp = _maxHp;
            BuildBar();

            _life = Lifetime;
            _attackCooldown = 0.35f;
            _counted = true;
            Alive.Add(this);
            return true;
        }

        void BuildBar()
        {
            var root = new GameObject("BossHp");
            root.transform.SetParent(transform, false);
            var parent = transform.localScale;
            var invX = Mathf.Abs(parent.x) > 0.001f ? 1f / parent.x : 1f;
            var invY = Mathf.Abs(parent.y) > 0.001f ? 1f / parent.y : 1f;
            var top = _renderer != null && _renderer.sprite != null ? _renderer.sprite.bounds.max.y : 0.7f;
            root.transform.localPosition = new Vector3(0f, top + 0.22f * invY, 0f);
            root.transform.localScale = new Vector3(1.55f * invX, 0.16f * invY, 1f);
            var back = root.AddComponent<SpriteRenderer>();
            back.sprite = BarSprite();
            back.color = new Color(0.08f, 0.1f, 0.08f, 0.9f);
            back.sortingOrder = 40;

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(root.transform, false);
            fillGo.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
            var fill = fillGo.AddComponent<SpriteRenderer>();
            fill.sprite = BarSprite();
            fill.color = new Color(0.35f, 0.95f, 0.42f, 1f);
            fill.sortingOrder = 41;
            _bar = fillGo.transform;
            RefreshBar();
        }

        void RefreshBar()
        {
            if (_bar == null || _maxHp <= 0) return;
            var ratio = Mathf.Clamp01(_hp / (float)_maxHp);
            _bar.localScale = new Vector3(ratio, 1f, 1f);
            _bar.localPosition = new Vector3(-0.5f + ratio * 0.5f, 0f, 0f);
        }

        static Sprite _barSprite;

        static Sprite BarSprite()
        {
            if (_barSprite != null) return _barSprite;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            var pixels = new Color[16];
            for (var i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            _barSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            return _barSprite;
        }

        void OnDestroy()
        {
            Alive.Remove(this);
            if (!_counted) return;
            _counted = false;
            NecromancerRoster.NotifyBossDespawn();
        }

        void Update()
        {
            if (!IsLiving)
            {
                Destroy(gameObject);
                return;
            }

            _life -= Time.deltaTime;
            _attackCooldown -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            if (_attackAnim > 0f)
            {
                _attackAnim -= Time.deltaTime;
                _moving = false;
                Present();
                return;
            }

            var target = FindClosestEnemy();
            var pos = (Vector2)transform.position;
            if (target == null)
            {
                _moving = false;
                Present();
                return;
            }

            var to = (Vector2)target.transform.position - pos;
            var dist = to.magnitude;
            if (dist > 0.05f) _facing = to / dist;
            if (Mathf.Abs(_facing.x) > 0.04f)
                Face(_facing.x > 0f);

            if (dist > ArcReach * 0.72f)
            {
                var step = Mathf.Min(MoveSpeed * Time.deltaTime, dist);
                transform.position += (Vector3)(_facing * step);
                _moving = true;
            }
            else
            {
                _moving = false;
                if (_attackCooldown <= 0f)
                {
                    _attackCooldown = AttackInterval;
                    _attackAnim = 0.4f;
                    _frame = 0;
                    _frameTimer = 0.07f;
                    StrikeArc();
                }
            }

            Present();
        }

        void Present()
        {
            if (_renderer == null) return;
            var frames = _attackAnim > 0f ? _attack : _moving ? _walk : _stand;
            if (frames == null || frames.Length == 0) return;
            _frameTimer -= Time.deltaTime;
            if (_frameTimer <= 0f)
            {
                _frameTimer = _attackAnim > 0f ? 0.07f : 0.1f;
                _frame = (_frame + 1) % frames.Length;
            }

            var sprite = frames[Mathf.Clamp(_frame, 0, frames.Length - 1)];
            if (sprite != null) _renderer.sprite = sprite;
        }

        void Face(bool faceRight)
        {
            if (_renderer == null) return;
            _renderer.flipX = _facesRight != faceRight;
        }

        void StrikeArc()
        {
            var origin = (Vector2)transform.position;
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                var to = (Vector2)enemy.transform.position - origin;
                var dist = to.magnitude;
                if (dist > ArcReach) continue;
                if (dist >= 0.2f && Vector2.Angle(_facing, to) > ArcHalfDegrees) continue;
                var stats = ResolveStats();
                var crit = false;
                var amount = stats != null ? stats.RollDamage(enemy, DamageMultiplier, out crit) : 4;
                enemy.TakeMinionDamage(amount, crit);
                HitFlash.FlashSprite(enemy.gameObject);
            }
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

        PlayerStats ResolveStats()
        {
            if (_stats != null && !_stats.IsDead) return _stats;
            if (_player == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) _player = player.transform;
            }

            if (_player == null) return null;
            _stats = _player.GetComponent<PlayerStats>();
            return _stats;
        }
    }
}
