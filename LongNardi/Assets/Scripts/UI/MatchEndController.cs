using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Match end screen with ELO update
    /// Task W4-005: Implement Match End Screen
    /// </summary>
    public class MatchEndController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _panelGameObject;
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _winTypeText;
        [SerializeField] private Text _eloBeforeText;
        [SerializeField] private Text _eloAfterText;
        [SerializeField] private Text _eloChangeText;
        [SerializeField] private Text _durationText;
        [SerializeField] private Text _moveCountText;
        [SerializeField] private Button _rematchButton;
        [SerializeField] private Button _newOpponentButton;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _mainMenuButton;

        [Header("Animation Settings")]
        [SerializeField] private float _eloAnimationDuration = 2f;

        // Data
        private GameResult _result;
        private int _eloBefore;
        private int _eloAfter;

        private void Start()
        {
            _panelGameObject.SetActive(false);
        }

        /// <summary>
        /// Show match end screen
        /// </summary>
        public void Show(GameResult result, int eloBefore, int eloAfter,
                           int moveCount, float durationMinutes)
        {
            _result = result;
            _eloBefore = eloBefore;
            _eloAfter = eloAfter;

            _panelGameObject.SetActive(true);

            SetTextContent(result, moveCount, durationMinutes);
            StartCoroutine(AnimateEloChange(eloBefore, eloAfter));
        }

        private void SetTextContent(GameResult result, int moveCount, float durationMinutes)
        {
            // Title
            bool playerWon = result.Winner == PlayerColor.White;  // Assuming local player is white
            _titleText.text = playerWon ? "VICTORY!" : "DEFEAT";

            // Win type
            _winTypeText.text = $"Win Type: {GetWinTypeText(result.WinType)}";

            // Stats
            _durationText.text = $"Duration: {FormatDuration(durationMinutes)}";
            _moveCountText.text = $"Moves: {moveCount}";
        }

        private string GetWinTypeText(WinType winType)
        {
            return winType switch
            {
                WinType.Normal => "Normal (1x)",
                WinType.Mars => "MARS (2x)",
                WinType.Oin => "OIN (3x)",
                _ => ""
            };
        }

        private string FormatDuration(float minutes)
        {
            if (minutes < 1)
            {
                return $"{(int)(minutes * 60)}s";
            }
            else if (minutes < 60)
            {
                return $"{(int)minutes}m {(int)((minutes % 1) * 60)}s";
            }
            else
            {
                int hours = (int)(minutes / 60);
                int mins = (int)(minutes % 60);
                return $"{hours}h {mins}m";
            }
        }

        /// <summary>
        /// Animate ELO change from old to new
        /// </summary>
        private IEnumerator AnimateEloChange(int fromElo, int toElo)
        {
            _eloBeforeText.text = $"Before: {fromElo}";
            _eloAfterText.text = $"After: {toElo}";

            int change = toElo - fromElo;
            _eloChangeText.text = "";

            // Color and animation
            float elapsedTime = 0f;
            while (elapsedTime < _eloAnimationDuration)
            {
                float progress = elapsedTime / _eloAnimationDuration;
                int currentValue = Mathf.RoundToInt(Mathf.Lerp(fromElo, toElo, progress));

                _eloChangeText.text = $"{(change > 0 ? "+" : "")}{currentValue - fromElo}";
                _eloChangeText.color = change > 0 ? Color.green : Color.red;

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Final value
            _eloChangeText.text = $"{(change > 0 ? "+" : "")}{toElo - fromElo}";
        }

        /// <summary>
        /// Setup event listeners
        /// </summary>
        public void SetupEventListeners(
            System.Action onRematch,
            System.Action onNewOpponent,
            System.Action onReplay,
            System.Action onMainMenu)
        {
            _rematchButton.onClick.AddListener(() => onRematch?.Invoke());
            _newOpponentButton.onClick.AddListener(() => onNewOpponent?.Invoke());
            _replayButton.onClick.AddListener(() => onReplay?.Invoke());
            _mainMenuButton.onClick.AddListener(() => onMainMenu?.Invoke());
        }

        /// <summary>
        /// Close the panel
        /// </summary>
        public void Close()
        {
            _panelGameObject.SetActive(false);
            StopAllCoroutines();
        }

        /// <summary>
        /// Show different win type styles
        /// </summary>
        public void SetWinStyle(GameResult result)
        {
            if (result.WinType == WinType.Mars || result.WinType == WinType.Oin)
            {
                // Special effects for Mars/Oin
                _titleText.color = new Color(1f, 0.8f, 0f);  // Gold
                _titleText.fontStyle = FontStyle.Bold;
            }
            else
            {
                _titleText.color = result.Winner == PlayerColor.White
                    ? Color.white
                    : new Color(0.8f, 0.8f, 0.8f);  // Gray for loss
                _titleText.fontStyle = FontStyle.Normal;
            }
        }
    }
}
