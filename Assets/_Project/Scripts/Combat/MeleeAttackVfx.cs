using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>Wide bright arcs for katana slashes and spear thrusts.</summary>
    public class MeleeAttackVfx : MonoBehaviour
    {
        const float SlashLife = 0.22f;
        const float ThrustLife = 0.18f;
        const int SortOrder = 4000;

        static Sprite _streak;

        float _age;
        float _life;
        float _scale = 1f;
        SpriteRenderer[] _bits;

        public static void Slash(Vector3 origin, Vector2 direction)
            => Slash(origin, direction, new Color(0.96f, 0.98f, 1f, 0.95f), 1f);

        public static void Slash(Vector3 origin, Vector2 direction, Color tint, float scale)
        {
            SpawnSlash(origin, direction, tint, scale, 0f);
            SpawnSlash(origin, direction, tint, scale, 20f);
        }

        static void SpawnSlash(Vector3 origin, Vector2 direction, Color tint, float scale, float extraDegrees)
        {
            var dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            if (Mathf.Abs(extraDegrees) > 0.01f)
            {
                var rad = extraDegrees * Mathf.Deg2Rad;
                var cos = Mathf.Cos(rad);
                var sin = Mathf.Sin(rad);
                dir = new Vector2(dir.x * cos - dir.y * sin, dir.x * sin + dir.y * cos);
            }

            var go = new GameObject("SlashVfx");
            // Arc center sits at torso height, straight along the swing.
            var sized = Mathf.Max(0.2f, scale);
            go.transform.position = origin + Vector3.up * 0.34f + (Vector3)(dir * (0.62f * sized));
            go.transform.localScale = Vector3.one * sized;
            var vfx = go.AddComponent<MeleeAttackVfx>();
            vfx._scale = sized;
            vfx._life = SlashLife;
            vfx._bits = new SpriteRenderer[7];
            var baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (var i = 0; i < vfx._bits.Length; i++)
            {
                var t = i / (float)(vfx._bits.Length - 1);
                var angle = baseAngle + Mathf.Lerp(-70f, 70f, t);
                // Tangent to the arc so the bright edge follows the attack, not a spoke.
                var bit = vfx.MakeBit(angle + 90f, tint);
                bit.transform.localPosition = Quaternion.Euler(0f, 0f, angle) * Vector3.right * 0.92f;
                bit.transform.localScale = new Vector3(0.78f, 0.32f, 1f);
                vfx._bits[i] = bit;
            }
        }

        public static void Thrust(Vector3 origin, Vector2 direction)
            => Thrust(origin, direction, new Color(1f, 0.97f, 0.86f, 0.95f), 1f);

        public static void Thrust(Vector3 origin, Vector2 direction, Color tint, float scale)
        {
            var dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            var go = new GameObject("ThrustVfx");
            var sized = Mathf.Max(0.2f, scale);
            go.transform.position = origin + Vector3.up * 0.34f;
            go.transform.localScale = Vector3.one * sized;
            var vfx = go.AddComponent<MeleeAttackVfx>();
            vfx._scale = sized;
            vfx._life = ThrustLife;
            vfx._bits = new SpriteRenderer[4];
            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (var i = 0; i < vfx._bits.Length; i++)
            {
                var bit = vfx.MakeBit(angle, tint);
                bit.transform.localPosition = (Vector3)(dir * (0.42f + i * 0.48f));
                bit.transform.localScale = new Vector3(1.05f, 0.2f, 1f);
                vfx._bits[i] = bit;
            }
        }

        SpriteRenderer MakeBit(float angle, Color color)
        {
            var go = new GameObject("Streak");
            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = Streak();
            renderer.color = color;
            renderer.sortingOrder = SortOrder;
            return renderer;
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Mathf.Max(0.05f, _life));
            if (_bits != null)
            {
                for (var i = 0; i < _bits.Length; i++)
                {
                    var bit = _bits[i];
                    if (bit == null) continue;
                    var color = bit.color;
                    color.a = (1f - u) * 0.95f;
                    bit.color = color;
                }
            }

            transform.localScale = Vector3.one * (_scale * Mathf.Lerp(0.92f, 1.18f, u));
            if (u >= 1f)
                Destroy(gameObject);
        }

        static Sprite Streak()
        {
            if (_streak != null) return _streak;
            const int w = 72;
            const int h = 18;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
            {
                var ux = x / (float)(w - 1);
                var uy = Mathf.Abs(y / (float)(h - 1) - 0.5f) * 2f;
                var a = Mathf.Clamp01(1f - uy * uy);
                a *= Mathf.Clamp01(Mathf.Sin(ux * Mathf.PI));
                pixels[y * w + x] = new Color(1f, 1f, 1f, a);
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _streak = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
            return _streak;
        }
    }
}
