using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>Gold-white burst when a Paladin reflects a blocked hit.</summary>
    public class HolyLightBurst : MonoBehaviour
    {
        const float Duration = 0.46f;
        const int Rays = 10;
        const int SortOrder = 4000;

        static Sprite _disc;
        static Sprite _ring;
        static Sprite _streak;

        float _age;
        SpriteRenderer _core;
        SpriteRenderer _ringRenderer;
        SpriteRenderer[] _rays;

        public static void Spawn(Vector3 position)
        {
            var go = new GameObject("HolyLight");
            go.transform.position = position;
            go.AddComponent<HolyLightBurst>();
        }

        void Awake()
        {
            _core = MakeSprite("Core", Disc(), new Color(1f, 0.97f, 0.82f, 0.95f), SortOrder + 1);
            _core.transform.localScale = Vector3.one * 1.15f;

            _ringRenderer = MakeSprite("Ring", Ring(), new Color(1f, 0.88f, 0.42f, 0.95f), SortOrder);
            _ringRenderer.transform.localScale = Vector3.one * 1.6f;

            _rays = new SpriteRenderer[Rays];
            for (var i = 0; i < Rays; i++)
            {
                var ray = MakeSprite("Ray", Streak(), new Color(1f, 0.94f, 0.7f, 0.9f), SortOrder);
                var angle = i * 360f / Rays;
                ray.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                ray.transform.localPosition = Quaternion.Euler(0f, 0f, angle) * Vector3.right * 0.55f;
                ray.transform.localScale = new Vector3(1.35f, 0.28f, 1f);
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
            if (_core != null)
            {
                _core.transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.8f, u);
                var color = _core.color;
                color.a = fade * 0.9f;
                _core.color = color;
            }

            if (_ringRenderer != null)
            {
                _ringRenderer.transform.localScale = Vector3.one * Mathf.Lerp(1.2f, 4.4f, u);
                var color = _ringRenderer.color;
                color.a = fade * 0.95f;
                _ringRenderer.color = color;
            }

            if (_rays != null)
            {
                for (var i = 0; i < _rays.Length; i++)
                {
                    var ray = _rays[i];
                    if (ray == null) continue;
                    var color = ray.color;
                    color.a = fade * 0.85f;
                    ray.color = color;
                    var angle = i * 360f / Rays;
                    ray.transform.localPosition = Quaternion.Euler(0f, 0f, angle) * Vector3.right * Mathf.Lerp(0.4f, 1.7f, u);
                    ray.transform.localScale = new Vector3(Mathf.Lerp(0.8f, 1.8f, u), 0.22f, 1f);
                }
            }

            if (u >= 1f)
                Destroy(gameObject);
        }

        static Sprite Disc()
        {
            if (_disc != null) return _disc;
            _disc = SoftCircle(falloff: 1.15f);
            return _disc;
        }

        static Sprite Ring()
        {
            if (_ring != null) return _ring;
            const int n = 96;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[n * n];
            var center = (n - 1) * 0.5f;
            for (var y = 0; y < n; y++)
            for (var x = 0; x < n; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;
                var band = 1f - Mathf.Abs(d - 0.78f) / 0.14f;
                var a = Mathf.Clamp01(band);
                a *= a;
                pixels[y * n + x] = new Color(1f, 1f, 1f, a);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _ring = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 32f);
            return _ring;
        }

        static Sprite Streak()
        {
            if (_streak != null) return _streak;
            const int w = 64;
            const int h = 16;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
            {
                var ux = x / (float)(w - 1);
                var uy = Mathf.Abs(y / (float)(h - 1) - 0.5f) * 2f;
                var a = Mathf.Clamp01(1f - uy);
                a *= Mathf.Clamp01(Mathf.Sin(ux * Mathf.PI));
                pixels[y * w + x] = new Color(1f, 1f, 1f, a);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _streak = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
            return _streak;
        }

        static Sprite SoftCircle(float falloff)
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[n * n];
            var center = (n - 1) * 0.5f;
            for (var y = 0; y < n; y++)
            for (var x = 0; x < n; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;
                var a = Mathf.Clamp01(1f - d * falloff);
                a *= a;
                pixels[y * n + x] = new Color(1f, 1f, 1f, a);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 32f);
        }
    }
}
