using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Player stats and leaderboard controller
    /// Task W4-009: Implement ELO Display and Leaderboard
    /// </summary>
    public class StatsController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _statsPanel;
        [SerializeField] private Text _currentEloText;
        [SerializeField] private Text _rankText;
        [SerializeField] private Image _rankIcon;
        [SerializeField] private Text _gamesPlayedText;
        [SerializeField] private Text _winsText;
        [SerializeField] private Text _lossesText;
        [SerializeField] private Text _winRateText;

        [Header("ELO Chart")]
        [SerializeField] private RectTransform _chartContainer;
        [SerializeField] private Sprite _chartPointSprite;
        [SerializeField] private Material _chartLineMaterial;
        [SerializeField] private Color _chartLineColor = Color.green;
        [SerializeField] private float _chartPointSize = 8f;

        [Header("Leaderboard")]
        [SerializeField] private Transform _leaderboardContent;
        [SerializeField] private GameObject _leaderboardItemPrefab;
        [SerializeField] private Button _globalTabButton;
        [SerializeField] private Button _regionalTabButton;
        [SerializeField] private Button _friendsTabButton;
        [SerializeField] private Text _leaderboardTitleText;

        [Header("Rank Icons")]
        [SerializeField] private Sprite[] _rankIcons;

        // Data
        private PlayerStats _playerStats;
        private List<EloHistoryPoint> _eloHistory = new List<EloHistoryPoint>();
        private LeaderboardType _currentLeaderboardType = LeaderboardType.Global;
        private List<GameObject> _leaderboardItems = new List<GameObject>();

        private void Awake()
        {
            SetupButtons();
        }

        private void OnEnable()
        {
            LoadPlayerStats();
            LoadEloHistory();
            UpdateUI();
            LoadLeaderboard(_currentLeaderboardType);
        }

        private void SetupButtons()
        {
            _globalTabButton.onClick.AddListener(() => SwitchLeaderboard(LeaderboardType.Global));
            _regionalTabButton.onClick.AddListener(() => SwitchLeaderboard(LeaderboardType.Regional));
            _friendsTabButton.onClick.AddListener(() => SwitchLeaderboard(LeaderboardType.Friends));
        }

        #region Player Stats

        /// <summary>
        /// Load player stats from storage
        /// </summary>
        private void LoadPlayerStats()
        {
            _playerStats = new PlayerStats
            {
                CurrentELO = PlayerPrefs.GetInt("PlayerELO", GameConstants.INITIAL_ELO),
                GamesPlayed = PlayerPrefs.GetInt("GamesPlayed", 0),
                Wins = PlayerPrefs.GetInt("Wins", 0),
                Losses = PlayerPrefs.GetInt("Losses", 0),
                Rank = CalculateRank(PlayerPrefs.GetInt("PlayerELO", GameConstants.INITIAL_ELO))
            };
        }

        /// <summary>
        /// Calculate rank based on ELO
        /// </summary>
        private PlayerRank CalculateRank(int elo)
        {
            return elo switch
            {
                >= 2000 => PlayerRank.Grandmaster,
                >= 1800 => PlayerRank.Master,
                >= 1600 => PlayerRank.Expert,
                >= 1400 => PlayerRank.Advanced,
                >= 1200 => PlayerRank.Intermediate,
                _ => PlayerRank.Beginner
            };
        }

        /// <summary>
        /// Get rank display name
        /// </summary>
        private string GetRankName(PlayerRank rank)
        {
            return rank switch
            {
                PlayerRank.Beginner => "Beginner",
                PlayerRank.Intermediate => "Intermediate",
                PlayerRank.Advanced => "Advanced",
                PlayerRank.Expert => "Expert",
                PlayerRank.Master => "Master",
                PlayerRank.Grandmaster => "Grandmaster",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Get rank icon index
        /// </summary>
        private int GetRankIconIndex(PlayerRank rank)
        {
            return (int)rank;
        }

        #endregion

        #region ELO History & Chart

        /// <summary>
        /// Load ELO history from storage or Firebase
        /// </summary>
        private void LoadEloHistory()
        {
            _eloHistory.Clear();

            // Load from PlayerPrefs (in production, fetch from Firebase)
            string historyJson = PlayerPrefs.GetString("EloHistory", "");

            if (!string.IsNullOrEmpty(historyJson))
            {
                // Parse JSON history
                // For now, generate sample data
                GenerateSampleEloHistory();
            }
            else
            {
                GenerateSampleEloHistory();
            }
        }

        /// <summary>
        /// Generate sample ELO history for demonstration
        /// </summary>
        private void GenerateSampleEloHistory()
        {
            int baseElo = _playerStats.CurrentELO;
            int points = 20;

            for (int i = 0; i < points; i++)
            {
                _eloHistory.Add(new EloHistoryPoint
                {
                    Timestamp = System.DateTime.Now.AddDays(-(points - i)),
                    ELO = baseElo + Random.Range(-100, 100)
                });
            }

            // Ensure last point matches current ELO
            if (_eloHistory.Count > 0)
            {
                _eloHistory[_eloHistory.Count - 1].ELO = baseElo;
            }
        }

        /// <summary>
        /// Draw ELO chart
        /// </summary>
        private void DrawEloChart()
        {
            // Clear existing chart
            foreach (Transform child in _chartContainer)
            {
                Destroy(child.gameObject);
            }

            if (_eloHistory.Count < 2)
                return;

            // Calculate chart dimensions
            float width = _chartContainer.rect.width;
            float height = _chartContainer.rect.height;

            // Find min/max ELO for scaling
            int minElo = int.MaxValue;
            int maxElo = int.MinValue;

            foreach (var point in _eloHistory)
            {
                if (point.ELO < minElo) minElo = point.ELO;
                if (point.ELO > maxElo) maxElo = point.ELO;
            }

            float eloRange = maxElo - minElo;
            if (eloRange < 100) eloRange = 100;

            // Create line renderer
            GameObject lineObj = new GameObject("ChartLine");
            lineObj.transform.SetParent(_chartContainer, false);
            LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
            lineRenderer.material = _chartLineMaterial;
            lineRenderer.color = _chartLineColor;
            lineRenderer.startWidth = 3f;
            lineRenderer.endWidth = 3f;
            lineRenderer.positionCount = _eloHistory.Count;

            // Plot points
            for (int i = 0; i < _eloHistory.Count; i++)
            {
                float x = (i / (float)(_eloHistory.Count - 1)) * width - (width / 2);
                float normalizedElo = (_eloHistory[i].ELO - minElo) / eloRange;
                float y = (normalizedElo * height) - (height / 2);

                Vector3 position = new Vector3(x, y, 0);
                lineRenderer.SetPosition(i, position);

                // Create point marker
                CreateChartPoint(position, _eloHistory[i].ELO);
            }
        }

        /// <summary>
        /// Create a point marker on the chart
        /// </summary>
        private void CreateChartPoint(Vector3 position, int elo)
        {
            GameObject point = new GameObject("ChartPoint");
            point.transform.SetParent(_chartContainer, false);
            point.transform.localPosition = position;

            Image pointImage = point.AddComponent<Image>();
            pointImage.sprite = _chartPointSprite;
            pointImage.color = _chartLineColor;

            RectTransform rectTransform = point.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(_chartPointSize, _chartPointSize);
        }

        #endregion

        #region Leaderboard

        /// <summary>
        /// Switch leaderboard type
        /// </summary>
        private void SwitchLeaderboard(LeaderboardType type)
        {
            _currentLeaderboardType = type;
            _leaderboardTitleText.text = $"{type} Leaderboard";

            // Update tab button states
            _globalTabButton.interactable = type != LeaderboardType.Global;
            _regionalTabButton.interactable = type != LeaderboardType.Regional;
            _friendsTabButton.interactable = type != LeaderboardType.Friends;

            LoadLeaderboard(type);
        }

        /// <summary>
        /// Load leaderboard data
        /// </summary>
        private void LoadLeaderboard(LeaderboardType type)
        {
            // Clear existing items
            foreach (var item in _leaderboardItems)
            {
                if (item != null)
                    Destroy(item);
            }
            _leaderboardItems.Clear();

            // In production, fetch from Firebase
            // For now, generate sample data
            List<LeaderboardEntry> entries = GenerateSampleLeaderboard(type);

            // Create leaderboard items
            for (int i = 0; i < entries.Count; i++)
            {
                CreateLeaderboardItem(entries[i], i + 1);
            }
        }

        /// <summary>
        /// Generate sample leaderboard entries
        /// </summary>
        private List<LeaderboardEntry> GenerateSampleLeaderboard(LeaderboardType type)
        {
            List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

            string[] sampleNames = { "NardiMaster", "BakuKing", "ShekiChampion", "GanjaPro", "AbsheronAce" };

            for (int i = 0; i < 10; i++)
            {
                entries.Add(new LeaderboardEntry
                {
                    Rank = i + 1,
                    PlayerName = i < sampleNames.Length ? sampleNames[i] : $"Player{i + 1}",
                    ELO = 2200 - (i * 80),
                    Wins = 100 - (i * 8),
                    IsLocalPlayer = i == 4 // Mark one as local player
                });
            }

            return entries;
        }

        /// <summary>
        /// Create a leaderboard item UI
        /// </summary>
        private void CreateLeaderboardItem(LeaderboardEntry entry, int displayRank)
        {
            GameObject item = Instantiate(_leaderboardItemPrefab, _leaderboardContent);
            _leaderboardItems.Add(item);

            // Set rank
            Text rankText = item.transform.Find("RankText")?.GetComponent<Text>();
            if (rankText != null)
                rankText.text = displayRank.ToString();

            // Set name
            Text nameText = item.transform.Find("NameText")?.GetComponent<Text>();
            if (nameText != null)
            {
                nameText.text = entry.PlayerName;
                if (entry.IsLocalPlayer)
                    nameText.color = Color.yellow;
            }

            // Set ELO
            Text eloText = item.transform.Find("EloText")?.GetComponent<Text>();
            if (eloText != null)
                eloText.text = entry.ELO.ToString();

            // Set wins
            Text winsText = item.transform.Find("WinsText")?.GetComponent<Text>();
            if (winsText != null)
                winsText.text = entry.Wins.ToString();

            // Highlight local player
            if (entry.IsLocalPlayer)
            {
                Image background = item.GetComponent<Image>();
                if (background != null)
                    background.color = new Color(0.2f, 0.2f, 0.4f);
            }
        }

        #endregion

        #region UI Updates

        /// <summary>
        /// Update all UI elements
        /// </summary>
        private void UpdateUI()
        {
            // Stats
            _currentEloText.text = _playerStats.CurrentELO.ToString();
            _rankText.text = GetRankName(_playerStats.Rank);
            _gamesPlayedText.text = _playerStats.GamesPlayed.ToString();
            _winsText.text = _playerStats.Wins.ToString();
            _lossesText.text = _playerStats.Losses.ToString();

            float winRate = _playerStats.GamesPlayed > 0
                ? (_playerStats.Wins / (float)_playerStats.GamesPlayed) * 100
                : 0;
            _winRateText.text = $"{winRate:F1}%";

            // Rank icon
            int iconIndex = GetRankIconIndex(_playerStats.Rank);
            if (iconIndex >= 0 && iconIndex < _rankIcons.Length)
            {
                _rankIcon.sprite = _rankIcons[iconIndex];
            }

            // Chart
            DrawEloChart();
        }

        /// <summary>
        /// Show the stats panel
        /// </summary>
        public void Show()
        {
            _statsPanel.SetActive(true);
        }

        /// <summary>
        /// Hide the stats panel
        /// </summary>
        public void Hide()
        {
            _statsPanel.SetActive(false);
        }

        #endregion

        #region Data Structures

        private class PlayerStats
        {
            public int CurrentELO { get; set; }
            public int GamesPlayed { get; set; }
            public int Wins { get; set; }
            public int Losses { get; set; }
            public PlayerRank Rank { get; set; }
        }

        private class EloHistoryPoint
        {
            public System.DateTime Timestamp { get; set; }
            public int ELO { get; set; }
        }

        private class LeaderboardEntry
        {
            public int Rank { get; set; }
            public string PlayerName { get; set; }
            public int ELO { get; set; }
            public int Wins { get; set; }
            public bool IsLocalPlayer { get; set; }
        }

        private enum PlayerRank
        {
            Beginner,
            Intermediate,
            Advanced,
            Expert,
            Master,
            Grandmaster
        }

        private enum LeaderboardType
        {
            Global,
            Regional,
            Friends
        }

        #endregion
    }
}
