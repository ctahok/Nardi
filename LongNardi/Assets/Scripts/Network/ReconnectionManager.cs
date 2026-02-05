using System;
using System.Collections;
using UnityEngine;
using Fusion;

namespace LongNardi.Network
{
    /// <summary>
    /// Handles disconnection and reconnection
    /// Task W5-004: Implement Reconnection Logic
    /// </summary>
    public class ReconnectionManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _reconnectTimeout = 30f;
        [SerializeField] private float _reconnectAttemptInterval = 2f;
        [SerializeField] private int _maxReconnectAttempts = 10;

        [Header("References")]
        [SerializeField] private NetworkManager _networkManager;
        [SerializeField] private NetworkGameState _gameState;

        [Header("UI References")]
        [SerializeField] private GameObject _reconnectingPanel;
        [SerializeField] private UnityEngine.UI.Text _reconnectStatusText;

        // State
        private bool _isReconnecting = false;
        private float _disconnectTime;
        private int _reconnectAttempts = 0;
        private string _lastRoomName;
        private NetworkRunner _lastRunner;

        // Events
        public event Action OnReconnected;
        public event Action OnReconnectFailed;

        private void Start()
        {
            if (_reconnectingPanel != null)
            {
                _reconnectingPanel.SetActive(false);
            }

            // Subscribe to network events
            if (_networkManager != null)
            {
                _networkManager.OnDisconnectedFromServer += OnDisconnected;
                _networkManager.OnConnectedToServer += OnConnected;
            }
        }

        /// <summary>
        /// Called when disconnected from server
        /// </summary>
        private void OnDisconnected(NetworkRunner runner)
        {
            if (_isReconnecting) return;

            Debug.LogWarning("Disconnected from server, attempting reconnection...");
            
            _disconnectTime = Time.time;
            _lastRunner = runner;
            _reconnectAttempts = 0;
            
            StartReconnection();
        }

        /// <summary>
        /// Called when connected to server
        /// </summary>
        private void OnConnected(NetworkRunner runner)
        {
            if (_isReconnecting)
            {
                Debug.Log("Reconnection successful!");
                StopReconnection(true);
            }
        }

        /// <summary>
        /// Start reconnection attempts
        /// </summary>
        private void StartReconnection()
        {
            _isReconnecting = true;
            
            if (_reconnectingPanel != null)
            {
                _reconnectingPanel.SetActive(true);
            }

            StartCoroutine(ReconnectionCoroutine());
        }

        /// <summary>
        /// Reconnection loop
        /// </summary>
        private IEnumerator ReconnectionCoroutine()
        {
            while (_isReconnecting)
            {
                float elapsed = Time.time - _disconnectTime;

                // Check timeout
                if (elapsed > _reconnectTimeout)
                {
                    Debug.LogError("Reconnection timeout");
                    StopReconnection(false);
                    yield break;
                }

                // Check max attempts
                if (_reconnectAttempts >= _maxReconnectAttempts)
                {
                    Debug.LogError("Max reconnection attempts reached");
                    StopReconnection(false);
                    yield break;
                }

                // Update UI
                UpdateReconnectUI(elapsed, _reconnectAttempts);

                // Attempt reconnection
                _reconnectAttempts++;
                AttemptReconnect();

                // Wait before next attempt
                yield return new WaitForSeconds(_reconnectAttemptInterval);
            }
        }

        /// <summary>
        /// Attempt to reconnect to the same room
        /// </summary>
        private async void AttemptReconnect()
        {
            Debug.Log($"Reconnection attempt #{_reconnectAttempts}...");

            if (_networkManager.Runner != null)
            {
                // Already have a runner, try to rejoin
                try
                {
                    // Get session name from runner
                    var sessionInfo = _networkManager.Runner.SessionInfo;
                    if (sessionInfo != null)
                    {
                        _lastRoomName = sessionInfo.Name;
                        _networkManager.StartClient(_lastRoomName);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Reconnection attempt failed: {e.Message}");
                }
            }
        }

        /// <summary>
        /// Stop reconnection attempts
        /// </summary>
        private void StopReconnection(bool success)
        {
            _isReconnecting = false;

            if (_reconnectingPanel != null)
            {
                _reconnectingPanel.SetActive(false);
            }

            if (success)
            {
                // Resync game state
                ResyncGameState();
                OnReconnected?.Invoke();
            }
            else
            {
                // Return to main menu or show error
                OnReconnectFailed?.Invoke();
                ForfeitMatch();
            }
        }

        /// <summary>
        /// Resync game state after reconnection
        /// </summary>
        private void ResyncGameState()
        {
            if (_gameState != null)
            {
                // Request full state from server
                Debug.Log("Resyncing game state...");
                
                // The NetworkGameState will automatically sync via Fusion
                // Just need to update UI
                StartCoroutine(WaitForStateSync());
            }
        }

        /// <summary>
        /// Wait for state to sync from server
        /// </summary>
        private IEnumerator WaitForStateSync()
        {
            yield return new WaitForSeconds(1f);
            
            // State should be synced now
            Debug.Log("Game state resynced");
            
            // Update local UI/controllers
            // This would trigger board view updates, etc.
        }

        /// <summary>
        /// Forfeit match due to disconnect
        /// </summary>
        private void ForfeitMatch()
        {
            Debug.Log("Match forfeited due to disconnect");
            
            // Return to main menu
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        /// <summary>
        /// Update reconnection UI
        /// </summary>
        private void UpdateReconnectUI(float elapsed, int attempts)
        {
            if (_reconnectStatusText != null)
            {
                int remaining = (int)(_reconnectTimeout - elapsed);
                _reconnectStatusText.text = 
                    $"Reconnecting...\nAttempt {attempts}/{_maxReconnectAttempts}\nTimeout in {remaining}s";
            }
        }

        /// <summary>
        /// Manually cancel reconnection
        /// </summary>
        public void CancelReconnection()
        {
            if (_isReconnecting)
            {
                Debug.Log("Reconnection cancelled by user");
                StopReconnection(false);
            }
        }

        /// <summary>
        /// Check if currently reconnecting
        /// </summary>
        public bool IsReconnecting => _isReconnecting;
    }
}
