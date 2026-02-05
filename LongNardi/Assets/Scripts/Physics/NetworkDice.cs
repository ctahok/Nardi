using System;
using System.Collections;
using UnityEngine;

namespace LongNardi.Physics
{
    /// <summary>
    /// Server-authoritative dice for multiplayer
    /// Task W3-006: Implement Server-Authoritative Dice (Multiplayer)
    /// </summary>
    public class NetworkDice : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Die[] _dice;
        [SerializeField] private DiceThrower _thrower;
        [SerializeField] private DiceResultDetector _detector;

        [Header("Network Settings")]
        [SerializeField] private float _syncInterval = 0.1f;
        [SerializeField] private int _maxSyncAttempts = 10;

        // Server data
        private int _lastServerSeed = 0;
        private int[] _serverDiceValues = new int[2];
        private bool _hasServerData = false;
        private int _syncAttempts = 0;

        // State
        private bool _isSyncing = false;

        private void Start()
        {
            // In multiplayer, wait for server dice data
            // In solo mode, proceed immediately
        }

        /// <summary>
        /// Called by network when dice roll is received from server
        /// </summary>
        /// <param name="seed">Random seed for deterministic physics</param>
        /// <param name="diceValues">Expected dice values</param>
        public void SetServerDiceData(int seed, int[] diceValues)
        {
            _lastServerSeed = seed;
            _serverDiceValues = diceValues;
            _hasServerData = true;
            _syncAttempts = 0;

            // Apply server data with deterministic throw
            _thrower?.SetServerDiceResults(diceValues, seed);
        }

        /// <summary>
        /// Called by network when local client throws dice
        /// </summary>
        public void OnClientThrowRequest()
        {
            // Generate random seed locally
            int localSeed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);

            // Request server roll
            RequestServerRoll(localSeed);
        }

        /// <summary>
        /// Request dice roll from server
        /// </summary>
        private void RequestServerRoll(int seed)
        {
            // This would use Photon Fusion's NetworkRunner
            // For now, simulating server response
            StartCoroutine(SimulateServerResponse(seed));
        }

        /// <summary>
        /// Simulate server response (replace with actual network call)
        /// </summary>
        private IEnumerator SimulateServerResponse(int seed)
        {
            // Simulate network delay
            yield return new WaitForSeconds(0.2f);

            // In production, server would:
            // 1. Validate client is allowed to roll
            // 2. Generate deterministic seed
            // 3. Calculate dice results on server
            // 4. Send seed + results to all clients

            int serverSeed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            int[] serverResults = new int[2]
            {
                UnityEngine.Random.Range(1, 7),
                UnityEngine.Random.Range(1, 7)
            };

            SetServerDiceData(serverSeed, serverResults);
        }

        /// <summary>
        /// Validate dice results match server values
        /// </summary>
        public void ValidateResults()
        {
            if (!_hasServerData) return;

            StartCoroutine(ValidateResultsCoroutine());
        }

        private IEnumerator ValidateResultsCoroutine()
        {
            int attempts = 0;
            bool valid = false;

            while (!valid && attempts < _maxSyncAttempts)
            {
                int[] currentValues = _detector.GetCurrentValues();

                if (currentValues[0] == _serverDiceValues[0] &&
                    currentValues[1] == _serverDiceValues[1])
                {
                    valid = true;
                }

                if (!valid)
                {
                    attempts++;
                    yield return new WaitForSeconds(_syncInterval);

                    // Force re-determination
                    foreach (var die in _dice)
                    {
                        die?.DetermineUpwardFace();
                    }
                }
            }

            if (!valid)
            {
                Debug.LogWarning($"Failed to sync dice results after {attempts} attempts. Using server values.");
                ForceServerValues();
            }
            else
            {
                Debug.Log("Dice results validated successfully.");
            }
        }

        /// <summary>
        /// Force dice to show server values (validation failed)
        /// </summary>
        private void ForceServerValues()
        {
            for (int i = 0; i < _dice.Length && i < _serverDiceValues.Length; i++)
            {
                if (_dice[i] != null)
                {
                    // Override value
                    var die = _dice[i];
                    die.GetType().GetProperty("Value")?.SetValue(die, _serverDiceValues[i]);
                    die.IsSettled = true;
                }
            }
        }

        /// <summary>
        /// Called by network when opponent's dice are rolled
        /// </summary>
        public void OnOpponentDiceRolled(int[] opponentDiceValues)
        {
            // Display opponent's dice
            // Could animate dice appearing with their values
            Debug.Log($"Opponent rolled: {opponentDiceValues[0]}, {opponentDiceValues[1]}");
        }

        /// <summary>
        /// Reset for new turn
        /// </summary>
        public void ResetForNewTurn()
        {
            _hasServerData = false;
            _syncAttempts = 0;
            _lastServerSeed = 0;
        }

        /// <summary>
        /// Enable/disable syncing based on game mode
        /// </summary>
        public void SetMultiplayerMode(bool isMultiplayer)
        {
            _isSyncing = isMultiplayer;

            if (!isMultiplayer)
            {
                // Solo mode - dice work normally
                _thrower?.EnableThrow();
            }
        }

        /// <summary>
        /// Get the server-provided seed (for anti-cheat)
        /// </summary>
        public int GetServerSeed()
        {
            return _lastServerSeed;
        }

        /// <summary>
        /// Get the server-provided dice values
        /// </summary>
        public int[] GetServerDiceValues()
        {
            return _serverDiceValues;
        }
    }
}
