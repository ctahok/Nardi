using System;
using UnityEngine;
using Fusion;

namespace LongNardi.Network
{
    /// <summary>
    /// Turn timer with server enforcement
    /// Task W5-005: Implement Turn Timer
    /// </summary>
    public class TurnTimer : NetworkBehaviour
    {
        [Header("Settings")]
        [Networked] public int TurnTimeSeconds { get; set; } = 60;
        [Networked] public TickTimer Timer { get; set; }
        [Networked] public NetworkBool IsActive { get; set; }
        
        [Header("UI References")]
        [SerializeField] private UnityEngine.UI.Text _timerText;
        [SerializeField] private UnityEngine.UI.Image _timerFillBar;

        [Header("Audio")]
        [SerializeField] private AudioClip _tickSound;
        [SerializeField] private AudioClip _timeoutSound;
        private AudioSource _audioSource;

        // Events
        public event Action OnTurnTimeout;

        private void Awake()
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }

        public override void Spawned()
        {
            Timer = TickTimer.None;
            IsActive = false;
        }

        public override void FixedUpdateNetwork()
        {
            if (!IsActive) return;
            if (!Object.HasStateAuthority) return;

            // Check if timer expired
            if (Timer.Expired(Runner))
            {
                OnTimerExpired();
            }
        }

        private void Update()
        {
            if (!IsActive) return;

            // Update UI
            UpdateTimerUI();
        }

        /// <summary>
        /// Start the turn timer
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void RPC_StartTimer()
        {
            if (Object.HasStateAuthority)
            {
                Timer = TickTimer.CreateFromSeconds(Runner, TurnTimeSeconds);
                IsActive = true;
            }

            Debug.Log($"Turn timer started: {TurnTimeSeconds}s");
        }

        /// <summary>
        /// Stop the turn timer
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void RPC_StopTimer()
        {
            if (Object.HasStateAuthority)
            {
                Timer = TickTimer.None;
                IsActive = false;
            }

            Debug.Log("Turn timer stopped");
        }

        /// <summary>
        /// Reset the turn timer
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void RPC_ResetTimer()
        {
            RPC_StopTimer();
            RPC_StartTimer();
        }

        /// <summary>
        /// Called when timer expires
        /// </summary>
        private void OnTimerExpired()
        {
            if (!Object.HasStateAuthority) return;

            Debug.LogWarning("Turn timer expired!");
            
            IsActive = false;
            Timer = TickTimer.None;

            // Notify all clients
            RPC_TimerExpired();
        }

        /// <summary>
        /// Broadcast timeout to all clients
        /// </summary>
        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_TimerExpired()
        {
            // Play timeout sound
            if (_timeoutSound != null && _audioSource != null)
            {
                _audioSource.PlayOneShot(_timeoutSound);
            }

            OnTurnTimeout?.Invoke();
            Debug.Log("Turn forfeited due to timeout");
        }

        /// <summary>
        /// Update timer UI
        /// </summary>
        private void UpdateTimerUI()
        {
            if (!IsActive)
            {
                if (_timerText != null) _timerText.text = "";
                if (_timerFillBar != null) _timerFillBar.fillAmount = 0f;
                return;
            }

            float remaining = Timer.RemainingTime(Runner) ?? 0f;
            int seconds = Mathf.CeilToInt(remaining);

            // Update text
            if (_timerText != null)
            {
                _timerText.text = FormatTime(seconds);
                
                // Change color when low
                if (seconds <= 10)
                {
                    _timerText.color = Color.red;
                    
                    // Play tick sound
                    if (seconds > 0 && seconds <= 5 && _tickSound != null && _audioSource != null)
                    {
                        if (!_audioSource.isPlaying)
                        {
                            _audioSource.PlayOneShot(_tickSound);
                        }
                    }
                }
                else if (seconds <= 30)
                {
                    _timerText.color = Color.yellow;
                }
                else
                {
                    _timerText.color = Color.white;
                }
            }

            // Update fill bar
            if (_timerFillBar != null)
            {
                float fillAmount = remaining / TurnTimeSeconds;
                _timerFillBar.fillAmount = fillAmount;
                
                // Change color
                if (fillAmount <= 0.17f)  // 10 seconds
                {
                    _timerFillBar.color = Color.red;
                }
                else if (fillAmount <= 0.5f)  // 30 seconds
                {
                    _timerFillBar.color = Color.yellow;
                }
                else
                {
                    _timerFillBar.color = Color.green;
                }
            }
        }

        /// <summary>
        /// Format time as MM:SS
        /// </summary>
        private string FormatTime(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            return $"{minutes:00}:{seconds:00}";
        }

        /// <summary>
        /// Get remaining time in seconds
        /// </summary>
        public float GetRemainingTime()
        {
            if (!IsActive) return 0f;
            return Timer.RemainingTime(Runner) ?? 0f;
        }

        /// <summary>
        /// Check if timer is running
        /// </summary>
        public bool IsRunning => IsActive;

        /// <summary>
        /// Set custom turn time
        /// </summary>
        public void SetTurnTime(int seconds)
        {
            if (Object.HasStateAuthority)
            {
                TurnTimeSeconds = seconds;
            }
        }
    }
}
