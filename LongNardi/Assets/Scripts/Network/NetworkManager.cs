using System;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Fusion.Sockets;

namespace LongNardi.Network
{
    /// <summary>
    /// Photon Fusion network manager
    /// Task W5-001: Setup Photon Fusion
    /// </summary>
    public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        [Header("Network Settings")]
        [SerializeField] private string _gameVersion = "1.0";
        [SerializeField] private int _maxPlayers = 2;
        [SerializeField] private string _photonAppId;

        [Header("Scene References")]
        [SerializeField] private NetworkPrefabRef _playerPrefab;

        private NetworkRunner _runner;
        private Dictionary<PlayerRef, NetworkObject> _spawnedPlayers = new();

        // Events
        public event Action<NetworkRunner> OnConnectedToServer;
        public event Action<NetworkRunner> OnDisconnectedFromServer;
        public event Action<PlayerRef> OnPlayerJoined;
        public event Action<PlayerRef> OnPlayerLeft;

        private void Start()
        {
            // Load Photon App ID from environment or config
            if (string.IsNullOrEmpty(_photonAppId))
            {
                _photonAppId = Environment.GetEnvironmentVariable("PHOTON_APP_ID");
            }
        }

        /// <summary>
        /// Start network runner in host mode
        /// </summary>
        public async void StartHost(string roomName)
        {
            _runner = gameObject.AddComponent<NetworkRunner>();
            _runner.ProvideInput = true;

            var startGameArgs = new StartGameArgs
            {
                GameMode = GameMode.Host,
                SessionName = roomName,
                Scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex,
                SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>(),
                PlayerCount = _maxPlayers
            };

            var result = await _runner.StartGame(startGameArgs);

            if (result.Ok)
            {
                Debug.Log($"Host started successfully for room: {roomName}");
                OnConnectedToServer?.Invoke(_runner);
            }
            else
            {
                Debug.LogError($"Failed to start host: {result.ShutdownReason}");
            }
        }

        /// <summary>
        /// Start network runner in client mode
        /// </summary>
        public async void StartClient(string roomName)
        {
            _runner = gameObject.AddComponent<NetworkRunner>();
            _runner.ProvideInput = true;

            var startGameArgs = new StartGameArgs
            {
                GameMode = GameMode.Client,
                SessionName = roomName,
                Scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex,
                SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>(),
                PlayerCount = _maxPlayers
            };

            var result = await _runner.StartGame(startGameArgs);

            if (result.Ok)
            {
                Debug.Log($"Client connected to room: {roomName}");
                OnConnectedToServer?.Invoke(_runner);
            }
            else
            {
                Debug.LogError($"Failed to connect: {result.ShutdownReason}");
            }
        }

        /// <summary>
        /// Disconnect from network
        /// </summary>
        public void Disconnect()
        {
            if (_runner != null)
            {
                _runner.Shutdown();
            }
        }

        #region INetworkRunnerCallbacks Implementation

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            Debug.Log($"Player joined: {player}");

            // Spawn player object if host
            if (runner.IsServer)
            {
                Vector3 spawnPosition = Vector3.zero;
                NetworkObject networkPlayerObject = runner.Spawn(_playerPrefab, spawnPosition, Quaternion.identity, player);
                _spawnedPlayers.Add(player, networkPlayerObject);
            }

            OnPlayerJoined?.Invoke(player);
        }

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            Debug.Log($"Player left: {player}");

            // Despawn player object
            if (_spawnedPlayers.TryGetValue(player, out NetworkObject networkObject))
            {
                runner.Despawn(networkObject);
                _spawnedPlayers.Remove(player);
            }

            OnPlayerLeft?.Invoke(player);
        }

        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
            // Input handling - will be implemented in game controller
        }

        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
        {
            // Handle missing input
        }

        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            Debug.Log($"Network shutdown: {shutdownReason}");
            OnDisconnectedFromServer?.Invoke(runner);
        }

        public void OnConnectedToServer(NetworkRunner runner)
        {
            Debug.Log("Connected to Photon Cloud");
            OnConnectedToServer?.Invoke(runner);
        }

        public void OnDisconnectedFromServer(NetworkRunner runner)
        {
            Debug.Log("Disconnected from Photon Cloud");
            OnDisconnectedFromServer?.Invoke(runner);
        }

        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
            // Accept or reject connection requests
            request.Accept();
        }

        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            Debug.LogError($"Connection failed: {reason}");
        }

        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
        {
            // Handle custom messages
        }

        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
            // Session list updated
        }

        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
        {
            // Custom authentication response
        }

        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
            // Handle host migration
        }

        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ArraySegment<byte> data)
        {
            // Reliable data received
        }

        public void OnSceneLoadDone(NetworkRunner runner)
        {
            // Scene load complete
        }

        public void OnSceneLoadStart(NetworkRunner runner)
        {
            // Scene load started
        }

        #endregion

        /// <summary>
        /// Get the network runner instance
        /// </summary>
        public NetworkRunner Runner => _runner;

        /// <summary>
        /// Check if this instance is the host
        /// </summary>
        public bool IsHost => _runner != null && _runner.IsServer;

        /// <summary>
        /// Get local player reference
        /// </summary>
        public PlayerRef LocalPlayer => _runner?.LocalPlayer ?? default;
    }
}
