using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Fusion;

namespace LongNardi.Network
{
    /// <summary>
    /// ELO-based matchmaking system
    /// Task W5-002: Implement Matchmaking
    /// </summary>
    public class MatchmakingManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _initialEloTolerance = 100;
        [SerializeField] private int _toleranceIncrement = 50;
        [SerializeField] private int _maxTolerance = 500;
        [SerializeField] private float _toleranceExpandInterval = 10f;
        [SerializeField] private float _matchmakingTimeout = 60f;

        [Header("Network Reference")]
        [SerializeField] private NetworkManager _networkManager;

        // State
        private bool _isSearching = false;
        private float _searchStartTime;
        private int _playerElo;
        private string _matchmakingRegion;

        // Events
        public event Action<string> OnMatchFound;
        public event Action OnMatchmakingCancelled;
        public event Action<string> OnMatchmakingFailed;

        /// <summary>
        /// Start searching for a match
        /// </summary>
        public void StartMatchmaking(int playerElo, string region = "")
        {
            if (_isSearching)
            {
                Debug.LogWarning("Already searching for match");
                return;
            }

            _isSearching = true;
            _searchStartTime = Time.time;
            _playerElo = playerElo;
            _matchmakingRegion = region;

            Debug.Log($"Starting matchmaking with ELO: {playerElo}, Region: {region}");
            
            StartCoroutine(SearchForMatch());
        }

        /// <summary>
        /// Cancel matchmaking search
        /// </summary>
        public void CancelMatchmaking()
        {
            _isSearching = false;
            OnMatchmakingCancelled?.Invoke();
            Debug.Log("Matchmaking cancelled");
        }

        /// <summary>
        /// Search for match with expanding ELO tolerance
        /// </summary>
        private System.Collections.IEnumerator SearchForMatch()
        {
            while (_isSearching)
            {
                float elapsed = Time.time - _searchStartTime;

                // Check timeout
                if (elapsed > _matchmakingTimeout)
                {
                    _isSearching = false;
                    OnMatchmakingFailed?.Invoke("Matchmaking timeout");
                    yield break;
                }

                // Calculate current tolerance
                int currentTolerance = GetCurrentTolerance(elapsed);

                // Search for session
                var sessionTask = FindMatchingSession(currentTolerance);
                yield return new WaitUntil(() => sessionTask.IsCompleted);

                if (sessionTask.Result != null)
                {
                    // Match found
                    _isSearching = false;
                    string roomName = sessionTask.Result;
                    OnMatchFound?.Invoke(roomName);
                    
                    // Join the room
                    _networkManager.StartClient(roomName);
                    yield break;
                }

                // Wait before next search
                yield return new WaitForSeconds(1f);
            }
        }

        /// <summary>
        /// Get current ELO tolerance based on search time
        /// </summary>
        private int GetCurrentTolerance(float elapsedSeconds)
        {
            int expansions = (int)(elapsedSeconds / _toleranceExpandInterval);
            int tolerance = _initialEloTolerance + (expansions * _toleranceIncrement);
            return Mathf.Min(tolerance, _maxTolerance);
        }

        /// <summary>
        /// Find a matching session (simulated - in production uses Photon session list)
        /// </summary>
        private async Task<string> FindMatchingSession(int tolerance)
        {
            // In production, this would query Photon session list
            // For now, simulating with custom property filtering

            // Simulate network delay
            await Task.Delay(500);

            // Generate room name based on ELO bracket
            int eloBracket = (_playerElo / 100) * 100;
            string roomName = $"LongNardi_{eloBracket}_{UnityEngine.Random.Range(1000, 9999)}";

            // In production: Check if room exists with compatible ELO
            // If found, return room name
            // If not found, create new room

            // For now, randomly decide if match found (simulate)
            bool matchFound = UnityEngine.Random.value > 0.7f;

            if (matchFound)
            {
                return roomName;
            }

            return null;
        }

        /// <summary>
        /// Create a new room and wait for opponent
        /// </summary>
        public void CreateRoomAndWait(int playerElo)
        {
            int eloBracket = (playerElo / 100) * 100;
            string roomName = $"LongNardi_{eloBracket}_{UnityEngine.Random.Range(1000, 9999)}";

            // Set custom properties for matchmaking
            var customProps = new Dictionary<string, object>
            {
                { "elo", playerElo },
                { "eloBracket", eloBracket },
                { "region", _matchmakingRegion }
            };

            // Start as host
            _networkManager.StartHost(roomName);
            
            Debug.Log($"Created room: {roomName} with ELO: {playerElo}");
        }

        /// <summary>
        /// Check if two players are a good match
        /// </summary>
        public bool IsGoodMatch(int player1Elo, int player2Elo, float searchTimeSeconds)
        {
            int tolerance = GetCurrentTolerance(searchTimeSeconds);
            return Mathf.Abs(player1Elo - player2Elo) <= tolerance;
        }

        /// <summary>
        /// Get matchmaking status text
        /// </summary>
        public string GetStatusText()
        {
            if (!_isSearching)
                return "";

            float elapsed = Time.time - _searchStartTime;
            int tolerance = GetCurrentTolerance(elapsed);

            return $"Searching... ELO: {_playerElo} ± {tolerance}\nTime: {(int)elapsed}s";
        }

        /// <summary>
        /// Check if currently searching
        /// </summary>
        public bool IsSearching => _isSearching;
    }

    /// <summary>
    /// Matchmaking UI controller
    /// </summary>
    public class MatchmakingUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _searchPanel;
        [SerializeField] private UnityEngine.UI.Text _statusText;
        [SerializeField] private UnityEngine.UI.Button _cancelButton;
        [SerializeField] private MatchmakingManager _matchmaking;

        private void Start()
        {
            _searchPanel.SetActive(false);
            _cancelButton.onClick.AddListener(OnCancelClicked);

            // Subscribe to events
            _matchmaking.OnMatchFound += OnMatchFound;
            _matchmaking.OnMatchmakingCancelled += OnMatchmakingCancelled;
            _matchmaking.OnMatchmakingFailed += OnMatchmakingFailed;
        }

        public void ShowSearching()
        {
            _searchPanel.SetActive(true);
        }

        public void HideSearching()
        {
            _searchPanel.SetActive(false);
        }

        private void Update()
        {
            if (_matchmaking.IsSearching)
            {
                _statusText.text = _matchmaking.GetStatusText();
            }
        }

        private void OnCancelClicked()
        {
            _matchmaking.CancelMatchmaking();
        }

        private void OnMatchFound(string roomName)
        {
            Debug.Log($"Match found: {roomName}");
            HideSearching();
            // Transition to game scene
        }

        private void OnMatchmakingCancelled()
        {
            HideSearching();
        }

        private void OnMatchmakingFailed(string reason)
        {
            Debug.LogError($"Matchmaking failed: {reason}");
            HideSearching();
            // Show error message
        }
    }
}
