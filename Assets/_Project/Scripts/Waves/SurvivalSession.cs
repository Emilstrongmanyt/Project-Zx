using System.Collections;
using ProjectZx.Combat;
using ProjectZx.Core;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.World;
using UnityEngine;

namespace ProjectZx.Waves
{
    public class SurvivalSession : MonoBehaviour
    {
        public int CurrentRound { get; private set; }
        public int EnemiesRemaining { get; private set; }
        public int RunKills { get; private set; }
        public SurvivalMapKind MapKind { get; private set; }

        Transform _player;
        GameHud _hud;
        bool _spawning;
        bool _roundActive;
        SurvivalMapKind _activeBiome;
        bool _darkBirdSpawned;
        bool _stageHoldActive;
        /// <summary>Snapshotted at run start so the first door clear still stops at R20.</summary>
        bool _emberwildsExtendsTo30;
        bool _stageClearExitStarted;

        public static SurvivalSession Instance { get; private set; }

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            EnemyRegistry.Clear();
        }

        public void Begin(Transform player, GameHud hud, SurvivalMapKind mapKind)
        {
            EnemyRegistry.Clear();
            NecromancerRoster.Reset();
            LootPickup.InvalidatePlayerCache();
            _player = player;
            _hud = hud;
            MapKind = mapKind;
            RunKills = 0;
            _stageHoldActive = false;
            if (mapKind == SurvivalMapKind.Outside)
                GameSave.MigrateEmberwildsDoorEntered();
            _emberwildsExtendsTo30 = mapKind == SurvivalMapKind.Outside && GameSave.EmberwildsDoorEntered;
            CurrentRound = GameSessionContext.FreshSurvivalRun
                ? Mathf.Max(0, GameSessionContext.StartingRound)
                : GameSessionContext.CarryRound;
            _activeBiome = GameSessionContext.GetVisualBiome(mapKind, Mathf.Max(1, CurrentRound + 1));
            StartCoroutine(RunLoop());
        }

        public bool IsStageHoldActive => _stageHoldActive;

        public string GetStageHoldObjective()
            => _stageHoldActive ? GetStageHoldBanner(CurrentRound) : string.Empty;

        IEnumerator RunLoop()
        {
            yield return null;

            while (true)
            {
                if (_player == null) break;
                var stats = _player.GetComponent<PlayerStats>();
                if (stats != null && stats.IsDead) break;

                CurrentRound++;
                if (MapKind == SurvivalMapKind.Crypt && CurrentRound > StatCaps.CryptMaxRound)
                    break;
                if (MapKind == SurvivalMapKind.Cinderfen && CurrentRound > 60)
                    break;
                if (MapKind == SurvivalMapKind.HollowChoir && CurrentRound > 70)
                    break;
                if (MapKind == SurvivalMapKind.Unlimited && CurrentRound > StatCaps.UnlimitedMaxRound)
                    break;

                yield return StartCoroutine(EnsureBiomeForRoundRoutine(CurrentRound));
                TrySpawnDarkBird(CurrentRound);
                _roundActive = true;
                yield return StartCoroutine(SpawnRound(CurrentRound));

                while (_roundActive)
                {
                    if (_player == null) break;
                    stats = _player.GetComponent<PlayerStats>();
                    if (stats != null && stats.IsDead) break;
                    if (EnemiesRemaining <= 0 && !_spawning)
                    {
                        _roundActive = false;
                        _hud?.SetRoundComplete(CurrentRound);
                        GameSave.RecordHighestRound(CurrentRound);
                        TryRecordWeaponProgress(CurrentRound);
                        // Banner while quest is still Active — NotifySurvivalRound flips milestone to Ready.
                        var unlimitedQuestBanner = MapKind == SurvivalMapKind.Unlimited
                            ? QuestCatalog.TryBuildUnlimitedQuestBanner(CurrentRound)
                            : string.Empty;
                        QuestCatalog.NotifySurvivalRound(MapKind, CurrentRound);
                        if (!string.IsNullOrEmpty(unlimitedQuestBanner))
                            _hud?.ShowBanner(unlimitedQuestBanner, 3.8f);
                        TryUnlockBowman(CurrentRound);
                        TryUnlockMagician(CurrentRound);

                        if (IsStageHoldRound(CurrentRound))
                        {
                            _stageHoldActive = true;
                            _hud?.ShowStickyBanner(GetStageHoldBanner(CurrentRound));
                            while (_player != null)
                            {
                                stats = _player.GetComponent<PlayerStats>();
                                if (stats != null && stats.IsDead) break;
                                yield return null;
                            }
                            break;
                        }

                        yield return new WaitForSeconds(2f);
                        break;
                    }
                    yield return null;
                }

                if (_player == null) break;
                stats = _player.GetComponent<PlayerStats>();
                if (stats != null && stats.IsDead) break;

                if (IsStageHoldRound(CurrentRound))
                    break;

                if (_emberwildsExtendsTo30 && CurrentRound >= 30)
                {
                    _hud?.ShowBanner("Emberwilds flank secured. Returning to camp…", 4f);
                    yield return new WaitForSeconds(3f);
                    break;
                }

                if (MapKind == SurvivalMapKind.Crypt && CurrentRound >= StatCaps.CryptMaxRound
                    && !IsStageHoldRound(CurrentRound))
                {
                    _hud?.ShowBanner("Silent Ossuary complete! Returning to camp…", 4f);
                    yield return new WaitForSeconds(3f);
                    break;
                }

                if (MapKind == SurvivalMapKind.Unlimited && CurrentRound >= StatCaps.UnlimitedMaxRound)
                {
                    _hud?.ShowBanner("The Endless Front complete! Returning to camp…", 4f);
                    yield return new WaitForSeconds(3f);
                    break;
                }
            }

            var finalStats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            var died = finalStats != null && finalStats.IsDead;
            finalStats?.BankRunGoldToSave();
            var goldBanked = GameSave.LastRunGoldBanked;
            GameSave.RecordLastRunSummary(goldBanked, CurrentRound, RunKills, died);

            if (died && _hud != null)
            {
                // Death results panel owns scene transition (Retry / Camp).
                yield return _hud.ShowRunResultsAndWait(
                    died: true,
                    CurrentRound,
                    RunKills,
                    goldBanked,
                    MapKind);
                yield break;
            }

            // Natural map completion (e.g. Unlimited R100) — win recap, then Camp.
            if (_hud != null)
            {
                var title = MapKind == SurvivalMapKind.Unlimited
                    ? "Endless Front Complete!"
                    : "Run Complete";
                yield return _hud.ShowRunResultsAndWait(
                    died: false,
                    CurrentRound,
                    RunKills,
                    goldBanked,
                    MapKind,
                    nextMap: null,
                    titleOverride: title,
                    unlockSummary: null);
                yield break;
            }

            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;
            GameFactory.LoadScene(GameScenes.MainMenuMap);
        }

        /// <summary>
        /// Stage portal / victory gate: stop the run loop and show win recap
        /// (Camp, and optionally Enter Next Map).
        /// </summary>
        public void BeginStageClearExit(
            SurvivalMapKind? nextMap,
            string title,
            string unlockSummary)
        {
            if (_stageClearExitStarted) return;
            _stageClearExitStarted = true;
            _roundActive = false;
            _stageHoldActive = false;
            StopAllCoroutines();
            StartCoroutine(StageClearExitRoutine(nextMap, title, unlockSummary));
        }

        IEnumerator StageClearExitRoutine(
            SurvivalMapKind? nextMap,
            string title,
            string unlockSummary)
        {
            TryRecordWeaponProgress(CurrentRound);
            var goldBanked = GameSave.LastRunGoldBanked;
            GameSave.RecordLastRunSummary(goldBanked, CurrentRound, RunKills, died: false);

            if (nextMap.HasValue)
                GameSessionContext.SetPendingNextMap(nextMap.Value);
            else
                GameSessionContext.ClearPendingNextMap();

            if (_hud != null)
            {
                yield return _hud.ShowRunResultsAndWait(
                    died: false,
                    CurrentRound,
                    RunKills,
                    goldBanked,
                    MapKind,
                    nextMap,
                    title,
                    unlockSummary);
                yield break;
            }

            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;
            GameFactory.LoadScene(GameScenes.MainMenuMap);
        }

        void TrySpawnDarkBird(int round)
        {
            if (_darkBirdSpawned) return;

            DarkBirdKind kind;
            string banner;
            if (QuestCatalog.ShouldSpawnDarkBird(MapKind, round))
            {
                kind = DarkBirdKind.CorvinCrow;
                banner = "A dark crow is watching nearby — find and free it!";
            }
            else if (QuestCatalog.ShouldSpawnFrontShade(MapKind, round))
            {
                kind = DarkBirdKind.FrontShade;
                banner = "An ash shade is near — find and banish it!";
            }
            else if (QuestCatalog.ShouldSpawnAshWraith(MapKind, round))
            {
                kind = DarkBirdKind.AshWraith;
                banner = "An Ash Wraith is near — find and banish it!";
            }
            else
            {
                return;
            }

            _darkBirdSpawned = true;
            var origin = _player != null ? (Vector2)_player.position : Vector2.zero;
            // Readable find near the player (not 18u into unloaded fog). Keep on loaded land.
            var pos = origin + new Vector2(6.5f, 4.5f);
            if (SurvivalChunkStreamer.Instance != null
                && !SurvivalChunkStreamer.Instance.IsInsideLoaded(pos))
            {
                pos = SurvivalChunkStreamer.Instance.RandomSpawnAroundPlayer(origin, 5f, 9f);
            }

            DarkBirdRescue.Spawn(pos, kind);
            WorldSparkle.Play(pos, 14);
            _hud?.ShowBanner(banner, 3.2f);
        }

        IEnumerator EnsureBiomeForRoundRoutine(int round)
        {
            if (MapKind != SurvivalMapKind.Unlimited) yield break;
            var biome = GameSessionContext.GetUnlimitedBiome(round);
            if (biome == _activeBiome) yield break;

            var crossing = biome switch
            {
                SurvivalMapKind.Inside => "Crossing into the Warded Halls…",
                SurvivalMapKind.Dungeon => "The Front shifts — Ironvault rises…",
                _ => "The Front shifts — Emberwilds ahead…"
            };
            _hud?.ShowStickyBanner(crossing);
            yield return new WaitForSeconds(0.85f);

            _activeBiome = biome;
            GameFactory.RebuildSurvivalEnvironment(biome);
            switch (biome)
            {
                case SurvivalMapKind.Inside:
                    AudioManager.Instance?.PlayInsideBgm();
                    break;
                case SurvivalMapKind.Dungeon:
                    AudioManager.Instance?.PlayDungeonBgm();
                    break;
                default:
                    AudioManager.Instance?.PlayOutsideBgm();
                    break;
            }

            _hud?.ClearStickyBanner();
            _hud?.ShowBanner(biome switch
            {
                SurvivalMapKind.Inside => "Entering the Warded Halls…",
                SurvivalMapKind.Dungeon => "Descending into Ironvault…",
                _ => "Back to the Emberwilds…"
            }, 2.5f);
            yield return new WaitForSeconds(0.35f);
        }

        bool IsStageHoldRound(int round)
        {
            if (round == 20 && MapKind == SurvivalMapKind.Outside && !_emberwildsExtendsTo30) return true;
            if (round == 30 && MapKind == SurvivalMapKind.Inside) return true;
            if (round == 40 && MapKind == SurvivalMapKind.Dungeon) return true;
            if (round == StatCaps.CryptMaxRound && MapKind == SurvivalMapKind.Crypt) return true;
            if (round == 60 && MapKind == SurvivalMapKind.Cinderfen) return true;
            if (round == 70 && MapKind == SurvivalMapKind.HollowChoir) return true;
            return false;
        }

        string GetStageHoldBanner(int round)
        {
            if (round == 20 && MapKind == SurvivalMapKind.Outside)
                return "Enter the door to the Warded Halls!";
            if (round == 30 && MapKind == SurvivalMapKind.Inside)
                return "Enter the gateway to Ironvault Survival!";
            if (round == 40 && MapKind == SurvivalMapKind.Dungeon)
                return "Enter the portal to Silent Ossuary Survival!";
            if (round == StatCaps.CryptMaxRound && MapKind == SurvivalMapKind.Crypt)
            {
                return GameSave.HasPrestiged
                    ? "Enter the gate. That opens Cinderfen. The Front stays shut."
                    : "Enter the victory portal — The Endless Front awaits!";
            }
            if (round == 60 && MapKind == SurvivalMapKind.Cinderfen)
                return "Enter the gate. That opens the Hollow Choir.";
            if (round == 70 && MapKind == SurvivalMapKind.HollowChoir)
                return "Enter the gate. That opens the Endless Front again.";
            return "Stage cleared!";
        }

        IEnumerator SpawnRound(int round)
        {
            _spawning = true;
            EnemiesRemaining = 0;
            _hud?.SetRound(round, MapKind);

            var bossRound = round % 10 == 0;
            var roundTwentyBoss = round == 20 && MapKind == SurvivalMapKind.Outside && !_emberwildsExtendsTo30;
            var roundThirtyBoss = round == 30 && MapKind == SurvivalMapKind.Inside;
            var roundFortyBoss = round == 40 && MapKind == SurvivalMapKind.Dungeon;
            var roundFiftyBoss = round == StatCaps.CryptMaxRound && MapKind == SurvivalMapKind.Crypt;
            var roundSixtyBoss = round == 60 && MapKind == SurvivalMapKind.Cinderfen;
            var roundSeventyBoss = round == 70 && MapKind == SurvivalMapKind.HollowChoir;
            // Unlimited uses standard bosses on every 10th round (not stage portals).
            if (MapKind == SurvivalMapKind.Unlimited && round == 100)
                bossRound = true;
            if (roundFiftyBoss || roundSixtyBoss || roundSeventyBoss)
                bossRound = true;

            var milestone = BuildMilestoneLine(round);
            if (ChallengeWaveCatalog.TryGet(MapKind, round, out var challenge))
            {
                var banner = challenge.Banner;
                if (!string.IsNullOrEmpty(milestone))
                    banner = string.IsNullOrEmpty(banner) ? milestone : milestone + "\n" + banner;
                if (!string.IsNullOrEmpty(banner))
                    _hud?.ShowBanner(banner, 3.2f);

                yield return StartCoroutine(SpawnChallengeTrash(round, challenge));
            }
            else
            {
                if (!string.IsNullOrEmpty(milestone))
                    _hud?.ShowBanner(milestone, 2.8f);
                yield return StartCoroutine(SpawnProbabilisticTrash(round, bossRound));
            }

            if (bossRound)
            {
                yield return new WaitForSeconds(0.35f);
                SpawnEnemy(
                    round,
                    true,
                    roundTwentyBoss,
                    roundThirtyBoss,
                    roundFortyBoss,
                    roundFiftyBoss,
                    roundSixtyBoss: roundSixtyBoss,
                    roundSeventyBoss: roundSeventyBoss);
                _hud?.ShowBossWarning(
                    roundTwentyBoss || roundThirtyBoss || roundFortyBoss || roundFiftyBoss
                    || roundSixtyBoss || roundSeventyBoss);
            }

            _spawning = false;
        }

        IEnumerator SpawnChallengeTrash(int round, ChallengeRoundDef challenge)
        {
            if (challenge.Specs == null || challenge.Specs.Length == 0) yield break;

            for (var s = 0; s < challenge.Specs.Length; s++)
            {
                var spec = challenge.Specs[s];
                var count = Mathf.Max(1, spec.Count);
                var side = RandomFormationSide();
                for (var i = 0; i < count; i++)
                {
                    SpawnEnemy(
                        round,
                        boss: false,
                        roundTwentyBoss: false,
                        roundThirtyBoss: false,
                        roundFortyBoss: false,
                        roundFiftyBoss: false,
                        forcedKind: spec.Kind,
                        forcedRanged: spec.Ranged || spec.Mode == EnemyMovementMode.Kite,
                        forcedElite: spec.Elite,
                        forcedMode: spec.Mode,
                        formation: spec.Formation,
                        formationIndex: i,
                        formationCount: count,
                        formationSide: side);
                    // Cap at 1 CreateEnemy per frame — late waves hitch when 2–3 land same frame.
                    yield return null;
                }

                if (s < challenge.Specs.Length - 1)
                    yield return new WaitForSeconds(GetWaveDelay(round) * 0.85f);
            }
        }

        IEnumerator SpawnProbabilisticTrash(int round, bool bossRound)
        {
            // Emberwilds stays sparse. Other maps keep the old density, then slower growth after R20.
            var emberwilds = MapKind == SurvivalMapKind.Outside;
            var total = emberwilds
                ? 3 + round * 2
                : round <= 20
                    ? 6 + round * 5
                    : 6 + 20 * 5 + (round - 20) * 2;
            if (bossRound) total = Mathf.Max(total - 1, 1);

            var waveCount = GetWaveCount(round);
            var waveBonus = emberwilds || round <= 10
                ? 0
                : round <= 20 ? (round - 10) / 4 : 2 + (round - 20) / 8;
            var basePerWave = Mathf.Max(1, total / waveCount);
            var remainder = total % waveCount;

            var lateRole = LateRoundRole(round);
            if (lateRole != EnemySpecialRole.None && string.IsNullOrEmpty(BuildMilestoneLine(round)))
                _hud?.ShowBanner(LateRoleBanner(lateRole), 2.4f);

            for (var wave = 0; wave < waveCount; wave++)
            {
                var count = basePerWave + (wave < remainder ? 1 : 0) + waveBonus;
                var formation = PickFormation(round);
                var side = RandomFormationSide();
                if (formation == WaveFormation.Pincer)
                    _hud?.ShowBanner("Enemies close in from both sides!", 1.6f);

                for (var i = 0; i < count; i++)
                {
                    var role = wave == 0 && i == 0 ? lateRole : EnemySpecialRole.None;
                    bool? ranged = null;
                    EnemyMovementMode? mode = null;
                    if (role == EnemySpecialRole.Hexer)
                    {
                        ranged = true;
                        mode = EnemyMovementMode.Kite;
                    }

                    SpawnEnemy(
                        round,
                        false,
                        false,
                        false,
                        false,
                        false,
                        forcedRanged: ranged,
                        forcedMode: mode,
                        formation: formation,
                        formationIndex: i,
                        formationCount: count,
                        formationSide: side,
                        specialRole: role);
                    // Cap at 1 CreateEnemy per frame — late waves hitch when 2–3 land same frame.
                    yield return null;
                }

                if (wave < waveCount - 1)
                    yield return new WaitForSeconds(GetWaveDelay(round));
            }
        }

        static WaveFormation PickFormation(int round)
        {
            if (round < 4) return WaveFormation.Scattered;
            var roll = Random.value;
            if (round < 8)
                return roll < 0.34f ? WaveFormation.Wall : WaveFormation.Scattered;
            if (roll < 0.28f) return WaveFormation.Pincer;
            if (roll < 0.62f) return WaveFormation.Wall;
            return WaveFormation.Scattered;
        }

        static Vector2 RandomFormationSide()
        {
            var side = Random.Range(0, 4);
            return side switch
            {
                0 => Vector2.up,
                1 => Vector2.right,
                2 => Vector2.down,
                _ => Vector2.left
            };
        }

        static int GetWaveCount(int round)
        {
            if (round <= 5) return 1;
            return Mathf.Min(8, 2 + (round - 6) / 2);
        }

        static float GetWaveDelay(int round) => Mathf.Clamp(2.8f - round * 0.03f, 1.2f, 2.8f);

        string BuildMilestoneLine(int round)
        {
            var holdRound = (MapKind == SurvivalMapKind.Cinderfen && round == 60)
                || (MapKind == SurvivalMapKind.HollowChoir && round == 70);
            if (round != 10 && round != 20 && round != 30 && !holdRound) return null;

            var door = MilestoneDoor(round);
            var weapon = WeaponCatalog.GetRunWeaponMilestone(GameSessionContext.SelectedClass);
            if (string.IsNullOrEmpty(door)) return weapon;
            if (string.IsNullOrEmpty(weapon)) return door;
            return door + " " + weapon;
        }

        string MilestoneDoor(int round)
        {
            switch (MapKind)
            {
                case SurvivalMapKind.Outside:
                    if (_emberwildsExtendsTo30) return null;
                    if (round == 10) return "Round 20 drops the door to the Warded Halls.";
                    if (round == 20) return "This boss drops the door to the Warded Halls.";
                    return null;
                case SurvivalMapKind.Inside:
                    return round == 30
                        ? "This boss drops the gateway to Ironvault."
                        : "Round 30 drops the gateway to Ironvault.";
                case SurvivalMapKind.Dungeon:
                    return "Round 40 drops the portal to the Silent Ossuary.";
                case SurvivalMapKind.Crypt:
                    return GameSave.HasPrestiged
                        ? "Round 50 drops the gate to Cinderfen. The Front stays shut."
                        : "Round 50 drops the gate to the Endless Front.";
                case SurvivalMapKind.Cinderfen:
                    return "Round 60 drops the gate to the Hollow Choir.";
                case SurvivalMapKind.HollowChoir:
                    return "Round 70 drops the gate to the Endless Front.";
                default:
                    return null;
            }
        }

        EnemySpecialRole LateRoundRole(int round)
        {
            if (round < 16) return EnemySpecialRole.None;
            if (MapKind == SurvivalMapKind.Unlimited)
            {
                return (round / 10 % 4) switch
                {
                    0 => EnemySpecialRole.Mender,
                    1 => EnemySpecialRole.Hexer,
                    2 => EnemySpecialRole.Bulwark,
                    _ => EnemySpecialRole.Volatile
                };
            }

            return MapKind switch
            {
                SurvivalMapKind.Outside => EnemySpecialRole.Mender,
                SurvivalMapKind.Inside => EnemySpecialRole.Hexer,
                SurvivalMapKind.Dungeon => EnemySpecialRole.Bulwark,
                SurvivalMapKind.Crypt => EnemySpecialRole.Volatile,
                SurvivalMapKind.Cinderfen => EnemySpecialRole.Hexer,
                SurvivalMapKind.HollowChoir => EnemySpecialRole.Volatile,
                _ => EnemySpecialRole.None
            };
        }

        static string LateRoleBanner(EnemySpecialRole role)
        {
            return role switch
            {
                EnemySpecialRole.Mender => "A mender is healing the pack. Kill it first.",
                EnemySpecialRole.Hexer => "A hexer is marking you. Close in and cut it down.",
                EnemySpecialRole.Bulwark => "A bulwark leads this wave. Hits from the front do less.",
                EnemySpecialRole.Volatile => "An unstable enemy will burst when it falls.",
                _ => null
            };
        }

        void TryUnlockBowman(int round)
        {
            if (MapKind != SurvivalMapKind.Inside || round < 30 || GameSave.BowmanUnlocked) return;
            GameSave.BowmanUnlocked = true;
            Achievements.UnlockInsideArcher();
            _hud?.ShowBanner("Bowman unlocked!", 3.5f);
        }

        void TryUnlockMagician(int round)
        {
            if (MapKind != SurvivalMapKind.Unlimited || round < 80 || GameSave.MagicianUnlocked) return;
            GameSave.MagicianUnlocked = true;
            _hud?.ShowBanner("Magician unlocked!", 3.5f);
        }

        void SpawnEnemy(
            int round,
            bool boss,
            bool roundTwentyBoss,
            bool roundThirtyBoss,
            bool roundFortyBoss,
            bool roundFiftyBoss,
            EnemyZombieKind? forcedKind = null,
            bool? forcedRanged = null,
            bool? forcedElite = null,
            EnemyMovementMode? forcedMode = null,
            WaveFormation formation = WaveFormation.Scattered,
            int formationIndex = 0,
            int formationCount = 1,
            Vector2 formationSide = default,
            EnemySpecialRole specialRole = EnemySpecialRole.None,
            bool roundSixtyBoss = false,
            bool roundSeventyBoss = false)
        {
            var origin = _player != null ? (Vector2)_player.position : Vector2.zero;
            var spawnPos = boss || formation == WaveFormation.Scattered
                ? ArenaBounds.RandomWaveSpawn(origin, preferDistance: boss)
                : ResolveFormationSpawn(origin, formation, formationIndex, formationCount, formationSide);
            var zombieKind = forcedKind ?? ResolveZombieKind(round);
            var ranged = forcedRanged ?? (!boss && ShouldSpawnRanged(round));
            // After R20: occasional elites (1.3× size, stronger stats/loot). Early rounds stay clean.
            var elite = forcedElite ?? (!boss && round > 20 && Random.value < EliteSpawnChance(round));

            GameFactory.CreateEnemy(
                spawnPos,
                round,
                boss,
                roundTwentyBoss,
                zombieKind,
                roundThirtyBoss,
                roundFortyBoss,
                isRanged: ranged,
                isRoundFiftyBoss: roundFiftyBoss,
                isElite: elite,
                forcedMovementMode: forcedMode,
                player: _player,
                specialRole: specialRole,
                isRoundSixtyBoss: roundSixtyBoss,
                isRoundSeventyBoss: roundSeventyBoss);
            EnemiesRemaining++;
        }

        static Vector2 ResolveFormationSpawn(
            Vector2 origin,
            WaveFormation formation,
            int index,
            int count,
            Vector2 side)
        {
            var distance = 10f;
            var spacing = 1.2f;
            var useSide = side.sqrMagnitude > 0.01f ? side.normalized : Vector2.right;
            var slot = index;
            var slots = Mathf.Max(1, count);
            if (formation == WaveFormation.Pincer)
            {
                var first = Mathf.Max(1, (count + 1) / 2);
                if (index >= first)
                {
                    useSide = -useSide;
                    slot = index - first;
                    slots = Mathf.Max(1, count - first);
                }
                else
                {
                    slots = first;
                }
            }

            var along = (slot - (slots - 1) * 0.5f) * spacing;
            if (SurvivalChunkStreamer.Instance != null)
                return SurvivalChunkStreamer.Instance.PlaceFormationSpawn(origin, useSide, along, distance);

            var lateral = new Vector2(-useSide.y, useSide.x);
            return ArenaBounds.ClampToPlayable(origin + useSide * distance + lateral * along);
        }

        /// <summary>R21 ~12%, climbing toward ~28% at very late rounds.</summary>
        static float EliteSpawnChance(int round)
        {
            if (round <= 20) return 0f;
            return Mathf.Clamp(0.12f + (round - 21) * 0.008f, 0.12f, 0.28f);
        }

        /// <summary>
        /// Late Dungeon / Crypt + Unlimited: mix in warlock/bat casters that fire projectiles.
        /// Chance ramps with round so early dungeon stays melee-heavy.
        /// </summary>
        bool ShouldSpawnRanged(int round)
        {
            if (MapKind == SurvivalMapKind.Dungeon)
            {
                if (round < 12) return false;
                // Half prior rates: R12 ~6%, R25 ~16%, R40 ~24% (capped).
                var chance = Mathf.Clamp(0.06f + (round - 12) * 0.0075f, 0.06f, 0.24f);
                return Random.value < chance;
            }

            if (MapKind == SurvivalMapKind.Crypt)
            {
                if (round < 8) return false;
                // Slightly more ranged than Dungeon: R8 ~10%, R25 ~22%, R50 ~32%.
                var chance = Mathf.Clamp(0.1f + (round - 8) * 0.008f, 0.1f, 0.32f);
                return Random.value < chance;
            }

            if (MapKind == SurvivalMapKind.Cinderfen)
            {
                if (round < 6) return false;
                var chance = Mathf.Clamp(0.12f + (round - 6) * 0.008f, 0.12f, 0.36f);
                return Random.value < chance;
            }

            if (MapKind == SurvivalMapKind.HollowChoir)
            {
                if (round < 4) return false;
                var chance = Mathf.Clamp(0.14f + (round - 4) * 0.008f, 0.14f, 0.40f);
                return Random.value < chance;
            }

            if (MapKind == SurvivalMapKind.Unlimited)
            {
                if (round < 20) return false;
                // R20 ~15%, R50 ~36%, R80+ ~50%.
                var chance = Mathf.Clamp(0.15f + (round - 20) * 0.007f, 0.15f, 0.5f);
                return Random.value < chance;
            }

            return false;
        }

        EnemyZombieKind ResolveZombieKind(int round)
        {
            if (MapKind == SurvivalMapKind.Unlimited)
            {
                // Mix of all enemy types; harder kinds more common later.
                var roll = Random.value;
                if (round <= 20)
                    return roll < 0.85f ? EnemyZombieKind.Outside : EnemyZombieKind.Inside;
                if (round <= 50)
                {
                    if (roll < 0.35f) return EnemyZombieKind.Outside;
                    if (roll < 0.8f) return EnemyZombieKind.Inside;
                    return EnemyZombieKind.InsideElite;
                }

                if (roll < 0.2f) return EnemyZombieKind.Outside;
                if (roll < 0.5f) return EnemyZombieKind.Inside;
                return EnemyZombieKind.InsideElite;
            }

            // Inside Survival: mix Outside + Inside zombies so the map is less brutal than pure Inside packs.
            if (MapKind == SurvivalMapKind.Inside)
                return Random.value < 0.45f ? EnemyZombieKind.Outside : EnemyZombieKind.Inside;

            return MapKind switch
            {
                SurvivalMapKind.Dungeon => EnemyZombieKind.InsideElite,
                SurvivalMapKind.Crypt => EnemyZombieKind.InsideElite,
                SurvivalMapKind.Cinderfen => EnemyZombieKind.InsideElite,
                SurvivalMapKind.HollowChoir => EnemyZombieKind.InsideElite,
                _ => EnemyZombieKind.Outside
            };
        }

        public void NotifyEnemyKilled(EnemyActor enemy)
        {
            if (!enemy.IsAlive)
            {
                EnemiesRemaining = Mathf.Max(0, EnemiesRemaining - 1);
                RunKills++;
                var goldBanner = GameSave.RecordEnemyKillForWeapon(
                    GameSessionContext.SelectedClass, enemy.IsBoss);
                if (!string.IsNullOrEmpty(goldBanner))
                    _hud?.ShowBanner(goldBanner, 4.5f);
            }
        }

        public void RetreatToCamp()
        {
            StopAllCoroutines();
            _roundActive = false;
            _stageHoldActive = false;

            var stats = _player != null ? _player.GetComponent<PlayerStats>() : null;
            var goldBefore = 0;
            if (stats != null && !stats.IsDead)
            {
                GameSave.RecordHighestRound(CurrentRound);
                TryRecordWeaponProgress(CurrentRound);
                goldBefore = stats.RunGold;
                stats.BankRunGoldToSave();
            }

            var goldBanked = GameSave.LastRunGoldBanked > 0 ? GameSave.LastRunGoldBanked : goldBefore;
            GameSave.RecordLastRunSummary(goldBanked, CurrentRound, RunKills, died: false);

            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;
            GameFactory.LoadScene(GameScenes.MainMenuMap);
        }

        /// <summary>
        /// Tracks Dungeon / Unlimited depth for weapon material unlocks (per class / weapon type).
        /// </summary>
        void TryRecordWeaponProgress(int round)
        {
            if (round <= 0) return;

            var weaponClass = GameSessionContext.SelectedClass;

            if (MapKind == SurvivalMapKind.Dungeon)
            {
                // Global map depth (doors / achievements) still uses the shared best.
                GameSave.RecordDungeonRound(round);

                var previous = GameSave.GetWeaponDungeonBest(weaponClass);
                if (GameSave.RecordWeaponDungeonRound(weaponClass, round))
                {
                    var banner = WeaponCatalog.TryNotifyDungeonIronUnlock(
                        weaponClass, previous, GameSave.GetWeaponDungeonBest(weaponClass));
                    if (!string.IsNullOrEmpty(banner))
                        _hud?.ShowBanner(banner, 4.5f);
                }

                Achievements.EvaluateWeaponTierAchievements();
                return;
            }

            if (MapKind == SurvivalMapKind.Crypt)
            {
                if (GameSave.RecordCryptRound(round) && round >= StatCaps.CryptMaxRound)
                {
                    _hud?.ShowBanner(
                        GameSave.HasPrestiged
                            ? "Silent Ossuary conquered. Cinderfen is the next road. The Front stays shut."
                            : "Silent Ossuary conquered! The Endless Front unlocked at camp.",
                        4.5f);
                }
                Achievements.EvaluateWeaponTierAchievements();
                return;
            }

            if (MapKind == SurvivalMapKind.Cinderfen)
            {
                GameSave.RecordCinderfenRound(round);
                Achievements.EvaluateWeaponTierAchievements();
                return;
            }

            if (MapKind == SurvivalMapKind.HollowChoir)
            {
                GameSave.RecordHollowChoirRound(round);
                Achievements.EvaluateWeaponTierAchievements();
                return;
            }

            if (MapKind != SurvivalMapKind.Unlimited) return;

            GameSave.RecordUnlimitedRound(round);
            // Bren milestone is also covered by NotifySurvivalRound on round clear.

            var prevUnlimited = GameSave.GetWeaponUnlimitedBest(weaponClass);
            if (GameSave.RecordWeaponUnlimitedRound(weaponClass, round))
            {
                var unlimitedBanner = WeaponCatalog.TryNotifyUnlimitedTierUnlock(
                    weaponClass, prevUnlimited, GameSave.GetWeaponUnlimitedBest(weaponClass));
                if (!string.IsNullOrEmpty(unlimitedBanner))
                    _hud?.ShowBanner(unlimitedBanner, 4.5f);
            }

            Achievements.EvaluateWeaponTierAchievements();
        }
    }
}
