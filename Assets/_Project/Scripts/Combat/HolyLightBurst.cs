using ProjectZx.Core;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>Gold-white burst when a Paladin reflects a blocked hit.</summary>
    public class HolyLightBurst : MonoBehaviour
    {
        const float Duration = 0.42f;
        const int Rays = 8;

        float _age;
        SpriteRenderer _core;
        SpriteRenderer[] _rays;

        public static void Spawn(Vector3 position)
        {
            var go = new GameObject("HolyLight");
            go.transform.position = position;
            go.AddComponent<HolyLightBurst>();
        }

        void Awake()
        {
            _core = MakeSprite("Core", ArtLibrary.Sparkles, new Color(1f, 0.96f, 0.72f, 0.95f), 36);
            _core.transform.localScale = Vector3.one * 0.35f;

            _rays = new SpriteRenderer[Rays];
            for (var i = 0; i < Rays; i++)
            {
                var ray = MakeSprite("Ray", ArtLibrary.Sparkles2 != null ? ArtLibrary.Sparkles2 : ArtLibrary.Sparkles,
                    new Color(1f, 0.86f, 0.35f, 0.9f), 34);
                var angle = i * 360f / Rays;
                ray.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                ray.transform.localPosition = Quaternion.Euler(0f, 0f, angle) * Vector3.right * 0.15f;
                ray.transform.localScale = new Vector3(0.85f, 0.22f, 1f);
                _rays[i] = ray;
            }
        }

        SpriteRenderer MakeSprite(string name, Sprite sprite, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
            return renderer;
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            var fade = 1f - u;
            transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.85f, u);
            if (_core != null)
            {
                var color = _core.color;
                color.a = fade * 0.95f;
                _core.color = color;
            }

            if (_rays != null)
            {
                for (var i = 0; i < _rays.Length; i++)
                {
                    var ray = _rays[i];
                    if (ray == null) continue;
                    var color = ray.color;
                    color.a = fade * 0.9f;
                    ray.color = color;
                    ray.transform.localScale = new Vector3(Mathf.Lerp(0.45f, 1.35f, u), 0.18f + fade * 0.08f, 1f);
                }
            }

            if (u >= 1f)
                Destroy(gameObject);
        }
    }
}
