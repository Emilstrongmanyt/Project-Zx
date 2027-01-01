using System;
using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.HeroEditor;
using ProjectZx.Player;
using ProjectZx.Waves;
using ProjectZx.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectZx.UI
{
    public partial class HubUi : MonoBehaviour
    {
        public static HubUi Instance { get; private set; }

        /// <summary>True while any camp menu (shop, settings, map, etc.) is open.</summary>
        public bool IsAnyMenuOpen =>
            IsPanelOpen(_shopPanel) || IsPanelOpen(_loadoutPanel) || IsPanelOpen(_statsPanel)
            || IsPanelOpen(_achievementsPanel) || IsPanelOpen(_mapPanel) || IsPanelOpen(_campfirePanel)
            || IsPanelOpen(_equipmentPanel) || IsPanelOpen(_settingsPanel) || IsPanelOpen(_questPanel)
            || IsPanelOpen(_onboardingPanel) || IsPanelOpen(_heroTalentPanel)
            || IsPanelOpen(_weaponPathPanel)
            || IsPanelOpen(_prestigePanel)
            || IsPanelOpen(_jewelPanel)
            || CharacterCreatorUi.IsOpen;

        static bool IsPanelOpen(GameObject panel) => panel != null && panel.activeSelf;

        float _safeRight = HubLayout.FallbackSafeRight;
        float _safeTop = HubLayout.FallbackSafeTop;
        /// <summary>Shared camp menu size. Scale stays 1; the stone frame is inset in the layout, not shrunk.</summary>
        static Vector2 HubMenuPanelSize => HubLayout.MenuPanelSize;

        Text _goldText;
        Text _statsBodyText;
        Text _achievementCountText;

        struct AchievementRowRefs
        {
            public AchievementId Id;
            public Image Background;
            public Text TitleText;
            public Text DescText;
        }

        readonly List<AchievementRowRefs> _achievementRows = new();

        // _shopPanel / _loadoutPanel + shop/loadout helpers live in HubUi.Shop.cs
        GameObject _statsPanel;
        GameObject _achievementsPanel;
        GameObject _mapPanel;
        GameObject _campfirePanel;
        GameObject _equipmentPanel;
        GameObject _questPanel;
        Image _questPortraitImage;
        GameObject _questPortraitFrame;
        Text _questTitleText;
        Text _questBodyText;
        Text _questStatusText;
        Text _questLogText;
        Button _questAcceptButton;
        Button _questTurnInButton;
        Button _questNextButton;
        Button _questMapsButton;
        Text _questAcceptLabel;
        Text _questTurnInLabel;
        QuestId _questPanelFocusId = QuestId.GrandWizardsPeril;
        QuestId[] _questPanelPool = Array.Empty<QuestId>();
        bool _questIdleGreeting;
        Text _equipmentStatusText;
        Button _rummageButton;
        Text _campObjectiveText;
        Image _campObjectiveBg;
        GameObject _campObjectiveChip;
        float _campObjectivePulse;
        bool _readyTurnInToastShown;
        readonly List<Button> _equipmentButtons = new();
        GameObject _jewelPanel;
        Text _jewelBody;
        readonly List<Button> _jewelButtons = new();
        readonly List<Text> _jewelLabels = new();
        readonly List<EquipmentId> _jewelIds = new();

        GameObject _onboardingPanel;
        Text _onboardingTitle;
        Text _onboardingBody;
        Text _onboardingStepLabel;
        int _onboardingStep;
        GameObject _runToastPanel;
        Text _runToastText;
        float _runToastTimer;

        static readonly string[] OnboardingSteps =
        {
            "The Second War never ended.\n\nThis campfire is the last free light. The dead keep coming because the breach is still open.",
            "Every enemy you cut down is one less body thrown at the fire.\nTalk to Mira, left of the campfire, when the camp needs to hold. Whirlwind is a strong early pick.",
            "Captain Bren, right of the fire, sends you into Emberwilds.\nSurvive the waves, bank your gold, and bring back word of who is still alive.",
            "Archmage Thalor holds what is left of the ward.\nHis pendant was stolen. Kael, Aldric, Lyra, and Corvin are still lost. Help them, and the camp can be rebuilt.",
            "Open Menu to bank gold and come home.\nUnstuck returns you to spawn once a run. 1x and 2x change the pace.\n\nKeep the fire lit."
        };

        void Awake()
        {
            Instance = this;
            Build();
            RefreshGold();
            Achievements.OnUnlocked += OnAchievementUnlockedAtCamp;
        }

        void Start()
        {
            Achievements.EvaluateKillAchievements();
            Achievements.EvaluateWeaponTierAchievements();
            Achievements.EvaluateRoundAchievements(Mathf.Max(GameSave.HighestRoundReached, GameSave.UnlimitedHighestRoundReached));
            Achievements.EvaluateCollectionAchievements();
            Achievements.GrantEarnedEquipment();
            TryShowLastRunToast();
            TryShowPrestigeToast();
            // Character creator runs before camp world spawn (GameBootstrap); only onboarding remains here.
            TryShowOnboarding();
            TryPromptHeroTalent();
            RefreshCampObjectiveTracker(force: true);
            TryShowReadyTurnInToast();
        }

        void OnDestroy()
        {
            Achievements.OnUnlocked -= OnAchievementUnlockedAtCamp;
            MovementJoystick.SetRepositionMode(false);
            if (Instance == this) Instance = null;
        }

        void OnAchievementUnlockedAtCamp(AchievementDef _)
        {
            RefreshGold();
        }

        void Build()
        {
            EventSystemSetup.EnsureExists();

            var canvasGo = new GameObject("HubCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            HubLayout.ApplyPhoneScaler(canvasGo.AddComponent<CanvasScaler>());
            canvasGo.AddComponent<GraphicRaycaster>();

            HubLayout.ReadCornerInsets(out _safeRight, out _safeTop);

            BuildHubGoldDisplay(canvasGo.transform);

            // Always available on the campfire map.
            CreateTopRightButton(canvasGo.transform, "Settings", new Vector2(-_safeRight, -_safeTop - 70f), OpenSettings);
            BuildCampObjectiveTracker(canvasGo.transform);

            _shopPanel = BuildShopPanel(canvasGo.transform);
            _loadoutPanel = BuildLoadoutPanel(canvasGo.transform);
            BuildWeaponPathPanel(canvasGo.transform);
            _statsPanel = BuildStatsPanel(canvasGo.transform);
            _achievementsPanel = BuildAchievementsPanel(canvasGo.transform);
            _mapPanel = BuildMapPanel(canvasGo.transform);
            _campfirePanel = BuildCampfirePanel(canvasGo.transform);
            _equipmentPanel = BuildEquipmentPanel(canvasGo.transform);
            _jewelPanel = BuildJewelPanel(canvasGo.transform);
            _settingsPanel = BuildSettingsPanel(canvasGo.transform);
            _prestigePanel = BuildPrestigePanel(canvasGo.transform);
            _questPanel = BuildQuestPanel(canvasGo.transform);
            _heroTalentPanel = BuildHeroTalentPanel(canvasGo.transform);
            _onboardingPanel = BuildOnboardingPanel(canvasGo.transform);
            _runToastPanel = BuildRunToastPanel(canvasGo.transform);
        }

        void Update()
        {
            TickRunToast();
            RefreshCampObjectiveTracker(force: false);
            PulseCampObjectiveChip();
        }

        void BuildCampObjectiveTracker(Transform parent)
        {
            _campObjectiveChip = new GameObject("CampObjectiveTracker");
            _campObjectiveChip.transform.SetParent(parent, false);
            var chipRect = _campObjectiveChip.AddComponent<RectTransform>();
            chipRect.anchorMin = new Vector2(1f, 1f);
            chipRect.anchorMax = new Vector2(1f, 1f);
            chipRect.pivot = new Vector2(1f, 1f);
            chipRect.anchoredPosition = new Vector2(-_safeRight, -_safeTop - 150f);
            chipRect.sizeDelta = new Vector2(480f, 100f);

            _campObjectiveBg = _campObjectiveChip.AddComponent<Image>();
            if (StoneUi.Available && StoneUi.ResourceBarBg != null)
            {
                _campObjectiveBg.sprite = StoneUi.ResourceBarBg;
                _campObjectiveBg.type = Image.Type.Sliced;
                _campObjectiveBg.color = new Color(1f, 1f, 1f, 0.92f);
            }
            else
            {
                _campObjectiveBg.color = new Color(0.06f, 0.07f, 0.12f, 0.78f);
            }

            var button = _campObjectiveChip.AddComponent<Button>();
            button.targetGraphic = _campObjectiveBg;
            button.onClick.AddListener(OnCampObjectiveClicked);

            var textGo = new GameObject("ObjectiveText");
            textGo.transform.SetParent(_campObjectiveChip.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(16f, 10f);
            textRect.offsetMax = new Vector2(-16f, -10f);
            _campObjectiveText = textGo.AddComponent<Text>();
            _campObjectiveText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _campObjectiveText.fontSize = 22;
            _campObjectiveText.fontStyle = FontStyle.Bold;
            _campObjectiveText.color = new Color(1f, 0.94f, 0.8f);
            _campObjectiveText.alignment = TextAnchor.UpperRight;
            _campObjectiveText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _campObjectiveText.verticalOverflow = VerticalWrapMode.Truncate;
            _campObjectiveText.raycastTarget = false;
            _campObjectiveText.text = "";
            _campObjectiveChip.SetActive(false);
        }

        float _campObjectiveRefreshTimer;

        void RefreshCampObjectiveTracker(bool force)
        {
            if (_campObjectiveText == null || _campObjectiveChip == null) return;
            if (IsAnyMenuOpen)
            {
                _campObjectiveChip.SetActive(false);
                return;
            }

            _campObjectiveRefreshTimer -= Time.unscaledDeltaTime;
            if (!force && _campObjectiveRefreshTimer > 0f) return;
            _campObjectiveRefreshTimer = 0.5f;

            var line = QuestCatalog.BuildHudObjectiveLine();
            if (string.IsNullOrEmpty(line))
            {
                _campObjectiveChip.SetActive(false);
                _campObjectiveText.text = "";
                return;
            }

            _campObjectiveChip.SetActive(true);
            _campObjectiveText.text = line;

            var ready = QuestCatalog.HasReadyToTurnInQuest();
            if (_campObjectiveBg != null)
            {
                _campObjectiveBg.color = ready
                    ? new Color(1f, 0.86f, 0.35f, 0.95f)
                    : StoneUi.Available && StoneUi.ResourceBarBg != null
                        ? new Color(1f, 1f, 1f, 0.92f)
                        : new Color(0.06f, 0.07f, 0.12f, 0.78f);
            }

            if (_campObjectiveText != null)
            {
                _campObjectiveText.color = ready
                    ? new Color(0.18f, 0.12f, 0.04f)
                    : new Color(1f, 0.94f, 0.8f);
            }
        }

        void PulseCampObjectiveChip()
        {
            if (_campObjectiveChip == null || !_campObjectiveChip.activeSelf) return;
            if (!QuestCatalog.HasReadyToTurnInQuest()) return;

            _campObjectivePulse += Time.unscaledDeltaTime * 3.2f;
            var scale = 1f + Mathf.Sin(_campObjectivePulse) * 0.035f;
            _campObjectiveChip.transform.localScale = new Vector3(scale, scale, 1f);
        }

        void TryShowReadyTurnInToast()
        {
            if (_readyTurnInToastShown) return;
            if (!QuestCatalog.TryGetReadyToTurnInQuest(out var def)) return;
            _readyTurnInToastShown = true;
            SparkleBurst.Play(transform, new Vector2(520f, 280f), 14);
            var giver = QuestCatalog.GetGiverDisplayName(def.Id);
            ShowCampQuestToast($"Quest ready — talk to {giver} ({def.Title}). Tap the objective chip.");
        }

        void ShowCampQuestToast(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            // Reuse the rotating tip strip so ready turn-ins are readable once per camp visit.
            CampTipController.EnsureExists()?.ShowForcedTip(message);
        }

        void OnCampObjectiveClicked()
        {
            if (QuestCatalog.TryGetReadyToTurnInQuest(out var ready))
            {
                OpenQuestForId(ready.Id);
                return;
            }

            if (QuestCatalog.TryGetActiveQuest(out var active))
            {
                OpenQuestForId(active.Id);
                return;
            }

            if (QuestCatalog.TryFindHudQuestAvailable(out var available))
            {
                OpenQuestForId(available.Id);
                return;
            }

            OpenQuestGiver();
        }

        /// <summary>Open dialogue with the correct NPC pool, focused on this quest (not the pool's primary).</summary>
        void OpenQuestForId(QuestId questId)
        {
            _questPanelPool = QuestCatalog.GetQuestPoolFor(questId);
            OpenQuestDialogue(questId);
        }

        GameObject BuildOnboardingPanel(Transform parent)
        {
            // Compact coach panel — not full hub size.
            var panel = CreateDialogPanel(parent, "OnboardingPanel", Vector2.zero, new Vector2(720f, 520f), ArtLibrary.ChallengeBoardUi);
            _onboardingTitle = CreateText(panel.transform, "Getting Started", 32, TextAnchor.MiddleCenter, new Vector2(0, 190), new Vector2(640, 40));
            _onboardingStepLabel = CreateText(panel.transform, "1 / 5", 20, TextAnchor.MiddleCenter, new Vector2(0, 148), new Vector2(160, 28));
            _onboardingStepLabel.color = new Color(1f, 0.9f, 0.55f);
            _onboardingBody = CreateText(panel.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(0, 10), new Vector2(640, 260));
            _onboardingBody.alignment = TextAnchor.UpperCenter;
            CreateButton(panel.transform, "Skip", new Vector2(-150, -190), CompleteOnboarding);
            CreateButton(panel.transform, "Next", new Vector2(150, -190), AdvanceOnboarding, large: true);
            panel.SetActive(false);
            return panel;
        }

        GameObject BuildRunToastPanel(Transform parent)
        {
            var panel = new GameObject("RunToast");
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -_safeTop - 8f);
            rect.sizeDelta = new Vector2(720f, 72f);

            var bg = panel.AddComponent<Image>();
            if (StoneUi.Available && StoneUi.ResourceBarBg != null)
            {
                bg.sprite = StoneUi.ResourceBarBg;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = new Color(0.08f, 0.1f, 0.14f, 0.9f);
            }

            _runToastText = CreateText(panel.transform, "", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(680f, 60f));
            _runToastText.color = new Color(1f, 0.94f, 0.72f);
            panel.SetActive(false);
            return panel;
        }

        void TryShowLastRunToast()
        {
            if (_runToastPanel == null || _runToastText == null) return;

            var gold = GameSave.LastRunGoldBanked;
            var round = GameSave.LastRunRound;
            var kills = GameSave.LastRunKills;
            var died = GameSave.LastRunWasDeath;
            var label = GameSave.LastRunMapLabel;
            if (gold <= 0 && round <= 0 && string.IsNullOrEmpty(label)) return;

            var parts = new System.Text.StringBuilder();
            if (gold > 0)
                parts.Append($"Banked {GoldFormat.Abbreviate(gold)} gold");
            if (!string.IsNullOrEmpty(label))
            {
                if (parts.Length > 0) parts.Append("  ·  ");
                parts.Append(label);
            }
            else if (round > 0)
            {
                if (parts.Length > 0) parts.Append("  ·  ");
                parts.Append(died ? $"Fell at R{round}" : $"Reached R{round}");
            }
            if (kills > 0)
            {
                if (parts.Length > 0) parts.Append("  ·  ");
                parts.Append($"{kills} kills");
            }

            if (parts.Length == 0) return;

            _runToastText.text = parts.ToString();
            _runToastPanel.SetActive(true);
            _runToastTimer = 5.5f;
            GameSave.ClearLastRunToast();
        }

        void TickRunToast()
        {
            if (_runToastPanel == null || !_runToastPanel.activeSelf) return;
            _runToastTimer -= Time.unscaledDeltaTime;
            if (_runToastTimer > 0f) return;
            _runToastPanel.SetActive(false);
        }

        void TryShowOnboarding()
        {
            if (GameSave.OnboardingCompleted) return;
            if (_onboardingPanel == null) return;
            _onboardingStep = 0;
            RefreshOnboardingStep();
            CloseAllHubPanels();
            _onboardingPanel.SetActive(true);
        }

        void RefreshOnboardingStep()
        {
            if (_onboardingBody == null) return;
            var total = OnboardingSteps.Length;
            var index = Mathf.Clamp(_onboardingStep, 0, total - 1);
            _onboardingBody.text = OnboardingSteps[index];
            if (_onboardingStepLabel != null)
                _onboardingStepLabel.text = $"{index + 1} / {total}";
            if (_onboardingTitle != null)
                _onboardingTitle.text = index == 0 ? "Welcome" : "Getting Started";
        }

        void AdvanceOnboarding()
        {
            if (_onboardingStep >= OnboardingSteps.Length - 1)
            {
                CompleteOnboarding();
                return;
            }

            _onboardingStep++;
            RefreshOnboardingStep();
        }

        void CompleteOnboarding()
        {
            GameSave.OnboardingCompleted = true;
            if (_onboardingPanel != null)
                _onboardingPanel.SetActive(false);
            TryPromptHeroTalent();
        }

        static MedievalNpcLibrary.Cast PortraitCastForQuest(QuestId id)
        {
            if (id == QuestId.KnightsBestFriend)
                return MedievalNpcLibrary.Cast.Aldric;
            if (id == QuestId.GreyWizardsCrow
                || id == QuestId.CorvinsOmen
                || id == QuestId.CorvinsShade
                || id == QuestId.AshCrownRising)
                return MedievalNpcLibrary.Cast.Corvin;
            if (id == QuestId.LyraVigil)
                return MedievalNpcLibrary.Cast.Lyra;
            if (id == QuestId.BrensWatch || id == QuestId.BrensLongWatch)
                return MedievalNpcLibrary.Cast.Bren;
            if (id == QuestId.KaelsRecon || id == QuestId.KaelsFlank)
                return MedievalNpcLibrary.Cast.Kael;
            if (id == QuestId.MirasStock || id == QuestId.MirasWardrobe)
                return MedievalNpcLibrary.Cast.Mira;
            if (id == QuestId.NessasSalve || id == QuestId.NessasLongBrew)
                return MedievalNpcLibrary.Cast.Nessa;
            if (id == QuestId.GarricksAnvil || id == QuestId.GarricksEdge)
                return MedievalNpcLibrary.Cast.Garrick;
            if (id == QuestId.TovesChart || id == QuestId.TovesDepths)
                return MedievalNpcLibrary.Cast.Tove;
            if (id == QuestId.VespersPrice)
                return MedievalNpcLibrary.Cast.Lyra;
            if (id == QuestId.BramsRoad)
                return MedievalNpcLibrary.Cast.Garrick;
            if (id == QuestId.SablesFen || id == QuestId.SablesGate)
                return MedievalNpcLibrary.Cast.Kael;
            if (id == QuestId.IseultsVerse || id == QuestId.IseultsSilence)
                return MedievalNpcLibrary.Cast.Lyra;
            return MedievalNpcLibrary.Cast.Thalor;
        }


        GameObject BuildAchievementsPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "AchievementsPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ChallengeBoardUi);
            CreateText(panel.transform, "Achievements", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));
            _achievementCountText = CreateText(panel.transform, "", 28, TextAnchor.MiddleCenter, new Vector2(0, 264), new Vector2(700, 40));
            var holdHint = CreateText(panel.transform, "Hold an unfinished achievement to see progress. Harder feats grant a chest piece.", 18, TextAnchor.MiddleCenter, new Vector2(0, 198), new Vector2(760, 36));
            holdHint.color = new Color(0.75f, 0.78f, 0.84f);

            var scrollGo = new GameObject("AchievementScroll");
            scrollGo.transform.SetParent(panel.transform, false);
            var scrollRectTransform = scrollGo.AddComponent<RectTransform>();
            scrollRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            scrollRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            scrollRectTransform.pivot = new Vector2(0.5f, 0.5f);
            scrollRectTransform.anchoredPosition = new Vector2(0f, -36f);
            scrollRectTransform.sizeDelta = new Vector2(768f, 400f);

            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;

            var viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollGo.transform, false);
            var viewportRect = viewport.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            viewport.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.02f);

            var content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            var contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;

            scroll.viewport = viewportRect;
            scroll.content = contentRect;

            var y = 0f;
            const float rowHeight = 104f;
            foreach (var def in Achievements.All)
            {
                _achievementRows.Add(CreateAchievementRow(content.transform, def, y));
                y -= rowHeight;
            }

            contentRect.sizeDelta = new Vector2(0f, Mathf.Abs(y));

            CreateButton(panel.transform, "Close", new Vector2(0, HubLayout.FooterCenterY), () => panel.SetActive(false), large: true);
            panel.SetActive(false);
            return panel;
        }

        AchievementRowRefs CreateAchievementRow(Transform parent, AchievementDef def, float y)
        {
            var go = new GameObject(def.Id + "Row");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(740f, 94f);

            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, new Vector2(740f, 94f));
            go.AddComponent<Button>();

            var title = CreateText(go.transform, def.Title, 30, TextAnchor.UpperLeft, new Vector2(20f, -12f), new Vector2(680f, 40f));
            title.alignment = TextAnchor.UpperLeft;
            var desc = CreateText(go.transform, def.Description, 24, TextAnchor.UpperLeft, new Vector2(20f, -50f), new Vector2(680f, 36f));
            desc.alignment = TextAnchor.UpperLeft;
            desc.color = new Color(0.88f, 0.9f, 0.95f);
            go.AddComponent<AchievementHoldProgress>().Bind(def.Id, desc);

            return new AchievementRowRefs
            {
                Id = def.Id,
                Background = image,
                TitleText = title,
                DescText = desc
            };
        }


        GameObject BuildStatsPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "StatsPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Character Stats", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));
            _statsBodyText = CreateText(panel.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(0, -10), new Vector2(760, 460));
            _statsBodyText.alignment = TextAnchor.UpperLeft;

            CreateButton(panel.transform, "Back to Shop", new Vector2(-180, HubLayout.FooterCenterY), () =>
            {
                panel.SetActive(false);
                OpenShop();
            }, size: new Vector2(300f, 72f));
            CreateButton(panel.transform, "Close", new Vector2(180, HubLayout.FooterCenterY), () => panel.SetActive(false), large: true);
            panel.SetActive(false);
            return panel;
        }

        GameObject BuildMapPanel(Transform parent) =>
            BuildSharedMapSelectPanel(
                parent,
                "MapPanel",
                "Survival Challenge",
                "Set class and technique with Mira first. Each run starts at round 1.");

        GameObject BuildCampfirePanel(Transform parent) =>
            BuildSharedMapSelectPanel(
                parent,
                "CampfirePanel",
                "Campfire Travel",
                "Each run starts at round 1. The green card is the next step.");

        GameObject BuildSharedMapSelectPanel(
            Transform parent,
            string panelName,
            string title,
            string subtitle)
        {
            var panel = CreateDialogPanel(parent, panelName, Vector2.zero, HubMenuPanelSize, ArtLibrary.ChallengeBoardUi);
            CreateText(panel.transform, title, HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));
            var subtitleText = CreateText(panel.transform, subtitle, 18, TextAnchor.MiddleCenter, new Vector2(0, 262), new Vector2(760, 40));
            subtitleText.horizontalOverflow = HorizontalWrapMode.Wrap;
            var path = CreateText(
                panel.transform,
                GameSave.HasPrestiged
                    ? "Emberwilds → Halls → Ironvault → Ossuary → Cinderfen → Choir → Front"
                    : "Emberwilds → Halls → Ironvault → Ossuary → Front",
                20,
                TextAnchor.MiddleCenter,
                new Vector2(0, 222),
                new Vector2(760, 48));
            path.horizontalOverflow = HorizontalWrapMode.Wrap;
            path.color = new Color(0.95f, 0.88f, 0.62f);

            var scroll = HubLayout.CreateVerticalScroll(panel.transform, new Vector2(-12f, -40f), new Vector2(748f, 400f), 632f);
            var scrollbar = CreateSideScrollbar(panel.transform, new Vector2(386f, -40f), 400f);
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            var content = scroll.content;
            const float cardStep = 124f;
            var center = 64f;
            CreateMapCard(content, SurvivalMapKind.Outside, center);
            center += cardStep;
            CreateMapCard(content, SurvivalMapKind.Inside, center);
            center += cardStep;
            CreateMapCard(content, SurvivalMapKind.Dungeon, center);
            center += cardStep;
            CreateMapCard(content, SurvivalMapKind.Crypt, center);
            center += cardStep;
            var contentHeight = 632f;
            if (GameSave.HasPrestiged)
            {
                CreateMapCard(content, SurvivalMapKind.Cinderfen, center);
                center += cardStep;
                CreateMapCard(content, SurvivalMapKind.HollowChoir, center);
                center += cardStep;
                contentHeight = 900f;
            }
            CreateMapCard(content, SurvivalMapKind.Unlimited, center);
            content.sizeDelta = new Vector2(0f, contentHeight);
            CreateButton(panel.transform, "Close", new Vector2(0, HubLayout.FooterCenterY), () => panel.SetActive(false), large: true);
            panel.SetActive(false);
            return panel;
        }

        GameObject BuildEquipmentPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "EquipmentPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Treasure Chest", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 330), new Vector2(700, 40));
            CreateText(panel.transform, "One of each slot. Set Ash Jewels with the jewelcrafter.", 18, TextAnchor.MiddleCenter, new Vector2(0, 292), new Vector2(760, 28));
            _equipmentStatusText = CreateText(panel.transform, "", 16, TextAnchor.UpperCenter, new Vector2(0, 214), new Vector2(760, 96));

            // Same scroll treatment as the shop so extra rows stay inside the frame.
            var scroll = HubLayout.CreateVerticalScroll(panel.transform, new Vector2(-16f, -48f), new Vector2(752f, 340f), 340f);
            var scrollbar = CreateSideScrollbar(panel.transform, new Vector2(386f, -48f), 340f);
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            var content = scroll.content;
            var column = content.gameObject.AddComponent<VerticalLayoutGroup>();
            column.spacing = 14f;
            column.padding = new RectOffset(8, 8, 4, 16);
            column.childAlignment = TextAnchor.UpperCenter;
            column.childControlWidth = true;
            column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var ringGrid = CreateEquipSection(content, "Rings");
            var neckGrid = CreateEquipSection(content, "Necklaces");
            var capeGrid = CreateEquipSection(content, "Capes");
            var helmGrid = CreateEquipSection(content, "Helms");

            _equipmentButtons.Clear();
            var catalogButtons = new List<Button>(EquipmentCatalog.All.Length);

            // Unequip slots first (refresh order depends on this), then catalog order.
            _equipmentButtons.Add(MakeEquipButton(ringGrid, "No Ring", () =>
            {
                GameSave.UnequipSlot(EquipmentSlot.Ring);
                RefreshEquipmentPanel();
            }));
            _equipmentButtons.Add(MakeEquipButton(neckGrid, "No Necklace", () =>
            {
                GameSave.UnequipSlot(EquipmentSlot.Necklace);
                RefreshEquipmentPanel();
            }));
            _equipmentButtons.Add(MakeEquipButton(capeGrid, "No Cape", () =>
            {
                GameSave.UnequipSlot(EquipmentSlot.Cape);
                RefreshEquipmentPanel();
                HeroEditorCombatBridge.RefreshLoadoutOnPlayer();
            }));
            _equipmentButtons.Add(MakeEquipButton(helmGrid, "No Helm", () =>
            {
                GameSave.UnequipSlot(EquipmentSlot.Helm);
                RefreshEquipmentPanel();
                HeroEditorCombatBridge.RefreshLoadoutOnPlayer();
            }));

            foreach (var def in EquipmentCatalog.All)
            {
                var id = def.Id;
                var grid = def.Slot switch
                {
                    EquipmentSlot.Necklace => neckGrid,
                    EquipmentSlot.Cape => capeGrid,
                    EquipmentSlot.Helm => helmGrid,
                    _ => ringGrid
                };
                catalogButtons.Add(MakeEquipButton(grid, def.DisplayName, () => SelectEquipment(id)));
            }

            _equipmentButtons.AddRange(catalogButtons);

            _rummageButton = CreateButton(
                panel.transform,
                "Rummage",
                new Vector2(-190f, HubLayout.FooterCenterY),
                RummageChest,
                large: true,
                size: new Vector2(250f, 72f));
            CreateButton(panel.transform, "Close", new Vector2(190f, HubLayout.FooterCenterY), () => panel.SetActive(false), large: true, size: new Vector2(220f, 72f));
            panel.SetActive(false);
            return panel;
        }

        void RummageChest()
        {
            var id = EquipmentCatalog.RollRummage();
            if (id == EquipmentId.None)
            {
                ShowCampQuestToast("No common or rare pieces left. Relics still drop from bosses.");
                return;
            }

            var cost = EquipmentCatalog.RummageCost;
            if (!GameSave.TrySpendGold(cost))
            {
                ShowCampQuestToast($"Rummage costs {cost:N0} gold.");
                return;
            }

            GameSave.UnlockEquipment(id);
            var def = EquipmentCatalog.Get(id);
            ShowCampQuestToast($"Rummaged {def.DisplayName} — {EquipmentCatalog.Describe(def)}");
            RefreshGold();
            RefreshEquipmentPanel();
        }

        static Transform CreateEquipSection(Transform parent, string title)
        {
            var block = new GameObject(title + "Section");
            block.transform.SetParent(parent, false);
            block.AddComponent<RectTransform>();
            var stack = block.AddComponent<VerticalLayoutGroup>();
            stack.spacing = 8f;
            stack.childAlignment = TextAnchor.UpperCenter;
            stack.childControlWidth = true;
            stack.childControlHeight = true;
            stack.childForceExpandWidth = true;
            stack.childForceExpandHeight = false;
            var blockFit = block.AddComponent<ContentSizeFitter>();
            blockFit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            blockFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var blockElement = block.AddComponent<LayoutElement>();
            blockElement.flexibleWidth = 1f;

            var header = CreateText(block.transform, title, 22, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(700f, 32f));
            var headerElement = header.gameObject.AddComponent<LayoutElement>();
            headerElement.preferredHeight = 32f;
            headerElement.minHeight = 32f;
            headerElement.flexibleWidth = 1f;

            var gridGo = new GameObject(title + "Grid");
            gridGo.transform.SetParent(block.transform, false);
            gridGo.AddComponent<RectTransform>();
            var grid = gridGo.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(176f, 86f);
            grid.spacing = new Vector2(10f, 10f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.UpperCenter;
            var gridElement = gridGo.AddComponent<LayoutElement>();
            gridElement.flexibleWidth = 1f;
            var gridFit = gridGo.AddComponent<ContentSizeFitter>();
            gridFit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            gridFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return gridGo.transform;
        }

        static Button MakeEquipButton(Transform parent, string label, Action onClick)
        {
            return FitEquipButton(CreateButton(parent, label, Vector2.zero, onClick, size: new Vector2(176f, 86f)));
        }

        /// <summary>Name + bonus line. Taller than the default hub button.</summary>
        static Button FitEquipButton(Button button)
        {
            if (button == null) return null;
            var rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(186f, 82f);
            var label = button.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.rectTransform.sizeDelta = new Vector2(170f, 72f);
                label.fontSize = 15;
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
            }

            return button;
        }



        void SelectEquipment(EquipmentId id)
        {
            if (!GameSave.OwnsEquipment(id)) return;
            var def = EquipmentCatalog.Get(id);
            if (GetEquippedInSlot(def.Slot) == id)
                return;

            GameSave.Equip(id);
            RefreshEquipmentPanel();
            HeroEditorCombatBridge.RefreshLoadoutOnPlayer();
            SparkleBurst.Play(_equipmentPanel != null ? _equipmentPanel.transform : transform, Vector2.zero, 12);
        }

        void RefreshEquipmentPanel()
        {
            if (_equipmentStatusText != null)
            {
                var ring = EquipmentCatalog.Get(GameSave.EquippedRing);
                var neck = EquipmentCatalog.Get(GameSave.EquippedNecklace);
                var cape = EquipmentCatalog.Get(GameSave.EquippedCape);
                var helm = EquipmentCatalog.Get(GameSave.EquippedHelm);
                string Line(EquipmentDef def, string empty)
                {
                    if (def.Id == EquipmentId.None) return empty;
                    var jewels = GameSave.JewelsOn(def.Id);
                    var bonus = jewels > 0 ? $" +{jewels * 10}%" : "";
                    return $"{def.DisplayName} ({EquipmentCatalog.Describe(def)}{bonus})";
                }
                EquipmentCatalog.CountOwned(out var common, out var rare, out var relic);
                _equipmentStatusText.text =
                    $"Equipped  ·  {Line(ring, "No ring")}  ·  {Line(neck, "No necklace")}\n"
                    + $"{Line(cape, "No cape")}  ·  {Line(helm, "No helm")}\n"
                    + $"Owned {common + rare + relic}/{EquipmentCatalog.All.Length}  ·  {common} common  ·  {rare} rare  ·  {relic} relic  ·  Ash Jewels {GameSave.AshJewels}\n"
                    + EquipmentCatalog.GetActiveSetLine();
            }

            if (_rummageButton != null)
            {
                var rummageLabel = _rummageButton.GetComponentInChildren<Text>();
                if (rummageLabel != null)
                    rummageLabel.text = $"Rummage\n{EquipmentCatalog.RummageCost:N0} gold";
            }

            // Button order: No Ring/Necklace/Cape/Helm, then catalog All in order.
            var buttonIndex = 0;
            RefreshEquipButton(GetEquipButton(buttonIndex++), EquipmentId.None, EquipmentSlot.Ring, "No Ring");
            RefreshEquipButton(GetEquipButton(buttonIndex++), EquipmentId.None, EquipmentSlot.Necklace, "No Necklace");
            RefreshEquipButton(GetEquipButton(buttonIndex++), EquipmentId.None, EquipmentSlot.Cape, "No Cape");
            RefreshEquipButton(GetEquipButton(buttonIndex++), EquipmentId.None, EquipmentSlot.Helm, "No Helm");

            foreach (var def in EquipmentCatalog.All)
                RefreshEquipButton(GetEquipButton(buttonIndex++), def.Id, def.Slot, def.DisplayName);
        }

        Button GetEquipButton(int index)
        {
            if (index < 0 || index >= _equipmentButtons.Count) return null;
            return _equipmentButtons[index];
        }

        static void RefreshEquipButton(Button button, EquipmentId id, EquipmentSlot slot, string baseLabel)
        {
            if (button == null) return;

            var owned = id == EquipmentId.None || GameSave.OwnsEquipment(id);
            var equipped = id == EquipmentId.None
                ? GetEquippedInSlot(slot) == EquipmentId.None
                : GetEquippedInSlot(slot) == id;

            button.interactable = owned;
            var image = button.GetComponent<Image>();
            if (image != null)
            {
                if (!owned)
                    image.color = new Color(0.25f, 0.25f, 0.28f, 0.7f);
                else if (equipped)
                    image.color = new Color(0.28f, 0.5f, 0.32f, 0.98f);
                else
                    image.color = new Color(0.2f, 0.35f, 0.55f, 0.95f);
            }

            var label = button.GetComponentInChildren<Text>();
            if (label == null) return;
            var icon = EnsureEquipIcon(button);

            if (id == EquipmentId.None)
            {
                label.text = baseLabel;
                label.rectTransform.anchoredPosition = Vector2.zero;
                label.rectTransform.sizeDelta = new Vector2(150f, 72f);
                if (icon != null) icon.enabled = false;
                return;
            }

            var def = EquipmentCatalog.Get(id);
            var rarity = EquipmentCatalog.RarityLabel(def.Rarity);
            if (!owned)
            {
                label.text = $"???\n{rarity} · Find in survival";
                if (icon != null) icon.enabled = false;
            }
            else
            {
                var jewels = GameSave.JewelsOn(id);
                var jewel = jewels > 0 ? $" · {jewels}/{GameSave.AshJewelMaxPerItem}" : "";
                label.text = equipped
                    ? $"{def.DisplayName} ✓\n{rarity} · {EquipmentCatalog.Describe(def)}{jewel}"
                    : $"{def.DisplayName}\n{rarity} · {EquipmentCatalog.Describe(def)}{jewel}";
                if (icon != null)
                {
                    icon.sprite = EquipmentCatalog.GetIcon(id);
                    icon.enabled = icon.sprite != null;
                    icon.color = Color.white;
                }
            }

            label.rectTransform.anchoredPosition = new Vector2(14f, 0f);
            label.rectTransform.sizeDelta = new Vector2(140f, 72f);
            label.fontSize = 15;
        }

        static Image EnsureEquipIcon(Button button)
        {
            if (button == null) return null;
            var existing = button.transform.Find("EquipIcon");
            if (existing != null) return existing.GetComponent<Image>();
            var go = new GameObject("EquipIcon");
            go.transform.SetParent(button.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(6f, 0f);
            rect.sizeDelta = new Vector2(28f, 28f);
            var image = go.AddComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            return image;
        }

        static EquipmentId GetEquippedInSlot(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.Ring => GameSave.EquippedRing,
            EquipmentSlot.Necklace => GameSave.EquippedNecklace,
            EquipmentSlot.Cape => GameSave.EquippedCape,
            EquipmentSlot.Helm => GameSave.EquippedHelm,
            _ => EquipmentId.None
        };

        public void OpenEquipmentChest()
        {
            CloseAllHubPanels();
            RefreshEquipmentPanel();
            if (_equipmentPanel != null)
            {
                _equipmentPanel.SetActive(true);
                SparkleBurst.Play(_equipmentPanel.transform, new Vector2(0f, 200f), 10);
            }
        }

        /// <summary>Camp jewelcrafter. Sockets stay off the chest so equipping a piece does not spend a jewel.</summary>
        public void OpenJewelcrafter()
        {
            CloseAllHubPanels();
            RefreshJewelPanel();
            if (_jewelPanel != null)
                _jewelPanel.SetActive(true);
        }

        GameObject BuildJewelPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "JewelPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Jewelcrafter", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0f, 316f), new Vector2(760f, 48f));
            _jewelBody = CreateText(panel.transform, "", 20, TextAnchor.MiddleCenter, new Vector2(0f, 258f), new Vector2(780f, 64f));
            _jewelBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            _jewelBody.color = new Color(0.95f, 0.92f, 0.82f);

            var scroll = HubLayout.CreateVerticalScroll(panel.transform, new Vector2(-16f, -36f), new Vector2(740f, 430f), 1600f);
            var scrollbar = CreateSideScrollbar(panel.transform, new Vector2(386f, -36f), 430f);
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            var content = scroll.content;
            var column = content.gameObject.AddComponent<VerticalLayoutGroup>();
            column.spacing = 8f;
            column.padding = new RectOffset(8, 8, 4, 12);
            column.childAlignment = TextAnchor.UpperCenter;
            column.childControlWidth = true;
            column.childControlHeight = true;
            column.childForceExpandWidth = true;
            column.childForceExpandHeight = false;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _jewelButtons.Clear();
            _jewelLabels.Clear();
            _jewelIds.Clear();
            AddJewelSection(content, "Rings", EquipmentSlot.Ring);
            AddJewelSection(content, "Necklaces", EquipmentSlot.Necklace);
            AddJewelSection(content, "Capes", EquipmentSlot.Cape);
            AddJewelSection(content, "Helms", EquipmentSlot.Helm);

            CreateButton(panel.transform, "Close", new Vector2(0f, HubLayout.FooterCenterY), () =>
            {
                if (_jewelPanel != null) _jewelPanel.SetActive(false);
            }, large: true);
            panel.SetActive(false);
            return panel;
        }

        void AddJewelSection(Transform content, string title, EquipmentSlot slot)
        {
            var header = CreateText(content, title, 22, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(680f, 32f));
            header.fontStyle = FontStyle.Bold;
            header.color = new Color(1f, 0.9f, 0.7f);
            var headerElement = header.gameObject.AddComponent<LayoutElement>();
            headerElement.preferredHeight = 32f;
            headerElement.minHeight = 32f;

            foreach (var def in EquipmentCatalog.All)
            {
                if (def.Slot != slot) continue;
                var id = def.Id;
                var button = CreateButton(
                    content,
                    def.DisplayName,
                    Vector2.zero,
                    () => SocketJewel(id),
                    size: new Vector2(680f, 72f));
                var element = button.gameObject.AddComponent<LayoutElement>();
                element.preferredHeight = 72f;
                element.minHeight = 72f;
                var label = button.GetComponentInChildren<Text>();
                if (label != null)
                    label.fontSize = 18;
                _jewelButtons.Add(button);
                _jewelLabels.Add(label);
                _jewelIds.Add(id);
            }
        }

        void RefreshJewelPanel()
        {
            if (_jewelBody != null)
            {
                _jewelBody.text =
                    "Each jewel adds 10% to that piece, up to 5. The bonus applies while you wear it.\n"
                    + $"Unspent Ash Jewels: {GameSave.AshJewels}";
            }

            for (var i = 0; i < _jewelIds.Count; i++)
            {
                var id = _jewelIds[i];
                var button = _jewelButtons[i];
                var label = _jewelLabels[i];
                if (button == null || label == null) continue;
                var def = EquipmentCatalog.Get(id);
                var owned = GameSave.OwnsEquipment(id);
                if (!owned)
                {
                    label.text = $"{def.DisplayName}\nNot owned yet";
                    button.interactable = false;
                    continue;
                }

                var set = GameSave.JewelsOn(id);
                var full = set >= GameSave.AshJewelMaxPerItem;
                var worn = GetEquippedInSlot(def.Slot) == id ? " · worn" : "";
                label.text = full
                    ? $"{def.DisplayName}{worn}\n{set}/5 jewels · +{set * 10}% · full"
                    : $"{def.DisplayName}{worn}\n{set}/5 jewels · +{set * 10}% · set one jewel";
                button.interactable = !full && GameSave.AshJewels > 0;
            }
        }

        void SocketJewel(EquipmentId id)
        {
            if (!GameSave.OwnsEquipment(id))
            {
                ShowCampQuestToast("You do not own that piece yet.");
                return;
            }

            var def = EquipmentCatalog.Get(id);
            if (GameSave.AshJewels <= 0)
            {
                ShowCampQuestToast("No Ash Jewels. They drop in the Ashstair.");
                RefreshJewelPanel();
                return;
            }

            if (!GameSave.TrySocketJewel(id))
            {
                ShowCampQuestToast($"{def.DisplayName} already holds 5 Ash Jewels.");
                RefreshJewelPanel();
                return;
            }

            var set = GameSave.JewelsOn(id);
            ShowCampQuestToast($"Ash Jewel set in {def.DisplayName} ({set}/5, +{set * 10}%).");
            RefreshJewelPanel();
            RefreshEquipmentPanel();
        }

        void CloseAllHubPanels()
        {
            if (_shopPanel != null) _shopPanel.SetActive(false);
            if (_loadoutPanel != null) _loadoutPanel.SetActive(false);
            if (_weaponPathPanel != null) _weaponPathPanel.SetActive(false);
            if (_statsPanel != null) _statsPanel.SetActive(false);
            if (_achievementsPanel != null) _achievementsPanel.SetActive(false);
            if (_mapPanel != null) _mapPanel.SetActive(false);
            if (_campfirePanel != null) _campfirePanel.SetActive(false);
            if (_equipmentPanel != null) _equipmentPanel.SetActive(false);
            if (_jewelPanel != null) _jewelPanel.SetActive(false);
            if (_questPanel != null) _questPanel.SetActive(false);
            if (_heroTalentPanel != null) _heroTalentPanel.SetActive(false);
            if (_settingsPanel != null && _settingsPanel.activeSelf)
                CloseSettings();
            else if (_settingsPanel != null)
                _settingsPanel.SetActive(false);
            if (_prestigePanel != null) _prestigePanel.SetActive(false);
        }

        GameObject BuildQuestPanel(Transform parent)
        {
            // Taller dialogue so title/status/log/body/actions/close stay inside the frame.
            var panel = CreateDialogPanel(parent, "QuestPanel", Vector2.zero, new Vector2(1040f, 720f), ArtLibrary.ShopUi);

            // Square stone frame so the 64×64 talk portrait fills without curved gaps.
            var frameGo = new GameObject("PortraitFrame");
            frameGo.transform.SetParent(panel.transform, false);
            var frameRect = frameGo.AddComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0.5f, 0.5f);
            frameRect.anchorMax = new Vector2(0.5f, 0.5f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.anchoredPosition = new Vector2(-310f, 70f);
            frameRect.sizeDelta = new Vector2(280f, 280f);
            var frameImage = frameGo.AddComponent<Image>();
            if (StoneUi.ButtonSquare != null)
            {
                frameImage.sprite = StoneUi.ButtonSquare;
                frameImage.type = Image.Type.Sliced;
                frameImage.pixelsPerUnitMultiplier = 1f;
            }
            else if (StoneUi.ListFrame != null)
            {
                frameImage.sprite = StoneUi.ListFrame;
                frameImage.type = Image.Type.Sliced;
            }
            else
            {
                frameImage.color = new Color(0.35f, 0.28f, 0.22f, 0.95f);
            }

            _questPortraitFrame = frameGo;

            var portraitGo = new GameObject("QuestPortrait");
            portraitGo.transform.SetParent(frameGo.transform, false);
            var portraitRect = portraitGo.AddComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.5f, 0.5f);
            portraitRect.anchorMax = new Vector2(0.5f, 0.5f);
            portraitRect.pivot = new Vector2(0.5f, 0.5f);
            portraitRect.anchoredPosition = Vector2.zero;
            portraitRect.sizeDelta = new Vector2(240f, 240f);
            _questPortraitImage = portraitGo.AddComponent<Image>();
            _questPortraitImage.sprite = MedievalNpcLibrary.Portrait(MedievalNpcLibrary.Cast.Thalor)
                ?? ArtLibrary.WizardPortrait;
            _questPortraitImage.preserveAspect = true;
            _questPortraitImage.raycastTarget = false;

            _questTitleText = CreateText(
                panel.transform,
                "Quest",
                34,
                TextAnchor.MiddleCenter,
                new Vector2(150f, 280f),
                new Vector2(540f, 44f));
            _questTitleText.alignment = TextAnchor.MiddleLeft;

            _questStatusText = CreateText(
                panel.transform,
                "",
                18,
                TextAnchor.MiddleCenter,
                new Vector2(150f, 232f),
                new Vector2(540f, 28f));
            _questStatusText.alignment = TextAnchor.MiddleLeft;
            _questStatusText.color = new Color(1f, 0.9f, 0.55f);

            _questLogText = CreateText(
                panel.transform,
                "",
                16,
                TextAnchor.MiddleCenter,
                new Vector2(150f, 175f),
                new Vector2(540f, 70f));
            _questLogText.alignment = TextAnchor.UpperLeft;
            _questLogText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _questLogText.verticalOverflow = VerticalWrapMode.Truncate;
            _questLogText.color = new Color(0.75f, 0.82f, 0.9f);

            _questBodyText = CreateText(
                panel.transform,
                "",
                22,
                TextAnchor.MiddleCenter,
                new Vector2(150f, -8f),
                new Vector2(540f, 248f));
            _questBodyText.alignment = TextAnchor.UpperLeft;
            _questBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _questBodyText.verticalOverflow = VerticalWrapMode.Truncate;
            _questBodyText.color = new Color(0.94f, 0.96f, 0.98f);

            // Primary actions on one row; Maps/Shop + Close on the next (keeps Close inside the frame).
            _questAcceptButton = CreateButton(panel.transform, "Accept", new Vector2(-130f, -175f), AcceptFocusedQuest);
            _questTurnInButton = CreateButton(panel.transform, "Turn In", new Vector2(130f, -175f), TurnInFocusedQuest);
            _questNextButton = CreateButton(panel.transform, "Next Task", new Vector2(390f, -175f), CycleQuestFocus);
            _questMapsButton = CreateButton(panel.transform, "Maps", new Vector2(-160f, -250f), OpenMapSelectFromQuest, large: true);
            _questAcceptLabel = _questAcceptButton.GetComponentInChildren<Text>();
            _questTurnInLabel = _questTurnInButton.GetComponentInChildren<Text>();
            CreateButton(panel.transform, "Close", new Vector2(160f, -250f), () => panel.SetActive(false), large: true);

            panel.SetActive(false);
            return panel;
        }

        /// <summary>Archmage Thalor — pendant, gate, and crow while still hunting.</summary>
        public void OpenQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.GetThalorQuestIds(), QuestCatalog.GrandWizardsPeril.Id);
        }

        /// <summary>Ashen Seer Corvin — crow, omen, shade, Ash Crown.</summary>
        public void OpenCorvinQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.CorvinQuestIds, QuestId.AshCrownRising);
        }

        /// <summary>Sir Aldric — Ironvault greatsword quest.</summary>
        public void OpenKnightQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.KnightQuestIds, QuestId.KnightsBestFriend);
        }

        /// <summary>Sister Lyra — Silent Ossuary vigil.</summary>
        public void OpenLyraQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.LyraQuestIds, QuestId.LyraVigil);
        }

        /// <summary>Pyre-keeper Bram — the second road after the gift.</summary>
        public void OpenBram()
        {
            OpenQuestGiverWithPool(QuestCatalog.BramQuestIds, QuestId.BramsRoad);
        }

        /// <summary>Warden Sable — Cinderfen report and the fen gate.</summary>
        public void OpenSable()
        {
            OpenQuestGiverWithPool(QuestCatalog.SableQuestIds, QuestId.SablesFen);
        }

        /// <summary>Cantor Iseult — the nave verse and the choir silence.</summary>
        public void OpenIseult()
        {
            OpenQuestGiverWithPool(QuestCatalog.IseultQuestIds, QuestId.IseultsVerse);
        }

        /// <summary>Scout Kael — Emberwilds recon / flank side quests.</summary>
        public void OpenKaelQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.KaelQuestIds, QuestId.KaelsRecon);
        }

        /// <summary>
        /// Mira the Outfitter: stock quest when open; otherwise shop.
        /// Quest panel Shop shortcut stays available while Mira's Stock is active.
        /// </summary>
        public void OpenMira()
        {
            if (QuestCatalog.HasOpenWork(QuestCatalog.MiraQuestIds))
            {
                OpenMiraQuestGiver();
                return;
            }

            OpenShop();
        }

        public void OpenMiraQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.MiraQuestIds, QuestId.MirasStock);
        }

        /// <summary>Herbalist Nessa — Warded Halls salve side quest.</summary>
        public void OpenNessaQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.NessaQuestIds, QuestId.NessasSalve);
        }

        /// <summary>Smith Garrick — Ironvault anvil side quest.</summary>
        public void OpenGarrickQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.GarrickQuestIds, QuestId.GarricksAnvil);
        }

        /// <summary>Cartographer Tove — Silent Ossuary chart side quest.</summary>
        public void OpenToveQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.ToveQuestIds, QuestId.TovesChart);
        }

        /// <summary>
        /// Captain Bren: briefing when Endless Front quest is open; otherwise map select.
        /// </summary>
        public void OpenBren()
        {
            if (QuestCatalog.HasOpenWork(QuestCatalog.BrenQuestIds))
            {
                OpenBrenQuestGiver();
                return;
            }

            OpenMapSelect();
        }

        public void OpenBrenQuestGiver()
        {
            OpenQuestGiverWithPool(QuestCatalog.BrenQuestIds, QuestId.BrensWatch);
        }

        /// <summary>Vesper — 450,000 gold for the Necromancer.</summary>
        public void OpenVesper()
        {
            OpenQuestGiverWithPool(QuestCatalog.VesperQuestIds, QuestId.VespersPrice);
        }

        void OpenMapSelectFromQuest()
        {
            if (_questPanelFocusId == QuestId.MirasStock || _questPanelFocusId == QuestId.MirasWardrobe)
            {
                OpenShop();
                return;
            }

            OpenMapSelect();
        }

        void OpenQuestGiverWithPool(QuestId[] pool, QuestId fallbackId)
        {
            _questPanelPool = pool ?? Array.Empty<QuestId>();
            if (!QuestCatalog.HasOpenWork(_questPanelPool))
            {
                _questIdleGreeting = true;
                _questPanelFocusId = _questPanelPool.Length > 0 ? _questPanelPool[0] : fallbackId;
                PresentQuestPanel();
                return;
            }

            _questIdleGreeting = false;
            if (!QuestCatalog.TryGetPrimaryOpenQuest(pool, out var def, out _))
            {
                if (!QuestCatalog.TryGet(fallbackId, out def))
                    def = QuestCatalog.GrandWizardsPeril;
            }

            OpenQuestDialogue(def.Id);
        }

        /// <summary>Open the quest panel focused on a specific quest id.</summary>
        public void OpenQuestDialogue(QuestId questId)
        {
            _questIdleGreeting = false;
            _questPanelFocusId = questId;
            // Always bind the giver pool to the focused quest (chip / external opens used to fall back to Thalor).
            if (_questPanelPool == null || _questPanelPool.Length == 0
                || System.Array.IndexOf(_questPanelPool, questId) < 0)
            {
                _questPanelPool = QuestCatalog.GetQuestPoolFor(questId);
            }

            PresentQuestPanel();
        }

        void PresentQuestPanel()
        {
            RefreshGold();
            CloseAllHubPanels();
            RefreshQuestPanel();
            if (_questPanel != null)
            {
                _questPanel.SetActive(true);
                var sparkleX = _questIdleGreeting ? -300f : QuestCatalog.UsesQuestPortrait(_questPanelFocusId) ? -300f : 0f;
                SparkleBurst.Play(_questPanel.transform, new Vector2(sparkleX, 40f), 8);
            }
        }

        void CycleQuestFocus()
        {
            if (_questPanelPool == null || _questPanelPool.Length <= 1) return;
            var start = Array.IndexOf(_questPanelPool, _questPanelFocusId);
            if (start < 0) start = 0;
            for (var step = 1; step <= _questPanelPool.Length; step++)
            {
                var next = _questPanelPool[(start + step) % _questPanelPool.Length];
                if (QuestCatalog.GetProgress(next) == QuestProgress.Locked) continue;
                _questPanelFocusId = next;
                RefreshQuestPanel();
                return;
            }
        }

        void RefreshQuestPanel()
        {
            if (_questIdleGreeting)
            {
                ShowIdleQuestGreeting();
                return;
            }

            if (!QuestCatalog.TryGet(_questPanelFocusId, out var def))
                def = QuestCatalog.GrandWizardsPeril;

            var progress = QuestCatalog.GetProgress(def.Id);
            var showPortrait = QuestCatalog.UsesQuestPortrait(def.Id);
            if (_questPortraitFrame != null)
                _questPortraitFrame.SetActive(showPortrait);

            if (showPortrait)
            {
                if (_questPortraitImage != null)
                {
                    _questPortraitImage.sprite = MedievalNpcLibrary.Portrait(PortraitCastForQuest(def.Id))
                        ?? ArtLibrary.WizardPortrait;
                    _questPortraitImage.enabled = true;
                }
            }
            else if (_questPortraitImage != null)
            {
                _questPortraitImage.enabled = false;
            }

            var textX = showPortrait ? 150f : 0f;
            var textW = showPortrait ? 540f : 920f;
            if (_questTitleText != null)
            {
                _questTitleText.text = def.Title;
                var titleRect = _questTitleText.rectTransform;
                titleRect.anchoredPosition = new Vector2(textX, 280f);
                titleRect.sizeDelta = new Vector2(textW, 44f);
            }

            if (_questStatusText != null)
            {
                var rewardSuffix = QuestCatalog.RewardSummary(def);
                _questStatusText.text = progress switch
                {
                    QuestProgress.Available => $"Available  ·  Reward: {rewardSuffix}",
                    QuestProgress.Active => def.Id == QuestId.EmberTithe
                        ? QuestCatalog.EmberTitheProgressLine()
                        : def.Id == QuestId.VespersPrice
                            ? QuestCatalog.VespersPriceProgressLine()
                        : string.IsNullOrEmpty(def.ActiveStatusHint)
                            ? "In progress"
                            : def.ActiveStatusHint,
                    QuestProgress.ReadyToTurnIn => $"Ready to turn in  ·  Reward: {rewardSuffix}",
                    QuestProgress.Completed => "Completed",
                    _ => "Locked"
                };
                var statusRect = _questStatusText.rectTransform;
                statusRect.anchoredPosition = new Vector2(textX, 232f);
                statusRect.sizeDelta = new Vector2(textW, 28f);
            }

            var showPoolLog = _questPanelPool != null && _questPanelPool.Length > 1;
            var campDigest = QuestCatalog.BuildCampQuestDigest(def.Id);
            // Thalor without crow (pendant + path only): prefer camp-wide digest so other NPCs stay visible.
            var isThalorSlimPool = _questPanelPool != null
                && _questPanelPool.Length <= 2
                && System.Array.IndexOf(_questPanelPool, QuestId.GrandWizardsPeril) >= 0;
            var showCampDigest = !string.IsNullOrEmpty(campDigest)
                                 && campDigest.IndexOf('\n') >= 0
                                 && (!showPoolLog || isThalorSlimPool);
            if (_questLogText != null)
            {
                if (showCampDigest)
                    _questLogText.text = campDigest;
                else if (showPoolLog)
                    _questLogText.text = QuestCatalog.BuildQuestLog(_questPanelPool, def.Id);
                else
                    _questLogText.text = string.Empty;

                var showLog = !string.IsNullOrEmpty(_questLogText.text);
                _questLogText.gameObject.SetActive(showLog);
                var logRect = _questLogText.rectTransform;
                logRect.anchoredPosition = new Vector2(textX, 175f);
                logRect.sizeDelta = new Vector2(textW, showCampDigest ? 78f : 56f);
            }

            if (_questBodyText != null)
            {
                _questBodyText.text = QuestCatalog.GetQuestBodyText(def.Id, progress);
                var bodyRect = _questBodyText.rectTransform;
                var showLog = showPoolLog || showCampDigest;
                // Keep body above the action row (y=-175); truncate instead of overflowing into buttons.
                var bodyY = showLog ? -4f : 28f;
                var bodyH = showLog ? 230f : 280f;
                bodyRect.anchoredPosition = new Vector2(textX, bodyY);
                bodyRect.sizeDelta = new Vector2(textW, bodyH);
            }

            var canAccept = progress == QuestProgress.Available;
            var canTurnIn = progress == QuestProgress.ReadyToTurnIn;
            var canCycle = _questPanelPool != null && _questPanelPool.Length > 1;
            // Maps shortcut while briefing Endless Front quests (Bren or Corvin).
            // Mira reuses the same button as "Shop" so outfitter stays reachable mid-quest.
            var showFrontMaps = def.Id == QuestId.BrensWatch
                || def.Id == QuestId.BrensLongWatch
                || def.Id == QuestId.CorvinsOmen
                || def.Id == QuestId.CorvinsShade
                || def.Id == QuestId.AshCrownRising;
            var showMiraShop = def.Id == QuestId.MirasStock || def.Id == QuestId.MirasWardrobe;
            var showSideButton = showFrontMaps || showMiraShop;
            if (_questAcceptButton != null)
            {
                _questAcceptButton.gameObject.SetActive(canAccept);
                _questAcceptButton.interactable = canAccept;
            }

            if (_questTurnInButton != null)
            {
                _questTurnInButton.gameObject.SetActive(canTurnIn);
                _questTurnInButton.interactable = canTurnIn;
            }

            if (_questNextButton != null)
            {
                _questNextButton.gameObject.SetActive(canCycle);
                _questNextButton.interactable = canCycle;
            }

            if (_questMapsButton != null)
            {
                _questMapsButton.gameObject.SetActive(showSideButton);
                _questMapsButton.interactable = showSideButton;
                var mapsLabel = _questMapsButton.GetComponentInChildren<Text>();
                if (mapsLabel != null)
                    mapsLabel.text = showMiraShop ? "Shop" : "Maps";
            }

            if (_questAcceptLabel != null) _questAcceptLabel.text = "Accept";
            if (_questTurnInLabel != null) _questTurnInLabel.text = "Turn In";
        }

        void ShowIdleQuestGreeting()
        {
            var sample = _questPanelPool != null && _questPanelPool.Length > 0
                ? _questPanelPool[0]
                : _questPanelFocusId;
            var giver = QuestCatalog.GetPoolGiverName(_questPanelPool);
            if (_questPortraitFrame != null)
                _questPortraitFrame.SetActive(true);
            if (_questPortraitImage != null)
            {
                _questPortraitImage.sprite = MedievalNpcLibrary.Portrait(PortraitCastForQuest(sample))
                    ?? ArtLibrary.WizardPortrait;
                _questPortraitImage.enabled = true;
            }

            const float textX = 150f;
            const float textW = 540f;
            if (_questTitleText != null)
            {
                _questTitleText.text = giver;
                var titleRect = _questTitleText.rectTransform;
                titleRect.anchoredPosition = new Vector2(textX, 280f);
                titleRect.sizeDelta = new Vector2(textW, 44f);
            }

            if (_questStatusText != null)
            {
                _questStatusText.text = "No open tasks";
                var statusRect = _questStatusText.rectTransform;
                statusRect.anchoredPosition = new Vector2(textX, 232f);
                statusRect.sizeDelta = new Vector2(textW, 28f);
            }

            if (_questLogText != null)
            {
                _questLogText.text = string.Empty;
                _questLogText.gameObject.SetActive(false);
            }

            if (_questBodyText != null)
            {
                _questBodyText.text = QuestCatalog.GetIdleGreeting(_questPanelPool);
                var bodyRect = _questBodyText.rectTransform;
                bodyRect.anchoredPosition = new Vector2(textX, 40f);
                bodyRect.sizeDelta = new Vector2(textW, 260f);
            }

            if (_questAcceptButton != null) _questAcceptButton.gameObject.SetActive(false);
            if (_questTurnInButton != null) _questTurnInButton.gameObject.SetActive(false);
            if (_questNextButton != null) _questNextButton.gameObject.SetActive(false);
            if (_questMapsButton != null) _questMapsButton.gameObject.SetActive(false);
        }

        void AcceptFocusedQuest()
        {
            if (!QuestCatalog.TryAccept(_questPanelFocusId)) return;
            RefreshGold();
            RefreshQuestPanel();
        }

        void TurnInFocusedQuest()
        {
            var questId = _questPanelFocusId;
            if (!QuestCatalog.TryTurnIn(questId, out var gold)) return;
            RefreshGold();
            RefreshQuestPanel();
            if (gold > 0)
                SparkleBurst.Play(_questPanel != null ? _questPanel.transform : transform, new Vector2(120f, 0f), 12);
            if (questId == QuestId.KnightsBestFriend && GameSave.FlameEnchantUnlocked)
                SparkleBurst.Play(_questPanel != null ? _questPanel.transform : transform, new Vector2(-120f, 40f), 10);
            if (questId == QuestId.BrensWatch
                && QuestCatalog.GetProgress(QuestId.CorvinsOmen) == QuestProgress.Available)
            {
                ShowCampQuestToast("The dead stir — talk to Corvin by the treeline (Corvin's Omen).");
            }
            else if (questId == QuestId.CorvinsOmen
                     && QuestCatalog.GetProgress(QuestId.CorvinsShade) == QuestProgress.Available)
            {
                ShowCampQuestToast("A shade tore free — talk to Corvin (Corvin's Shade).");
            }
            else if (questId == QuestId.CorvinsShade
                     && QuestCatalog.GetProgress(QuestId.AshCrownRising) == QuestProgress.Available)
            {
                ShowCampQuestToast("The Ash Crown stirs — talk to Corvin (Ash Crown Rising).");
            }
            else if (questId == QuestId.AshCrownRising)
            {
                ShowCampQuestToast("Ash Crown answered — Altair unlocked in Loadout (Fateful power, no AOE).");
            }
            else if (questId == QuestId.EmberTithe && GameSave.ElementalistUnlocked)
            {
                ShowCampQuestToast("Elementalist unlocked — choose it in Build Loadout. A staff, and all three elements.");
            }
            else if (questId == QuestId.VespersPrice && GameSave.NecromancerUnlocked)
            {
                ShowCampQuestToast("Necromancer unlocked — choose it in Build Loadout. Shadowbolts every 1.5s, and every 5 kills raises a minion.");
            }
            else if (questId == QuestId.MirasWardrobe)
                ShowCampQuestToast("+10% to Road Cape while you wear it.");
            else if (questId == QuestId.NessasLongBrew)
                ShowCampQuestToast("+10% to Wanderer Cape while you wear it.");
            else if (questId == QuestId.GarricksEdge)
                ShowCampQuestToast("+10% to Silver Signet while you wear it.");
            else if (questId == QuestId.TovesDepths)
                ShowCampQuestToast("+10% to Pathfinder Hood while you wear it.");
            else if (questId == QuestId.BrensLongWatch)
                ShowCampQuestToast("+10% to Bat Cape while you wear it.");
        }


        void EnterSurvival(SurvivalMapKind mapKind)
        {
            if (mapKind == SurvivalMapKind.Inside && !GameSave.InsideMapUnlocked) return;
            if (mapKind == SurvivalMapKind.Dungeon && !GameSave.DungeonMapUnlocked) return;
            if (mapKind == SurvivalMapKind.Crypt && !GameSave.CryptMapUnlocked) return;
            if (mapKind == SurvivalMapKind.Cinderfen && !GameSave.CinderfenMapUnlocked) return;
            if (mapKind == SurvivalMapKind.HollowChoir && !GameSave.HollowChoirMapUnlocked) return;
            if (mapKind == SurvivalMapKind.Unlimited && !GameSave.UnlimitedMapUnlocked) return;

            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.SurvivalMap = mapKind;
            GameSessionContext.SelectedHero = PlayableHero.RollZy;
            GameSessionContext.SelectedClass = GameSave.SelectedClass;
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.CarryRound = 0;
            // Every map starts a fresh run at round 1 (StartingRound 0 → ++).
            GameSessionContext.StartingRound = 0;
            GameSessionContext.RunSnapshot = default;
            _shopPanel.SetActive(false);
            _loadoutPanel.SetActive(false);
            _statsPanel.SetActive(false);
            _achievementsPanel.SetActive(false);
            CloseAllHubPanels();
            GameFactory.LoadScene(GameScenes.SurvivalArena);
        }

        public static void EnterStackedFront()
        {
            if (!StackedFrontCatalog.ContentReady) return;
            if (!GameSave.UnlimitedMapUnlocked) return;

            GameSessionContext.ClearPendingNextMap();
            GameSessionContext.SurvivalMap = SurvivalMapKind.StackedFront;
            GameSessionContext.SelectedHero = PlayableHero.RollZy;
            GameSessionContext.SelectedClass = GameSave.SelectedClass;
            GameSessionContext.FreshSurvivalRun = true;
            GameSessionContext.StartingRound = 0;
            GameSessionContext.CarryRound = 0;
            GameSessionContext.RunSnapshot = default;
            GameFactory.LoadScene(GameScenes.SurvivalArena);
        }


        public void OpenStats()
        {
            RefreshStats();
            CloseAllHubPanels();
            _statsPanel.SetActive(true);
        }

        public void OpenAchievements()
        {
            // Retroactively grant arsenal achievements if progress already unlocked the tiers.
            Achievements.EvaluateKillAchievements();
            Achievements.EvaluateWeaponTierAchievements();
            Achievements.EvaluateCollectionAchievements();
            Achievements.GrantEarnedEquipment();
            RefreshAchievements();
            CloseAllHubPanels();
            _achievementsPanel.SetActive(true);
        }

        void RefreshAchievements()
        {
            if (_achievementCountText != null)
                _achievementCountText.text =
                    $"Unlocked {Achievements.UnlockedCount}/{Achievements.All.Count}  ·  +{Achievements.CompletionGoldReward} gold each";

            foreach (var row in _achievementRows)
            {
                var unlocked = Achievements.IsUnlocked(row.Id);
                if (row.Background != null)
                {
                    row.Background.color = unlocked
                        ? new Color(0.35f, 0.72f, 0.42f, 1f)
                        : new Color(0.42f, 0.44f, 0.48f, 0.82f);
                }

                if (row.TitleText != null)
                {
                    row.TitleText.text = unlocked
                        ? Achievements.GetDef(row.Id).Title
                        : $"???  {Achievements.GetDef(row.Id).Title}";
                    row.TitleText.color = unlocked ? Color.white : new Color(0.78f, 0.8f, 0.84f);
                }

                if (row.DescText != null)
                {
                    row.DescText.text = Achievements.GetDef(row.Id).Description;
                    row.DescText.color = unlocked
                        ? new Color(0.92f, 0.96f, 0.98f)
                        : new Color(0.62f, 0.66f, 0.7f);
                }
            }
        }

        void RefreshStats()
        {
            if (_statsBodyText == null) return;

            var selected = GameSave.SelectedClass;
            var className = GetClassDisplayName(selected);
            var baseDamage = 10f * GameSave.DamageMultiplier * EquipmentCatalog.CombinedDamageMultiplier()
                * WeaponCatalog.DamageMultiplier(selected);
            if (selected == PlayerClass.Bowman) baseDamage *= 1.4f;
            else if (selected == PlayerClass.Spearman) baseDamage *= 1.15f;
            else if (selected == PlayerClass.Samurai) baseDamage *= 0.7f;
            else if (selected == PlayerClass.Paladin) baseDamage *= 0.7f;
            var moveSpeed = TapMovement.DefaultBaseSpeed * GameSave.SpeedMultiplier
                            * EquipmentCatalog.CombinedMoveSpeedMultiplier();
            var maxHp = GameSave.MaxHp + EquipmentCatalog.CombinedBonusMaxHp();
            var movementLabel = GameSave.UsesJoystickMovement ? "Joystick" : "Tap / Hold";
            var rangeMul = StatCaps.ScaleAttackRangeMultiplier(selected, GameSave.AttackRangeMultiplier);

            var attackMode = GameSave.GetSelectedAttackMode(selected);
            var technique = AttackModeCatalog.GetLabel(attackMode, selected);
            var weaponBlock = "Weapon: " + WeaponCatalog.GetLoadoutCard(selected);
            if (selected == PlayerClass.Necromancer)
                weaponBlock += "\nShadowbolt every 1.5s. A minion every 5 kills for 30 seconds (max 20, level-up can raise it to 50). A full pack is consumed by a grave champion for 60 seconds. Two champions can stand.";
            _statsBodyText.text =
                "CURRENT BUILD\n" +
                $"Hero: RollZy\n" +
                $"Class: {className}\n" +
                $"Technique: {technique}\n" +
                $"Movement: {movementLabel}\n" +
                $"{weaponBlock}\n" +
                $"Max HP: {maxHp}  ·  Run cap: {Mathf.RoundToInt(StatCaps.RunMaxHp * StatCaps.HpCapMultiplier(selected))}\n" +
                (StatCaps.BaseBlockChance(selected) > 0f
                    ? $"Starts at {StatCaps.BaseBlockChance(selected) * 100f:0}% block and {StatCaps.BaseDamageReduction(selected) * 100f:0}% damage reduction.\n"
                    : "") +
                $"Base Damage: {baseDamage:0.#}\n" +
                $"Move Speed: {moveSpeed:0.##}\n" +
                $"Attack Range: x{rangeMul:0.##}{(StatCaps.UsesFullRangeUpgrades(selected) ? "" : " (melee keeps a quarter of range bonuses)")}\n" +
                $"HP Upgrades: {GameSave.HpUpgradeLevel}   Damage: {GameSave.DamageUpgradeLevel}   Speed: {GameSave.SpeedUpgradeLevel}   Range: {GameSave.RangeUpgradeLevel}\n" +
                $"Whirlwind: {(GameSave.WhirlwindUnlocked ? "Owned" : "Locked")}\n" +
                $"Piercing Shot: {(GameSave.PiercingShotUnlocked ? "Owned" : "Locked")}\n" +
                $"Storm Burst: {(GameSave.StormBurstUnlocked ? "Owned" : "Locked")}\n" +
                $"Frost Tip: {(GameSave.FrostTipUnlocked ? "Owned" : "Locked")}\n" +
                $"Shattering: {(GameSave.ShatteringUnlocked ? "Owned (+40% vs slowed)" : GameSave.DungeonSurvivalCleared ? "Available" : "Clear Ironvault")}\n" +
                $"Flame Enchant: {(GameSave.FlameEnchantUnlocked ? "Owned" : "Sir Aldric quest reward")}\n" +
                $"Gold Magnet: {(GameSave.GoldMagnetUnlocked ? "Owned" : "Locked")}\n" +
                $"Thick Hide: T{GameSave.ThickHideLevel} ({(1f - GameSave.ThickHideDamageTakenMultiplier) * 100f:0}% DR)\n" +
                $"Second Wind: {GameSave.SecondWindMaxCharges} charge(s)/run\n" +
                $"Campfire Blessing: {(GameSave.CampfireBlessingUnlocked ? "Owned" : "Locked")}\n" +
                $"Achievement XP: x{Achievements.AchievementXpMultiplier:0.##}\n" +
                $"Silent Ossuary: {(GameSave.CryptMapUnlocked ? "Unlocked" : "Locked")}\n" +
                $"Endless Front: {(GameSave.UnlimitedMapUnlocked ? "Unlocked" : GameSave.HasPrestiged ? "Locked · clear Cinderfen round 60 and Hollow Choir round 70" : "Clear Silent Ossuary R50")}\n" +
                $"Ring: {EquipName(GameSave.EquippedRing)}\n" +
                $"Necklace: {EquipName(GameSave.EquippedNecklace)}\n" +
                $"Cape: {EquipName(GameSave.EquippedCape)}\n" +
                $"Helm: {EquipName(GameSave.EquippedHelm)}\n" +
                $"Set: {EquipmentCatalog.GetActiveSetLine()}\n" +
                $"Equip DR: {EquipmentCatalog.CombinedDamageReduction() * 100f:0}%   Equip Block: {EquipmentCatalog.CombinedBlockChance() * 100f:0}%\n" +
                $"Spearman: {(GameSave.SpearmanUnlocked ? "Unlocked" : "Defeat the Emberwilds round 20 boss")}\n" +
                $"Bowman: {(GameSave.BowmanUnlocked ? "Unlocked" : "Clear Warded Halls round 30")}\n" +
                $"Samurai: {(GameSave.SamuraiUnlocked ? "Unlocked" : "Defeat the Ironvault round 40 boss")}\n" +
                $"Magician: {(GameSave.MagicianUnlocked ? "Unlocked" : "Reach Endless Front round 80")}\n" +
                $"Paladin: {(GameSave.PaladinUnlocked ? "Unlocked" : $"{GameSave.EnemiesSincePrestige:N0}/{GameSave.PaladinUnlockKills:N0} enemies")}\n" +
                $"Elementalist: {(GameSave.ElementalistUnlocked ? "Unlocked" : $"{GameSave.Gold:N0}/{GameSave.ElementalistUnlockGold:N0} gold to Thalor")}\n" +
                $"Necromancer: {(GameSave.NecromancerUnlocked ? "Unlocked" : $"{GameSave.Gold:N0}/{GameSave.NecromancerUnlockGold:N0} gold to Vesper")}\n\n" +
                "LIFETIME RECORDS\n" +
                $"Zombie Kills: {GameSave.LifetimeZombieKills}\n" +
                $"Boss Kills: {GameSave.LifetimeBossKills}\n" +
                $"Deaths: {GameSave.LifetimeDeaths}\n" +
                $"Gold Earned: {GameSave.LifetimeGoldEarned}\n" +
                $"Highest Round: {GameSave.HighestRoundReached}\n" +
                $"Ironvault Best: {GameSave.DungeonHighestRoundReached}\n" +
                $"Ossuary Best: {GameSave.CryptHighestRoundReached}\n" +
                $"Cinderfen Best: {GameSave.CinderfenHighestRoundReached}\n" +
                $"Hollow Choir Best: {GameSave.HollowChoirHighestRoundReached}\n" +
                $"Endless Front Best: {GameSave.UnlimitedHighestRoundReached}";
        }

        static string EquipName(EquipmentId id)
        {
            if (id == EquipmentId.None) return "None";
            var def = EquipmentCatalog.Get(id);
            return def.Id != EquipmentId.None ? def.DisplayName : "None";
        }

        public void OpenMapSelect()
        {
            CloseAllHubPanels();
            RefreshMapButtons(_mapPanel);
            _mapPanel.SetActive(true);
        }

        public void OpenCampfireTravel()
        {
            CloseAllHubPanels();
            RefreshMapButtons(_campfirePanel);
            _campfirePanel.SetActive(true);
        }

        static void RefreshMapButtons(GameObject panel)
        {
            if (panel == null) return;
            var recommended = GetRecommendedMap();

            foreach (var tag in panel.GetComponentsInChildren<MapSelectButtonTag>(true))
            {
                if (tag == null) continue;
                var button = tag.GetComponent<Button>();
                if (button == null) continue;
                var recommendedHere = tag.Kind == recommended;

                switch (tag.Kind)
                {
                    case SurvivalMapKind.Outside:
                        button.interactable = true;
                        SetMapCard(
                            tag,
                            "Emberwilds",
                            "The breach feeding the dead. Round 20 opens the halls.",
                            GameSave.InsideMapUnlocked ? "R20 door cleared" : "The halls gate is still ahead.",
                            recommendedHere,
                            locked: false);
                        break;
                    case SurvivalMapKind.Inside:
                    {
                        var unlocked = GameSave.InsideMapUnlocked;
                        button.interactable = unlocked;
                        SetMapCard(
                            tag,
                            "Warded Halls",
                            "Thalor's lost sanctum. Round 30 opens Ironvault.",
                            unlocked
                                ? GameSave.InsideSurvivalCleared ? "Round 30 cleared" : "Hold the sanctum through round 30."
                                : "Locked · clear Emberwilds round 20",
                            unlocked && recommendedHere,
                            !unlocked);
                        break;
                    }
                    case SurvivalMapKind.Dungeon:
                    {
                        var unlocked = GameSave.DungeonMapUnlocked;
                        button.interactable = unlocked;
                        var status = unlocked
                            ? GameSave.DungeonSurvivalCleared
                                ? $"Best R{GameSave.DungeonHighestRoundReached}. Portal cleared."
                                : $"Best R{GameSave.DungeonHighestRoundReached}. Round 40 opens the Ossuary."
                            : "Locked · clear Warded Halls round 30";
                        SetMapCard(tag, "Ironvault", "The holdfast Aldric fled.", status, unlocked && recommendedHere, !unlocked);
                        break;
                    }
                    case SurvivalMapKind.Crypt:
                    {
                        var unlocked = GameSave.CryptMapUnlocked;
                        button.interactable = unlocked;
                        var status = unlocked
                            ? GameSave.CryptSurvivalCleared
                                ? $"Best R{GameSave.CryptHighestRoundReached}. The Minotaur is silenced."
                                : GameSave.HasPrestiged
                                    ? $"Best R{GameSave.CryptHighestRoundReached}. Round 50 opens Cinderfen."
                                    : $"Best R{GameSave.CryptHighestRoundReached}. Round 50 opens the Front."
                            : "Locked · clear Ironvault round 40";
                        SetMapCard(tag, "Silent Ossuary", "The war's graves, pounding to get out.", status, unlocked && recommendedHere, !unlocked);
                        break;
                    }
                    case SurvivalMapKind.Unlimited:
                    {
                        var unlocked = GameSave.UnlimitedMapUnlocked;
                        button.interactable = unlocked;
                        var status = unlocked
                            ? $"Best R{GameSave.UnlimitedHighestRoundReached}. No ending."
                            : GameSave.HasPrestiged
                                ? "Locked · clear Cinderfen round 60 and Hollow Choir round 70"
                                : "Locked · clear Silent Ossuary round 50";
                        SetMapCard(tag, "The Endless Front", "Where the Second War never ended.", status, unlocked && recommendedHere, !unlocked);
                        break;
                    }
                    case SurvivalMapKind.Cinderfen:
                    {
                        var unlocked = GameSave.CinderfenMapUnlocked;
                        button.interactable = unlocked;
                        var status = unlocked
                            ? GameSave.CinderfenSurvivalCleared
                                ? $"Best R{GameSave.CinderfenHighestRoundReached}. Gate cleared."
                                : $"Best R{GameSave.CinderfenHighestRoundReached}. Round 60 opens the choir."
                            : "Locked · clear Silent Ossuary round 50 after the dark gift";
                        SetMapCard(
                            tag,
                            "Cinderfen",
                            "Ash ground past the ossuary. Round 60 opens the choir.",
                            status,
                            unlocked && recommendedHere,
                            !unlocked);
                        break;
                    }
                    case SurvivalMapKind.HollowChoir:
                    {
                        var unlocked = GameSave.HollowChoirMapUnlocked;
                        button.interactable = unlocked;
                        var status = unlocked
                            ? GameSave.HollowChoirSurvivalCleared
                                ? $"Best R{GameSave.HollowChoirHighestRoundReached}. Gate cleared."
                                : $"Best R{GameSave.HollowChoirHighestRoundReached}. Round 70 opens the Front."
                            : "Locked · clear Cinderfen round 60";
                        SetMapCard(
                            tag,
                            "Hollow Choir",
                            "The nave under the graves. Round 70 opens the Front.",
                            status,
                            unlocked && recommendedHere,
                            !unlocked);
                        break;
                    }
                }
            }
        }

        static void SetMapCard(MapSelectButtonTag tag, string title, string blurb, string status, bool recommended, bool locked)
        {
            if (tag.Title != null)
                tag.Title.text = title;
            if (tag.Detail != null)
            {
                var line = recommended ? $"Next up · {status}" : status;
                tag.Detail.text = blurb + "\n" + line;
            }

            var image = tag.GetComponent<Image>();
            if (image == null) return;
            if (locked)
                image.color = new Color(0.22f, 0.22f, 0.26f, 1f);
            else if (recommended)
                image.color = new Color(0.28f, 0.5f, 0.32f, 0.98f);
            else
                image.color = new Color(0.2f, 0.35f, 0.55f, 1f);
        }

        /// <summary>
        /// Next map in the unlock chain the player should play (or Unlimited once fully unlocked).
        /// </summary>
        public static SurvivalMapKind GetRecommendedMap()
        {
            if (!GameSave.InsideMapUnlocked) return SurvivalMapKind.Outside;
            if (!GameSave.DungeonMapUnlocked) return SurvivalMapKind.Inside;
            if (!GameSave.CryptMapUnlocked) return SurvivalMapKind.Dungeon;
            if (!GameSave.HasPrestiged)
                return GameSave.UnlimitedMapUnlocked ? SurvivalMapKind.Unlimited : SurvivalMapKind.Crypt;
            if (!GameSave.CinderfenMapUnlocked) return SurvivalMapKind.Crypt;
            if (!GameSave.CinderfenSurvivalCleared) return SurvivalMapKind.Cinderfen;
            if (!GameSave.HollowChoirSurvivalCleared) return SurvivalMapKind.HollowChoir;
            return SurvivalMapKind.Unlimited;
        }

        Button CreateMapCard(Transform parent, SurvivalMapKind kind, float centerFromTop)
        {
            var button = CreateButton(
                parent,
                SurvivalMapNames.DisplayName(kind),
                Vector2.zero,
                () => EnterSurvival(kind),
                size: new Vector2(720f, 112f));
            var rect = button.GetComponent<RectTransform>();
            HubLayout.PlaceFromTop(rect, 0f, centerFromTop);

            var title = button.GetComponentInChildren<Text>();
            if (title != null)
            {
                title.fontSize = 26;
                title.alignment = TextAnchor.UpperLeft;
                title.horizontalOverflow = HorizontalWrapMode.Wrap;
                title.verticalOverflow = VerticalWrapMode.Truncate;
                var titleRect = title.rectTransform;
                titleRect.anchorMin = new Vector2(0f, 1f);
                titleRect.anchorMax = new Vector2(0f, 1f);
                titleRect.pivot = new Vector2(0f, 1f);
                titleRect.anchoredPosition = new Vector2(24f, -12f);
                titleRect.sizeDelta = new Vector2(670f, 34f);
            }

            var detail = CreateText(button.transform, "", 18, TextAnchor.UpperLeft, new Vector2(24f, -48f), new Vector2(670f, 54f));
            detail.color = new Color(0.9f, 0.93f, 0.97f);
            detail.horizontalOverflow = HorizontalWrapMode.Wrap;
            detail.verticalOverflow = VerticalWrapMode.Truncate;

            var tag = button.gameObject.AddComponent<MapSelectButtonTag>();
            tag.Kind = kind;
            tag.Title = title;
            tag.Detail = detail;
            button.gameObject.name = $"MapBtn_{kind}";
            return button;
        }

        public void RefreshGold()
        {
            if (_goldText != null) _goldText.text = GoldFormat.Abbreviate(GameSave.Gold);
        }

        void BuildHubGoldDisplay(Transform parent)
        {
            // Stone resource chip: bar background + coin icon + abbreviated gold.
            var chip = new GameObject("GoldChip");
            chip.transform.SetParent(parent, false);
            var chipRect = chip.AddComponent<RectTransform>();
            chipRect.anchorMin = new Vector2(1f, 1f);
            chipRect.anchorMax = new Vector2(1f, 1f);
            chipRect.pivot = new Vector2(1f, 1f);
            chipRect.anchoredPosition = new Vector2(-_safeRight + 40f, -_safeTop);
            chipRect.sizeDelta = new Vector2(220f, 56f);

            var bg = chip.AddComponent<Image>();
            if (StoneUi.Available && StoneUi.ResourceBarBg != null)
            {
                bg.sprite = StoneUi.ResourceBarBg;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = new Color(0.08f, 0.1f, 0.14f, 0.72f);
            }

            var coinSprite = StoneUi.Available && StoneUi.ResourceIconCoin != null
                ? StoneUi.ResourceIconCoin
                : StoneUi.Available && StoneUi.IconGold != null
                    ? StoneUi.IconGold
                    : ArtLibrary.GoldCoin;

            var coinGo = new GameObject("CoinIcon");
            coinGo.transform.SetParent(chip.transform, false);
            var coinRect = coinGo.AddComponent<RectTransform>();
            coinRect.anchorMin = new Vector2(0f, 0.5f);
            coinRect.anchorMax = new Vector2(0f, 0.5f);
            coinRect.pivot = new Vector2(0f, 0.5f);
            coinRect.anchoredPosition = new Vector2(14f, 0f);
            coinRect.sizeDelta = new Vector2(40f, 40f);
            var coinImage = coinGo.AddComponent<Image>();
            coinImage.sprite = coinSprite;
            coinImage.raycastTarget = false;

            _goldText = CreateText(chip.transform, "0", 28, TextAnchor.MiddleCenter, new Vector2(18f, 0f), new Vector2(140f, 42f));
            _goldText.alignment = TextAnchor.MiddleCenter;
            _goldText.color = new Color(1f, 0.94f, 0.72f);
        }

        static Text CreateText(Transform parent, string text, int size, TextAnchor anchor, Vector2 pos, Vector2 sizeDelta)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            var topAnchored = anchor == TextAnchor.UpperLeft || anchor == TextAnchor.UpperCenter || anchor == TextAnchor.UpperRight;
            if (topAnchored)
            {
                rect.anchorMin = new Vector2(anchor == TextAnchor.UpperRight ? 1f : anchor == TextAnchor.UpperCenter ? 0.5f : 0f, 1f);
                rect.anchorMax = rect.anchorMin;
                rect.pivot = new Vector2(anchor == TextAnchor.UpperRight ? 1f : anchor == TextAnchor.UpperCenter ? 0.5f : 0f, 1f);
            }
            else
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
            }
            rect.anchoredPosition = pos;
            rect.sizeDelta = sizeDelta;
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = text;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = anchor;
            label.raycastTarget = false;
            return label;
        }

        static GameObject CreateDialogPanel(Transform parent, string name, Vector2 pos, Vector2 size, Sprite background)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var image = go.AddComponent<Image>();
            // Same Stone border as talent pick windows (popup_bg); fall back to legacy art.
            UiSprites.ApplyPanelSprite(image, background, largeMenu: false);
            return go;
        }

        static void CreateUiIcon(Transform parent, Sprite sprite, Vector2 pos, Vector2 size, TextAnchor anchor)
        {
            var go = new GameObject(sprite != null ? sprite.name + "Icon" : "Icon");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            var topAnchored = anchor == TextAnchor.UpperLeft || anchor == TextAnchor.UpperCenter || anchor == TextAnchor.UpperRight;
            if (topAnchored)
            {
                rect.anchorMin = new Vector2(anchor == TextAnchor.UpperRight ? 1f : anchor == TextAnchor.UpperCenter ? 0.5f : 0f, 1f);
                rect.anchorMax = rect.anchorMin;
                rect.pivot = new Vector2(anchor == TextAnchor.UpperRight ? 1f : anchor == TextAnchor.UpperCenter ? 0.5f : 0f, 1f);
            }
            else
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
            }

            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
        }

        static Button CreateButton(
            Transform parent,
            string label,
            Vector2 pos,
            Action onClick,
            bool large = false,
            Vector2 size = default)
        {
            var go = new GameObject(label + "Button");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.x < 1f || size.y < 1f)
                size = large ? new Vector2(300f, 72f) : new Vector2(240f, 58f);
            if (label != "−" && label != "+" && large && size.y < 72f)
                size.y = 72f;
            // Compact +/- volume buttons
            if (label == "−" || label == "+")
                size = new Vector2(88, 58);
            rect.sizeDelta = size;
            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, size);
            var button = go.AddComponent<Button>();
            button.onClick.AddListener(() => onClick());
            var fontSize = large ? 30 : 24;
            if (label == "−" || label == "+")
                fontSize = 32;
            var labelText = CreateText(go.transform, label, fontSize, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(size.x - 24f, size.y - 10f));
            labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
            labelText.verticalOverflow = VerticalWrapMode.Truncate;
            return button;
        }

        static Button CreateTopRightButton(Transform parent, string label, Vector2 pos, Action onClick)
        {
            var go = new GameObject(label + "Button");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = pos;
            var size = new Vector2(200, 56);
            rect.sizeDelta = size;
            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, size);
            var button = go.AddComponent<Button>();
            button.onClick.AddListener(() => onClick());
            var labelText = CreateText(go.transform, label, 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(size.x - 20f, size.y - 10f));
            labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
            labelText.verticalOverflow = VerticalWrapMode.Truncate;
            return button;
        }

        /// <summary>Hold an unfinished achievement row to replace its description with live progress.</summary>
        sealed class AchievementHoldProgress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
        {
            const float HoldSeconds = 0.4f;

            AchievementId _id;
            Text _desc;
            float _held;
            bool _pressing;
            bool _showing;

            public void Bind(AchievementId id, Text desc)
            {
                _id = id;
                _desc = desc;
            }

            void Update()
            {
                if (!_pressing || _showing || _desc == null) return;
                if (Achievements.IsUnlocked(_id)) return;

                _held += Time.unscaledDeltaTime;
                if (_held < HoldSeconds) return;

                _desc.text = Achievements.GetHoldProgressText(_id);
                _desc.color = new Color(1f, 0.92f, 0.55f);
                _showing = true;
            }

            public void OnPointerDown(PointerEventData eventData)
            {
                if (Achievements.IsUnlocked(_id)) return;
                _pressing = true;
                _held = 0f;
            }

            public void OnPointerUp(PointerEventData eventData) => Release();

            public void OnPointerExit(PointerEventData eventData) => Release();

            void Release()
            {
                _pressing = false;
                _held = 0f;
                if (!_showing || _desc == null) return;

                var unlocked = Achievements.IsUnlocked(_id);
                _desc.text = Achievements.GetDef(_id).Description;
                _desc.color = unlocked
                    ? new Color(0.92f, 0.96f, 0.98f)
                    : new Color(0.62f, 0.66f, 0.7f);
                _showing = false;
            }
        }
    }
}
