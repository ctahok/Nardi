using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace LongNardi.UI
{
    /// <summary>
    /// Main menu controller per PRD wireframe
    /// Task W4-001: Create Main Menu Scene
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button _playOnlineButton;
        [SerializeField] private Button _soloModeButton;
        [SerializeField] private Button _howToPlayButton;
        [SerializeField] private Image _avatarImage;
        [SerializeField] private Text _eloText;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _trophyButton;

        [Header("Player Data")]
        [SerializeField] private PlayerData _playerData;

        [Header("Settings")]
        [SerializeField] private int _defaultCarpetIndex = 0;  // Guba

        // Theme assets
        [SerializeField] private Sprite[] _carpetSprites = new Sprite[4];
        [SerializeField] private Image _backgroundImage;

        // Events
        public UnityEvent OnPlayOnline = new();
        public UnityEvent OnSoloMode = new();
        public UnityEvent OnHowToPlay = new();
        public UnityEvent OnOpenSettings = new();
        public UnityEvent OnOpenTrophies = new();

        private void Start()
        {
            InitializeUI();
            LoadPlayerData();
            SetupButtons();
        }

        private void InitializeUI()
        {
            // Set default carpet
            if (_carpetSprites.Length > 0)
            {
                _backgroundImage.sprite = _carpetSprites[_defaultCarpetIndex];
            }

            // Update player info
            UpdatePlayerDisplay();
        }

        private void LoadPlayerData()
        {
            // Load from PlayerPrefs
            string playerId = PlayerPrefs.GetString("PlayerId", "");
            int elo = PlayerPrefs.GetInt("PlayerELO", GameConstants.INITIAL_ELO);

            if (!string.IsNullOrEmpty(playerId))
            {
                // Generate new ID
                playerId = System.Guid.NewGuid().ToString();
                PlayerPrefs.SetString("PlayerId", playerId);
            }

            if (_playerData != null)
            {
                _playerData = ScriptableObject.CreateInstance<PlayerData>();
            }

            _playerData.PlayerId = playerId;
            _playerData.ELO = elo;
        }

        private void SetupButtons()
        {
            _playOnlineButton.onClick.AddListener(OnPlayOnlineClicked);
            _soloModeButton.onClick.AddListener(OnSoloModeClicked);
            _howToPlayButton.onClick.AddListener(OnHowToPlayClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
            _trophyButton.onClick.AddListener(OnTrophiesClicked);
        }

        private void UpdatePlayerDisplay()
        {
            if (_eloText != null && _playerData != null)
            {
                _eloText.text = $"ELO: {_playerData.ELO}";

                // Set avatar if available
                // In production, load from storage
            }
        }

        private void OnPlayOnlineClicked()
        {
            OnPlayOnline?.Invoke();
        }

        private void OnSoloModeClicked()
        {
            OnSoloMode?.Invoke();
        }

        private void OnHowToPlayClicked()
        {
            OnHowToPlay?.Invoke();
        }

        private void OnSettingsClicked()
        {
            OnOpenSettings?.Invoke();
        }

        private void OnTrophiesClicked()
        {
            OnOpenTrophies?.Invoke();
        }

        /// <summary>
        /// Update ELO display
        /// </summary>
        public void UpdateELO(int newELO)
        {
            _playerData.ELO = newELO;
            PlayerPrefs.SetInt("PlayerELO", newELO);
            UpdatePlayerDisplay();
        }

        /// <summary>
        /// Get player data
        /// </summary>
        public PlayerData GetPlayerData()
        {
            return _playerData;
        }
    }

    /// <summary>
    /// Player data ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerData", menuName = "Long Nardi/Player Data")]
    public class PlayerData : ScriptableObject
    {
        public string PlayerId { get; set; }
        public string DisplayName { get; set; }
        public int ELO { get; set; }
        public int GamesPlayed { get; set; }
        public int Wins { get; set; }
    }
}
