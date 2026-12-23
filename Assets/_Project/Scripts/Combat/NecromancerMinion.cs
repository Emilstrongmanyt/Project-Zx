using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>
    /// Run-only kill counter for Necromancer kills.
    /// Every 5th kill raises one non-boss corpse, up to 40 living minions.
    /// </summary>
    public static class NecromancerRoster
    {
        public const int KillsPerMinion = 5;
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

            if (victim.IsBoss) return;

            _kills++;
            if (_kills % KillsPerMinion != 0 || _alive >= MaxMinions) return;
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

        void OnDestroy()
        {
            if (_listed)
            {
                _listed = false;
                Alive.Remove(this);
            }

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
}
