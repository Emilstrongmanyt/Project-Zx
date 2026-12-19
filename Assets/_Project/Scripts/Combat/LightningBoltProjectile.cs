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
            float splashRadius)
        {
            if (target == null || source == null) return;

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
            bolt._primaryMultiplier = primaryMultiplier;
            bolt._splashMultiplier = splashMultiplier;
            bolt._splashRadius = splashRadius;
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
            var origin = _caster != null
                ? _caster.position + new Vector3(0f, 0.36f, 0f)
                : _fallbackOrigin;
            _fallbackOrigin = origin;

            var aim = origin + Vector3.right * 0.6f;
            if (_target != null)
                aim = _target.transform.position + Vector3.up * TorsoOffsetY;

            var delta = (Vector2)(aim - origin);
            if (delta.sqrMagnitude < 0.0001f)
                delta = Vector2.right;

            var dist = delta.magnitude;
            var dir = delta / dist;
            transform.position = origin;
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
            if (_source != null && _target != null)
                CombatDamage.Apply(_source, _target, _primaryMultiplier);

            var center = _target != null ? _target.transform.position : (Vector3)_fallbackOrigin;
            Splash(center);
            Destroy(gameObject);
        }

        void Splash(Vector3 center)
        {
            if (_source == null || _splashRadius <= 0f) return;

            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || enemy == _target || !enemy.IsAlive) continue;
                if (Vector2.Distance(center, enemy.transform.position) > _splashRadius) continue;
                CombatDamage.Apply(_source, enemy, _splashMultiplier);
            }
        }
    }
}
