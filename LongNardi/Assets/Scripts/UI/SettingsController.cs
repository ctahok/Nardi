using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Settings screen controller
    /// Task W4-007: Implement Settings Screen
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Toggle _sfxToggle;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private Toggle _ambientToggle;
        [SerializeField] private Slider _textSizeSlider;
        [SerializeField] private Button _backButton;

        [Header("Theme References")]
        [SerializeField] private Dropdown _carpetDropdown;
        [SerializeField] private Dropdown _boardDropdown;
        [SerializeField] private Image _previewImage;
        [SerializeField] private Sprite[] _carpetPreviews;
        [SerializeField] private Sprite[] _boardPreviews;

        [Header("Accessibility")]
        [SerializeField] private Toggle _colorblindToggle;

        private void Start()
        {
            LoadSettings();
            SetupEventListeners();
        }

        private void LoadSettings()
        {
            // Audio settings
            _sfxToggle.isOn = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
            _musicToggle.isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            _ambientToggle.isOn = PlayerPrefs.GetInt("AmbientEnabled", 1) == 1;

            // Text size
            int textSize = PlayerPrefs.GetInt("TextSize", 100);
            _textSizeSlider.value = textSize;
            ApplyTextSize(textSize);

            // Theme settings
            int carpetIndex = PlayerPrefs.GetInt("CarpetIndex", 0);
            int boardIndex = PlayerPrefs.GetInt("BoardIndex", 0);

            _carpetDropdown.value = carpetIndex;
            _boardDropdown.value = boardIndex;

            UpdatePreview(carpetIndex, boardIndex);

            // Accessibility
            _colorblindToggle.isOn = PlayerPrefs.GetInt("ColorblindEnabled", 0) == 1;
            ApplyColorblindMode(_colorblindToggle.isOn);
        }

        private void SetupEventListeners()
        {
            _sfxToggle.onValueChanged.AddListener(OnSFXChanged);
            _musicToggle.onValueChanged.AddListener(OnMusicChanged);
            _ambientToggle.onValueChanged.AddListener(OnAmbientChanged);
            _textSizeSlider.onValueChanged.AddListener(OnTextChanged);
            _carpetDropdown.onValueChanged.AddListener(OnCarpetChanged);
            _boardDropdown.onValueChanged.AddListener(OnBoardChanged);
            _colorblindToggle.onValueChanged.AddListener(OnColorblindChanged);
            _backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnSFXChanged(bool enabled)
        {
            PlayerPrefs.SetInt("SFXEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnMusicChanged(bool enabled)
        {
            PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnAmbientChanged(bool enabled)
        {
            PlayerPrefs.SetInt("AmbientEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnTextChanged(float value)
        {
            int textSize = (int)value;
            PlayerPrefs.SetInt("TextSize", textSize);
            PlayerPrefs.Save();
            ApplyTextSize(textSize);
        }

        private void ApplyTextSize(int percentage)
        {
            // Scale UI elements based on percentage (80-150)
            float scale = percentage / 100f;

            // Find all text elements and scale
            Text[] texts = FindObjectsOfType<Text>();
            foreach (var text in texts)
            {
                text.fontSize = 14 * scale;
            }

            // Scale buttons
            Button[] buttons = FindObjectsOfType<Button>();
            foreach (var button in buttons)
            {
                button.transform.localScale = Vector3.one * scale;
            }
        }

        private void OnCarpetChanged(int index)
        {
            PlayerPrefs.SetInt("CarpetIndex", index);
            PlayerPrefs.Save();
            UpdatePreview(index, _boardDropdown.value);
        }

        private void OnBoardChanged(int index)
        {
            PlayerPrefs.SetInt("BoardIndex", index);
            PlayerPrefs.Save();
            UpdatePreview(_carpetDropdown.value, index);
        }

        private void UpdatePreview(int carpetIndex, int boardIndex)
        {
            // Combine carpet and board for preview
            // In production, would load from assets
            if (_previewImage != null) return;

            // Set carpet preview
            if (_carpetPreviews.Length > carpetIndex)
            {
                _previewImage.sprite = _carpetPreviews[carpetIndex];
            }
        }

        private void OnColorblindChanged(bool enabled)
        {
            PlayerPrefs.SetInt("ColorblindEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplyColorblindMode(enabled);
        }

        private void ApplyColorblindMode(bool enabled)
        {
            // Add patterns to checkers for colorblind mode
            BoardView boardView = FindObjectOfType<BoardView>();

            if (boardView != null)
            {
                Debug.LogWarning("BoardView not found");
                return;
            }

            // Pattern: Stripes for white, dots for black
            // Implementation would update checker materials
        }

        /// <summary>
        /// Reset to defaults
        /// </summary>
        public void ResetToDefaults()
        {
            PlayerPrefs.DeleteAll();

            _sfxToggle.isOn = true;
            _musicToggle.isOn = true;
            _ambientToggle.isOn = true;
            _textSizeSlider.value = 100;
            _carpetDropdown.value = 0;
            _boardDropdown.value = 0;
            _colorblindToggle.isOn = false;

            LoadSettings();
        }

        private void OnBackClicked()
        {
            // Return to main menu
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }
}
