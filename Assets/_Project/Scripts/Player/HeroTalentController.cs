using ProjectZx.Combat;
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
        float _enrageRemaining;
        float _absorbRemaining;
        float _effectRemaining;
        float _elementalCooldown = 1.2f;
        float _fireCooldown = 1.2f;
        float _iceCooldown = 1.6f;
        float _thunderCooldown = 2f;
        float _tempoRemaining;
        int _tempoStacks;

        public float CooldownRemaining => Mathf.Max(0f, _cooldown);
        public float EffectRemaining => Mathf.Max(0f, _effectRemaining);
        public float ElementalCooldownRemaining => Mathf.Max(0f, _elementalCooldown);
        public bool CastsAllElements => GameSessionContext.SelectedClass == PlayerClass.Elementalist;

        public float SpellCooldown(HeroTalentId id)
        {
            if (CastsAllElements)
            {
                return id switch
                {
                    HeroTalentId.Fireball => Mathf.Max(0f, _fireCooldown),
                    HeroTalentId.IceBoomerang => Mathf.Max(0f, _iceCooldown),
                    HeroTalentId.ThunderStrike => Mathf.Max(0f, _thunderCooldown),
                    _ => 0f
                };
            }

            if (id != GameSave.ChosenHeroTalentTier3) return 0f;
            return ElementalCooldownRemaining;
        }
        public bool EnrageActive => _enrageRemaining > 0f;
        public bool Absorbing => _absorbRemaining > 0f;

        public static float AttackSpeedMultiplier
        {
            get
            {
                var mul = 1f;
                if (Instance != null && Instance.EnrageActive)
                    mul *= HeroTalentCatalog.EnrageAttackSpeedMultiplier;
                if (Instance != null
                    && GameSave.ChosenHeroTalentTier4 == HeroTalentId.KillingTempo
                    && Instance._tempoRemaining > 0f
                    && Instance._tempoStacks > 0)
                    mul *= 1f + HeroTalentCatalog.KillingTempoAttackSpeed * Instance._tempoStacks;
                return mul;
            }
        }

        public static float MoveSpeedMultiplier
        {
            get
            {
                var mul = 1f;
                if (Instance != null && Instance.EnrageActive)
                    mul *= HeroTalentCatalog.EnrageMoveSpeedMultiplier;
                if (GameSave.ChosenHeroTalentTier4 == HeroTalentId.Warpath)
                    mul *= HeroTalentCatalog.WarpathMoveSpeedMultiplier;
                return mul;
            }
        }

        public static void NotifyEnemyKilled()
        {
            if (GameSave.ChosenHeroTalentTier4 != HeroTalentId.KillingTempo) return;
            if (Instance == null) return;
            Instance._tempoStacks = Mathf.Min(HeroTalentCatalog.KillingTempoMaxStacks, Instance._tempoStacks + 1);
            Instance._tempoRemaining = HeroTalentCatalog.KillingTempoDuration;
        }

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
            if (_effectRemaining > 0f)
                _effectRemaining = Mathf.Max(0f, _effectRemaining - dt);
            if (_tempoRemaining > 0f)
            {
                _tempoRemaining = Mathf.Max(0f, _tempoRemaining - dt);
                if (_tempoRemaining <= 0f)
                    _tempoStacks = 0;
            }

            TickElemental(dt);
        }

        public void EndActiveEffects()
        {
            _enrageRemaining = 0f;
            _absorbRemaining = 0f;
            _effectRemaining = 0f;
            _tempoRemaining = 0f;
            _tempoStacks = 0;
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

            return true;
        }

        void TickElemental(float dt)
        {
            if (CastsAllElements)
            {
                TickSpell(HeroTalentId.Fireball, ref _fireCooldown, dt, scaleWithAttackSpeed: true);
                TickSpell(HeroTalentId.IceBoomerang, ref _iceCooldown, dt, scaleWithAttackSpeed: true);
                TickSpell(HeroTalentId.ThunderStrike, ref _thunderCooldown, dt, scaleWithAttackSpeed: true);
                return;
            }

            var id = GameSave.ChosenHeroTalentTier3;
            if (!HeroTalentCatalog.IsTierThree(id)) return;
            TickSpell(id, ref _elementalCooldown, dt, scaleWithAttackSpeed: false);
        }

        void TickSpell(HeroTalentId id, ref float cooldown, float dt, bool scaleWithAttackSpeed)
        {
            if (cooldown > 0f)
            {
                cooldown = Mathf.Max(0f, cooldown - dt);
                return;
            }

            var stats = GetComponent<PlayerStats>();
            if (stats == null || stats.IsDead) return;
            if (!ElementalBurst.TryCast(id, stats)) return;
            var speed = scaleWithAttackSpeed ? Mathf.Max(0.25f, stats.EffectiveAttackSpeed) : 1f;
            cooldown = HeroTalentCatalog.ElementalCooldown(id) / speed;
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
