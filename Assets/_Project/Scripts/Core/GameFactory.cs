using System.Collections.Generic;
using ProjectZx.Combat;
using ProjectZx.Enemies;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.Waves;
using ProjectZx.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectZx.Core
{
    public static class GameFactory
    {
        static Material _floorMaterial;

        public static GameObject CreateSprite(string name, Sprite sprite, Vector3 position, float scale = 1f, int sortingOrder = 0)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scale;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = sortingOrder;
            return go;
        }

        /// <summary>Used by <see cref="SurvivalChunkStreamer"/> pooled floor tiles.</summary>
        public static void ApplyFloorMaterialPublic(SpriteRenderer renderer) => ApplyFloorMaterial(renderer);

        static void ApplyFloorMaterial(SpriteRenderer renderer)
        {
            if (renderer == null) return;

            _floorMaterial ??= CreateFloorMaterial();
            if (_floorMaterial != null)
                renderer.sharedMaterial = _floorMaterial;
        }

        static Material CreateFloorMaterial()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            return shader != null ? new Material(shader) : null;
        }

        public static GameObject CreateTiledField(string name, float width, float height, SurvivalMapKind mapKind, float tileSize = 1f)
        {
            var root = new GameObject(name);
            var cols = Mathf.CeilToInt(width / tileSize);
            var rows = Mathf.CeilToInt(height / tileSize);
            var originX = -(cols * tileSize) * 0.5f + tileSize * 0.5f;
            var originY = -(rows * tileSize) * 0.5f + tileSize * 0.5f;
            // Survival: wrap teleport at playable edge, no water — full biome floor including skirt.
            // Camp: water ring on the outer tiles.
            var borderDepth = ArenaBounds.WorldWrapEnabled
                ? 0
                : Mathf.Max(1, ArenaBounds.WaterBorderDepth);
            // Cache once so every border cell uses the same water sprite (no land fallback).
            var waterSprite = borderDepth > 0 ? ArtLibrary.WaterTile : null;
            if (borderDepth > 0 && waterSprite == null)
                Debug.LogError("[GameFactory] Water tile sprite failed to load; borders will be missing.");

            // Playable tile grid (center of the visual field) — used to clone opposite-edge art into the skirt.
            var playableCols = Mathf.Max(1, Mathf.RoundToInt(ArenaBounds.ArenaWidth / tileSize));
            var playableRows = Mathf.Max(1, Mathf.RoundToInt(ArenaBounds.ArenaHeight / tileSize));
            var playableOriginX = -(playableCols * tileSize) * 0.5f + tileSize * 0.5f;
            var playableOriginY = -(playableRows * tileSize) * 0.5f + tileSize * 0.5f;

            for (var row = 0; row < rows; row++)
            for (var col = 0; col < cols; col++)
            {
                var pos = new Vector3(originX + col * tileSize, originY + row * tileSize, 0f);
                var isBorder = borderDepth > 0 && (row < borderDepth || row >= rows - borderDepth
                    || col < borderDepth || col >= cols - borderDepth);
                // Skirt past the wrap edge samples the opposite playable strip so approaching
                // the border already looks like the destination side of the torus.
                var sampleCol = col;
                var sampleRow = row;
                if (ArenaBounds.WorldWrapEnabled && !isBorder)
                {
                    var wrapped = ArenaBounds.WrapToPlayable(new Vector2(pos.x, pos.y));
                    sampleCol = Mathf.Clamp(
                        Mathf.RoundToInt((wrapped.x - playableOriginX) / tileSize),
                        0,
                        playableCols - 1);
                    sampleRow = Mathf.Clamp(
                        Mathf.RoundToInt((wrapped.y - playableOriginY) / tileSize),
                        0,
                        playableRows - 1);
                }

                var tileIndex = sampleCol + sampleRow * 7;
                Sprite sprite;
                if (isBorder)
                    sprite = waterSprite;
                // Dungeon + Crypt share Dungeon_Tile floors; Unlimited uses SandTile.
                else if (mapKind == SurvivalMapKind.Unlimited)
                    sprite = ArtLibrary.GetSandTile(tileIndex);
                else if (mapKind == SurvivalMapKind.Dungeon || mapKind == SurvivalMapKind.Crypt
                    || mapKind == SurvivalMapKind.HollowChoir)
                    sprite = ArtLibrary.GetDungeonTile(tileIndex);
                else if (mapKind == SurvivalMapKind.Cinderfen)
                    sprite = ArtLibrary.GetOutsideTile(tileIndex);
                else if (mapKind == SurvivalMapKind.Inside)
                    sprite = ArtLibrary.GetInsideTile(tileIndex);
                else
                    sprite = ArtLibrary.GetOutsideTile(tileIndex);

                if (sprite == null) continue;

                var tileScale = ArtLibrary.GetTileScale(sprite, tileSize);
                var sortOrder = isBorder ? ArenaBounds.WaterSortOrder : ArenaBounds.FloorSortOrder;
                var tile = CreateSprite(
                    isBorder ? $"Water_{col}_{row}" : $"Tile_{col}_{row}",
                    sprite,
                    pos,
                    tileScale,
                    sortOrder);
                var tileRenderer = tile.GetComponent<SpriteRenderer>();
                // URP 2D needs an explicit sprite material; without it water can vanish on device.
                ApplyFloorMaterial(tileRenderer);
                if (tileRenderer != null)
                    tileRenderer.color = isBorder ? Color.white : FloorTint(mapKind);
                if (isBorder)
                {
                    tile.AddComponent<WaterTile>();
                    var waterCol = tile.AddComponent<BoxCollider2D>();
                    // Local size so world collider matches one tile after scale is applied.
                    // Inset + edgeRadius rounds corners so players slide instead of snagging.
                    var scale = Mathf.Max(0.001f, tile.transform.localScale.x);
                    const float worldInset = 0.14f;
                    const float worldEdgeRadius = 0.1f;
                    var localEdge = worldEdgeRadius / scale;
                    var localInner = Mathf.Max(0.05f, (tileSize - worldInset * 2f - worldEdgeRadius * 2f) / scale);
                    waterCol.size = Vector2.one * localInner;
                    waterCol.edgeRadius = localEdge;
                    waterCol.isTrigger = false;
                }
                tile.transform.SetParent(root.transform, true);
            }

            return root;
        }

        public static GameObject CreatePropObstacle(string name, Sprite sprite, Vector3 position, float scale, float colliderRadius = 0.34f)
        {
            var go = CreateSprite(name, sprite, position, scale, 0);
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = colliderRadius;
            go.AddComponent<ArenaObstacle>();
            go.AddComponent<YSortRenderer>();
            return go;
        }

        public static GameObject CreateStoneObstacle(Vector3 position, float scale, Sprite sprite = null)
        {
            var go = CreateSprite("Stone", sprite ?? ArtLibrary.GetRandomRockSprite(), position, scale, 0);
            go.AddComponent<ArenaObstacle>();
            go.AddComponent<StoneObstacle>();
            return go;
        }

        public static GameObject CreateTreeObstacle(Vector3 position, float scale, Sprite sprite = null)
        {
            var go = CreateSprite("Tree", sprite ?? ArtLibrary.GetRandomTreeSprite(), position, scale, 0);
            go.AddComponent<ArenaObstacle>();
            go.AddComponent<TreeObstacle>();
            return go;
        }

        public static GameObject CreateCampfireObstacle(Vector3 position, float scale = 0.55f)
        {
            var go = CreateSprite("Campfire", ArtLibrary.Campfire, position, scale, 0);
            go.AddComponent<YSortRenderer>();
            var glow = new GameObject("CampfireGlow");
            glow.transform.SetParent(go.transform, false);
            glow.transform.localPosition = Vector3.zero;
            var glowRenderer = glow.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = ArtLibrary.Campfire;
            glowRenderer.color = new Color(1f, 0.55f, 0.15f, 0.35f);
            glow.AddComponent<YSortRenderer>().Configure(1);
            glow.transform.localScale = Vector3.one * 1.6f;

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;
            go.AddComponent<ArenaObstacle>();
            return go;
        }

        public static GameObject ScatterArenaObstacles(float arenaWidth, float arenaHeight, int stoneCount, int treeCount, int campfireCount)
        {
            BeginScatterPass();
            var root = new GameObject("ArenaObstacles");
            var rng = new System.Random(90210);

            // Extra footprint padding so large tree crowns cannot cover reserved NPC pads.
            for (var i = 0; i < stoneCount; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 2.6f, 6f, 1.7f,
                    pos => CreateStoneObstacle(new Vector3(pos.x, pos.y, 0f), 1f), footprintPadding: 1.1f);

            for (var i = 0; i < treeCount; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 3.2f, 5f, 1.7f,
                    pos => CreateTreeObstacle(new Vector3(pos.x, pos.y, 0f), 1f), footprintPadding: 1.8f);

            for (var i = 0; i < campfireCount; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 4f, 8f, 1f,
                    pos => CreateCampfireObstacle(new Vector3(pos.x, pos.y, 0f), 0.55f), footprintPadding: 0.8f);

            PruneObstaclesInClearings(root.transform);
            return root;
        }

        public static GameObject ScatterInsideObstacles(float arenaWidth, float arenaHeight)
        {
            BeginScatterPass();
            ReserveClearing(Vector2.zero, 4f);
            var root = new GameObject("InsideObstacles");
            var rng = new System.Random(90211);
            var insideBag = new SpriteVariantBag(ArtLibrary.InsidePropVariants, rng);
            var computerBag = new SpriteVariantBag(ArtLibrary.ComputerVariants, rng);
            var warheadBag = new SpriteVariantBag(ArtLibrary.WarheadVariants, rng);

            for (var i = 0; i < 12; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 2.6f, 5f, 1.8f,
                    pos => CreatePropObstacle("InsideProp", insideBag.Pick(), new Vector3(pos.x, pos.y, 0f), 1f, 0.32f));

            for (var i = 0; i < 8; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 2.8f, 5f, 1.6f,
                    pos => CreatePropObstacle("Computer", computerBag.Pick(), new Vector3(pos.x, pos.y, 0f), 1f, 0.36f));

            for (var i = 0; i < 6; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 3f, 6f, 1.7f,
                    pos => CreatePropObstacle("Warhead", warheadBag.Pick(), new Vector3(pos.x, pos.y, 0f), 1f, 0.3f));

            return root;
        }

        /// <summary>
        /// Dungeon + Crypt obstacles — same CryptSheet props for both maps.
        /// </summary>
        public static GameObject ScatterCryptObstacles(float arenaWidth, float arenaHeight)
        {
            BeginScatterPass();
            ReserveClearing(Vector2.zero, 4f);
            var root = new GameObject("CryptObstacles");
            var rng = new System.Random(90212);
            var cryptBag = new SpriteVariantBag(ArtLibrary.CryptVariants, rng);

            for (var i = 0; i < 22; i++)
                TryPlaceObstacle(root.transform, rng, arenaWidth, arenaHeight, 2.5f, 5f, 1.8f,
                    pos => CreatePropObstacle("CryptProp", cryptBag.Pick(), new Vector3(pos.x, pos.y, 0f), 1f, 0.34f));

            return root;
        }

        static readonly List<Vector2> ScatterPlaced = new();
        static readonly List<Vector2> ScatterClearingCenters = new();
        static readonly List<float> ScatterClearingRadii = new();

        /// <summary>Start a scatter pass. Call <see cref="ReserveClearing"/> first for NPC/spawn zones.</summary>
        public static void BeginScatterPass()
        {
            ScatterPlaced.Clear();
            // Keep reserved clearings until the next explicit reset of reservations.
        }

        public static void ClearScatterReservations()
        {
            ScatterClearingCenters.Clear();
            ScatterClearingRadii.Clear();
            ScatterPlaced.Clear();
        }

        /// <summary>Keep trees/rocks away from NPCs, campfire, and player spawns.</summary>
        public static void ReserveClearing(Vector2 center, float radius)
        {
            ScatterClearingCenters.Add(center);
            ScatterClearingRadii.Add(Mathf.Max(0.5f, radius));
        }

        static bool IsInsideReservedClearing(Vector2 pos, float footprintPadding = 0f)
        {
            for (var i = 0; i < ScatterClearingCenters.Count; i++)
            {
                var limit = ScatterClearingRadii[i] + footprintPadding;
                if (Vector2.Distance(pos, ScatterClearingCenters[i]) < limit)
                    return true;
            }

            return false;
        }

        /// <summary>Destroy any obstacle that still overlaps a reserved NPC/spawn clearing.</summary>
        public static void PruneObstaclesInClearings(Transform root = null)
        {
            if (ScatterClearingCenters.Count == 0) return;

            var obstacles = Object.FindObjectsByType<ArenaObstacle>();
            for (var i = 0; i < obstacles.Length; i++)
            {
                var obstacle = obstacles[i];
                if (obstacle == null) continue;
                if (root != null && !obstacle.transform.IsChildOf(root) && obstacle.transform != root)
                    continue;

                var pos = (Vector2)obstacle.transform.position;
                // Trees are tall/wide after scale — use generous prune radius.
                var isTree = obstacle.GetComponent<TreeObstacle>() != null;
                var pad = isTree ? 2.0f : 1.2f;
                if (!IsInsideReservedClearing(pos, pad)) continue;
                Object.Destroy(obstacle.gameObject);
            }
        }

        static void TryPlaceObstacle(
            Transform parent,
            System.Random rng,
            float arenaWidth,
            float arenaHeight,
            float minSpacing,
            float minCenterDist,
            float scaleMultiplier,
            System.Func<Vector2, GameObject> create,
            float footprintPadding = 0f)
        {
            var margin = 2.5f;
            var halfW = arenaWidth * 0.5f - margin;
            var halfH = arenaHeight * 0.5f - margin;

            for (var attempt = 0; attempt < 64; attempt++)
            {
                var pos = new Vector2(
                    ((float)rng.NextDouble() * 2f - 1f) * halfW,
                    ((float)rng.NextDouble() * 2f - 1f) * halfH);

                if (pos.magnitude < minCenterDist) continue;
                if (IsInsideReservedClearing(pos, footprintPadding)) continue;

                var tooClose = false;
                foreach (var other in ScatterPlaced)
                {
                    if (Vector2.Distance(other, pos) >= minSpacing) continue;
                    tooClose = true;
                    break;
                }

                if (tooClose) continue;

                ScatterPlaced.Add(pos);
                var scale = (0.38f + (float)rng.NextDouble() * 0.42f) * scaleMultiplier;
                var obstacle = create(pos);
                obstacle.transform.localScale = Vector3.one * scale;
                obstacle.transform.SetParent(parent, true);
                return;
            }
        }

        sealed class SpriteVariantBag
        {
            readonly Sprite[] _sprites;
            readonly System.Random _rng;
            readonly List<int> _remaining = new();

            public SpriteVariantBag(Sprite[] sprites, System.Random rng)
            {
                _sprites = sprites;
                _rng = rng;
                Refill();
            }

            public Sprite Pick()
            {
                if (_remaining.Count == 0) Refill();
                var index = _rng.Next(_remaining.Count);
                var spriteIndex = _remaining[index];
                _remaining.RemoveAt(index);
                return _sprites[spriteIndex];
            }

            void Refill()
            {
                _remaining.Clear();
                if (_sprites == null) return;

                for (var i = 0; i < _sprites.Length; i++)
                {
                    if (_sprites[i] != null) _remaining.Add(i);
                }
            }
        }

        public static GameObject CreateArenaDoor(Vector3 position)
        {
            var go = CreateSprite("ArenaDoor", ArtLibrary.Door, position, 0.9f, 8);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.1f, 1.8f);
            col.isTrigger = true;
            return go;
        }

        public static GameObject CreateArenaGateway(Vector3 position)
        {
            var go = CreateSprite("ArenaGateway", ArtLibrary.Gateway, position, 1.15f, 10);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 2.1f);
            col.isTrigger = true;
            return go;
        }

        public static GameObject CreateArenaVictoryGate(Vector3 position)
        {
            var go = CreateSprite("ArenaVictoryGate", ArtLibrary.Gateway, position, 1.2f, 10);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 2.1f);
            col.isTrigger = true;
            // Slight gold tint so it reads as a return portal.
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = new Color(1f, 0.92f, 0.55f, 1f);
            return go;
        }

        public static GameObject CreateArenaCryptPortal(Vector3 position)
        {
            var go = CreateSprite("ArenaCryptPortal", ArtLibrary.Gateway, position, 1.18f, 10);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 2.1f);
            col.isTrigger = true;
            // Cool violet so it reads as the Crypt descent portal.
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = new Color(0.72f, 0.55f, 1f, 1f);
            return go;
        }

        public static GameObject CreateArenaCinderfenPortal(Vector3 position)
        {
            var go = CreateSprite("ArenaCinderfenPortal", ArtLibrary.Gateway, position, 1.18f, 10);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 2.1f);
            col.isTrigger = true;
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = new Color(1f, 0.45f, 0.22f, 1f);
            return go;
        }

        public static GameObject CreateArenaChoirGate(Vector3 position)
        {
            var go = CreateSprite("ArenaChoirGate", ArtLibrary.Gateway, position, 1.2f, 10);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 2.1f);
            col.isTrigger = true;
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = new Color(0.72f, 0.62f, 1f, 1f);
            return go;
        }

        static Color FloorTint(SurvivalMapKind mapKind) => mapKind switch
        {
            SurvivalMapKind.Cinderfen => new Color(0.72f, 0.48f, 0.32f, 1f),
            SurvivalMapKind.HollowChoir => new Color(0.62f, 0.55f, 0.82f, 1f),
            _ => Color.white
        };

        /// <summary>
        /// Unlimited mid-run biome transition: restyle streamed props (no underfoot nuke).
        /// </summary>
        public static void RebuildSurvivalEnvironment(SurvivalMapKind visualBiome)
        {
            if (SurvivalChunkStreamer.Instance != null)
            {
                SurvivalChunkStreamer.Instance.SetPropBiome(visualBiome);
            }

            var isInside = visualBiome == SurvivalMapKind.Inside;
            var isDungeon = visualBiome == SurvivalMapKind.Dungeon;
            var isCrypt = visualBiome == SurvivalMapKind.Crypt;
            var cam = Camera.main;
            if (cam != null)
            {
                if (GameSessionContext.SurvivalMap == SurvivalMapKind.Unlimited)
                    cam.backgroundColor = new Color(0.55f, 0.45f, 0.28f);
                else
                    cam.backgroundColor = isDungeon || isCrypt
                        ? new Color(0.08f, 0.07f, 0.1f)
                        : isInside
                            ? new Color(0.2f, 0.16f, 0.12f)
                            : new Color(0.16f, 0.32f, 0.14f);
            }
        }

        static void DestroyNamed(string name)
        {
            var go = GameObject.Find(name);
            if (go != null)
                Object.Destroy(go);
        }

        /// <summary>
        /// Outdoor camp / hub ground with the same water ring as survival arenas.
        /// </summary>
        public static GameObject CreateGrassField(string name, float width, float height, float tileSize = 1f)
        {
            return CreateTiledField(name, width, height, SurvivalMapKind.Outside, tileSize);
        }

        public static GameObject CreateCampfire(Vector3 position)
        {
            return CreateCampfireObstacle(position, 0.45f);
        }

        public static GameObject CreatePlayer(
            Vector3 position,
            bool survivalMode,
            PlayerClass playerClass = PlayerClass.Batter,
            PlayableHero hero = PlayableHero.RollZy,
            float scale = 0.42f * 1.3f)
        {
            var sanitizedHero = GameSave.SanitizeHero(hero);
            var go = CreateSprite("Player", ArtLibrary.GetHeroIdleSprite(sanitizedHero), position, scale, 0);
            go.tag = "Player";
            go.AddComponent<YSortRenderer>().Configure(2);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.useFullKinematicContacts = true;

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            // Survival still needs NPC taps (RowZi unlock at the R20 door).
            go.AddComponent<TapMovement>().Configure(true, sanitizedHero);
            go.AddComponent<HitFlash>();
            var stats = go.AddComponent<PlayerStats>();
            stats.ConfigureForRun(survivalMode);

            if (survivalMode)
                AttachCombatForClass(go, playerClass);

            // Custom HeroEditor body replaces RollZy sheet art.
            if (sanitizedHero == PlayableHero.RollZy)
            {
                ProjectZx.HeroEditor.HeroEditorCharacterView.Attach(
                    go,
                    GameSave.SanitizeClass(playerClass),
                    applyLoadout: true,
                    ProjectZx.HeroEditor.HeroAppearanceSource.PlayerSave);
            }

            return go;
        }

        /// <summary>
        /// Inactive hero companion for survival — follows the player, uses the leader's class/loadout,
        /// deals 20% damage, and collects loot for the leader.
        /// </summary>
        public static GameObject CreateCompanion(
            Transform leader,
            PlayerStats leaderStats,
            PlayableHero hero,
            PlayerClass playerClass,
            // ~25% smaller than the previous companion scale so the standby hero reads as support.
            float scale = 0.42f * 1.3f * 0.92f * 0.75f)
        {
            if (leader == null || leaderStats == null) return null;

            // Keep RowZi identity — do not SanitizeHero (that forces RollZy for the player slot).
            var companionHero = hero == PlayableHero.RowZi ? PlayableHero.RowZi : PlayableHero.RollZy;
            var spawn = leader.position + Vector3.left * 1.5f;
            var go = CreateSprite(
                $"Companion_{GameSave.GetHeroDisplayName(companionHero)}",
                ArtLibrary.GetHeroIdleSprite(companionHero),
                spawn,
                scale,
                0);
            // No Player tag — enemies only chase the main hero.
            go.AddComponent<YSortRenderer>().Configure(2);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.useFullKinematicContacts = false;

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.4f;
            col.isTrigger = true;

            go.AddComponent<HitFlash>();
            var stats = go.AddComponent<PlayerStats>();
            stats.ConfigureAsCompanion(leaderStats);

            AttachCombatForClass(go, playerClass);

            // RowZi uses a fixed HeroEditor alt look (not pink sheets, not the player's face).
            ProjectZx.HeroEditor.HeroEditorCharacterView.Attach(
                go,
                GameSave.SanitizeClass(playerClass),
                applyLoadout: true,
                companionHero == PlayableHero.RowZi
                    ? ProjectZx.HeroEditor.HeroAppearanceSource.RowZiAlt
                    : ProjectZx.HeroEditor.HeroAppearanceSource.PlayerSave);

            var follower = go.AddComponent<CompanionFollower>();
            follower.Bind(leader, leaderStats, companionHero);
            return go;
        }

        static void AttachCombatForClass(GameObject go, PlayerClass playerClass)
        {
            var selected = GameSave.SanitizeClass(playerClass);
            switch (selected)
            {
                case PlayerClass.Spearman:
                    go.AddComponent<SpearmanCombat>();
                    break;
                case PlayerClass.Bowman:
                    go.AddComponent<BowmanCombat>();
                    break;
                case PlayerClass.Magician:
                    go.AddComponent<MagicianCombat>();
                    break;
                case PlayerClass.Samurai:
                    go.AddComponent<SamuraiCombat>();
                    break;
                case PlayerClass.Paladin:
                    var paladin = go.AddComponent<PlayerCombat>();
                    paladin.Configure(PlayerClass.Paladin);
                    break;
                case PlayerClass.Elementalist:
                    break;
                case PlayerClass.Necromancer:
                    go.AddComponent<NecromancerCombat>();
                    break;
                default:
                    go.AddComponent<PlayerCombat>();
                    break;
            }
        }

        public static GameObject CreateEnemy(
            Vector3 position,
            int round,
            bool isBoss,
            bool isRoundTwentyBoss = false,
            EnemyZombieKind zombieKind = EnemyZombieKind.Outside,
            bool isRoundThirtyBoss = false,
            bool isRoundFortyBoss = false,
            bool isRanged = false,
            bool isRoundFiftyBoss = false,
            bool isElite = false,
            EnemyMovementMode? forcedMovementMode = null,
            Transform player = null,
            EnemySpecialRole specialRole = EnemySpecialRole.None,
            bool isRoundSixtyBoss = false,
            bool isRoundSeventyBoss = false)
        {
            // Resolve anim pack once — GetEnemyAnimSet rolls randomly; loading again in
            // EnemyActor.ApplySprites caused a second pack pick + hitch on every spawn.
            var animSet = ResolveEnemyAnimSet(
                round,
                isBoss,
                isRoundTwentyBoss,
                zombieKind,
                isRoundThirtyBoss,
                isRoundFortyBoss,
                isRanged,
                isRoundFiftyBoss,
                forcedMovementMode);
            var sprite = animSet.Idle;
            if (sprite == null)
                ArtLibrary.GetZombieSprites(zombieKind, out sprite, out _);
            if (sprite == null)
                sprite = isBoss ? ArtLibrary.Boss : ArtLibrary.Zombie;

            var isStageBoss = isRoundTwentyBoss || isRoundThirtyBoss || isRoundFortyBoss || isRoundFiftyBoss;
            // Sanctum 96–128px sprites: previous footprint ×4 so demons read at combat scale.
            var scale = (isBoss ? 0.55f : 0.32f * 2.5f) * 1.5f * 4f;
            if (isBoss) scale *= 1.5f;
            // Stage bosses share the same large combat footprint.
            if (isStageBoss) scale *= 2.5f;
            // Minotaur sheet is denser; pull scale back slightly so it fits the arena.
            if (isRoundFiftyBoss)
                scale *= 0.72f;
            // Decade bosses need a boost after the 4× pass; R10 was still oversized in play.
            if (isBoss && round == 10)
                scale *= 1.3f;
            else if (isBoss && round == 20 && !isRoundFiftyBoss)
                scale *= 1.7f;
            // Outside survival R20 stage boss was still ~2× too large in TestFlight.
            if (isRoundTwentyBoss)
                scale *= 0.5f;
            // Post-R20 elites read larger than trash packs.
            if (isElite && !isBoss)
                scale *= 1.3f;
            // Chapter maps: trash and bosses grow a little. The hold boss grows again.
            // These flags are not stage bosses, so they do not take the 2.5× footprint.
            var chapterMap = GameSessionContext.SurvivalMap;
            if (chapterMap == SurvivalMapKind.Cinderfen)
            {
                scale *= isBoss ? 1.12f : 1.08f;
                if (isRoundSixtyBoss)
                    scale *= 2.2f;
            }
            else if (chapterMap == SurvivalMapKind.HollowChoir)
            {
                scale *= isBoss ? 1.22f : 1.18f;
                if (isRoundSeventyBoss)
                    scale *= 2.2f;
            }
            var go = CreateSprite(
                isBoss ? "Boss" : isElite ? "EliteDemon" : isRanged ? "RangedDemon" : "Demon",
                sprite,
                position,
                scale,
                0);
            go.tag = "Enemy";
            go.AddComponent<YSortRenderer>();

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            // No solid enemy-enemy contacts — swarms must stack so every zombie can reach the player.
            rb.useFullKinematicContacts = false;

            // Visual scale is large; keep WORLD hitboxes body-sized (local radius = world / scale).
            var worldHitRadius = isStageBoss ? 1.35f : isBoss ? 0.95f : isElite ? 0.65f : 0.55f;
            if (isBoss && round == 10)
                worldHitRadius *= 1.15f;
            else if (isBoss && round == 20 && !isRoundFiftyBoss)
                worldHitRadius *= 1.35f;
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = worldHitRadius / Mathf.Max(0.001f, scale);
            col.offset = new Vector2(0f, 0.05f);
            col.isTrigger = true;

            go.AddComponent<HitFlash>();
            var enemy = go.AddComponent<EnemyActor>();
            enemy.Initialize(
                round,
                isBoss,
                isRoundTwentyBoss,
                zombieKind,
                isRoundThirtyBoss,
                isRoundFortyBoss,
                isRanged,
                isRoundFiftyBoss,
                isElite,
                forcedMovementMode,
                animSet,
                player,
                specialRole,
                isRoundSixtyBoss,
                isRoundSeventyBoss);
            return go;
        }

        /// <summary>
        /// Stair body. Does not call CreateEnemy or Initialize, so stage scale and the round curve stay off.
        /// </summary>
        public static GameObject CreateStackedEnemy(
            Vector3 position,
            StackedFrontStatRow stats,
            int lootAliasRound,
            bool isBoss,
            StackedBossId bossId = StackedBossId.None,
            bool elite = false)
        {
            if (isBoss) elite = false;
            var isRanged = !isBoss && !elite && Random.value < 0.125f;
            var animSet = ResolveStackedAnimSet(isBoss, bossId, isRanged);
            var sprite = animSet.Idle;
            if (sprite == null)
                sprite = isBoss ? ArtLibrary.Boss : ArtLibrary.Zombie;

            var scale = isBoss
                ? 0.55f * 1.5f * 4f * 1.5f
                : 0.32f * 2.5f * 1.5f * 4f * (elite ? 1.3f : 1f);
            var go = CreateSprite(
                isBoss ? "Boss" : isRanged ? "RangedDemon" : "Demon",
                sprite,
                position,
                scale,
                0);
            go.tag = "Enemy";
            go.AddComponent<YSortRenderer>();

            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.useFullKinematicContacts = false;

            var worldHitRadius = isBoss ? 0.95f : elite ? 0.7f : 0.55f;
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = worldHitRadius / Mathf.Max(0.001f, scale);
            col.offset = new Vector2(0f, 0.05f);
            col.isTrigger = true;

            go.AddComponent<HitFlash>();
            var enemy = go.AddComponent<EnemyActor>();
            enemy.InitializeStackedFront(stats, lootAliasRound, isBoss, bossId, isRanged, animSet, elite);
            return go;
        }

        static MonsterAnimSet ResolveStackedAnimSet(bool isBoss, StackedBossId bossId, bool isRanged)
        {
            if (isBoss && TryRogueBoss(bossId, out var rogueId))
                return ArtLibrary.GetRogueBossAnimSet(rogueId);
            if (isRanged)
                return ArtLibrary.GetRangedEnemyAnimSet();
            return ArtLibrary.GetEnemyAnimSet(EnemyZombieKind.Inside, forbidFlying: true);
        }

        static bool TryRogueBoss(StackedBossId bossId, out BossArtCatalog.RogueBossId rogueId)
        {
            switch (bossId)
            {
                case StackedBossId.KilnWarden:
                    rogueId = BossArtCatalog.RogueBossId.AncientBear;
                    return true;
                case StackedBossId.AshMaul:
                    rogueId = BossArtCatalog.RogueBossId.Molarbeast;
                    return true;
                case StackedBossId.AshHerald:
                    rogueId = BossArtCatalog.RogueBossId.Osiris;
                    return true;
                case StackedBossId.CinderMaul:
                    rogueId = BossArtCatalog.RogueBossId.TitanGuard;
                    return true;
                case StackedBossId.ChoirOfCinders:
                    rogueId = BossArtCatalog.RogueBossId.PumpkinJack;
                    return true;
                case StackedBossId.IronOssuary:
                    rogueId = BossArtCatalog.RogueBossId.Werewolf;
                    return true;
                case StackedBossId.GraveBell:
                    rogueId = BossArtCatalog.RogueBossId.Abysslime;
                    return true;
                case StackedBossId.AshRevenant:
                    rogueId = BossArtCatalog.RogueBossId.ChompBug;
                    return true;
                case StackedBossId.CinderWyrm:
                    rogueId = BossArtCatalog.RogueBossId.ToxicVermin;
                    return true;
                case StackedBossId.CrownWarden:
                    rogueId = BossArtCatalog.RogueBossId.PumpkinJack;
                    return true;
                case StackedBossId.LastEmber:
                    rogueId = BossArtCatalog.RogueBossId.Abysslime;
                    return true;
                default:
                    rogueId = default;
                    return false;
            }
        }

        /// <summary>
        /// Single anim-pack resolve for preview sprite + EnemyActor (avoids double random load).
        /// </summary>
        static MonsterAnimSet ResolveEnemyAnimSet(
            int round,
            bool isBoss,
            bool isRoundTwentyBoss,
            EnemyZombieKind zombieKind,
            bool isRoundThirtyBoss,
            bool isRoundFortyBoss,
            bool isRanged,
            bool isRoundFiftyBoss,
            EnemyMovementMode? forcedMovementMode)
        {
            if (isRoundFiftyBoss)
                return ArtLibrary.GetMinotaurBossAnimSet();
            if (isRoundFortyBoss)
                return ArtLibrary.GetLordBossAnimSet(highPhase: true, seed: round * 17 + 40);
            if (isBoss
                && BossArtCatalog.TryGetDecadeBossSet(
                    GameSessionContext.SurvivalMap,
                    round,
                    isRoundTwentyBoss,
                    isRoundThirtyBoss,
                    isRoundFortyBoss,
                    isRoundFiftyBoss,
                    out var rogueSet))
                return rogueSet;
            if (isBoss)
                return ArtLibrary.GetGolemBossAnimSet(seed: round * 31 + 7);
            if (forcedMovementMode == EnemyMovementMode.Fly)
                return ArtLibrary.GetFlyingEnemyAnimSet();
            if (isRanged || forcedMovementMode == EnemyMovementMode.Kite)
                return ArtLibrary.GetRangedEnemyAnimSet();

            var forbidFlying = forcedMovementMode is EnemyMovementMode.Chase or EnemyMovementMode.Sprint
                or EnemyMovementMode.Charge or EnemyMovementMode.Orbit or EnemyMovementMode.Strafe;
            return ArtLibrary.GetEnemyAnimSet(zombieKind, forbidFlying: forbidFlying);
        }

        public static GameObject CreateNpc(string name, Sprite sprite, Vector3 position, System.Action onInteract, float scale = 0.38f)
        {
            var go = CreateSprite(name, sprite, position, scale, 6);
            go.AddComponent<YSortRenderer>().Configure(3);
            var proximity = go.AddComponent<CircleCollider2D>();
            proximity.isTrigger = true;
            proximity.radius = 2.8f;
            go.AddComponent<NpcInteractable>().Initialize(onInteract);
            return go;
        }

        /// <summary>Camp NPC with multi-frame idle animation (Fantasy Medieval Character Pack).</summary>
        public static GameObject CreateAnimatedNpc(
            string name,
            Sprite[] frames,
            Vector3 position,
            System.Action onInteract,
            float scale = 0.38f,
            float fps = 4f)
        {
            var first = frames != null && frames.Length > 0 ? frames[0] : null;
            var go = CreateSprite(name, first, position, scale, 6);
            go.AddComponent<YSortRenderer>().Configure(3);
            var proximity = go.AddComponent<CircleCollider2D>();
            proximity.isTrigger = true;
            proximity.radius = 2.8f;
            if (onInteract != null)
                go.AddComponent<NpcInteractable>().Initialize(onInteract);
            if (frames != null && frames.Length > 1)
                go.AddComponent<SpriteFrameAnimator>().Initialize(frames, fps);
            return go;
        }

        public static GameObject CreateHeroCampNpc(
            Vector3 position,
            PlayableHero hero,
            float scale = 0.38f,
            bool interactive = false)
        {
            var go = CreateSprite($"{GameSave.GetHeroDisplayName(hero)}CampNpc", ArtLibrary.GetHeroIdleSprite(hero), position, scale, 9);
            if (hero == PlayableHero.RowZi)
            {
                // Camp décor: same fixed HeroEditor alt as the survival companion (no pink robot).
                ProjectZx.HeroEditor.HeroEditorCharacterView.Attach(
                    go,
                    GameSave.SanitizeClass(GameSave.SelectedClass),
                    applyLoadout: true,
                    ProjectZx.HeroEditor.HeroAppearanceSource.RowZiAlt);
            }

            if (!interactive) return go;

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.55f;
            col.isTrigger = true;
            go.AddComponent<NpcInteractable>();
            go.AddComponent<HeroCampNpc>().Initialize(hero);
            return go;
        }

        public static GameObject CreateRowZiUnlockNpc(Vector3 position)
        {
            var go = CreateSprite("RowZiUnlockNpc", ArtLibrary.GetHeroIdleSprite(PlayableHero.RowZi), position, 0.55f, 12);
            ProjectZx.HeroEditor.HeroEditorCharacterView.Attach(
                go,
                GameSave.SanitizeClass(GameSave.SelectedClass),
                applyLoadout: true,
                ProjectZx.HeroEditor.HeroAppearanceSource.RowZiAlt);
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.85f;
            col.isTrigger = true;
            go.AddComponent<YSortRenderer>().Configure(4);
            go.AddComponent<NpcInteractable>().Initialize(() =>
            {
                if (GameSave.RowZiUnlocked)
                {
                    GameHud.Instance?.ShowBanner("RowZi already joins your runs!", 2.5f);
                    return;
                }

                GameSave.RowZiUnlocked = true;
                Achievements.UnlockTogetherAgain();
                // Companion appears after return to camp; she mirrors your class/loadout, not your face.
                GameHud.Instance?.ShowBanner("RowZi unlocked! She joins runs with your loadout.", 3.5f);
            });
            return go;
        }

        public static GameObject CreatePickup(Vector3 position, PickupType type, int amount)
        {
            var name = type switch
            {
                PickupType.Xp => "XpPickup",
                PickupType.HpPotion => "HpPotionPickup",
                PickupType.MapLoot => "MapLootPickup",
                PickupType.Equipment => "EquipmentPickup",
                PickupType.EpicCrystal => "EpicCrystalPickup",
                PickupType.TwinLightningPendant => "TwinLightningPendantPickup",
                PickupType.KnightsGreatsword => "KnightsGreatswordPickup",
                _ => "GoldPickup"
            };

            var go = new GameObject(name);
            go.transform.position = position;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = type == PickupType.Xp ? 0.55f
                : type == PickupType.MapLoot ? 0.75f
                : type == PickupType.Equipment ? 0.8f
                : type == PickupType.EpicCrystal ? 0.85f
                : type == PickupType.TwinLightningPendant ? 0.8f
                : type == PickupType.KnightsGreatsword ? 0.95f
                : 0.85f;
            go.AddComponent<LootPickup>().Initialize(type, amount);
            return go;
        }

        public static GameObject CreateEquipmentPickup(Vector3 position, EquipmentId equipmentId)
        {
            var go = CreatePickup(position, PickupType.Equipment, (int)equipmentId);
            return go;
        }

        public static void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}