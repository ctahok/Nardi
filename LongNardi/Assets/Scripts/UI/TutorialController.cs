using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Interactive tutorial controller for new players
    /// Task W4-008: Implement Tutorial Flow
    /// </summary>
    public class TutorialController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _tutorialPanel;
        [SerializeField] private Text _titleText;
        [SerializeField] private Text _instructionText;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _skipButton;
        [SerializeField] private Button _backButton;
        [SerializeField] private Image _highlightOverlay;
        [SerializeField] private RectTransform _pointerTransform;

        [Header("Board References")]
        [SerializeField] private BoardView _boardView;
        [SerializeField] private GameController _gameController;

        [Header("Tutorial Settings")]
        [SerializeField] private float _typingSpeed = 0.05f;
        [SerializeField] private float _pointerMoveSpeed = 5f;

        // Tutorial state
        private int _currentStep = 0;
        private bool _isTyping = false;
        private bool _waitingForPlayerAction = false;
        private TutorialStep[] _steps;
        private GameObject _forcedChecker;

        // Tutorial data
        private readonly string[] _stepTitles = new string[]
        {
            "Welcome to Long Nardi!",
            "Board Setup",
            "Movement Rules",
            "The Head Rule",
            "No Hitting Rule",
            "Blocking",
            "Win Conditions",
            "Practice Game"
        };

        private readonly string[] _stepInstructions = new string[]
        {
            "Long Nardi is a traditional Azerbaijani backgammon variant. Let's learn the rules!",
            "White starts with 15 checkers on point 24. Black starts with 15 on point 12. Both move counter-clockwise toward point 1.",
            "Checkers move based on dice rolls. Click on a checker, then click where you want to move it.",
            "You can only move ONE checker from your starting position (Head) per turn. Exception: doubles on first turn allow two head moves!",
            "Unlike regular backgammon, there's NO HITTING. Checkers can share points peacefully.",
            "A point with 2+ opponent checkers is BLOCKED. You cannot land there. Plan your moves carefully!",
            "Bear off all 15 checkers to win. Mars = opponent has 0 checkers off. Oin = opponent has checkers in your home.",
            "Let's practice! Try to move a checker from point 24."
        };

        private void Awake()
        {
            if (_boardView == null)
                _boardView = FindObjectOfType<BoardView>();

            if (_gameController == null)
                _gameController = FindObjectOfType<GameController>();

            InitializeSteps();
        }

        private void Start()
        {
            SetupButtons();
            StartTutorial();
        }

        private void InitializeSteps()
        {
            _steps = new TutorialStep[8];

            for (int i = 0; i < 8; i++)
            {
                _steps[i] = new TutorialStep
                {
                    Title = _stepTitles[i],
                    Instruction = _stepInstructions[i],
                    RequiresAction = i == 7, // Only last step requires action
                    HighlightPoint = GetHighlightPointForStep(i)
                };
            }
        }

        private void SetupButtons()
        {
            _nextButton.onClick.AddListener(OnNextClicked);
            _skipButton.onClick.AddListener(OnSkipClicked);
            _backButton.onClick.AddListener(OnBackClicked);
        }

        /// <summary>
        /// Start the tutorial from beginning
        /// </summary>
        public void StartTutorial()
        {
            _currentStep = 0;
            _tutorialPanel.SetActive(true);
            ShowStep(0);
        }

        /// <summary>
        /// Show a specific tutorial step
        /// </summary>
        private void ShowStep(int stepIndex)
        {
            if (stepIndex < 0 || stepIndex >= _steps.Length)
            {
                EndTutorial();
                return;
            }

            _currentStep = stepIndex;
            TutorialStep step = _steps[stepIndex];

            // Update UI
            _titleText.text = step.Title;
            StopAllCoroutines();
            StartCoroutine(TypeInstruction(step.Instruction));

            // Update button states
            _backButton.interactable = stepIndex > 0;
            _nextButton.interactable = !step.RequiresAction;

            // Highlight relevant board area
            HighlightBoardArea(step.HighlightPoint);

            // Setup practice mode for last step
            if (step.RequiresAction)
            {
                SetupPracticeMode();
            }
        }

        /// <summary>
        /// Type out instruction text
        /// </summary>
        private IEnumerator TypeInstruction(string text)
        {
            _isTyping = true;
            _instructionText.text = "";

            foreach (char c in text)
            {
                _instructionText.text += c;
                yield return new WaitForSeconds(_typingSpeed);
            }

            _isTyping = false;
        }

        /// <summary>
        /// Highlight a specific board area
        /// </summary>
        private void HighlightBoardArea(int? point)
        {
            if (point.HasValue)
            {
                // Show highlight overlay at point position
                Vector3 worldPos = GetPointWorldPosition(point.Value);
                Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

                // Move pointer to this position
                StartCoroutine(MovePointer(screenPos));

                // Highlight the point
                _boardView.HighlightLegalMoves(new List<int> { point.Value }, PlayerColor.White);
            }
            else
            {
                // Clear highlights
                _boardView.ClearHighlights();
                _pointerTransform.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Move pointer to screen position
        /// </summary>
        private IEnumerator MovePointer(Vector3 targetScreenPos)
        {
            _pointerTransform.gameObject.SetActive(true);

            Vector2 targetPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _tutorialPanel.GetComponent<RectTransform>(),
                targetScreenPos,
                null,
                out targetPos);

            while (Vector2.Distance(_pointerTransform.anchoredPosition, targetPos) > 1f)
            {
                _pointerTransform.anchoredPosition = Vector2.Lerp(
                    _pointerTransform.anchoredPosition,
                    targetPos,
                    Time.deltaTime * _pointerMoveSpeed);
                yield return null;
            }
        }

        /// <summary>
        /// Setup practice mode for interactive step
        /// </summary>
        private void SetupPracticeMode()
        {
            _waitingForPlayerAction = true;

            // Reset board to initial position
            _gameController.ResetGame();

            // Highlight legal moves from point 24
            var legalMoves = _gameController.GetLegalDestinations(24);
            _boardView.HighlightLegalMoves(legalMoves, PlayerColor.White);

            // Listen for valid move
            _gameController.OnMoveMade += OnPracticeMoveMade;
        }

        /// <summary>
        /// Called when player makes a move in practice mode
        /// </summary>
        private void OnPracticeMoveMade(object sender, System.EventArgs e)
        {
            if (_waitingForPlayerAction)
            {
                _waitingForPlayerAction = false;
                _gameController.OnMoveMade -= OnPracticeMoveMade;

                // Show success message
                StartCoroutine(ShowSuccessAndContinue());
            }
        }

        /// <summary>
        /// Show success and continue to next step
        /// </summary>
        private IEnumerator ShowSuccessAndContinue()
        {
            _instructionText.text = "Excellent! You've made your first move. Let's continue...";
            yield return new WaitForSeconds(2f);

            _nextButton.interactable = true;
            OnNextClicked();
        }

        /// <summary>
        /// Get which point to highlight for each step
        /// </summary>
        private int? GetHighlightPointForStep(int step)
        {
            return step switch
            {
                1 => 24, // Board setup - White head
                2 => 24, // Movement - from head
                3 => 24, // Head rule
                4 => 19, // No hitting example
                5 => 18, // Blocking example
                6 => 1,  // Win condition - home
                7 => 24, // Practice - from head
                _ => null
            };
        }

        /// <summary>
        /// Get world position of a board point
        /// </summary>
        private Vector3 GetPointWorldPosition(int point)
        {
            // This would query the actual board geometry
            // Placeholder implementation
            return Vector3.zero;
        }

        #region Button Handlers

        private void OnNextClicked()
        {
            if (_isTyping)
            {
                // Skip typing animation
                StopAllCoroutines();
                _instructionText.text = _steps[_currentStep].Instruction;
                _isTyping = false;
                return;
            }

            ShowStep(_currentStep + 1);
        }

        private void OnBackClicked()
        {
            ShowStep(_currentStep - 1);
        }

        private void OnSkipClicked()
        {
            EndTutorial();
        }

        #endregion

        /// <summary>
        /// End tutorial and return to main menu
        /// </summary>
        public void EndTutorial()
        {
            StopAllCoroutines();
            _tutorialPanel.SetActive(false);
            _boardView.ClearHighlights();

            // Mark tutorial as completed
            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();

            // Return to main menu
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        /// <summary>
        /// Check if tutorial has been completed
        /// </summary>
        public static bool IsTutorialCompleted()
        {
            return PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
        }

        /// <summary>
        /// Reset tutorial completion (for testing)
        /// </summary>
        public static void ResetTutorial()
        {
            PlayerPrefs.DeleteKey("TutorialCompleted");
        }
    }

    /// <summary>
    /// Data for a tutorial step
    /// </summary>
    public class TutorialStep
    {
        public string Title { get; set; }
        public string Instruction { get; set; }
        public bool RequiresAction { get; set; }
        public int? HighlightPoint { get; set; }
    }
}
