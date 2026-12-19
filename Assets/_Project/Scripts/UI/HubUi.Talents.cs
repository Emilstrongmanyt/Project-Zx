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
        readonly Button[] _heroTalentButtons = new Button[3];
        readonly Text[] _heroTalentLabels = new Text[3];
        readonly Image[] _heroTalentImages = new Image[3];
        Button _heroTalentRefundButton;
        Text _heroTalentRefundLabel;

        static readonly HeroTalentId[] TierOneTalents =
        {
            HeroTalentId.Enrage,
            HeroTalentId.IcyChill,
            HeroTalentId.DesperatePrayer
        };

        GameObject BuildHeroTalentPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "HeroTalentPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            _heroTalentTitle = CreateText(panel.transform, "Hero Talents", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0f, 316f), new Vector2(760f, 48f));
            _heroTalentHint = CreateText(panel.transform, "", 20, TextAnchor.MiddleCenter, new Vector2(0f, 262f), new Vector2(780f, 52f));
            _heroTalentHint.horizontalOverflow = HorizontalWrapMode.Wrap;
            _heroTalentHint.color = new Color(0.95f, 0.92f, 0.82f);

            var y = 156f;
            for (var i = 0; i < TierOneTalents.Length; i++)
            {
                var id = TierOneTalents[i];
                CreateTalentChoice(panel.transform, i, id, new Vector2(0f, y));
                y -= 108f;
            }

            CreateLockedTierRow(panel.transform, "Tier 2    Not yet open", new Vector2(0f, -162f));
            CreateLockedTierRow(panel.transform, "Tier 3    Not yet open", new Vector2(0f, -220f));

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

        void CreateTalentChoice(Transform parent, int index, HeroTalentId id, Vector2 pos)
        {
            var go = new GameObject(id + "Talent");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(760f, 96f);

            var image = go.AddComponent<Image>();
            UiSprites.ApplyButtonSprite(image, rect.sizeDelta);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => ChooseHeroTalent(id));

            var label = CreateText(go.transform, "", 20, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(720f, 84f));
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.alignment = TextAnchor.MiddleCenter;

            _heroTalentButtons[index] = button;
            _heroTalentLabels[index] = label;
            _heroTalentImages[index] = image;
        }

        static void CreateLockedTierRow(Transform parent, string caption, Vector2 pos)
        {
            var go = new GameObject("LockedTier");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(760f, 48f);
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
            if (GameSave.ChosenHeroTalent == HeroTalentId.None) return;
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
            var canChoose = chosen == HeroTalentId.None && GameSave.HeroTalentPoints > 0;

            if (_heroTalentTitle != null)
                _heroTalentTitle.text = canChoose ? "Choose a Hero Talent" : "Hero Talents";

            if (_heroTalentHint != null)
            {
                if (canChoose)
                    _heroTalentHint.text = "You earned a talent point. Double-tap anywhere in survival to use it.";
                else if (chosen != HeroTalentId.None)
                    _heroTalentHint.text = $"Double-tap in survival to use it. Refunding costs {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)} gold.";
                else
                    _heroTalentHint.text = "Clear Emberwilds to earn your first hero talent.";
            }

            if (_heroTalentRefundButton != null)
                _heroTalentRefundButton.interactable = chosen != HeroTalentId.None;
            if (_heroTalentRefundLabel != null)
            {
                _heroTalentRefundLabel.text = chosen == HeroTalentId.None
                    ? "Refund talent"
                    : $"Refund {GoldFormat.Abbreviate(GameSave.HeroTalentResetCost)}";
            }

            for (var i = 0; i < TierOneTalents.Length; i++)
            {
                var id = TierOneTalents[i];
                var label = _heroTalentLabels[i];
                var button = _heroTalentButtons[i];
                var image = _heroTalentImages[i];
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
