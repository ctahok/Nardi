using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LongNardi.UI
{
    /// <summary>
    /// Move history panel
    /// Task W4-006: Create History Panel
    /// </summary>
    public class HistoryPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject _panelGameObject;
        [SerializeField] private Transform _contentTransform;
        [SerializeField] private GameObject _moveItemPrefab;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Text _turnCountText;

        [Header("Game State Reference")]
        [SerializeField] private GameState _gameState;

        private List<GameObject> _moveItems = new List<GameObject>();
        private bool _isOpen = false;

        private void Start()
        {
            _panelGameObject.SetActive(false);
        }

        /// <summary>
        /// Toggle history panel
        /// </summary>
        public void Toggle()
        {
            _isOpen = !_isOpen;
            _panelGameObject.SetActive(_isOpen);

            if (_isOpen)
            {
                RefreshHistory();
            }
        }

        /// <summary>
        /// Close the panel
        /// </summary>
        public void Close()
        {
            _isOpen = false;
            _panelGameObject.SetActive(false);
        }

        /// <summary>
        /// Refresh the move list
        /// </summary>
        public void RefreshHistory()
        {
            if (_gameState == null) return;

            ClearMoveItems();
            PopulateHistory();
            UpdateTurnCount();
        }

        private void ClearMoveItems()
        {
            foreach (var item in _moveItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            _moveItems.Clear();
        }

        private void PopulateHistory()
        {
            var moves = _gameState.MoveHistory;

            // Create move items (reverse order - newest first)
            for (int i = moves.Count - 1; i >= 0; i--)
            {
                CreateMoveItem(moves[i], i + 1);
            }
        }

        private void CreateMoveItem(Move move, int displayIndex)
        {
            GameObject item = Instantiate(_moveItemPrefab, _contentTransform);
            _moveItems.Add(item);

            // Set text
            Text[] texts = item.GetComponentsInChildren<Text>();
            if (texts.Length >= 3)
            {
                // Format: "Turn 5: 5-3, 24→19, 19→16"
                string moveText = FormatMoveText(move, displayIndex);
                texts[0].text = moveText;  // Turn label
                texts[1].text = $"{move.DiceRoll[0]}, {move.DiceRoll[1]}";  // Dice
                texts[2].text = $"{move.FromPoint}/{move.ToPoint}";  // Positions
            }
        }

        private string FormatMoveText(Move move, int displayIndex)
        {
            string player = move.PlayerId == _gameState.WhitePlayer?.UserId ? "White" : "Black";
            return $"{player}: Turn {displayIndex}";
        }

        private void UpdateTurnCount()
        {
            if (_turnCountText != null && _gameState != null)
            {
                _turnCountText.text = $"Turns: {_gameState.TurnNumber}";
            }
        }

        /// <summary>
        /// Subscribe to move events
        /// </summary>
        public void SubscribeToMoveEvents(GameController controller)
        {
            controller.OnMoveMade += OnMoveMade;
        }

        private void OnMoveMade(object sender, EventArgs e)
        {
            if (_isOpen)
            {
                RefreshHistory();
            }
        }

        private void Awake()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(Close);
            }
        }

        /// <summary>
        /// Auto-scroll to latest move
        /// </summary>
        public void ScrollToTop()
        {
            if (_scrollRect != null)
            {
                _scrollRect.normalizedPosition = Vector2.zero;  // Scroll to top (newest)
            }
        }

        /// <summary>
        /// Jump to specific turn
        /// </summary>
        public void JumpToTurn(int turnNumber)
        {
            int index = _moveItems.Count - turnNumber;
            if (index >= 0 && index < _moveItems.Count)
            {
                GameObject targetItem = _moveItems[index];
                if (targetItem != null)
                {
                    // Scroll to this item
                    RectTransform itemRect = targetItem.GetComponent<RectTransform>();
                    RectTransform contentRect = _contentTransform as RectTransform;

                    if (itemRect != null && contentRect != null && _scrollRect != null)
                    {
                        Vector2 itemPos = new Vector2(
                            itemRect.localPosition.x,
                            itemRect.localPosition.y - contentRect.rect.height / 2
                        );

                        _scrollRect.normalizedPosition = Vector2.zero;
                    }
                }
            }
        }
    }
}
