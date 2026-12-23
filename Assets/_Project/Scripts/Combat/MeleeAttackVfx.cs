using ProjectZx.Core;
using UnityEngine;

namespace ProjectZx.Combat
{
    /// <summary>Short white arcs for katana slashes and spear thrusts.</summary>
    public class MeleeAttackVfx : MonoBehaviour
    {
        const float SlashLife = 0.18f;
        const float ThrustLife = 0.16f;

        float _age;
        float _life;
        SpriteRenderer[] _bits;

        public static void Slash(Vector3 origin, Vector2 direction)
        {
            var dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            var go = new GameObject("SlashVfx");
            go.transform.position = origin + (Vector3)(dir * 0.55f);
            var vfx = go.AddComponent<MeleeAttackVfx>();
            vfx._life = SlashLife;
            vfx._bits = new SpriteRenderer[5];
            var baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (var i = 0; i < vfx._bits.Length; i++)
            {
                var t = i / (float)(vfx._bits.Length - 1);
                var angle = baseAngle + Mathf.Lerp(-70f, 70f, t);
                var bit = vfx.MakeBit(angle, new Color(0.92f, 0.95f, 1f, 0.9f));
                bit.transform.localPosition = Quaternion.Euler(0f, 0f, angle) * Vector3.right * Mathf.Lerp(0.15f, 0.85f, Mathf.Sin(t * Mathf.PI));
                bit.transform.localScale = new Vector3(0.7f, 0.16f, 1f);
                vfx._bits[i] = bit;
            }
        }

        public static void Thrust(Vector3 origin, Vector2 direction)
        {
            var dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            var go = new GameObject("ThrustVfx");
            go.transform.position = origin + (Vector3)(dir * 0.35f);
            var vfx = go.AddComponent<MeleeAttackVfx>();
            vfx._life = ThrustLife;
            vfx._bits = new SpriteRenderer[4];
            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (var i = 0; i < vfx._bits.Length; i++)
            {
                var bit = vfx.MakeBit(angle, new Color(1f, 0.96f, 0.82f, 0.92f));
                bit.transform.localPosition = (Vector3)(dir * (0.22f + i * 0.38f));
                bit.transform.localScale = new Vector3(0.55f - i * 0.06f, 0.1f, 1f);
                vfx._bits[i] = bit;
            }
        }

        SpriteRenderer MakeBit(float angle, Color color)
        {
            var go = new GameObject("Streak");
            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ArtLibrary.Sparkles;
            renderer.color = color;
            renderer.sortingOrder = 32;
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
                    color.a = (1f - u) * 0.92f;
                    bit.color = color;
                }
            }

            transform.localScale = Vector3.one * Mathf.Lerp(1f, 1.2f, u);
            if (u >= 1f)
                Destroy(gameObject);
        }
    }
}