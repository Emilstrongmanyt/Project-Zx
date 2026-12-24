using ProjectZx.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectZx.UI
{
    public partial class HubUi
    {
        GameObject _heroTalentPanel;
        Text _heroTalentTitle;
        Text _heroTalentHint;
        readonly Button[] _heroTalentButtons = new Button[12];
        readonly Text[] _heroTalentLabels = new Text[12];
        readonly Image[] _heroTalentImages = new Image[12];
        Button _heroTalentRefundButton;
        Text _heroTalentRefundLabel;

        static readonly HeroTalentId[] TierOneTalents =
        {
            HeroTalentId.Enrage,
            HeroTalentId.IcyChill,
            HeroTalentId.DesperatePrayer
        };

        static readonly HeroTalentId[] TierTwoTalents =
        {
            HeroTalentId.Quickened,
            HeroTalentId.DrawnOut,
            HeroTalentId.PhoenixHeart
        };

        static readonly HeroTalentId[] TierThreeTalents =
        {
            HeroTalentId.Fireball,
            HeroTalentId.IceBoomerang,
            HeroTalentId.ThunderStrike
        };

        static readonly HeroTalentId[] TierFourTalents =
        {
            HeroTalentId.Warpath,
            HeroTalentId.IronOath,
            HeroTalentId.KillingTempo
        };

        GameObject BuildHeroTalentPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "HeroTalentPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            _heroTalentTitle = CreateText(panel.transform, "Hero Talents", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0f, 316f), new Vector2(760f, 48f));
            _heroTalentHint = CreateText(panel.transform, "", 20, TextAnchor.MiddleCenter, new Vector2(0f, 262f), new Vector2(780f, 52f));
            _heroTalentHint.horizontalOverflow = HorizontalWrapMode.Wrap;
            _heroTalentHint.color = new Color(0.95f, 0.92f, 0.82f);

            // Twelve talent rows. Scroll sits between the hint and the footer.
            var scroll = HubLayout.CreateVerticalScroll(panel.transform, new Vector2(-16f, -16f), new Vector2(748f, 440f), 1280f);
            var scrollbar = CreateSideScrollbar(panel.transform, new Vector2(384f, -16f), 440f);
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            var content = scroll.content;
            for (var i = 0; i < TierOneTalents.Length; i++)
                CreateTalentChoice(content, i, TierOneTalents[i], 52f + i * 100f);
            for (var i = 0; i < TierTwoTalents.Length; i++)
                CreateTalentChoice(content, TierOneTalents.Length + i, TierTwoTalents[i], 52f + (TierOneTalents.Length + i) * 100f);
            var tierThreeStart = TierOneTalents.Length + TierTwoTalents.Length;
            for (var i = 0; i < TierThreeTalents.Length; i++)
                CreateTalentChoice(content, tierThreeStart + i, TierThreeTalents[i], 52f + (tierThreeStart + i) * 100f);
            var tierFourStart = tierThreeStart + TierThreeTalents.Length;
            for (var i = 0; i < TierFourTalents.Length; i++)
                CreateTalentChoice(content, tierFourStart + i, TierFourTalents[i], 52f + (tierFourStart + i) * 100f);

            _heroTalentRefundButton = CreateButton(
                panel.transform,
                "Refund talent",
                new Vector2(-180f, HubLayout.FooterCenterY),
                RefundHeroTalent,
                size: new Vector2(300f, 72f));
            _heroTalentRefundLabel = _heroTalentRefundButton.GetComponentInChildren<Text>();
            CreateButton(panel.transform, "Close", new Vector2(180f, HubLayout.FooterCenterY), () =>
            {
                if (_heroTalentPanel != null) _heroTalentPanel.SetActive(false);
            }, large: true);

            panel.SetActive(false);
            return panel;
        }

        void CreateTalentChoice(Transform parent, int index, HeroTalentId id, float centerFromTop)
        {
            var go = new GameObject(id + "Talent");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            HubLayout.PlaceFromTop(rect, 0f, centerFromTop);
            rect.sizeDelta = new Vector2(700f, 92f);

            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, rect.sizeDelta);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ChooseHeroTalent(id));

            var label = CreateText(go.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(660f, 80f));
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.alignment = TextAnchor.MiddleCenter;

            _heroTalentButtons[index] = button;
            _heroTalentLabels[index] = label;
            _heroTalentImages[index] = image;
        }

        public void OpenHeroTalents()
        {
            CloseAllHubPanels();
            RefreshHeroTalentPanel();
            if (_heroTalentPanel != null)
                _heroTalentPanel.SetActive(true);
        }

        void TryPromptHeroTalent()
        {
            if (!GameSave.HasUnspentHeroTalent) return;
            if (_onboardingPanel != null && _onboardingPanel.activeSelf) return;
            if (IsAnyMenuOpen) return;
            OpenHeroTalents();
        }

        void ChooseHeroTalent(HeroTalentId id)
        {
            if (!GameSave.TryChooseHeroTalent(id)) return;
            RefreshHeroTalentPanel();
            if (_heroTalentPanel != null)
                SparkleBurst.Play(_heroTalentPanel.transform, Vector2.zero, 16);
        }

        void RefundHeroTalent()
        {
            if (GameSave.ChosenHeroTalent == HeroTalentId.None
                && GameSave.ChosenHeroTalentTier2 == HeroTalentId.None
                && GameSave.ChosenHeroTalentTier3 == HeroTalentId.None
                && GameSave.ChosenHeroTalentTier4 == HeroTalentId.None)
                return;
            var cost = GameSave.HeroTalentResetCost;
            if (GameSave.Gold < cost)
            {
                if (_heroTalentHint != null)
                    _heroTalentHint.text = $"Need {GoldFormat.Abbreviate(cost)} gold to refund every hero talent.";
                return;
            }

            if (!GameSave.TryRefundHeroTalent()) return;
            RefreshGold();
            RefreshHeroTalentPanel();
            if (_heroTalentPanel != null)
                SparkleBurst.Play(_heroTalentPanel.transform, Vector2.zero, 12);
        }

        void RefreshHeroTalentPanel()
        {
            var chosen = GameSave.ChosenHeroTalent;
            var chosenTier2 = GameSave.ChosenHeroTalentTier2;
            var chosenTier3 = GameSave.ChosenHeroTalentTier3;
            var chosenTier4 = GameSave.ChosenHeroTalentTier4;
            var canChooseTier1 = chosen == HeroTalentId.None && GameSave.HeroTalentPoints > 0;
            var canChooseTier2 = chosen != HeroTalentId.None
                && chosenTier2 == HeroTalentId.None
                && GameSave.StageTwoTalentGranted
                && GameSave.HeroTalentPoints > 0;
            var canChooseTier3 = chosen != HeroTalentId.None
                && chosenTier2 != HeroTalentId.None
                && chosenTier3 == HeroTalentId.None
                && GameSave.StageThreeTalentGranted
                && GameSave.HeroTalentPoints > 0;
            var canChooseTier4 = chosen != HeroTalentId.None
                && chosenTier2 != HeroTalentId.None
                && chosenTier3 != HeroTalentId.None
                && chosenTier4 == HeroTalentId.None
                && GameSave.StageFourTalentGranted
                && GameSave.HeroTalentPoints > 0;

            if (_heroTalentTitle != null)
                _heroTalentTitle.text = canChooseTier1 || canChooseTier2 || canChooseTier3 || canChooseTier4
                    ? "Choose a Hero Talent"
                    : "Hero Talents";

            if (_heroTalentHint != null)
            {
                if (canChooseTier1)
                    _heroTalentHint.text = "You earned a talent point. Double-tap anywhere in survival to use a tier 1 talent.";
                else if (canChooseTier2)
                    _heroTalentHint.text = "You earned a tier 2 point. It changes your tier 1 talent, or arms Phoenix Heart.";
                else if (canChooseTier3)
                    _heroTalentHint.text = "You earned a tier 3 point. It adds an elemental attack that fires on a short cooldown.";
                else if (canChooseTier4)
                    _heroTalentHint.text = "You earned a tier 4 point. It stays on for every run.";
                else if (chosen != HeroTalentId.None)
                {
                    var refund = $"A refund costs {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)} gold and returns every talent point.";
                    if (!GameSave.StageTwoTalentGranted)
                        _heroTalentHint.text = $"Double-tap in survival to use tier 1. Clear Warded Halls for tier 2. {refund}";
                    else if (chosenTier2 != HeroTalentId.None && !GameSave.StageThreeTalentGranted)
                        _heroTalentHint.text = $"Double-tap in survival to use tier 1. Clear Ironvault for tier 3. {refund}";
                    else if (chosenTier3 != HeroTalentId.None && !GameSave.StageFourTalentGranted)
                        _heroTalentHint.text = $"Double-tap in survival to use tier 1. Clear the Silent Ossuary for tier 4. {refund}";
                    else
                        _heroTalentHint.text = $"Double-tap in survival to use tier 1. {refund}";
                }
                else
                    _heroTalentHint.text = "Clear Emberwilds to earn your first hero talent.";
            }

            if (_heroTalentRefundButton != null)
                _heroTalentRefundButton.interactable = chosen != HeroTalentId.None
                    || chosenTier2 != HeroTalentId.None
                    || chosenTier3 != HeroTalentId.None
                    || chosenTier4 != HeroTalentId.None;
            if (_heroTalentRefundLabel != null)
            {
                var anyTalent = chosen != HeroTalentId.None
                    || chosenTier2 != HeroTalentId.None
                    || chosenTier3 != HeroTalentId.None
                    || chosenTier4 != HeroTalentId.None;
                _heroTalentRefundLabel.text = anyTalent
                    ? $"Refund all  {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)}"
                    : "Refund all";
            }

            PaintTalentRow(TierOneTalents, 0, chosen, canChooseTier1);
            PaintTalentRow(TierTwoTalents, TierOneTalents.Length, chosenTier2, canChooseTier2);
            PaintTalentRow(TierThreeTalents, TierOneTalents.Length + TierTwoTalents.Length, chosenTier3, canChooseTier3);
            PaintTalentRow(
                TierFourTalents,
                TierOneTalents.Length + TierTwoTalents.Length + TierThreeTalents.Length,
                chosenTier4,
                canChooseTier4);
        }

        void PaintTalentRow(HeroTalentId[] ids, int offset, HeroTalentId chosen, bool canChoose)
        {
            for (var i = 0; i < ids.Length; i++)
            {
                var index = offset + i;
                var id = ids[i];
                var label = _heroTalentLabels[index];
                var button = _heroTalentButtons[index];
                var image = _heroTalentImages[index];
                if (label == null || button == null) continue;

                var mine = chosen == id;
                var mark = mine ? "✓  " : "";
                label.text = $"{mark}{HeroTalentCatalog.Title(id)}\n{HeroTalentCatalog.Detail(id)}";
                button.interactable = canChoose;

                if (image == null) continue;
                if (mine)
                    image.color = new Color(1f, 0.84f, 0.42f, 1f);
                else if (canChoose)
                    image.color = Color.white;
                else
                    image.color = new Color(0.62f, 0.64f, 0.68f, 1f);
            }
        }
    }
}
