using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.Waves;
using ProjectZx.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectZx.Core
{
    public static class GameBootstrap
    {
        static bool _registered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterSceneHook()
        {
            if (_registered) return;
            _registered = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == GameScenes.MainMenuMap)
            {
                // Dev play redirects into the arena. The logo callback is DontDestroyOnLoad and would build camp there.
                if (!StackedFrontDevEntry.SuppressCampBuild)
                    BuildMainMenu();
            }
            else if (scene.name == GameScenes.SurvivalArena)
                BuildSurvival(GameSessionContext.SurvivalMap);
        }

        static void EnsureAudioManager()
        {
            if (AudioManager.Instance != null) return;
            new GameObject("AudioManager").AddComponent<AudioManager>();
        }

        static void BuildMainMenu()
        {
            // SoloDreams logo once per cold start (MyClicker BootLoader timing), then camp/create.
            SoloDreamsIntro.PlayOnceThen(BuildMainMenuAfterIntro);
        }

        static void BuildMainMenuAfterIntro()
        {
            EnsureAudioManager();
            GameSave.EnsureCharacterAppearanceMigrated();
            // Player is always RollZy; RowZi is companion-only.
            GameSave.SelectedHero = PlayableHero.RollZy;
            ArenaBounds.SetWorldWrap(false);
            ArenaBounds.SetStreaming(false);

            // First launch: customize before any camp world / characters spawn.
            if (!GameSave.CharacterCreated)
            {
                // Match HubUi menu backdrop tone.
                SetupCamera(new Color(0.08f, 0.1f, 0.14f));
                CharacterCreatorUi.Show(BuildCampWorld);
                return;
            }

            BuildCampWorld();
        }

        static void BuildCampWorld()
        {
            GameSave.EnforcePrestigedFrontLock();
            GameSave.ResetTimeScale();
            AllowScreenSleep();
            GameSave.TryGrantStageOneHeroTalent();
            GameSave.TryGrantStageTwoHeroTalent();
            GameSave.TryGrantStageThreeHeroTalent();
            GameSave.TryGrantStageFourHeroTalent();
            EnsureAudioManager();
            AudioManager.Instance?.PlayCampBgm();
            ArenaBounds.SetWorldWrap(false);
            ArenaBounds.SetStreaming(false);
            ArenaBounds.ClearWorldRoots();
            // Deep water clear color so the ring reads clearly past the tile edge.
            SetupCamera(new Color(0.1f, 0.2f, 0.48f));
            GameFactory.CreateGrassField("CampGrass", ArenaBounds.CampWidth, ArenaBounds.CampHeight, 1f);

            // Keep trees/rocks off campfire, map NPCs, and hero stand points (generous radii).
            GameFactory.ClearScatterReservations();
            GameFactory.ReserveClearing(Vector2.zero, 4.5f);                 // campfire (map travel)
            GameFactory.ReserveClearing(new Vector2(-2.1f, 1.1f), 3.6f);     // wizard shop
            GameFactory.ReserveClearing(new Vector2(2.1f, 1.1f), 3.6f);      // knight map
            GameFactory.ReserveClearing(new Vector2(4.2f, 1.6f), 3.6f);      // grand wizard
            GameFactory.ReserveClearing(new Vector2(7.4f, -0.6f), 3.0f);     // grey wizard (decorative)
            GameFactory.ReserveClearing(new Vector2(7.0f, 6.6f), 3.6f);      // quest knight (north trees)
            GameFactory.ReserveClearing(new Vector2(0f, 2.8f), 3.6f);        // achievement board
            // Chest sits far left of the wizard so it never overlaps the shop NPC.
            GameFactory.ReserveClearing(new Vector2(-6.4f, -0.6f), 2.4f);    // treasure chest
            GameFactory.ReserveClearing(new Vector2(0f, -4.2f), 3.2f);       // player spawn
            GameFactory.ReserveClearing(new Vector2(2.6f, -3.4f), 3.0f);     // talent sage
            GameFactory.ReserveClearing(new Vector2(-2.6f, -3.4f), 2.8f);    // alternate hero slot
            // Extra pads between campfire and side NPCs (trees often wedged here).
            GameFactory.ReserveClearing(new Vector2(-1.2f, 0.6f), 2.4f);
            GameFactory.ReserveClearing(new Vector2(1.2f, 0.6f), 2.4f);
            GameFactory.ReserveClearing(new Vector2(0f, 1.4f), 2.8f);
            GameFactory.ReserveClearing(new Vector2(-3.15f, 0.72f), 1.8f);
            GameFactory.ReserveClearing(new Vector2(-3.6f, -5.6f), 1.8f);
            GameFactory.ReserveClearing(new Vector2(3.45f, -2.72f), 1.4f);
            GameFactory.ReserveClearing(new Vector2(-5.6f, -1.4f), 2.2f);
            GameFactory.ReserveClearing(new Vector2(-3.2f, 3.5f), 2.2f);
            GameFactory.ReserveClearing(new Vector2(5.6f, 3.8f), 2.2f);
            GameFactory.ReserveClearing(new Vector2(6.4f, 0.2f), 2.2f);
            ReserveCampProgression();
            if (GameSave.HasPrestiged)
            {
                GameFactory.ReserveClearing(new Vector2(-8.2f, -4.6f), 1.8f);
                GameFactory.ReserveClearing(new Vector2(10.4f, -2.4f), 1.4f);
                GameFactory.ReserveClearing(new Vector2(10.4f, -4.8f), 1.4f);
            }

            GameFactory.ScatterArenaObstacles(
                ArenaBounds.CampWidth - ArenaBounds.WaterMargin * 2f,
                ArenaBounds.CampHeight - ArenaBounds.WaterMargin * 2f,
                6, 10, 0);

            var campfire = GameFactory.CreateCampfire(Vector3.zero);
            var hub = new GameObject("HubUi").AddComponent<HubUi>();
            new GameObject("CampHeroManager").AddComponent<CampHeroManager>().Setup();

            // Fantasy Medieval cast: Mira, Bren (flipped), Thalor, midgame support (Kael/Nessa/
            // Garrick/Tove), Corvin (rescued), Aldric (returned), Sister Lyra (Ossuary).
            MedievalNpcLibrary.Create(
                "MiraOutfitter",
                MedievalNpcLibrary.Cast.Mira,
                new Vector3(-2.1f, 1.1f),
                () => hub.OpenMira(),
                MedievalNpcLibrary.CampScale);
            PlaceCampSupply("MiraCrate", "prop_01_TX_Props_Crate", new Vector3(-3.25f, 0.48f), 1.45f);
            PlaceCampSupply("MiraCrateSmall", "prop_03_TX_Props_Crate_Small", new Vector3(-3.72f, 1.05f), 1.2f);
            PlaceCampSupply("MiraBarrel", "prop_05_TX_Props_Barrel", new Vector3(-2.72f, 0.18f), 1.35f);
            if (GameSave.HasPrestiged)
            {
                var giftTint = new Color(1f, 0.42f, 0.18f, 1f);
                PlaceCampSupply(
                    "CampGiftLanternNorth",
                    "rock_20_TX_Props_Stone_Lantern",
                    new Vector3(10.4f, -2.4f),
                    1.7f,
                    tint: giftTint);
                PlaceCampSupply(
                    "CampGiftLanternSouth",
                    "rock_20_TX_Props_Stone_Lantern",
                    new Vector3(10.4f, -4.8f),
                    1.7f,
                    tint: giftTint);
            }
            MedievalNpcLibrary.Create(
                "CaptainBren",
                MedievalNpcLibrary.Cast.Bren,
                new Vector3(2.1f, 1.1f),
                () => hub.OpenBren(),
                MedievalNpcLibrary.CampScale,
                flipX: true);
            MedievalNpcLibrary.Create(
                "ArchmageThalor",
                MedievalNpcLibrary.Cast.Thalor,
                new Vector3(4.2f, 1.6f),
                () => hub.OpenQuestGiver(),
                MedievalNpcLibrary.QuestScale);
            MedievalNpcLibrary.Create(
                "SageElowen",
                MedievalNpcLibrary.Cast.Elowen,
                new Vector3(2.6f, -3.4f),
                () => hub.OpenHeroTalents(),
                MedievalNpcLibrary.ElowenScale,
                flipX: true);
            var orb = GameFactory.CreateSprite(
                "ElowenOrb",
                CampLandmarkSprites.Orb,
                new Vector3(3.45f, -2.72f),
                1.15f,
                8);
            orb.AddComponent<YSortRenderer>().Configure(12);
            orb.AddComponent<CampOrbFloat>();
            // Midgame support cast — side quests between main chapters.
            if (GameSave.QuestGrandWizardsPerilCompleted)
            {
                MedievalNpcLibrary.Create(
                    "ScoutKael",
                    MedievalNpcLibrary.Cast.Kael,
                    new Vector3(-5.6f, -1.4f),
                    () => hub.OpenKaelQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.InsideMapUnlocked)
            {
                MedievalNpcLibrary.Create(
                    "HerbalistNessa",
                    MedievalNpcLibrary.Cast.Nessa,
                    new Vector3(-3.2f, 3.5f),
                    () => hub.OpenNessaQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.DungeonMapUnlocked)
            {
                MedievalNpcLibrary.Create(
                    "SmithGarrick",
                    MedievalNpcLibrary.Cast.Garrick,
                    new Vector3(5.6f, 3.8f),
                    () => hub.OpenGarrickQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.CryptMapUnlocked)
            {
                MedievalNpcLibrary.Create(
                    "CartographerTove",
                    MedievalNpcLibrary.Cast.Tove,
                    new Vector3(6.4f, 0.2f),
                    () => hub.OpenToveQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.QuestGreyWizardRescued || GameSave.QuestGreyWizardCompleted)
            {
                MedievalNpcLibrary.Create(
                    "AshenSeerCorvin",
                    MedievalNpcLibrary.Cast.Corvin,
                    new Vector3(7.4f, -0.6f),
                    () => hub.OpenCorvinQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.DungeonKnightReturnedToCamp)
            {
                MedievalNpcLibrary.Create(
                    "SirAldric",
                    MedievalNpcLibrary.Cast.Aldric,
                    new Vector3(7.0f, 6.6f),
                    () => hub.OpenKnightQuestGiver(),
                    MedievalNpcLibrary.KnightScale);
            }
            if (GameSave.CryptMapUnlocked)
            {
                MedievalNpcLibrary.Create(
                    "SisterLyra",
                    MedievalNpcLibrary.Cast.Lyra,
                    new Vector3(-4.8f, 2.2f),
                    () => hub.OpenLyraQuestGiver(),
                    MedievalNpcLibrary.QuestScale);
            }
            if (GameSave.HasPrestiged)
            {
                TintCampNpc(
                    MedievalNpcLibrary.Create(
                        "PyrekeeperBram",
                        MedievalNpcLibrary.Cast.Garrick,
                        new Vector3(-8.2f, -4.6f),
                        () => hub.OpenBram(),
                        MedievalNpcLibrary.QuestScale),
                    new Color(1f, 0.46f, 0.22f, 1f));
            }
            if (GameSave.CinderfenMapUnlocked)
            {
                TintCampNpc(
                    MedievalNpcLibrary.Create(
                        "WardenSable",
                        MedievalNpcLibrary.Cast.Kael,
                        new Vector3(-8.4f, 4.2f),
                        () => hub.OpenSable(),
                        MedievalNpcLibrary.QuestScale),
                    new Color(0.55f, 0.52f, 0.48f, 1f));
            }
            if (GameSave.HollowChoirMapUnlocked)
            {
                TintCampNpc(
                    MedievalNpcLibrary.Create(
                        "CantorIseult",
                        MedievalNpcLibrary.Cast.Lyra,
                        new Vector3(12.4f, 0.2f),
                        () => hub.OpenIseult(),
                        MedievalNpcLibrary.QuestScale,
                        flipX: true),
                    new Color(0.72f, 0.62f, 0.95f, 1f));
            }
            if (GameSave.CanOfferPrestige)
            {
                var cinder = MedievalNpcLibrary.Create(
                    "Cinder",
                    MedievalNpcLibrary.Cast.Corvin,
                    new Vector3(8.8f, -3.6f),
                    () => hub.OpenPrestige(),
                    MedievalNpcLibrary.CampScale,
                    flipX: true);
                var renderers = cinder.GetComponentsInChildren<SpriteRenderer>();
                for (var i = 0; i < renderers.Length; i++)
                    renderers[i].color = new Color(1f, 0.38f, 0.22f, 1f);
            }
            MedievalNpcLibrary.Create(
                "Vesper",
                MedievalNpcLibrary.Cast.Lyra,
                new Vector3(-3.6f, -5.6f),
                () => hub.OpenVesper(),
                MedievalNpcLibrary.CampScale);
            if (GameSave.UnlimitedMapUnlocked && StackedFrontCatalog.ContentReady)
            {
                // East of the smith, clear of Garrick, so the amber robe reads as its own stall.
                TintCampNpc(
                    MedievalNpcLibrary.Create(
                        "Jewelcrafter",
                        MedievalNpcLibrary.Cast.Elowen,
                        new Vector3(10.4f, 4.2f),
                        () => hub.OpenJewelcrafter(),
                        MedievalNpcLibrary.CampScale,
                        flipX: true),
                    new Color(1f, 0.82f, 0.45f, 1f));
                PlaceCampSupply(
                    "JewelcrafterLantern",
                    "rock_20_TX_Props_Stone_Lantern",
                    new Vector3(9.35f, 3.35f),
                    1.45f,
                    tint: new Color(1f, 0.78f, 0.35f, 1f));
            }
            // Layer Lab stage frame + trophy composite (readable world prop).
            GameFactory.CreateNpc("AchievementBoard", ArtLibrary.AchievementKeeper, new Vector3(0f, 2.8f), () => hub.OpenAchievements(), 0.55f);
            // Layer Lab gold lucky-box chest.
            GameFactory.CreateNpc("TreasureChest", ArtLibrary.TreasureChest, new Vector3(-6.4f, -0.6f), () => hub.OpenEquipmentChest(), 0.336f);
            PlaceCampProgression();

            var campfireNpc = campfire.AddComponent<NpcInteractable>();
            campfireNpc.Initialize(() => hub.OpenCampfireTravel());

            MovementJoystick.EnsureExists();
            CampTipController.EnsureExists();
        }

        static void PlaceCampSupply(
            string name,
            string resourceName,
            Vector3 position,
            float scale,
            bool solid = false,
            float zRotation = 0f,
            Color? tint = null)
        {
            var sprite = ArtLibrary.CampSupplySprite(resourceName);
            if (sprite == null) return;
            var prop = GameFactory.CreateSprite(name, sprite, position, scale, 4);
            if (Mathf.Abs(zRotation) > 0.01f)
                prop.transform.rotation = Quaternion.Euler(0f, 0f, zRotation);
            if (tint.HasValue)
            {
                var sr = prop.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.color = tint.Value;
            }
            prop.AddComponent<YSortRenderer>().Configure(2);
            if (solid)
                AddStructureCollider(prop, sprite);
        }

        static void TintCampNpc(GameObject npc, Color color)
        {
            if (npc == null) return;
            var renderers = npc.GetComponentsInChildren<SpriteRenderer>();
            for (var i = 0; i < renderers.Length; i++)
                renderers[i].color = color;
        }

        /// <summary>
        /// Footprint at the base of a building so the hero stops on the art instead of walking through it.
        /// </summary>
        static void AddStructureCollider(GameObject prop, Sprite sprite)
        {
            var box = prop.AddComponent<BoxCollider2D>();
            var bounds = sprite.bounds;
            var height = Mathf.Max(0.28f, bounds.size.y * 0.7f);
            box.size = new Vector2(Mathf.Max(0.32f, bounds.size.x * 0.92f), height);
            box.offset = new Vector2(bounds.center.x, bounds.min.y + height * 0.5f);
        }

        /// <summary>
        /// Keep trees off the structures that appear as each survival map unlocks.
        /// </summary>
        static void ReserveCampProgression()
        {
            if (!GameSave.InsideMapUnlocked) return;

            GameFactory.ReserveClearing(new Vector2(0f, -7.85f), 1.9f);
            GameFactory.ReserveClearing(new Vector2(-10.6f, 0.2f), 2.15f);
            GameFactory.ReserveClearing(new Vector2(5.9f, -6.2f), 1.2f);

            if (!GameSave.DungeonMapUnlocked) return;
            GameFactory.ReserveClearing(new Vector2(0f, 8.75f), 2.35f);
            GameFactory.ReserveClearing(new Vector2(-5.15f, -7.75f), 1.4f);
            GameFactory.ReserveClearing(new Vector2(3.65f, -7.35f), 1.4f);
            GameFactory.ReserveClearing(new Vector2(-6.5f, -8.6f), 1.55f);
            GameFactory.ReserveClearing(new Vector2(6.5f, -8.6f), 1.55f);

            if (!GameSave.CryptMapUnlocked) return;
            GameFactory.ReserveClearing(new Vector2(-9.15f, 7.45f), 2.6f);
            GameFactory.ReserveClearing(new Vector2(-3.6f, 10.65f), 2f);
            GameFactory.ReserveClearing(new Vector2(0f, 10.65f), 2f);
            GameFactory.ReserveClearing(new Vector2(3.6f, 10.65f), 2f);

            if (GameSave.CinderfenMapUnlocked)
            {
                GameFactory.ReserveClearing(new Vector2(-8.4f, 4.2f), 1.8f);
                GameFactory.ReserveClearing(new Vector2(-11.2f, 4.6f), 1.4f);
                if (GameSave.CinderfenSurvivalCleared)
                {
                    GameFactory.ReserveClearing(new Vector2(-11.2f, 3.2f), 1.4f);
                    GameFactory.ReserveClearing(new Vector2(-12.0f, 4.6f), 1.4f);
                }
            }

            if (GameSave.HollowChoirMapUnlocked)
            {
                GameFactory.ReserveClearing(new Vector2(12.4f, 0.2f), 1.8f);
                GameFactory.ReserveClearing(new Vector2(9.8f, 2.0f), 1.4f);
                GameFactory.ReserveClearing(new Vector2(10.4f, 3.3f), 1.2f);
                GameFactory.ReserveClearing(new Vector2(11.5f, 3.3f), 1.2f);
                GameFactory.ReserveClearing(new Vector2(12.6f, 3.3f), 1.2f);
            }

            if (!GameSave.UnlimitedMapUnlocked) return;
            GameFactory.ReserveClearing(new Vector2(-4.8f, -8.6f), 3f);
            GameFactory.ReserveClearing(new Vector2(4.8f, -8.6f), 3f);
            if (GameSave.CanOfferPrestige)
                GameFactory.ReserveClearing(new Vector2(8.8f, -3.6f), 1.6f);
            if (StackedFrontCatalog.ContentReady)
            {
                GameFactory.ReserveClearing(new Vector2(3.6f, 11.15f), 2.2f);
                GameFactory.ReserveClearing(new Vector2(3.6f, 9.2f), 1.6f);
            }

            ReserveCastlePerimeter();
        }

        /// <summary>Keep trees off the finished castle ring.</summary>
        static void ReserveCastlePerimeter()
        {
            const float west = -13.5f;
            const float east = 13.5f;
            const float south = -12.2f;
            const float north = 12.4f;
            const float step = 2.4f;
            for (var x = west; x <= east + 0.01f; x += step)
            {
                GameFactory.ReserveClearing(new Vector2(x, north), 1.7f);
                if (Mathf.Abs(x) > 2.4f)
                    GameFactory.ReserveClearing(new Vector2(x, south), 1.7f);
            }

            GameFactory.ReserveClearing(new Vector2(0f, south), 2.4f);
            for (var y = south; y <= north + 0.01f; y += step)
            {
                GameFactory.ReserveClearing(new Vector2(west, y), 1.7f);
                GameFactory.ReserveClearing(new Vector2(east, y), 1.7f);
            }
        }

        /// <summary>
        /// Each newly unlocked map adds a layer to the camp.
        /// Halls raise a gate and a well, Ironvault adds the stone yard,
        /// the Ossuary walls that yard in, and the Endless Front closes
        /// the grass with a castle wall.
        /// </summary>
        static void PlaceCampProgression()
        {
            if (!GameSave.InsideMapUnlocked) return;

            // The castle ring replaces this smaller south gate.
            if (!GameSave.UnlimitedMapUnlocked)
                PlaceCampSupply("CampGate", "prop_16_TX_Props_Wooden_Gate", new Vector3(0f, -7.85f), 2.8f, true);
            PlaceCampSupply("CampWell", "prop_18_TX_Props_Well", new Vector3(-10.6f, 0.35f), 2.15f, true);
            PlaceCampSupply("CampPotA", "prop_08_TX_Props_Pot_A", new Vector3(-9.7f, -0.55f), 1.25f);
            PlaceCampSupply("CampPotB", "prop_09_TX_Props_Pot_B", new Vector3(-11.45f, -0.15f), 1.2f);
            PlaceCampSupply("CampRoadSign", "prop_06_TX_Props_Road_Sign_E", new Vector3(5.9f, -6.2f), 1.85f);

            if (!GameSave.DungeonMapUnlocked) return;

            PlaceCampSupply("CampStatue", "prop_11_TX_Props_Statue", new Vector3(0f, 8.75f), 2.2f, true);
            PlaceCampSupply("CampLanternWest", "rock_20_TX_Props_Stone_Lantern", new Vector3(-1.75f, 8.05f), 1.75f);
            PlaceCampSupply("CampLanternEast", "rock_20_TX_Props_Stone_Lantern", new Vector3(1.75f, 8.05f), 1.75f);
            PlaceCampSupply("CampBenchWest", "rock_12_TX_Props_Stone_Bench_W", new Vector3(-5.15f, -7.75f), 1.65f);
            PlaceCampSupply("CampBenchEast", "rock_13_TX_Props_Stone_Bench_E", new Vector3(3.65f, -7.35f), 1.65f);
            if (!GameSave.UnlimitedMapUnlocked)
            {
                PlaceCampSupply("CampPillarWest", "rock_21_TX_Props_Pillar", new Vector3(-6.35f, -8.6f), 2.15f, true);
                PlaceCampSupply("CampPillarEast", "rock_21_TX_Props_Pillar", new Vector3(6.35f, -8.6f), 2.15f, true);
            }
            PlaceCampSupply("CampYardLanternWest", "rock_20_TX_Props_Stone_Lantern", new Vector3(-6.7f, -7.35f), 1.6f);
            PlaceCampSupply("CampYardLanternEast", "rock_20_TX_Props_Stone_Lantern", new Vector3(4.55f, -7.25f), 1.6f);

            if (!GameSave.CryptMapUnlocked) return;

            PlaceCampSupply("CampAltar", "prop_12_TX_Props_Altar", new Vector3(-9.15f, 7.15f), 1.45f, true);
            PlaceCampSupply("CampRuneWest", "rock_02_TX_Props_Rune_Pillar_X3", new Vector3(-11.05f, 6.85f), 2.15f, true);
            PlaceCampSupply("CampRuneEast", "rock_02_TX_Props_Rune_Pillar_X3", new Vector3(-7.35f, 8.05f), 2.15f, true);
            PlaceCampBrickRun("CampAltarWall", 8.9f, -11.15f, -7.05f, 1.45f, 3.2f, true);
            var northWallEnd = GameSave.UnlimitedMapUnlocked && StackedFrontCatalog.ContentReady ? 2.2f : 5.2f;
            PlaceCampBrickRun("CampNorthWall", 10.65f, -5.2f, northWallEnd, 1.45f, 3.2f, true);

            if (GameSave.CinderfenMapUnlocked)
            {
                PlaceCampSupply(
                    "CampFenSign",
                    "prop_06_TX_Props_Road_Sign_E",
                    new Vector3(-11.2f, 4.6f),
                    1.85f,
                    tint: new Color(0.7f, 0.55f, 0.4f, 1f));
            }

            if (GameSave.CinderfenSurvivalCleared)
            {
                PlaceCampSupply("CampFenBench", "rock_12_TX_Props_Stone_Bench_W", new Vector3(-11.2f, 3.2f), 1.65f);
                PlaceCampSupply(
                    "CampFenPillar",
                    "rock_21_TX_Props_Pillar",
                    new Vector3(-12.0f, 4.6f),
                    2.0f,
                    tint: new Color(0.85f, 0.55f, 0.35f, 1f));
            }

            if (GameSave.HollowChoirMapUnlocked)
            {
                PlaceCampBrickRun("CampChoirNave", 3.3f, 10.4f, 12.6f, 1.55f, 1.45f, false);
                PlaceCampSupply(
                    "CampChoirRune",
                    "rock_02_TX_Props_Rune_Pillar_X3",
                    new Vector3(9.8f, 2.0f),
                    2.0f,
                    tint: new Color(0.72f, 0.62f, 0.95f, 1f));
            }

            if (!GameSave.UnlimitedMapUnlocked) return;

            PlaceCastlePerimeter();
            if (StackedFrontCatalog.ContentReady)
            {
                var portal = GameFactory.CreateSprite(
                    "CampAshstairPortal",
                    ArtLibrary.Gateway,
                    new Vector3(3.6f, 11.15f, 0f),
                    1.18f,
                    10);
                var portalBox = portal.AddComponent<BoxCollider2D>();
                portalBox.size = new Vector2(1.4f, 2.1f);
                portalBox.isTrigger = true;
                var portalRenderer = portal.GetComponent<SpriteRenderer>();
                if (portalRenderer != null)
                    portalRenderer.color = new Color(1f, 0.62f, 0.28f, 1f);
                // The gate stands north of CampNorthWall, so a plain y-sort paints the bricks across it.
                portal.AddComponent<YSortRenderer>().Configure(36);
                portal.AddComponent<NpcInteractable>().Initialize(HubUi.EnterStackedFront);
            }
        }

        /// <summary>One rounded brick ring with an open south gate.</summary>
        static void PlaceCastlePerimeter()
        {
            const float west = -13.5f;
            const float east = 13.5f;
            const float south = -12.2f;
            const float north = 12.4f;
            const float spacing = 1.55f;
            const float scale = 3.6f;
            const float gateGap = 1.6f;
            PlaceCampBrickRun("CampCastleNorth", north, west + 0.8f, east - 0.8f, spacing, scale, false);
            PlaceCampBrickRun("CampCastleSouthWest", south, west + 0.8f, -gateGap, spacing, scale, false);
            PlaceCampBrickRun("CampCastleSouthEast", south, gateGap, east - 0.8f, spacing, scale, false);
            // The brick art is wider than it is tall. Side runs rotate 90° so the long edge
            // runs vertically and the pieces meet, instead of leaving a gap between each brick.
            PlaceCampBrickColumn("CampCastleWest", west, south + 0.8f, north - 0.8f, spacing, scale, false, 90f);
            PlaceCampBrickColumn("CampCastleEast", east, south + 0.8f, north - 0.8f, spacing, scale, false, 90f);
            AddSmoothWall("CampCastleNorthSolid", new Vector2(west, north), new Vector2(east, north));
            AddSmoothWall("CampCastleSouthWestSolid", new Vector2(west, south), new Vector2(-gateGap, south));
            AddSmoothWall("CampCastleSouthEastSolid", new Vector2(gateGap, south), new Vector2(east, south));
            AddSmoothWall("CampCastleWestSolid", new Vector2(west, south), new Vector2(west, north));
            AddSmoothWall("CampCastleEastSolid", new Vector2(east, south), new Vector2(east, north));
            PlaceCampSupply("CampCastleGate", "prop_16_TX_Props_Wooden_Gate", new Vector3(0f, south + 1.31f), 3.5f);
            PlaceCampSupply("CampCastleCornerNW", "rock_21_TX_Props_Pillar", new Vector3(west, north), 2.45f);
            PlaceCampSupply("CampCastleCornerNE", "rock_21_TX_Props_Pillar", new Vector3(east, north), 2.45f);
            PlaceCampSupply("CampCastleCornerSW", "rock_21_TX_Props_Pillar", new Vector3(west, south), 2.45f);
            PlaceCampSupply("CampCastleCornerSE", "rock_21_TX_Props_Pillar", new Vector3(east, south), 2.45f);
        }

        static void PlaceCampBrickRun(string name, float y, float startX, float endX, float spacing, float scale, bool solidRun)
        {
            if (spacing < 0.2f) return;
            if (endX < startX)
            {
                var swap = startX;
                startX = endX;
                endX = swap;
            }

            var count = 0;
            for (var x = startX; x <= endX + 0.02f; x += spacing)
            {
                PlaceCampSupply($"{name}_{count}", "prop_15_TX_Props_Brick_03", new Vector3(x, y, 0f), scale);
                count++;
            }

            if (solidRun)
                AddSmoothWall(name + "Solid", new Vector2(startX, y), new Vector2(endX, y));
        }

        static void PlaceCampBrickColumn(string name, float x, float startY, float endY, float spacing, float scale, bool solidRun, float zRotation = 0f)
        {
            if (spacing < 0.2f) return;
            if (endY < startY)
            {
                var swap = startY;
                startY = endY;
                endY = swap;
            }

            var count = 0;
            for (var y = startY; y <= endY + 0.02f; y += spacing)
            {
                PlaceCampSupply($"{name}_{count}", "prop_15_TX_Props_Brick_03", new Vector3(x, y, 0f), scale, false, zRotation);
                count++;
            }

            if (solidRun)
                AddSmoothWall(name + "Solid", new Vector2(x, startY), new Vector2(x, endY));
        }

        /// <summary>
        /// One rounded bar per straight run. Per-brick boxes caught the hero on every seam.
        /// </summary>
        static void AddSmoothWall(string name, Vector2 from, Vector2 to)
        {
            var delta = to - from;
            var length = delta.magnitude;
            if (length < 0.2f) return;

            var go = new GameObject(name);
            go.transform.position = (from + to) * 0.5f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(length, 0.12f);
            box.edgeRadius = 0.3f;
        }

        static void BuildSurvival(SurvivalMapKind mapKind)
        {
            if (mapKind == SurvivalMapKind.StackedFront)
            {
                BuildStackedFront();
                return;
            }

            KeepScreenAwake();
            EnsureAudioManager();
            var startRound = GameSessionContext.FreshSurvivalRun
                ? Mathf.Max(1, GameSessionContext.StartingRound + 1)
                : Mathf.Max(1, GameSessionContext.CarryRound + 1);
            var visualBiome = GameSessionContext.GetVisualBiome(mapKind, startRound);

            var audioBiome = mapKind == SurvivalMapKind.Cinderfen
                ? SurvivalMapKind.Outside
                : mapKind == SurvivalMapKind.HollowChoir
                    ? SurvivalMapKind.Dungeon
                    : visualBiome;
            switch (audioBiome)
            {
                case SurvivalMapKind.Inside:
                    AudioManager.Instance?.PlayInsideBgm();
                    break;
                case SurvivalMapKind.Dungeon:
                case SurvivalMapKind.Crypt:
                    AudioManager.Instance?.PlayDungeonBgm();
                    break;
                default:
                    AudioManager.Instance?.PlayOutsideBgm();
                    break;
            }

            var isInside = visualBiome == SurvivalMapKind.Inside;
            var isDungeon = visualBiome == SurvivalMapKind.Dungeon;
            var isCrypt = visualBiome == SurvivalMapKind.Crypt;
            var isUnlimited = mapKind == SurvivalMapKind.Unlimited;
            var isCinderfen = mapKind == SurvivalMapKind.Cinderfen;
            var isChoir = mapKind == SurvivalMapKind.HollowChoir;
            // Endless chunk streaming (no torus wrap teleport).
            ArenaBounds.SetStreaming(true);
            SetupCamera(isUnlimited
                ? new Color(0.55f, 0.45f, 0.28f) // sand-adjacent clear color
                : isChoir
                ? new Color(0.07f, 0.05f, 0.12f)
                : isCinderfen
                ? new Color(0.22f, 0.12f, 0.08f)
                : isDungeon || isCrypt
                ? new Color(0.08f, 0.07f, 0.1f)
                : isInside
                    ? new Color(0.2f, 0.16f, 0.12f)
                    // Grass-adjacent clear color (no water ring on survival).
                    : new Color(0.16f, 0.32f, 0.14f));

            // Unlimited keeps sand floor; other maps match visual biome tiles.
            var floorKind = isUnlimited
                ? SurvivalMapKind.Unlimited
                : visualBiome == SurvivalMapKind.Unlimited ? SurvivalMapKind.Outside : visualBiome;

            var activeHero = GameSessionContext.SelectedHero;
            var activeClass = GameSave.GetHeroClass(activeHero);
            GameSessionContext.SelectedClass = activeClass;

            var player = GameFactory.CreatePlayer(
                Vector3.zero,
                true,
                activeClass,
                activeHero);
            var playerStats = player.GetComponent<PlayerStats>();
            if (!GameSessionContext.FreshSurvivalRun)
                playerStats?.RestoreSnapshot(GameSessionContext.RunSnapshot);
            player.AddComponent<HeroTalentController>();

            SurvivalChunkStreamer.Ensure(
                player.transform,
                floorKind,
                propBiome: visualBiome,
                worldSeed: isCinderfen ? 90214
                    : isChoir ? 90215
                    : isUnlimited ? 90210
                    : isCrypt ? 90213
                    : isDungeon ? 90212
                    : isInside ? 90211
                    : 90210);

            var hud = new GameObject("GameHud").AddComponent<GameHud>();
            hud.BindPlayer(player.transform);

            var session = new GameObject("SurvivalSession").AddComponent<SurvivalSession>();
            session.Begin(player.transform, hud, mapKind);

            DungeonKnightEncounter.TrySpawnInDungeon();

            var bossAudio = new GameObject("BossProximityAudio").AddComponent<BossProximityAudio>();
            bossAudio.BindPlayer(player.transform);

            MovementJoystick.EnsureExists();
        }

        static void BuildStackedFront()
        {
            var devEntry = StackedFrontDevEntry.Allow && StackedFrontDevEntry.Requested;
            if (!devEntry && !GameSave.UnlimitedMapUnlocked)
            {
                AllowScreenSleep();
                GameFactory.LoadScene(GameScenes.MainMenuMap);
                return;
            }

            if (!StackedFrontCatalog.ContentReady && !devEntry)
            {
                AllowScreenSleep();
                GameFactory.LoadScene(GameScenes.MainMenuMap);
                return;
            }

            var level = devEntry ? StackedFrontDevEntry.Floor : 1;
            if (!StackedFrontCatalog.TryGetFloor(level, out var floor))
            {
                AllowScreenSleep();
                GameFactory.LoadScene(GameScenes.MainMenuMap);
                return;
            }

            KeepScreenAwake();
            EnsureAudioManager();
            ArenaBounds.SetStreaming(false);
            ArenaBounds.SetWorldWrap(false);
            var half = floor.PlayableHalf;
            ArenaBounds.SetFixedBox(new Vector2(-half.x, -half.y), new Vector2(half.x, half.y));
            var dungeon = floor.Level == 3;
            SetupCamera(dungeon
                ? new Color(0.08f, 0.07f, 0.1f)
                : new Color(0.22f, 0.12f, 0.08f));
            if (dungeon)
                AudioManager.Instance?.PlayDungeonBgm();
            else
                AudioManager.Instance?.PlayOutsideBgm();

            var player = GameFactory.CreatePlayer(
                new Vector3(floor.Entry.x, floor.Entry.y, 0f),
                survivalMode: true,
                GameSave.SelectedClass,
                PlayableHero.RollZy);
            player.AddComponent<HeroTalentController>();

            var hud = new GameObject("GameHud").AddComponent<GameHud>();
            hud.BindPlayer(player.transform);
            // HUD constructor applies the 2x survival pref. The stair stays at 1.
            GameSave.ResetTimeScale();

            var bossAudio = new GameObject("BossProximityAudio").AddComponent<BossProximityAudio>();
            bossAudio.BindPlayer(player.transform);
            MovementJoystick.EnsureExists();

            var session = new GameObject("StackedFrontSession").AddComponent<StackedFrontSession>();
            session.Begin(player.transform, hud, level);
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("Project Zx/Play Ashstair Floor 1")]
        static void PlayAshstairFloor1() => PlayAshstairDev(1);

        [UnityEditor.MenuItem("Project Zx/Play Ashstair Floor 3")]
        static void PlayAshstairFloor3() => PlayAshstairDev(3);

        [UnityEditor.MenuItem("Project Zx/Play Ashstair Floor 4")]
        static void PlayAshstairFloor4() => PlayAshstairDev(4);

        [UnityEditor.MenuItem("Project Zx/Play Ashstair Floor 5")]
        static void PlayAshstairFloor5() => PlayAshstairDev(5);

        static void PlayAshstairDev(int floor)
        {
            StackedFrontDevEntry.Request(floor);
            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.SurvivalMap = SurvivalMapKind.StackedFront;
            GameSessionContext.SelectedHero = PlayableHero.RollZy;
            GameSessionContext.SelectedClass = GameSave.SelectedClass;
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;
            if (!Application.isPlaying)
            {
                StackedFrontDevEntry.UseArenaStartScene();
                UnityEditor.EditorApplication.isPlaying = true;
                return;
            }

            GameFactory.LoadScene(GameScenes.SurvivalArena);
        }
#endif

        /// <summary>Survival can be a long stand-still. Don't let the phone lock.</summary>
        static void KeepScreenAwake() => Screen.sleepTimeout = SleepTimeout.NeverSleep;

        static void AllowScreenSleep() => Screen.sleepTimeout = SleepTimeout.SystemSetting;

        static void SetupCamera(Color background)
        {
            var cam = Camera.main;
            if (cam == null) return;

            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.backgroundColor = background;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            if (cam.GetComponent<CenterCamera>() == null)
                cam.gameObject.AddComponent<CenterCamera>().BindWhenReady();
            else
                cam.GetComponent<CenterCamera>().BindWhenReady();
        }
    }
}