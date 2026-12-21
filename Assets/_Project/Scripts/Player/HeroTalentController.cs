using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.UI;
using UnityEngine;

namespace ProjectZx.Player
{
    /// <summary>
    /// Survival-only hero talent. Cooldowns reset each run. The chosen talent is permanent.
    /// </summary>
    public class HeroTalentController : MonoBehaviour
    {
        public static HeroTalentController Instance { get; private set; }

        float _cooldown;
        float _assignedCooldown;
        float _enrageRemaining;
        float _absorbRemaining;
        float _effectRemaining;
        bool _echoPending;

        public bool GuardsDamage =>
            _effectRemaining > 0f && GameSave.ChosenHeroTalentTier3 == HeroTalentId.GuardedRite;

        public static void NotifyEnemyKilled()
        {
            if (Instance == null) return;
            if (GameSave.ChosenHeroTalentTier3 != HeroTalentId.BattleTempo) return;
            if (Instance._effectRemaining <= 0f) return;
            if (Instance._assignedCooldown <= 0f) return;
            var floor = Instance._assignedCooldown * 0.5f;
            Instance._cooldown = Mathf.Max(floor, Instance._cooldown - 1.5f);
        }

        public float CooldownRemaining => Mathf.Max(0f, _cooldown);
        public float EffectRemaining => Mathf.Max(0f, _effectRemaining);
        public bool EnrageActive => _enrageRemaining > 0f;
        public bool Absorbing => _absorbRemaining > 0f;

        public static float AttackSpeedMultiplier =>
            Instance != null && Instance.EnrageActive ? HeroTalentCatalog.EnrageAttackSpeedMultiplier : 1f;

        public static float MoveSpeedMultiplier =>
            Instance != null && Instance.EnrageActive ? HeroTalentCatalog.EnrageMoveSpeedMultiplier : 1f;

        public static float LifestealBonus =>
            Instance != null && Instance.EnrageActive ? HeroTalentCatalog.EnrageLifesteal : 0f;

        public static bool IsAbsorbing => Instance != null && Instance.Absorbing;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            var dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (_cooldown > 0f)
                _cooldown = Mathf.Max(0f, _cooldown - dt);
            if (_enrageRemaining > 0f)
                _enrageRemaining = Mathf.Max(0f, _enrageRemaining - dt);
            if (_absorbRemaining > 0f)
                _absorbRemaining = Mathf.Max(0f, _absorbRemaining - dt);
            var effectWasUp = _effectRemaining > 0f;
            if (_effectRemaining > 0f)
                _effectRemaining = Mathf.Max(0f, _effectRemaining - dt);
            if (effectWasUp && _effectRemaining <= 0f)
                TryStartEcho();
        }

        public void EndActiveEffects()
        {
            _enrageRemaining = 0f;
            _absorbRemaining = 0f;
            _effectRemaining = 0f;
            _echoPending = false;
        }

        public bool TryActivate()
        {
            var id = GameSave.ChosenHeroTalent;
            if (!HeroTalentCatalog.IsTierOne(id)) return false;
            if (_cooldown > 0f) return false;

            var stats = GetComponent<PlayerStats>();
            if (stats == null || stats.IsDead) return false;

            var tierTwo = GameSave.ChosenHeroTalentTier2;
            var durationScale = HeroTalentCatalog.DurationMultiplier(tierTwo);
            var cooldownScale = HeroTalentCatalog.CooldownMultiplier(tierTwo);

            switch (id)
            {
                case HeroTalentId.Enrage:
                    _enrageRemaining = HeroTalentCatalog.EnrageDuration * durationScale;
                    _effectRemaining = _enrageRemaining;
                    _cooldown = HeroTalentCatalog.EnrageCooldown * cooldownScale;
                    GameHud.Instance?.ShowBanner("Enrage! Attack speed, move speed, and lifesteal up.", 1.6f);
                    break;
                case HeroTalentId.IcyChill:
                    var freeze = HeroTalentCatalog.IcyChillFreezeDuration * durationScale;
                    FreezeEveryone(freeze);
                    IceWave.Spawn(transform.position);
                    _effectRemaining = freeze;
                    _cooldown = HeroTalentCatalog.IcyChillCooldown * cooldownScale;
                    GameHud.Instance?.ShowBanner("Icy Chill! Enemies frozen.", 1.4f);
                    break;
                case HeroTalentId.DesperatePrayer:
                    var absorb = HeroTalentCatalog.DesperatePrayerAbsorbDuration * durationScale;
                    stats.Heal(stats.MaxHp);
                    _absorbRemaining = absorb;
                    _effectRemaining = absorb;
                    _cooldown = HeroTalentCatalog.DesperatePrayerCooldown * cooldownScale;
                    GameHud.Instance?.ShowBanner("Desperate Prayer! Fully healed.", 1.4f);
                    break;
                default:
                    return false;
            }

            _assignedCooldown = _cooldown;
            _echoPending = GameSave.ChosenHeroTalentTier3 == HeroTalentId.EchoRite;
            return true;
        }

        void TryStartEcho()
        {
            if (!_echoPending) return;
            _echoPending = false;

            var tierTwo = GameSave.ChosenHeroTalentTier2;
            var half = 0.5f * HeroTalentCatalog.DurationMultiplier(tierTwo);
            switch (GameSave.ChosenHeroTalent)
            {
                case HeroTalentId.Enrage:
                    _enrageRemaining = HeroTalentCatalog.EnrageDuration * half;
                    _effectRemaining = _enrageRemaining;
                    break;
                case HeroTalentId.IcyChill:
                    var freeze = HeroTalentCatalog.IcyChillFreezeDuration * half;
                    FreezeEveryone(freeze);
                    IceWave.Spawn(transform.position);
                    _effectRemaining = freeze;
                    break;
                case HeroTalentId.DesperatePrayer:
                    var absorb = HeroTalentCatalog.DesperatePrayerAbsorbDuration * half;
                    _absorbRemaining = absorb;
                    _effectRemaining = absorb;
                    break;
            }
        }

        static void FreezeEveryone(float seconds)
        {
            var enemies = EnemyRegistry.All;
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive) continue;
                enemy.ApplyHardFreeze(seconds);
            }
        }
    }

    /// <summary>Short expanding ring so Icy Chill reads as a full-circle wave.</summary>
    public class IceWave : MonoBehaviour
    {
        const int Count = 28;
        const float Duration = 0.45f;
        const float EndRadius = 7.4f;

        SpriteRenderer[] _dots;
        float _age;

        public static void Spawn(Vector3 origin)
        {
            var go = new GameObject("IceWave");
            go.transform.position = origin;
            go.AddComponent<IceWave>();
        }

        void Awake()
        {
            var sprite = ArtLibrary.Sparkles != null ? ArtLibrary.Sparkles : ArtLibrary.Sparkles2;
            _dots = new SpriteRenderer[Count];
            for (var i = 0; i < Count; i++)
            {
                var child = new GameObject("Ice");
                child.transform.SetParent(transform, false);
                child.transform.localScale = Vector3.one * 0.42f;
                var renderer = child.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 60;
                renderer.color = new Color(0.68f, 0.92f, 1f, 0.95f);
                _dots[i] = renderer;
            }
        }

        void Update()
        {
            _age += Time.deltaTime;
            var u = Mathf.Clamp01(_age / Duration);
            var radius = Mathf.Lerp(0.4f, EndRadius, u);
            var alpha = (1f - u) * 0.95f;
            for (var i = 0; i < _dots.Length; i++)
            {
                var dot = _dots[i];
                if (dot == null) continue;
                var angle = i / (float)_dots.Length * Mathf.PI * 2f;
                dot.transform.localPosition = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
                var color = dot.color;
                color.a = alpha;
                dot.color = color;
            }

            if (_age >= Duration)
                Destroy(gameObject);
        }
    }
}
