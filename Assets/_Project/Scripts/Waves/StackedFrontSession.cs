using System.Collections;
using System.Collections.Generic;
using ProjectZx.Combat;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Waves
{
    /// <summary>
    /// Three fixed floors on one PlayerStats. Does not start SurvivalSession and does not record survival rounds.
    /// </summary>
    public class StackedFrontSession : MonoBehaviour
    {
        public static StackedFrontSession Instance { get; private set; }

        public bool IsSpawnLocked { get; private set; }
        public int Level { get; private set; }
        public int BossesAlive { get; private set; }
        public bool PortalOpen { get; private set; }
        public Vector2 FloorEntry { get; private set; }

        StackedFrontBaker _baker;
        Transform _player;
        PlayerStats _stats;
        Rigidbody2D _body;
        TapMovement _move;
        GameHud _hud;
        StackedFrontFloor _floor;
        readonly List<StackedPack> _packs = new();
        readonly List<EnemyActor> _despawn = new();
        readonly List<Vector2> _anchors = new();
        readonly List<int> _sizes = new();
        readonly List<Collider2D> _overlap = new();
        ArenaStackedPortal _portal;
        Coroutine _floorRoutine;
        bool _ended;
        int _kills;
        float _floorStartedAt;

        void Awake()
        {
            Instance = this;
            _baker = gameObject.AddComponent<StackedFrontBaker>();
        }

        void OnEnable()
        {
            EnemyActor.StackedFrontKilled -= OnStackedKilled;
            EnemyActor.StackedFrontKilled += OnStackedKilled;
        }

        void OnDisable()
        {
            EnemyActor.StackedFrontKilled -= OnStackedKilled;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Update()
        {
            // Camp's sceneLoaded returns before the first Update, so the skip has already happened.
            if (StackedFrontDevEntry.SuppressCampBuild)
                StackedFrontDevEntry.ClearSuppressCamp();
            if (_stats != null && _stats.IsDead && !_ended)
                EndRun("death");
            if (!IsSpawnLocked || _body == null) return;
            _body.linearVelocity = Vector2.zero;
        }

        public void Begin(Transform player, GameHud hud, int level)
        {
            GameSave.ClearLastRunToast();
            _player = player;
            _hud = hud;
            _stats = player != null ? player.GetComponent<PlayerStats>() : null;
            _body = player != null ? player.GetComponent<Rigidbody2D>() : null;
            _move = player != null ? player.GetComponent<TapMovement>() : null;
            BeginFloor(level);
        }

        public void BeginFloor(int level)
        {
            if (_ended) return;
            if (!StackedFrontCatalog.TryGetFloor(level, out _))
                return;
            // Only an exit-portal take sets this. The opening BeginFloor does not.
            if (PortalOpen)
                RememberExitFloor(Level);
            if (_floorRoutine != null)
                StopCoroutine(_floorRoutine);
            _floorRoutine = StartCoroutine(RunFloor(level));
        }

        public void RetreatToCamp() => EndRun("retreat");

        public void CompleteRun() => EndRun("clear");

        IEnumerator RunFloor(int level)
        {
            if (!StackedFrontCatalog.TryGetFloor(level, out var floor))
                yield break;

            _floor = floor;
            Level = floor.Level;
            FloorEntry = floor.Entry;
            BossesAlive = floor.Bosses != null ? floor.Bosses.Length : 0;
            PortalOpen = false;
            _packs.Clear();
            _floorStartedAt = Time.realtimeSinceStartup;
            RefreshHud();

            var half = floor.PlayableHalf;
            ArenaBounds.SetFixedBox(new Vector2(-half.x, -half.y), new Vector2(half.x, half.y));
            PlacePlayer(floor.Entry);

            // Scale stays 1. Zeroing it would freeze this coroutine and the Herald clock.
            IsSpawnLocked = true;
            SetFillCombat(false);
            _hud?.ShowStickyBanner(FillingLine(floor.Level));

            // TryEnter still has to return into ClearMovement, and the tile grid is the heavy part.
            yield return null;

            var pace = new StackedFrontBaker.Pacer();
            if (_portal != null)
            {
                Destroy(_portal.gameObject);
                _portal = null;
                if (pace.Tick())
                    yield return null;
            }

            _despawn.Clear();
            var alive = EnemyRegistry.All;
            for (var i = 0; i < alive.Count; i++)
                _despawn.Add(alive[i]);
            for (var i = 0; i < _despawn.Count; i++)
            {
                var actor = _despawn[i];
                if (actor != null)
                    actor.DespawnSilent();
                if (pace.Tick())
                    yield return null;
            }

            yield return DestroyKind<BossFireProjectile>(pace);
            yield return DestroyKind<EnemyRangedProjectile>(pace);
            yield return DestroyKind<StackedDetonationMark>(pace);
            yield return DestroyKind<LootPickup>(pace);
            if (_baker != null)
                yield return _baker.DestroyContents(pace);

            yield return null;
            if (_baker != null)
                yield return _baker.Bake(floor);

            DrawPackSizes(floor.RegularCount, _sizes);
            PlaceAnchors(CandidateAnchors(floor), _sizes.Count, _anchors);
            FitSizesToAnchors(_anchors, _sizes);

            var bakeFrames = _baker != null ? _baker.LastBakeFrames : 0;
            Debug.Log($"[ProjectZx] Ashstair floor {Level} start regulars={floor.RegularCount} packs={_sizes.Count} bosses={BossesAlive} bakeFrames={bakeFrames}");

            var perFrame = Mathf.Max(1, StackedFrontCatalog.SpawnLockEnemiesPerFrame);
            var spawnedThisFrame = 0;
            if (floor.Bosses != null)
            {
                for (var i = 0; i < floor.Bosses.Length; i++)
                {
                    var home = floor.Bosses[i];
                    var go = GameFactory.CreateStackedEnemy(
                        new Vector3(home.Home.x, home.Home.y, 0f),
                        home.Stats,
                        floor.LootAliasRound,
                        true,
                        home.Id);
                    var actor = go != null ? go.GetComponent<EnemyActor>() : null;
                    if (actor == null)
                        BossesAlive = Mathf.Max(0, BossesAlive - 1);
                    else
                        actor.AllowStackedTicks = false;

                    spawnedThisFrame++;
                    if (spawnedThisFrame < perFrame) continue;
                    spawnedThisFrame = 0;
                    yield return null;
                }
            }

            var capped = false;
            for (var p = 0; p < _sizes.Count && !capped; p++)
            {
                var pack = new StackedPack(_anchors[p]) { AllowRoam = false };
                _packs.Add(pack);
                var elites = StackedFrontCatalog.ElitesPerPack(floor.Level);
                for (var m = 0; m < _sizes[p]; m++)
                {
                    var elite = elites > 0 && m >= _sizes[p] - elites;
                    if (!TrySpawnRegular(floor, _anchors[p], pack, elite))
                    {
                        capped = true;
                        break;
                    }

                    spawnedThisFrame++;
                    if (spawnedThisFrame < perFrame) continue;
                    spawnedThisFrame = 0;
                    yield return null;
                }
            }

            ReleaseSpawnLock();
            var ms = Mathf.RoundToInt((Time.realtimeSinceStartup - _floorStartedAt) * 1000f);
            Debug.Log($"[ProjectZx] Ashstair spawn lock cleared level {Level} ms={ms}");
        }

        void ReleaseSpawnLock()
        {
            var alive = EnemyRegistry.All;
            for (var i = 0; i < alive.Count; i++)
            {
                if (alive[i] != null)
                    alive[i].AllowStackedTicks = true;
            }

            for (var i = 0; i < _packs.Count; i++)
                _packs[i].AllowRoam = true;

            SetFillCombat(true);
            IsSpawnLocked = false;
            if (_ended) return;
            RefreshHud();
            if (BossesAlive <= 0)
                OpenPortal();
            else
                _hud?.ClearStickyBanner();
        }

        bool TrySpawnRegular(StackedFrontFloor floor, Vector2 anchor, StackedPack pack, bool elite)
        {
            if (CountLivingRegulars() >= floor.LivingNonBossCap)
                return false;

            var stats = elite
                ? StackedFrontCatalog.EliteStats(floor.Regular, floor.Level)
                : floor.Regular;
            var go = GameFactory.CreateStackedEnemy(
                new Vector3(anchor.x, anchor.y, 0f),
                stats,
                floor.LootAliasRound,
                false,
                elite: elite);
            var actor = go != null ? go.GetComponent<EnemyActor>() : null;
            if (actor == null) return false;
            actor.AllowStackedTicks = false;
            pack.Add(actor);
            return true;
        }

        void OnStackedKilled(EnemyActor actor)
        {
            if (_ended || actor == null) return;
            _kills++;
            if (actor.IsBoss && BossesAlive > 0)
                BossesAlive--;
            RefreshHud();
            if (BossesAlive > 0 || PortalOpen || IsSpawnLocked)
                return;
            OpenPortal();
        }

        void OpenPortal()
        {
            if (_ended || PortalOpen || _portal != null) return;
            PortalOpen = true;
            RefreshHud();
            var exit = _floor.Exit;
            var returnCamp = Level >= StackedFrontCatalog.FloorCount;
            _portal = ArenaStackedPortal.Spawn(
                new Vector3(exit.x, exit.y, 0f),
                returnCamp,
                Level + 1);
            _hud?.ShowStickyBanner(PortalLine(Level));
            Debug.Log($"[ProjectZx] Ashstair portal open level {Level} leftover={CountLivingRegulars()}");
        }

        void EndRun(string reason)
        {
            if (_ended) return;
            _ended = true;
            StopAllCoroutines();
            _floorRoutine = null;
            IsSpawnLocked = false;
            GameSave.ResetTimeScale();
            StartCoroutine(FinishRun(reason));
        }

        IEnumerator FinishRun(string reason)
        {
            if (_stats != null && !_stats.IsDead)
                _stats.BankRunGoldToSave();

            var died = reason == "death" || (_stats != null && _stats.IsDead);
            var cleared = reason == "clear" && !died;
            if (cleared)
                RememberExitFloor(Level);

            var floorClear = cleared && Level >= StackedFrontCatalog.FloorCount;
            var grantAshstair = floorClear && !Achievements.IsUnlocked(AchievementId.Ashstair);
            if (floorClear)
                GameSave.AshstairClears = GameSave.AshstairClears + 1;

            string unlockSummary = null;
            if (grantAshstair)
            {
                var def = Achievements.GetDef(AchievementId.Ashstair);
                unlockSummary = $"{def.Title}\n+{Achievements.CompletionGoldReward} gold";
            }

            var level = Mathf.Max(1, Level);
            var label = cleared
                ? "Cleared the Ashstair"
                : $"Fell in the Ashstair, level {level}";
            GameSave.RecordLastRunSummary(GameSave.LastRunGoldBanked, 0, _kills, died, label);
            _hud?.ClearStickyBanner();

            Debug.Log($"[ProjectZx] Ashstair run end level {Level} reason={reason} gold={GameSave.LastRunGoldBanked} kills={_kills}");

            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;

            if (_hud != null && reason != "retreat")
            {
                var title = cleared ? "Ashstair Cleared" : "You Fell";
                yield return _hud.ShowRunResultsAndWait(
                    died,
                    level,
                    _kills,
                    GameSave.LastRunGoldBanked,
                    SurvivalMapKind.StackedFront,
                    null,
                    title,
                    unlockSummary,
                    grantAshstair ? () => Achievements.TryUnlock(AchievementId.Ashstair) : null);
                yield break;
            }

            if (grantAshstair)
                Achievements.TryUnlock(AchievementId.Ashstair);
            GameFactory.LoadScene(GameScenes.MainMenuMap);
        }

        void RememberExitFloor(int level)
        {
            if (level <= 0 || level <= GameSave.AshstairBestLevel) return;
            GameSave.AshstairBestLevel = level;
        }

        void RefreshHud()
        {
            if (_hud == null) return;
            var total = _floor.Bosses != null ? _floor.Bosses.Length : 0;
            _hud.SetStackedFrontStatus(Level, BossesAlive, total, _floor.Name, PortalOpen);
        }

        void PlacePlayer(Vector2 entry)
        {
            if (_player == null) return;
            _player.position = new Vector3(entry.x, entry.y, 0f);
            if (_body == null) return;
            _body.position = entry;
            _body.linearVelocity = Vector2.zero;
        }

        void SetFillCombat(bool enabled)
        {
            if (_player == null) return;
            // Class weapons and elemental ticks fire from their own Update. TakeDamage is not enough.
            SetEnabled<PlayerCombat>(enabled);
            SetEnabled<SpearmanCombat>(enabled);
            SetEnabled<BowmanCombat>(enabled);
            SetEnabled<MagicianCombat>(enabled);
            SetEnabled<SamuraiCombat>(enabled);
            SetEnabled<NecromancerCombat>(enabled);
            SetEnabled<HeroTalentController>(enabled);
            if (_move != null)
                _move.enabled = enabled;
            if (!enabled && _body != null)
                _body.linearVelocity = Vector2.zero;
        }

        void SetEnabled<T>(bool enabled) where T : Behaviour
        {
            var behaviour = _player.GetComponent<T>();
            if (behaviour != null)
                behaviour.enabled = enabled;
        }

        int CountLivingRegulars()
        {
            var count = 0;
            var alive = EnemyRegistry.All;
            for (var i = 0; i < alive.Count; i++)
            {
                var actor = alive[i];
                if (actor != null && actor.IsAlive && !actor.IsBoss)
                    count++;
            }

            return count;
        }

        IEnumerator DestroyKind<T>(StackedFrontBaker.Pacer pace) where T : Component
        {
            var found = Object.FindObjectsByType<T>();
            for (var i = 0; i < found.Length; i++)
            {
                if (found[i] == null) continue;
                Destroy(found[i].gameObject);
                if (pace.Tick())
                    yield return null;
            }
        }

        List<Vector2> CandidateAnchors(StackedFrontFloor floor)
        {
            var pool = new List<Vector2>();
            var half = floor.PlayableHalf;
            var minX = -half.x + 8f;
            var maxX = half.x - 8f;
            var minY = -half.y + 8f;
            var maxY = half.y - 8f;
            var i0 = Mathf.CeilToInt(minX / 8f);
            var i1 = Mathf.FloorToInt(maxX / 8f);
            var j0 = Mathf.CeilToInt(minY / 8f);
            var j1 = Mathf.FloorToInt(maxY / 8f);
            for (var j = j0; j <= j1; j++)
            for (var i = i0; i <= i1; i++)
            {
                var point = new Vector2(i * 8f, j * 8f);
                if (RejectAnchor(floor, point) || HitsSolid(point))
                    continue;
                pool.Add(point);
            }

            return pool;
        }

        static bool RejectAnchor(StackedFrontFloor floor, Vector2 point)
        {
            if (BlockedLane(floor.Level, point)) return true;
            if (Vector2.Distance(point, floor.Entry) <= StackedFrontCatalog.EntryAnchorExclusion) return true;
            if (Vector2.Distance(point, floor.Exit) <= StackedFrontCatalog.ExitAnchorExclusion) return true;

            var bosses = floor.Bosses;
            if (bosses == null) return false;
            for (var i = 0; i < bosses.Length; i++)
            {
                var home = bosses[i].Home;
                if (Vector2.Distance(point, home) <= StackedFrontCatalog.BossAnchorExclusion)
                    return true;
                if (Vector2.Distance(point, home) <= StackedFrontCatalog.BossPropClearRadius)
                    return true;
            }

            return false;
        }

        static bool BlockedLane(int level, Vector2 point)
        {
            var ax = Mathf.Abs(point.x);
            var ay = Mathf.Abs(point.y);
            if (level == 1)
                return ax <= 3.5f || ay <= 3.5f;
            if (level == 2)
                return ax <= 3.5f;
            return ax <= 8f && ay <= 8f;
        }

        bool HitsSolid(Vector2 point)
        {
            var filter = ContactFilter2D.noFilter;
            filter.useTriggers = false;
            _overlap.Clear();
            return Physics2D.OverlapCircle(point, 3f, filter, _overlap) > 0;
        }

        static void PlaceAnchors(List<Vector2> pool, int needed, List<Vector2> anchors)
        {
            anchors.Clear();
            if (needed <= 0 || pool == null || pool.Count == 0) return;

            var best = new List<Vector2>();
            var working = new List<Vector2>(pool.Count);
            float[] seps = { 8f, 6f, 4f };
            for (var s = 0; s < seps.Length; s++)
            {
                working.Clear();
                working.AddRange(pool);
                Shuffle(working);
                var placed = new List<Vector2>();
                var sep = seps[s];
                for (var i = 0; i < working.Count; i++)
                {
                    var point = working[i];
                    var crowded = false;
                    for (var j = 0; j < placed.Count; j++)
                    {
                        if (Vector2.Distance(point, placed[j]) >= sep) continue;
                        crowded = true;
                        break;
                    }

                    if (crowded) continue;
                    placed.Add(point);
                    if (placed.Count >= needed) break;
                }

                if (placed.Count > best.Count)
                {
                    best.Clear();
                    best.AddRange(placed);
                }

                if (best.Count >= needed) break;
            }

            anchors.AddRange(best);
        }

        static void DrawPackSizes(int budget, List<int> sizes)
        {
            sizes.Clear();
            var placed = 0;
            while (placed < budget)
            {
                var draw = Random.Range(StackedFrontCatalog.PackSizeMin, StackedFrontCatalog.PackSizeMax + 1);
                if (sizes.Count > 0 && placed + draw > budget)
                {
                    sizes[sizes.Count - 1] += budget - placed;
                    return;
                }

                if (placed + draw > budget)
                {
                    sizes.Add(budget - placed);
                    return;
                }

                sizes.Add(draw);
                placed += draw;
            }
        }

        static void FitSizesToAnchors(List<Vector2> anchors, List<int> sizes)
        {
            if (anchors.Count == 0)
            {
                // Entry 19 and boss 14 stay. Dropping bodies would hide a placement miss.
                Debug.LogWarning("[ProjectZx] Ashstair placed no pack anchors. Regulars were not spawned.");
                sizes.Clear();
                return;
            }

            if (sizes.Count > anchors.Count)
            {
                var extra = 0;
                for (var i = anchors.Count; i < sizes.Count; i++)
                    extra += sizes[i];
                sizes.RemoveRange(anchors.Count, sizes.Count - anchors.Count);
                var slot = sizes.Count - 1;
                while (extra > 0)
                {
                    sizes[slot]++;
                    extra--;
                    slot--;
                    if (slot < 0)
                        slot = sizes.Count - 1;
                }
            }
            else if (anchors.Count > sizes.Count)
            {
                anchors.RemoveRange(sizes.Count, anchors.Count - sizes.Count);
            }
        }

        static void Shuffle(List<Vector2> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = Random.Range(0, i + 1);
                var swap = list[i];
                list[i] = list[j];
                list[j] = swap;
            }
        }

        static string FillingLine(int level)
        {
            if (level == 1) return "The court is filling…";
            if (level == 2) return "The gallery is filling…";
            return "The stair is filling…";
        }

        static string PortalLine(int level)
        {
            if (level == 1) return "Both lords are down. The north portal is open.";
            if (level == 2) return "The gallery gate is open.";
            if (level >= StackedFrontCatalog.FloorCount)
                return "The crown is down. Camp is through the door.";
            return $"The next stair is open. Level {level + 1} is through the door.";
        }
    }
}
