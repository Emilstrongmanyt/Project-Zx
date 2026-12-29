using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Enemies
{
    /// <summary>
    /// Choir telegraph. Not an enemy and not a sparkle: the sparkle is optional VFX only.
    /// </summary>
    public class StackedDetonationMark : MonoBehaviour
    {
        const float FuseSeconds = 1.4f;
        const float Radius = 3.2f;

        float _timer;
        int _damage;
        EnemyActor _source;
        Transform _player;
        bool _cancelled;

        public static StackedDetonationMark Place(Vector3 position, int damage, EnemyActor source)
        {
            var go = new GameObject("StackedDetonationMark");
            go.transform.position = position;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ArtLibrary.Sparkles;
            sr.color = new Color(1f, 0.45f, 0.25f, 0.9f);
            sr.sortingOrder = 16;
            go.AddComponent<YSortRenderer>().Configure(8);
            var width = sr.sprite != null ? sr.sprite.bounds.size.x : 1f;
            var scale = (Radius * 2f) / Mathf.Max(0.2f, width);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            var mark = go.AddComponent<StackedDetonationMark>();
            mark._timer = FuseSeconds;
            mark._damage = Mathf.Max(1, damage);
            mark._source = source;
            mark._player = GameObject.FindGameObjectWithTag("Player")?.transform;
            WorldSparkle.Play(position, 8);
            return mark;
        }

        public void CancelWithoutDamage()
        {
            if (_cancelled) return;
            _cancelled = true;
            Destroy(gameObject);
        }

        void Update()
        {
            if (_cancelled) return;
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            _cancelled = true;
            _player ??= GameObject.FindGameObjectWithTag("Player")?.transform;
            if (_player != null && Vector2.Distance(transform.position, _player.position) <= Radius)
            {
                var stats = _player.GetComponent<PlayerStats>();
                if (stats != null && !stats.IsDead)
                    stats.TakeDamage(_damage, _source);
            }

            WorldSparkle.Play(transform.position, 10);
            Destroy(gameObject);
        }
    }
}
