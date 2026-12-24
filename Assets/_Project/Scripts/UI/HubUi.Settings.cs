using ProjectZx.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectZx.UI
{
    /// <summary>Camp settings. Movement and audio stay on their saved values.</summary>
    public partial class HubUi
    {
        GameObject _settingsPanel;
        Text _largeDamageNumbersLabel;

        GameObject BuildSettingsPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "SettingsPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Settings", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));
            CreateText(panel.transform, "Accessibility", 26, TextAnchor.MiddleCenter, new Vector2(0, 220), new Vector2(700, 36));
            var damageButton = CreateButton(
                panel.transform,
                "Large Damage Numbers",
                new Vector2(0, 150),
                ToggleLargeDamageNumbers,
                size: new Vector2(720f, HubLayout.ButtonHeight));
            _largeDamageNumbersLabel = damageButton != null
                ? damageButton.GetComponentInChildren<Text>()
                : null;

            CreateButton(panel.transform, "Close", new Vector2(0, HubLayout.FooterCenterY), () => CloseSettings(), large: true);
            panel.SetActive(false);
            return panel;
        }

        void ToggleLargeDamageNumbers()
        {
            GameSave.LargeDamageNumbers = !GameSave.LargeDamageNumbers;
            RefreshLargeDamageNumbersButton();
        }

        void RefreshLargeDamageNumbersButton()
        {
            if (_largeDamageNumbersLabel == null) return;
            _largeDamageNumbersLabel.text = GameSave.LargeDamageNumbers
                ? "Large Damage Numbers: ON"
                : "Large Damage Numbers: OFF";
        }

        void OpenSettings()
        {
            CloseAllHubPanels();
            GameSave.HasOpenedSettings = true;
            RefreshSettingsPanel();
            if (_settingsPanel != null)
                _settingsPanel.SetActive(true);
        }

        void CloseSettings()
        {
            if (_settingsPanel != null)
                _settingsPanel.SetActive(false);
        }

        void RefreshSettingsPanel()
        {
            RefreshLargeDamageNumbersButton();
        }
    }
}
