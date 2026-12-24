using ProjectZx.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectZx.UI
{
    /// <summary>Cinder's bargain after Endless Front round 100.</summary>
    public partial class HubUi
    {
        GameObject _prestigePanel;
        Text _prestigeBody;

        const string PrestigeOffer =
            "Round 100 is done. I can clear what the camp still keeps: the roads, the gold, the ranks, and the classes you unlocked. Gear you already found stays.\n\n" +
            "Hellbound stays too. Every class with a weapon gets it, and the Elementalist gets the same edge. Hits ignite, and the next run starts with one free level-up.";

        const string PrestigeOfferAgain =
            "You already have Hellbound. Take the bargain again and the camp is wiped the same way. The gift does not get any stronger.";

        GameObject BuildPrestigePanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "PrestigePanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Cinder", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));
            _prestigeBody = CreateText(panel.transform, "", 22, TextAnchor.UpperCenter, new Vector2(0, 16), new Vector2(720, 460));
            _prestigeBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            _prestigeBody.verticalOverflow = VerticalWrapMode.Truncate;
            var footer = HubLayout.FooterCenterY;
            CreateButton(panel.transform, "Take the dark gift", new Vector2(-180f, footer), AcceptPrestige, large: true, size: new Vector2(340f, 72f));
            CreateButton(panel.transform, "Not now", new Vector2(180f, footer), ClosePrestige, large: true, size: new Vector2(240f, 72f));
            panel.SetActive(false);
            return panel;
        }

        public void OpenPrestige()
        {
            if (!GameSave.CanOfferPrestige) return;
            CloseAllHubPanels();
            if (_prestigeBody != null)
                _prestigeBody.text = GameSave.HasPrestiged ? PrestigeOfferAgain : PrestigeOffer;
            if (_prestigePanel != null)
            {
                _prestigePanel.SetActive(true);
                _prestigePanel.transform.SetAsLastSibling();
            }
        }

        void AcceptPrestige()
        {
            if (!GameSave.TryPrestige()) return;
            GameFactory.LoadScene(GameScenes.MainMenuMap);
        }

        void ClosePrestige()
        {
            if (_prestigePanel != null)
                _prestigePanel.SetActive(false);
        }

        void TryShowPrestigeToast()
        {
            if (!GameSave.PrestigeAnnouncementPending) return;
            GameSave.PrestigeAnnouncementPending = false;
            ShowCampQuestToast("Hellbound is yours. The camp lost the roads, the gold, and the ranks.");
        }
    }
}
