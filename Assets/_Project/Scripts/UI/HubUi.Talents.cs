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
        readonly Button[] _heroTalentButtons = new Button[6];
        readonly Text[] _heroTalentLabels = new Text[6];
        readonly Image[] _heroTalentImages = new Image[6];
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

        GameObject BuildHeroTalentPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "HeroTalentPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            _heroTalentTitle = CreateText(panel.transform, "Hero Talents", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0f, 316f), new Vector2(760f, 48f));
            _heroTalentHint = CreateText(panel.transform, "", 20, TextAnchor.MiddleCenter, new Vector2(0f, 262f), new Vector2(780f, 52f));
            _heroTalentHint.horizontalOverflow = HorizontalWrapMode.Wrap;
            _heroTalentHint.color = new Color(0.95f, 0.92f, 0.82f);

            // Six talent rows plus the locked tier 3 line. Scroll sits between the hint and the footer.
            var scroll = HubLayout.CreateVerticalScroll(panel.transform, new Vector2(-16f, -16f), new Vector2(748f, 440f), 760f);
            var scrollbar = CreateSideScrollbar(panel.transform, new Vector2(384f, -16f), 440f);
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            var content = scroll.content;
            for (var i = 0; i < TierOneTalents.Length; i++)
                CreateTalentChoice(content, i, TierOneTalents[i], 52f + i * 100f);
            for (var i = 0; i < TierTwoTalents.Length; i++)
                CreateTalentChoice(content, TierOneTalents.Length + i, TierTwoTalents[i], 52f + (TierOneTalents.Length + i) * 100f);
            CreateLockedTierInScroll(content, "Tier 3    Not yet open", 52f + 6 * 100f);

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

        static void CreateLockedTierInScroll(Transform parent, string caption, float centerFromTop)
        {
            var go = new GameObject("LockedTier");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            HubLayout.PlaceFromTop(rect, 0f, centerFromTop);
            rect.sizeDelta = new Vector2(700f, 48f);
            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, rect.sizeDelta);
            image.color = new Color(0.45f, 0.48f, 0.52f, 0.85f);
            image.raycastTarget = false;

            var label = CreateText(go.transform, caption, 22, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(720f, 40f));
            label.color = new Color(0.82f, 0.84f, 0.88f);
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
                && GameSave.ChosenHeroTalentTier2 == HeroTalentId.None)
                return;
            var cost = GameSave.HeroTalentResetCost;
            if (GameSave.Gold < cost)
            {
                if (_heroTalentHint != null)
                    _heroTalentHint.text = $"Need {GoldFormat.Abbreviate(cost)} gold to refund this talent.";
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
            var canChooseTier1 = chosen == HeroTalentId.None && GameSave.HeroTalentPoints > 0;
            var canChooseTier2 = chosen != HeroTalentId.None
                && chosenTier2 == HeroTalentId.None
                && GameSave.StageTwoTalentGranted
                && GameSave.HeroTalentPoints > 0;

            if (_heroTalentTitle != null)
                _heroTalentTitle.text = canChooseTier1 || canChooseTier2 ? "Choose a Hero Talent" : "Hero Talents";

            if (_heroTalentHint != null)
            {
                if (canChooseTier1)
                    _heroTalentHint.text = "You earned a talent point. Double-tap anywhere in survival to use a tier 1 talent.";
                else if (canChooseTier2)
                    _heroTalentHint.text = "You earned a tier 2 point. It changes your tier 1 talent, or arms Phoenix Heart.";
                else if (chosen != HeroTalentId.None)
                {
                    var refund = $"Refunding costs {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)} gold.";
                    _heroTalentHint.text = GameSave.StageTwoTalentGranted
                        ? $"Double-tap in survival to use tier 1. {refund}"
                        : $"Double-tap in survival to use tier 1. Clear Warded Halls for tier 2. {refund}";
                }
                else
                    _heroTalentHint.text = "Clear Emberwilds to earn your first hero talent.";
            }

            var refundingTier2 = chosenTier2 != HeroTalentId.None;
            if (_heroTalentRefundButton != null)
                _heroTalentRefundButton.interactable = chosen != HeroTalentId.None;
            if (_heroTalentRefundLabel != null)
            {
                if (chosen == HeroTalentId.None)
                    _heroTalentRefundLabel.text = "Refund talent";
                else if (refundingTier2)
                    _heroTalentRefundLabel.text = $"Refund tier 2  {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)}";
                else
                    _heroTalentRefundLabel.text = $"Refund {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)}";
            }

            PaintTalentRow(TierOneTalents, 0, chosen, canChooseTier1);
            PaintTalentRow(TierTwoTalents, TierOneTalents.Length, chosenTier2, canChooseTier2);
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
