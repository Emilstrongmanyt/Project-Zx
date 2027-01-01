using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.UI;
using UnityEngine;

namespace ProjectZx.World
{
    public enum PickupType
    {
        Xp,
        Gold,
        HpPotion,
        MapLoot,
        Equipment,
        EpicCrystal,
        TwinLightningPendant,
        KnightsGreatsword,
        AshJewel
    }

    public class LootPickup : MonoBehaviour
    {
        const float BaseCollectRange = 1.45f;
        // Admurin loot sprites are sized in ArtLibrary; XP/pink tuned for readability without dominating.
        const float XpPickupScale = 1.45f / 2.5f;
        const float DroppedPickupScale = 0.55f * 3f * 1.5f;
        const float MapLootScale = 1.55f / 2.5f;
        // Rings / necklaces / capes / quest pendant — large enough to spot on mobile.
        const float EquipmentPickupScale = 1.7f * 2f;
        /// <summary>Ground equipment is fit to this world height so sheet icons and crystals stay the same size.</summary>
        const float EquipmentDropWorldHeight = 1.1f;
        // Silver_Weapon5 is a small sheet sprite — 3× so it reads as a greatsword drop.
        const float KnightsGreatswordScale = EquipmentPickupScale * 3f;
        const float EpicCrystalScale = 0.72f;

        PickupType _type;
        int _amount;
        EquipmentId _equipmentId;
        SpriteRenderer _renderer;
        bool _collected;

        // Avoid FindGameObjectWithTag every Update while gems sit on the ground.
        static Transform _cachedPlayer;
        static PlayerStats _cachedPlayerStats;

        public PickupType Type => _type;

        public static void InvalidatePlayerCache()
        {
            _cachedPlayer = null;
            _cachedPlayerStats = null;
        }

        static void EnsurePlayerCache()
        {
            if (_cachedPlayer != null) return;
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            _cachedPlayer = player.transform;
            _cachedPlayerStats = player.GetComponent<PlayerStats>();
        }

        public void Initialize(PickupType type, int amount)
        {
            _type = type;
            _amount = amount;
            _equipmentId = EquipmentId.None;
            _renderer = gameObject.AddComponent<SpriteRenderer>();

            switch (type)
            {
                case PickupType.Xp:
                    _renderer.sprite = ArtLibrary.XpGem;
                    transform.localScale = Vector3.one * XpPickupScale;
                    break;
                case PickupType.HpPotion:
                    _renderer.sprite = ArtLibrary.HpHeartDropped;
                    transform.localScale = Vector3.one * DroppedPickupScale;
                    break;
                case PickupType.MapLoot:
                    _renderer.sprite = ArtLibrary.PinkCrystal;
                    transform.localScale = Vector3.one * MapLootScale;
                    break;
                case PickupType.Equipment:
                    _equipmentId = EquipmentCatalog.IsValid((EquipmentId)amount)
                        ? (EquipmentId)amount
                        : EquipmentCatalog.RollRandomDrop();
                    var icon = EquipmentCatalog.GetIcon(_equipmentId) ?? ArtLibrary.GoldCoin;
                    _renderer.sprite = icon;
                    FitSpriteHeight(icon, EquipmentDropWorldHeight);
                    break;
                case PickupType.EpicCrystal:
                    _renderer.sprite = ArtLibrary.EpicCrystal;
                    transform.localScale = Vector3.one * EpicCrystalScale;
                    break;
                case PickupType.TwinLightningPendant:
                    _renderer.sprite = ArtLibrary.TwinLightningPendant;
                    transform.localScale = Vector3.one * EquipmentPickupScale;
                    break;
                case PickupType.KnightsGreatsword:
                    _renderer.sprite = ArtLibrary.KnightsGreatsword;
                    transform.localScale = Vector3.one * KnightsGreatswordScale;
                    break;
                case PickupType.AshJewel:
                    _renderer.sprite = ArtLibrary.EpicCrystal;
                    _renderer.color = new Color(1f, 0.82f, 0.35f, 1f);
                    transform.localScale = Vector3.one * (EpicCrystalScale * 0.72f);
                    break;
                default:
                    _renderer.sprite = ArtLibrary.GoldCoinDropped;
                    transform.localScale = Vector3.one * DroppedPickupScale;
                    break;
            }

            _renderer.sortingOrder = type is PickupType.MapLoot or PickupType.Equipment
                or PickupType.EpicCrystal or PickupType.TwinLightningPendant
                or PickupType.KnightsGreatsword or PickupType.AshJewel
                ? 10
                : 8;
        }

        /// <summary>Scale a pickup so its sprite height matches <paramref name="worldHeight"/>.</summary>
        void FitSpriteHeight(Sprite sprite, float worldHeight)
        {
            var height = sprite != null ? sprite.bounds.size.y : 0f;
            if (height < 0.01f)
                height = 0.5f;
            transform.localScale = Vector3.one * (worldHeight / height);
        }

        public void InitializeEquipment(EquipmentId equipmentId)
        {
            Initialize(PickupType.Equipment, (int)equipmentId);
        }

        void Update()
        {
            TryCollect();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            TryCollect(other);
        }

        void TryCollect(Collider2D other = null)
        {
            if (_collected) return;

            Transform playerTransform;
            PlayerStats stats;

            if (other != null)
            {
                if (!other.CompareTag("Player")) return;
                playerTransform = other.transform;
                stats = other.GetComponent<PlayerStats>();
            }
            else
            {
                EnsurePlayerCache();
                if (_cachedPlayer == null) return;
                playerTransform = _cachedPlayer;
                stats = _cachedPlayerStats;
                var lootRange = stats != null
                    ? BaseCollectRange * stats.EffectiveLootRangeMultiplier
                    : BaseCollectRange;
                if (ArenaBounds.ToroidalDistance(transform.position, playerTransform.position) > lootRange)
                    return;
            }

            if (stats == null) return;
            Collect(stats);
        }

        /// <summary>Apply this pickup's reward and destroy it (used by map-loot crystal / companion).</summary>
        public void ForceCollect(PlayerStats stats)
        {
            if (_collected || stats == null) return;
            // Pink map-loot crystals only vacuum other piles; never re-enter the vacuum path.
            // Epic crystals must still award talent picks (do not destroy them silently).
            if (_type == PickupType.MapLoot)
            {
                _collected = true;
                Destroy(gameObject);
                return;
            }

            Collect(stats);
        }

        /// <summary>Companion / external collect — always credits the real player.</summary>
        public void CollectFor(PlayerStats stats) => Collect(stats);

        void Collect(PlayerStats stats)
        {
            if (_collected || stats == null) return;
            // Player or companion — gold / XP / crystals always land on the run leader.
            stats = stats.LootCreditTarget;
            if (stats == null) return;
            _collected = true;

            switch (_type)
            {
                case PickupType.Xp:
                    stats.AddXp(_amount);
                    break;
                case PickupType.HpPotion:
                    stats.Heal(_amount);
                    break;
                case PickupType.MapLoot:
                    CollectAllMapLoot(stats);
                    break;
                case PickupType.Equipment:
                    CollectEquipment();
                    break;
                case PickupType.EpicCrystal:
                    CollectEpicCrystal(stats);
                    break;
                case PickupType.TwinLightningPendant:
                    CollectTwinLightningPendant(stats.transform.position);
                    break;
                case PickupType.KnightsGreatsword:
                    CollectKnightsGreatsword();
                    break;
                case PickupType.AshJewel:
                    GameSave.AshJewels++;
                    GameHud.Instance?.ShowBanner("Ash Jewel. The jewelcrafter at camp can set it.", 2.4f);
                    break;
                default:
                    stats.AddRunGold(_amount);
                    break;
            }

            Destroy(gameObject);
        }

        void CollectEpicCrystal(PlayerStats stats)
        {
            // Always resolve to the leader so companion vacuum grants epic talent UI.
            stats = stats != null ? stats.LootCreditTarget : null;
            if (stats == null) return;

            if (!stats.CanAcceptEpicCrystal) return;

            stats.OfferEpicTalentChoice();
        }

        void CollectEquipment()
        {
            var id = EquipmentCatalog.IsValid(_equipmentId)
                ? _equipmentId
                : EquipmentCatalog.RollRandomDrop();
            var def = EquipmentCatalog.Get(id);
            if (def.Id == EquipmentId.None) return;

            GameSave.UnlockEquipment(id);
        }

        void CollectTwinLightningPendant(Vector2 nearPlayer)
        {
            GameSave.HasTwinLightningPendant = true;
            if (FieldQuestVisit.TrySpawn(GameSessionContext.SurvivalMap, nearPlayer) == 0)
            {
                GameHud.Instance?.ShowBanner(
                    $"{QuestCatalog.TwinLightningPendantName} recovered! Return it to Archmage Thalor at camp.",
                    3.4f);
            }
        }

        void CollectKnightsGreatsword()
        {
            GameSave.HasKnightsGreatsword = true;
            GameHud.Instance?.ShowBanner(
                $"{QuestCatalog.KnightsGreatswordName} recovered! Return it to the Knight at camp.",
                3.4f);
        }

        static void CollectAllMapLoot(PlayerStats stats)
        {
            var pickups = Object.FindObjectsByType<LootPickup>();
            for (var i = 0; i < pickups.Length; i++)
            {
                var pickup = pickups[i];
                if (pickup == null || pickup._collected) continue;
                if (pickup._type == PickupType.MapLoot) continue;
                pickup.ForceCollect(stats);
            }
        }
    }
}
