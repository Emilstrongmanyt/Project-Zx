using ProjectZx.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectZx.UI
{
    /// <summary>Camp settings: movement, survival music, volume, and large damage numbers.</summary>
    public partial class HubUi
    {
        GameObject _settingsPanel;
        Text _bgmVolumeLabel;
        Text _sfxVolumeLabel;
        Text _bgmGenreStatusText;
        Button _bgmDnBButton;
        Button _bgmMetalButton;
        Button _movementJoystickButton;
        Button _movementTapHoldButton;
        Text _largeDamageNumbersLabel;
        Text _controllerLabel;

        GameObject BuildSettingsPanel(Transform parent)
        {
            var panel = CreateDialogPanel(parent, "SettingsPanel", Vector2.zero, HubMenuPanelSize, ArtLibrary.ShopUi);
            CreateText(panel.transform, "Settings", HubLayout.TitleFont, TextAnchor.MiddleCenter, new Vector2(0, 316), new Vector2(700, 48));

            // 768×480 at y=20 spans 260 to -220, between the title and Close.
            const float contentHeight = 860f;
            var scroll = HubLayout.CreateVerticalScroll(
                panel.transform,
                new Vector2(0f, 20f),
                new Vector2(768f, 480f),
                contentHeight);
            var body = scroll.content;
            // Old stack top was y=310. That edge becomes the content top.
            float Y(float oldCenter) => oldCenter + (contentHeight * 0.5f - 310f);

            CreateText(body, "Movement Control", 28, TextAnchor.MiddleCenter, new Vector2(0, Y(290)), new Vector2(620, 40));
            CreateText(body, "Joystick and Tap / Hold are still one at a time. Controller does not turn either off.", 20, TextAnchor.MiddleCenter, new Vector2(0, Y(250)), new Vector2(700, 32));
            _movementJoystickButton = CreateButton(body, "Joystick", new Vector2(-160, Y(185)), () => SelectMovementControl(MovementControlType.Joystick));
            _movementTapHoldButton = CreateButton(body, "Tap / Hold", new Vector2(160, Y(185)), () => SelectMovementControl(MovementControlType.TapHold));
            var joystickHint = CreateText(body, "Drag the on-screen joystick to place it. Position locks when you close Settings.", 18, TextAnchor.MiddleCenter, new Vector2(0, Y(125)), new Vector2(748, 40));
            joystickHint.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateText(body, "Controller", 26, TextAnchor.MiddleCenter, new Vector2(0, Y(87)), new Vector2(400, 36));
            var controllerButton = CreateButton(
                body,
                "Controller: OFF",
                new Vector2(0, Y(29)),
                ToggleController,
                size: new Vector2(520f, HubLayout.ButtonHeight));
            _controllerLabel = controllerButton != null
                ? controllerButton.GetComponentInChildren<Text>()
                : null;
            var controllerHint = CreateText(
                body,
                "Xbox-style pad. Left stick moves. A talks or uses a door. A also fires a double-tap talent when nothing is in reach. Controller does not click menus.",
                18,
                TextAnchor.MiddleCenter,
                new Vector2(0, Y(-31)),
                new Vector2(748, 40));
            controllerHint.horizontalOverflow = HorizontalWrapMode.Wrap;

            CreateText(body, "Survival Music", 26, TextAnchor.MiddleCenter, new Vector2(0, Y(-70)), new Vector2(400, 36));
            _bgmGenreStatusText = CreateText(body, "", 18, TextAnchor.MiddleCenter, new Vector2(0, Y(-105)), new Vector2(748, 32));
            _bgmGenreStatusText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _bgmDnBButton = CreateButton(body, "DnB", new Vector2(-160, Y(-155)), () => SelectBgmGenre(GameSave.BgmGenreDnB));
            _bgmMetalButton = CreateButton(body, "Metal", new Vector2(160, Y(-155)), () => SelectBgmGenre(GameSave.BgmGenreMetal));

            CreateText(body, "Music Volume", 26, TextAnchor.MiddleCenter, new Vector2(0, Y(-230)), new Vector2(400, 36));
            _bgmVolumeLabel = CreateText(body, "70%", 22, TextAnchor.MiddleCenter, new Vector2(0, Y(-270)), new Vector2(120, 32));
            CreateButton(body, "−", new Vector2(-200, Y(-270)), () => AdjustBgmVolume(-0.1f));
            CreateButton(body, "+", new Vector2(200, Y(-270)), () => AdjustBgmVolume(0.1f));

            CreateText(body, "SFX Volume", 26, TextAnchor.MiddleCenter, new Vector2(0, Y(-340)), new Vector2(400, 36));
            _sfxVolumeLabel = CreateText(body, "85%", 22, TextAnchor.MiddleCenter, new Vector2(0, Y(-380)), new Vector2(120, 32));
            CreateButton(body, "−", new Vector2(-200, Y(-380)), () => AdjustSfxVolume(-0.1f));
            CreateButton(body, "+", new Vector2(200, Y(-380)), () => AdjustSfxVolume(0.1f));

            CreateText(body, "Accessibility", 26, TextAnchor.MiddleCenter, new Vector2(0, Y(-430)), new Vector2(400, 36));
            var damageButton = CreateButton(
                body,
                "Large Damage Numbers",
                new Vector2(0, Y(-485)),
                ToggleLargeDamageNumbers,
                size: new Vector2(520f, HubLayout.ButtonHeight));
            _largeDamageNumbersLabel = damageButton != null
                ? damageButton.GetComponentInChildren<Text>()
                : null;

            CreateButton(panel.transform, "Close", new Vector2(0, HubLayout.FooterCenterY), () => CloseSettings(), large: true);
            panel.SetActive(false);
            return panel;
        }

        void ToggleController()
        {
            GameSave.GamepadEnabled = !GameSave.GamepadEnabled;
            RefreshControllerButton();
        }

        void RefreshControllerButton()
        {
            if (_controllerLabel == null) return;
            _controllerLabel.text = GameSave.GamepadEnabled
                ? "Controller: ON"
                : "Controller: OFF";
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
            // Allow dragging the stick while Settings is open; lock on close.
            MovementJoystick.EnsureExists();
            MovementJoystick.SetRepositionMode(GameSave.UsesJoystickMovement);
        }

        void CloseSettings()
        {
            MovementJoystick.SetRepositionMode(false);
            if (_settingsPanel != null)
                _settingsPanel.SetActive(false);
        }

        void RefreshSettingsPanel()
        {
            RefreshMovementControlPicker();
            RefreshBgmGenrePicker();
            RefreshVolumeLabels();
            RefreshLargeDamageNumbersButton();
            RefreshControllerButton();
        }

        void SelectBgmGenre(string genre)
        {
            GameSave.BgmGenre = genre;
            RefreshBgmGenrePicker();
            AudioManager.Instance?.ReloadSurvivalBgmFromSettings();
        }

        void RefreshBgmGenrePicker()
        {
            var metal = string.Equals(GameSave.BgmGenre, GameSave.BgmGenreMetal, System.StringComparison.OrdinalIgnoreCase);
            if (_bgmGenreStatusText != null)
            {
                _bgmGenreStatusText.text = metal
                    ? "Survival maps play Metal. Camp music is unchanged."
                    : "Survival maps play DnB. Camp music is unchanged.";
            }

            RefreshToggleButton(_bgmDnBButton, selected: !metal, interactable: true, "DnB");
            RefreshToggleButton(_bgmMetalButton, selected: metal, interactable: true, "Metal");
        }

        static void RefreshToggleButton(Button button, bool selected, bool interactable, string label)
        {
            if (button == null) return;
            button.interactable = interactable;
            var image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = !interactable
                    ? new Color(0.45f, 0.45f, 0.5f, 0.85f)
                    : selected
                        ? new Color(0.35f, 0.72f, 0.42f, 1f)
                        : Color.white;
            }

            var text = button.GetComponentInChildren<Text>();
            if (text != null) text.text = label;
        }

        void AdjustBgmVolume(float delta)
        {
            GameSave.BgmVolume = Mathf.Clamp01(GameSave.BgmVolume + delta);
            AudioManager.Instance?.ApplySavedVolumes();
            RefreshVolumeLabels();
        }

        void AdjustSfxVolume(float delta)
        {
            GameSave.SfxVolume = Mathf.Clamp01(GameSave.SfxVolume + delta);
            AudioManager.Instance?.ApplySavedVolumes();
            RefreshVolumeLabels();
            AudioManager.Instance?.PlaySwingSfx();
        }

        void RefreshVolumeLabels()
        {
            if (_bgmVolumeLabel != null)
                _bgmVolumeLabel.text = $"{Mathf.RoundToInt(GameSave.BgmVolume * 100f)}%";
            if (_sfxVolumeLabel != null)
                _sfxVolumeLabel.text = $"{Mathf.RoundToInt(GameSave.SfxVolume * 100f)}%";
        }

        void SelectMovementControl(MovementControlType controlType)
        {
            GameSave.SelectedMovementControl = controlType;
            MovementJoystick.ApplyControlMode();
            var settingsOpen = _settingsPanel != null && _settingsPanel.activeSelf;
            MovementJoystick.SetRepositionMode(settingsOpen && controlType == MovementControlType.Joystick);
            RefreshMovementControlPicker();
        }

        void RefreshMovementControlPicker()
        {
            var selected = GameSave.SelectedMovementControl;
            RefreshMovementControlButton(_movementJoystickButton, MovementControlType.Joystick, selected, "Joystick");
            RefreshMovementControlButton(_movementTapHoldButton, MovementControlType.TapHold, selected, "Tap / Hold");
        }

        static void RefreshMovementControlButton(Button button, MovementControlType mode, MovementControlType selected, string label)
        {
            if (button == null) return;
            button.interactable = true;
            var image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected == mode
                    ? new Color(0.28f, 0.5f, 0.32f, 0.98f)
                    : new Color(0.2f, 0.35f, 0.55f, 0.95f);
            }

            var buttonLabel = button.GetComponentInChildren<Text>();
            if (buttonLabel != null)
                buttonLabel.text = label;
        }
    }
}
