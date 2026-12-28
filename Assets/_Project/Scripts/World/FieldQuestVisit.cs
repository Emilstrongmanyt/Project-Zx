using System.Collections;
using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.UI;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// A camp quest giver who walks into a survival run when a task is ready and the next task is theirs.
    /// Talking pauses the run. Turning the task in accepts the follow-up, then they leave through a door.
    /// </summary>
    public class FieldQuestVisit : MonoBehaviour
    {
        const float WalkDuration = 0.9f;

        static readonly HashSet<QuestId> Spawned = new();

        QuestId _ready;
        QuestId _follow;
        bool _talking;
        bool _leaving;
        SpriteRenderer _renderer;

        public static void ResetRun()
        {
            Spawned.Clear();
        }

        /// <summary>Spawns each ready giver once this run. Returns how many appeared.</summary>
        public static int TrySpawn(SurvivalMapKind map, Vector2 playerPosition)
        {
            var handoffs = QuestCatalog.GetFieldHandoffs(map);
            if (handoffs.Count == 0) return 0;

            var spawned = 0;
            var firstReady = default(QuestId);
            for (var i = 0; i < handoffs.Count; i++)
            {
                var handoff = handoffs[i];
                if (Spawned.Contains(handoff.Ready)) continue;
                var pos = playerPosition + new Vector2(4f, 2f - spawned * 1.8f);
                if (!Spawn(pos, handoff.Ready, handoff.Follow)) continue;
                Spawned.Add(handoff.Ready);
                if (spawned == 0) firstReady = handoff.Ready;
                spawned++;
            }

            if (spawned == 1)
            {
                var name = QuestCatalog.GetGiverDisplayName(firstReady);
                GameHud.Instance?.ShowBanner($"{name} is nearby.", 2.6f);
            }
            else if (spawned > 1)
            {
                GameHud.Instance?.ShowBanner("Quest keepers are nearby.", 2.6f);
            }

            return spawned;
        }

        static bool Spawn(Vector2 position, QuestId ready, QuestId follow)
        {
            var cast = CastFor(ready);
            var go = MedievalNpcLibrary.Create(
                "FieldQuest_" + ready,
                cast,
                new Vector3(position.x, position.y, 0f),
                onInteract: null,
                MedievalNpcLibrary.QuestScale,
                proximityRadius: 1.6f,
                flipX: ready == QuestId.IseultsVerse);
            if (go == null) return false;

            TintFor(go, ready);
            var visit = go.AddComponent<FieldQuestVisit>();
            visit._ready = ready;
            visit._follow = follow;
            go.AddComponent<NpcInteractable>().Initialize(visit.OnInteract);
            return true;
        }

        void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        void OnInteract()
        {
            if (_leaving || _talking) return;
            if (GameHud.Instance == null || GameHud.Instance.IsGamePaused) return;

            _talking = true;
            if (!GameHud.Instance.OpenFieldQuest(_ready, _follow, OnDialogueClosed))
                _talking = false;
        }

        void OnDialogueClosed(bool accepted)
        {
            _talking = false;
            if (!accepted || _leaving) return;
            _leaving = true;
            var talk = GetComponent<NpcInteractable>();
            if (talk != null) talk.enabled = false;
            StartCoroutine(LeaveRoutine());
        }

        IEnumerator LeaveRoutine()
        {
            var doorPos = transform.position + Vector3.right * 1.6f;
            var door = GameFactory.CreateArenaDoor(doorPos);
            door.name = "FieldQuestDoor";
            door.AddComponent<FieldQuestPortal>();

            WorldSparkle.Play(transform.position, 8);
            var start = transform.position;
            var t = 0f;
            while (t < WalkDuration)
            {
                t += Time.deltaTime;
                var u = Mathf.Clamp01(t / WalkDuration);
                var ease = u * u * (3f - 2f * u);
                transform.position = Vector3.Lerp(start, doorPos, ease);
                if (_renderer != null)
                {
                    var c = _renderer.color;
                    c.a = 1f - ease * 0.85f;
                    _renderer.color = c;
                }

                yield return null;
            }

            WorldSparkle.Play(doorPos, 8);
            if (door != null) Destroy(door);
            Destroy(gameObject);
        }

        static MedievalNpcLibrary.Cast CastFor(QuestId id)
        {
            switch (id)
            {
                case QuestId.KnightsBestFriend:
                    return MedievalNpcLibrary.Cast.Aldric;
                case QuestId.GreyWizardsCrow:
                case QuestId.CorvinsOmen:
                case QuestId.CorvinsShade:
                case QuestId.AshCrownRising:
                    return MedievalNpcLibrary.Cast.Corvin;
                case QuestId.LyraVigil:
                case QuestId.VespersPrice:
                case QuestId.IseultsVerse:
                case QuestId.IseultsSilence:
                    return MedievalNpcLibrary.Cast.Lyra;
                case QuestId.BrensWatch:
                case QuestId.BrensLongWatch:
                    return MedievalNpcLibrary.Cast.Bren;
                case QuestId.KaelsRecon:
                case QuestId.KaelsFlank:
                case QuestId.SablesFen:
                case QuestId.SablesGate:
                    return MedievalNpcLibrary.Cast.Kael;
                case QuestId.MirasStock:
                case QuestId.MirasWardrobe:
                    return MedievalNpcLibrary.Cast.Mira;
                case QuestId.NessasSalve:
                case QuestId.NessasLongBrew:
                    return MedievalNpcLibrary.Cast.Nessa;
                case QuestId.GarricksAnvil:
                case QuestId.GarricksEdge:
                case QuestId.BramsRoad:
                    return MedievalNpcLibrary.Cast.Garrick;
                case QuestId.TovesChart:
                case QuestId.TovesDepths:
                    return MedievalNpcLibrary.Cast.Tove;
                default:
                    return MedievalNpcLibrary.Cast.Thalor;
            }
        }

        static void TintFor(GameObject npc, QuestId id)
        {
            if (npc == null) return;
            Color tint;
            switch (id)
            {
                case QuestId.BramsRoad:
                    tint = new Color(1f, 0.46f, 0.22f, 1f);
                    break;
                case QuestId.SablesFen:
                case QuestId.SablesGate:
                    tint = new Color(0.55f, 0.52f, 0.48f, 1f);
                    break;
                case QuestId.IseultsVerse:
                case QuestId.IseultsSilence:
                    tint = new Color(0.72f, 0.62f, 0.95f, 1f);
                    break;
                default:
                    return;
            }

            var renderers = npc.GetComponentsInChildren<SpriteRenderer>();
            for (var i = 0; i < renderers.Length; i++)
                renderers[i].color = tint;
        }
    }

    /// <summary>Visual door left behind a field quest giver. Shifted with the floating origin.</summary>
    public class FieldQuestPortal : MonoBehaviour
    {
    }
}
