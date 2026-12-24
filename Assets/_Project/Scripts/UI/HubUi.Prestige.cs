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
            "The hundredth round is behind you, and the Second War is still feeding on this fire. " +
            "I can take the camp's memory: the roads you opened, the gold you held, the ranks you bought, and the classes you earned. " +
            "What you already pulled from the dead stays with you.\n\n" +
            "Hellbound remains. It is the heavenly weapon, burning red, for every class that carries steel. " +
            "The Elementalist carries the same burn in the three elements. Hits stay lit, and each survival begins with one free blessing.";

        const string PrestigeOfferAgain =
            "You already carry Hellbound. Another bargain wipes the camp again: the roads, the gold, the ranks, and the classes. The gift does not grow.";

        GameObject BuildPrestigePanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "PrestigePanel", Vector2.zero, new Vector2(920f, 700f), ArtLibrary.ShopUi);
            CreateText(panel.transform, "Cinder", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 290), new Vector2(700, 48));
            _prestigeBody = CreateText(panel.transform, "", 22, TextAnchor.UpperCenter, new Vector2(0, 30), new Vector2(800, 380));
            _prestigeBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            _prestigeBody.verticalOverflow = VerticalWrapMode.Truncate;
            CreateButton(panel.transform, "Take the dark gift", new Vector2(-190f, -270f), AcceptPrestige, large: true, size: new Vector2(360f, 76f));
            CreateButton(panel.transform, "Not now", new Vector2(200f, -270f), ClosePrestige, large: true, size: new Vector2(280f, 76f));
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
            ShowCampQuestToast("Hellbound is yours. The camp forgot the roads, the gold, and the ranks. The fire did not.");
        }
    }
}
