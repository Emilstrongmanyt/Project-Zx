using System.Collections;
using ProjectZx.Core;
using ProjectZx.UI;
using UnityEngine;
// GameFactory lives in ProjectZx.Core

namespace ProjectZx.World
{
    public enum DarkBirdKind
    {
        /// <summary>Warded Halls — free Corvin from crow glamour.</summary>
        CorvinCrow = 0,
        /// <summary>Endless Front — banish the ash shade after Corvin's Omen.</summary>
        FrontShade = 1,
        /// <summary>Endless Front — banish the Ash Wraith after Ash Crown Rising.</summary>
        AshWraith = 2
    }

    /// <summary>
    /// Quest bird / shade / wraith prop.
    /// Crow: Warded Halls after R10. Shade: Front after R40. Ash Wraith: Front after R55.
    /// Tap while near to complete the rescue / banish step.
    /// </summary>
    public class DarkBirdRescue : MonoBehaviour
    {
        const float FlyDuration = 0.85f;
        const float FlyDistance = 18f;

        bool _rescued;
        DarkBirdKind _kind = DarkBirdKind.CorvinCrow;
        SpriteRenderer _renderer;

        public static GameObject Spawn(Vector2 position, DarkBirdKind kind = DarkBirdKind.CorvinCrow)
        {
            var goName = kind switch
            {
                DarkBirdKind.FrontShade => "FrontAshShade",
                DarkBirdKind.AshWraith => "FrontAshWraith",
                _ => "DarkBirdRescue"
            };
            var go = GameFactory.CreateSprite(
                goName,
                ArtLibrary.DarkBird,
                new Vector3(position.x, position.y, 0f),
                // 32×32 at 100 PPU is tiny — 2× base, then ×1.5 for readability on mobile.
                scale: 2f * 1.5f,
                sortingOrder: 8);
            go.AddComponent<YSortRenderer>().Configure(6);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 1.4f;
            var bird = go.AddComponent<DarkBirdRescue>();
            bird._kind = kind;
            go.AddComponent<NpcInteractable>().Initialize(bird.OnInteract);
            return go;
        }

        void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            ApplyKindTint();
        }

        void Start()
        {
            ApplyKindTint();
        }

        void ApplyKindTint()
        {
            if (_renderer == null) return;
            _renderer.color = _kind switch
            {
                DarkBirdKind.FrontShade => new Color(0.62f, 0.48f, 0.82f, 1f),
                DarkBirdKind.AshWraith => new Color(0.78f, 0.55f, 0.28f, 1f),
                _ => Color.white
            };
        }

        void OnInteract()
        {
            if (_rescued) return;

            if (_kind == DarkBirdKind.AshWraith)
            {
                if (QuestCatalog.GetProgress(QuestId.AshCrownRising) != QuestProgress.Active) return;
                _rescued = true;
                GameSave.QuestAshCrownBanished = true;
                if (FieldQuestVisit.TrySpawn(GameSessionContext.SurvivalMap, PlayerSpot()) == 0)
                    GameHud.Instance?.ShowBanner("The Ash Wraith scatters! Return to Corvin at camp.", 3.5f);
            }
            else if (_kind == DarkBirdKind.FrontShade)
            {
                if (QuestCatalog.GetProgress(QuestId.CorvinsShade) != QuestProgress.Active) return;
                _rescued = true;
                GameSave.QuestCorvinsShadeBanished = true;
                if (FieldQuestVisit.TrySpawn(GameSessionContext.SurvivalMap, PlayerSpot()) == 0)
                    GameHud.Instance?.ShowBanner("The ash shade scatters! Return to Corvin at camp.", 3.5f);
            }
            else
            {
                if (QuestCatalog.GetProgress(QuestId.GreyWizardsCrow) != QuestProgress.Active) return;
                _rescued = true;
                GameSave.QuestGreyWizardRescued = true;
                if (FieldQuestVisit.TrySpawn(GameSessionContext.SurvivalMap, PlayerSpot()) == 0)
                    GameHud.Instance?.ShowBanner("The crow is free! Return to Corvin at camp.", 3.5f);
            }

            WorldSparkle.Play(transform.position, 10);
            StartCoroutine(FlyAway());
        }

        Vector2 PlayerSpot()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            return player != null ? (Vector2)player.transform.position : (Vector2)transform.position;
        }

        IEnumerator FlyAway()
        {
            var start = transform.position;
            var dir = (Random.insideUnitCircle.normalized + Vector2.up * 0.65f).normalized;
            if (dir.sqrMagnitude < 0.01f) dir = Vector2.up;
            var end = start + (Vector3)(dir * FlyDistance);
            var t = 0f;
            while (t < FlyDuration)
            {
                t += Time.deltaTime;
                var u = Mathf.Clamp01(t / FlyDuration);
                var ease = u * u;
                transform.position = Vector3.Lerp(start, end, ease);
                if (_renderer != null)
                {
                    var c = _renderer.color;
                    c.a = 1f - ease;
                    _renderer.color = c;
                }

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
