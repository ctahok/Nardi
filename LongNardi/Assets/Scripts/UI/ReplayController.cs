using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Game replay viewer for completed matches
    /// Task W4-010: Create Replay Viewer
    /// </summary>
    public class ReplayController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _replayPanel;
        [SerializeField] private Text _turnInfoText;
        [SerializeField] private Text _diceDisplayText;
        [SerializeField] private Text _moveInfoText;
        [SerializeField] private Button _playPauseButton;
        [SerializeField] private Button _stepBackButton;
        [SerializeField] private Button _stepForwardButton;
        [SerializeField] private Button _jumpStartButton;
        [SerializeField] private Button _jumpEndButton;
        [SerializeField] private Slider _progressSlider;
        [SerializeField] private Text _matchInfoText;
        [SerializeField] private Button _closeButton;

        [Header("Board References")]
        [SerializeField] private BoardView _boardView;
        [SerializeField] private GameObject _diceDisplay;

        [Header("Replay Settings")]
        [SerializeField] private float _autoPlayInterval = 2f;
        [SerializeField] private float _moveAnimationSpeed = 1f;

        // Replay state
        private List<Move> _moveHistory = new List<Move>();
        private int _currentMoveIndex = -1;
        private bool _isPlaying = false;
        private bool _isAutoPlaying = false;
        private Coroutine _autoPlayCoroutine;
        private BoardState _replayBoardState;

        // Match info
        private string _matchId;
        private System.DateTime _matchDate;
        private int _whiteFinalElo;
        private int _blackFinalElo;
        private WinType _winType;

        private void Awake()
        {
            if (_boardView == null)
                _boardView = FindObjectOfType<BoardView>();

            SetupButtons();
        }

        private void SetupButtons()
        {
            _playPauseButton.onClick.AddListener(ToggleAutoPlay);
            _stepBackButton.onClick.AddListener(StepBack);
            _stepForwardButton.onClick.AddListener(StepForward);
            _jumpStartButton.onClick.AddListener(JumpToStart);
            _jumpEndButton.onClick.AddListener(JumpToEnd);
            _progressSlider.onValueChanged.AddListener(OnProgressSliderChanged);
            _closeButton.onClick.AddListener(CloseReplay);
        }

        #region Replay Loading

        /// <summary>
        /// Load a match for replay from match ID
        /// </summary>
        public void LoadReplay(string matchId)
        {
            _matchId = matchId;

            // In production, fetch from Firebase
            // For now, load from PlayerPrefs or generate sample
            LoadMatchData(matchId);

            InitializeReplay();
        }

        /// <summary>
        /// Load match data from storage
        /// </summary>
        private void LoadMatchData(string matchId)
        {
            // Load match data
            string matchJson = PlayerPrefs.GetString($"Match_{matchId}", "");

            if (!string.IsNullOrEmpty(matchJson))
            {
                // Parse match data
                // For now, generate sample data
                GenerateSampleMatchData();
            }
            else
            {
                GenerateSampleMatchData();
            }
        }

        /// <summary>
        /// Generate sample match data for demonstration
        /// </summary>
        private void GenerateSampleMatchData()
        {
            _matchDate = System.DateTime.Now.AddDays(-1);
            _whiteFinalElo = 1450;
            _blackFinalElo = 1380;
            _winType = WinType.Normal;

            _moveHistory = new List<Move>
            {
                new Move { TurnNumber = 1, PlayerId = "white", DiceRoll = new[] { 5, 3 }, FromPoint = 24, ToPoint = 19 },
                new Move { TurnNumber = 1, PlayerId = "white", DiceRoll = new[] { 5, 3 }, FromPoint = 19, ToPoint = 16 },
                new Move { TurnNumber = 2, PlayerId = "black", DiceRoll = new[] { 6, 2 }, FromPoint = 12, ToPoint = 6 },
                new Move { TurnNumber = 2, PlayerId = "black", DiceRoll = new[] { 6, 2 }, FromPoint = 6, ToPoint = 4 },
                new Move { TurnNumber = 3, PlayerId = "white", DiceRoll = new[] { 4, 4 }, FromPoint = 24, ToPoint = 20 },
                new Move { TurnNumber = 3, PlayerId = "white", DiceRoll = new[] { 4, 4 }, FromPoint = 20, ToPoint = 16 },
                new Move { TurnNumber = 3, PlayerId = "white", DiceRoll = new[] { 4, 4 }, FromPoint = 16, ToPoint = 12 },
                new Move { TurnNumber = 3, PlayerId = "white", DiceRoll = new[] { 4, 4 }, FromPoint = 12, ToPoint = 8 },
                new Move { TurnNumber = 4, PlayerId = "black", DiceRoll = new[] { 2, 1 }, FromPoint = 12, ToPoint = 10 },
                new Move { TurnNumber = 4, PlayerId = "black", DiceRoll = new[] { 2, 1 }, FromPoint = 10, ToPoint = 9 }
            };
        }

        /// <summary>
        /// Initialize replay state
        /// </summary>
        private void InitializeReplay()
        {
            _replayBoardState = BoardState.InitialPosition();
            _currentMoveIndex = -1;
            _isPlaying = false;
            _isAutoPlaying = false;

            // Reset board to initial state
            _boardView.ResetToInitialState();

            // Update UI
            UpdateMatchInfo();
            UpdateTurnInfo();
            UpdateProgressSlider();
            UpdateButtonStates();

            _replayPanel.SetActive(true);
        }

        #endregion

        #region Replay Controls

        /// <summary>
        /// Step forward one move
        /// </summary>
        public void StepForward()
        {
            if (_currentMoveIndex >= _moveHistory.Count - 1)
                return;

            _currentMoveIndex++;
            ApplyMove(_moveHistory[_currentMoveIndex]);
            UpdateTurnInfo();
            UpdateProgressSlider();
        }

        /// <summary>
        /// Step back one move
        /// </summary>
        public void StepBack()
        {
            if (_currentMoveIndex < 0)
                return;

            // Reset and replay up to previous move
            int targetIndex = _currentMoveIndex - 1;
            ResetToMove(targetIndex);
        }

        /// <summary>
        /// Jump to start of replay
        /// </summary>
        public void JumpToStart()
        {
            StopAutoPlay();
            ResetToMove(-1);
        }

        /// <summary>
        /// Jump to end of replay
        /// </summary>
        public void JumpToEnd()
        {
            StopAutoPlay();
            ResetToMove(_moveHistory.Count - 1);
        }

        /// <summary>
        /// Toggle auto-play
        /// </summary>
        public void ToggleAutoPlay()
        {
            if (_isAutoPlaying)
            {
                StopAutoPlay();
            }
            else
            {
                StartAutoPlay();
            }
        }

        /// <summary>
        /// Start auto-play
        /// </summary>
        private void StartAutoPlay()
        {
            _isAutoPlaying = true;
            UpdatePlayPauseButton();
            _autoPlayCoroutine = StartCoroutine(AutoPlayRoutine());
        }

        /// <summary>
        /// Stop auto-play
        /// </summary>
        private void StopAutoPlay()
        {
            _isAutoPlaying = false;
            UpdatePlayPauseButton();

            if (_autoPlayCoroutine != null)
            {
                StopCoroutine(_autoPlayCoroutine);
                _autoPlayCoroutine = null;
            }
        }

        /// <summary>
        /// Auto-play coroutine
        /// </summary>
        private IEnumerator AutoPlayRoutine()
        {
            while (_isAutoPlaying && _currentMoveIndex < _moveHistory.Count - 1)
            {
                StepForward();
                yield return new WaitForSeconds(_autoPlayInterval);
            }

            // Reached end
            StopAutoPlay();
        }

        /// <summary>
        /// Handle progress slider change
        /// </summary>
        private void OnProgressSliderChanged(float value)
        {
            if (_isAutoPlaying)
                StopAutoPlay();

            int targetIndex = Mathf.RoundToInt(value * (_moveHistory.Count - 1));
            ResetToMove(targetIndex);
        }

        #endregion

        #region Move Application

        /// <summary>
        /// Apply a move to the replay state
        /// </summary>
        private void ApplyMove(Move move)
        {
            // Update board state
            PlayerColor color = move.PlayerId == "white" ? PlayerColor.White : PlayerColor.Black;

            // Animate the move on board
            StartCoroutine(AnimateMove(move, color));

            // Update board state logic
            _replayBoardState = MoveExecutor.ExecuteMove(_replayBoardState, move, color);
        }

        /// <summary>
        /// Animate a move on the board
        /// </summary>
        private IEnumerator AnimateMove(Move move, PlayerColor color)
        {
            // Get checker at from position
            // This would integrate with BoardView to animate
            // For now, just update the visual representation

            yield return new WaitForSeconds(0.5f / _moveAnimationSpeed);
        }

        /// <summary>
        /// Reset board to specific move index
        /// </summary>
        private void ResetToMove(int targetIndex)
        {
            // Reset board to initial state
            _replayBoardState = BoardState.InitialPosition();
            _boardView.ResetToInitialState();

            // Replay all moves up to target
            for (int i = 0; i <= targetIndex && i < _moveHistory.Count; i++)
            {
                Move move = _moveHistory[i];
                PlayerColor color = move.PlayerId == "white" ? PlayerColor.White : PlayerColor.Black;
                _replayBoardState = MoveExecutor.ExecuteMove(_replayBoardState, move, color);

                // Update visual (without animation for speed)
                UpdateBoardVisualForMove(move, color);
            }

            _currentMoveIndex = targetIndex;
            UpdateTurnInfo();
            UpdateProgressSlider();
        }

        /// <summary>
        /// Update board visual for a move (without animation)
        /// </summary>
        private void UpdateBoardVisualForMove(Move move, PlayerColor color)
        {
            // This would update the BoardView to reflect the move
            // Integration with BoardView needed
        }

        #endregion

        #region UI Updates

        /// <summary>
        /// Update turn information display
        /// </summary>
        private void UpdateTurnInfo()
        {
            if (_currentMoveIndex < 0 || _currentMoveIndex >= _moveHistory.Count)
            {
                _turnInfoText.text = "Initial Position";
                _diceDisplayText.text = "--";
                _moveInfoText.text = "Ready to start";
                return;
            }

            Move move = _moveHistory[_currentMoveIndex];
            string playerName = move.PlayerId == "white" ? "White" : "Black";

            _turnInfoText.text = $"Turn {move.TurnNumber}: {playerName}";
            _diceDisplayText.text = $"{move.DiceRoll[0]}-{move.DiceRoll[1]}";
            _moveInfoText.text = $"{move.FromPoint} \u2192 {move.ToPoint}";
        }

        /// <summary>
        /// Update match information display
        /// </summary>
        private void UpdateMatchInfo()
        {
            string winTypeStr = _winType switch
            {
                WinType.Normal => "Normal",
                WinType.Mars => "Mars",
                WinType.Oin => "Oin",
                _ => "Unknown"
            };

            _matchInfoText.text = $"Match: {_matchDate:yyyy-MM-dd} | Win: {winTypeStr}";
        }

        /// <summary>
        /// Update progress slider
        /// </summary>
        private void UpdateProgressSlider()
        {
            if (_moveHistory.Count == 0)
            {
                _progressSlider.value = 0;
                return;
            }

            float progress = (_currentMoveIndex + 1) / (float)_moveHistory.Count;
            _progressSlider.value = progress;
        }

        /// <summary>
        /// Update button states
        /// </summary>
        private void UpdateButtonStates()
        {
            _stepBackButton.interactable = _currentMoveIndex >= 0;
            _stepForwardButton.interactable = _currentMoveIndex < _moveHistory.Count - 1;
            _jumpStartButton.interactable = _currentMoveIndex >= 0;
            _jumpEndButton.interactable = _currentMoveIndex < _moveHistory.Count - 1;
        }

        /// <summary>
        /// Update play/pause button icon
        /// </summary>
        private void UpdatePlayPauseButton()
        {
            Text buttonText = _playPauseButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = _isAutoPlaying ? "Pause" : "Play";
            }
        }

        #endregion

        #region Cleanup

        /// <summary>
        /// Close replay and return to previous screen
        /// </summary>
        public void CloseReplay()
        {
            StopAutoPlay();
            _replayPanel.SetActive(false);

            // Return to match history or main menu
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        #endregion

        #region Data Structures

        [System.Serializable]
        public class ReplayData
        {
            public string MatchId;
            public System.DateTime MatchDate;
            public string WhitePlayerId;
            public string BlackPlayerId;
            public int WhiteELO;
            public int BlackELO;
            public WinType WinType;
            public List<Move> MoveHistory;
            public float DurationMinutes;
        }

        #endregion
    }
}
