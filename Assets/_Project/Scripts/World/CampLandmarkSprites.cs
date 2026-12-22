using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>Small camp markers so Mira's shop and Elowen's talent circle read at a glance.</summary>
    public static class CampLandmarkSprites
    {
        static Sprite _stall;
        static Sprite _orb;

        public static Sprite Stall => _stall ??= CreateStall();
        public static Sprite Orb => _orb ??= CreateOrb();

        static Sprite CreateStall()
        {
            const int w = 96;
            const int h = 72;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            var clear = new Color(0f, 0f, 0f, 0f);
            var pixels = new Color[w * h];
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            Fill(pixels, w, 8, 4, 80, 16, new Color(0.45f, 0.16f, 0.12f));
            Fill(pixels, w, 8, 20, 80, 8, new Color(0.93f, 0.86f, 0.62f));
            Fill(pixels, w, 8, 28, 80, 8, new Color(0.55f, 0.18f, 0.14f));
            Fill(pixels, w, 14, 36, 68, 22, new Color(0.42f, 0.26f, 0.14f));
            Fill(pixels, w, 18, 40, 60, 6, new Color(0.62f, 0.4f, 0.2f));
            Fill(pixels, w, 22, 50, 10, 8, new Color(0.95f, 0.78f, 0.2f));
            Fill(pixels, w, 40, 48, 22, 12, new Color(0.86f, 0.9f, 0.95f));

            tex.SetPixels(pixels);
            tex.Apply(false, false);
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.2f), 64f);
            sprite.name = "MiraShopStall";
            return sprite;
        }

        static Sprite CreateOrb()
        {
            const int size = 48;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[size * size];
            var clear = new Color(0f, 0f, 0f, 0f);
            for (var i = 0; i < pixels.Length; i++)
                pixels[i] = clear;

            var cx = 23.5f;
            var cy = 23.5f;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    Color color;
                    if (dist <= 5f)
                        color = new Color(0.95f, 0.98f, 1f, 1f);
                    else if (dist <= 10f)
                        color = new Color(0.45f, 0.75f, 1f, 1f);
                    else if (dist <= 15f)
                        color = new Color(0.35f, 0.28f, 0.85f, 0.95f);
                    else if (dist <= 20f)
                        color = new Color(0.18f, 0.08f, 0.45f, 0.45f);
                    else
                        continue;
                    pixels[y * size + x] = color;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, false);
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
            sprite.name = "ElowenOrb";
            return sprite;
        }

        static void Fill(Color[] pixels, int width, int x, int y, int w, int h, Color color)
        {
            for (var yy = y; yy < y + h; yy++)
            {
                for (var xx = x; xx < x + w; xx++)
                {
                    if (xx < 0 || yy < 0 || xx >= width) continue;
                    var index = yy * width + xx;
                    if (index < 0 || index >= pixels.Length) continue;
                    pixels[index] = color;
                }
            }
        }
    }

    /// <summary>Slow bob so the talent orb stays easy to spot.</summary>
    public class CampOrbFloat : MonoBehaviour
    {
        Vector3 _origin;

        void Start() => _origin = transform.position;

        void Update()
        {
            var bob = Mathf.Sin(Time.unscaledTime * 2.2f) * 0.12f;
            transform.position = _origin + new Vector3(0f, bob, 0f);
        }
    }
}
