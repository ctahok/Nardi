using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace LongNardi.UI
{
    /// <summary>
    /// Handles drag and drop for checkers
    /// Task W4-004: Implement Checker Drag & Drop
    /// </summary>
    public class CheckerDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("References")]
        [SerializeField] private BoardView _boardView;
        [SerializeField] private GameController _gameController;
        [SerializeField] private Camera _gameCamera;

        [Header("Drag Settings")]
        [SerializeField] private float _dragHeight = 0.5f;
        [SerializeField] private float _snapBackDuration = 0.3f;
        [SerializeField] private float _shakeAmount = 0.1f;
        [SerializeField] private float _shakeDuration = 0.2f;

        // State
        private GameObject _draggedChecker;
        private PlayerColor _draggedColor;
        private int _fromPoint;
        private Vector3 _originalPosition;
        private List<int> _legalDestinations = new List<int>();
        private bool _isDragging = false;

        // Layer mask for raycasting
        private int _boardLayerMask;

        private void Awake()
        {
            if (_boardView == null)
                _boardView = FindObjectOfType<BoardView>();

            if (_gameController == null)
                _gameController = FindObjectOfType<GameController>();

            if (_gameCamera == null)
                _gameCamera = Camera.main;

            _boardLayerMask = LayerMask.GetMask("Board", "Default");
        }

        /// <summary>
        /// Called when drag begins
        /// </summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!TryGetCheckerFromPointer(eventData, out _draggedChecker, out _fromPoint, out _draggedColor))
                return;

            // Check if it's the current player's turn
            if (_gameController.CurrentPlayer != _draggedColor)
            {
                _draggedChecker = null;
                return;
            }

            _isDragging = true;
            _originalPosition = _draggedChecker.transform.position;

            // Get legal moves
            _legalDestinations = _gameController.GetLegalDestinations(_fromPoint);

            // Highlight legal destinations
            _boardView.HighlightLegalMoves(_legalDestinations, _draggedColor);

            // Lift checker
            Vector3 liftPos = _originalPosition + Vector3.up * _dragHeight;
            StartCoroutine(AnimateLift(_draggedChecker, liftPos));
        }

        /// <summary>
        /// Called during drag
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging || _draggedChecker == null)
                return;

            // Raycast from camera to board plane
            Ray ray = _gameCamera.ScreenPointToRay(eventData.position);
            Plane boardPlane = new Plane(Vector3.up, _originalPosition);

            if (boardPlane.Raycast(ray, out float distance))
            {
                Vector3 worldPos = ray.GetPoint(distance);
                worldPos.y = _originalPosition.y + _dragHeight;
                _draggedChecker.transform.position = worldPos;
            }
        }

        /// <summary>
        /// Called when drag ends
        /// </summary>
        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging || _draggedChecker == null)
                return;

            _isDragging = false;
            _boardView.ClearHighlights();

            // Determine drop point
            int toPoint = GetPointFromPosition(_draggedChecker.transform.position);

            // Validate move
            if (_legalDestinations.Contains(toPoint))
            {
                // Valid move - execute
                ExecuteMove(_fromPoint, toPoint);
            }
            else
            {
                // Invalid move - snap back with shake
                StartCoroutine(SnapBackWithShake(_draggedChecker, _originalPosition));
            }

            _draggedChecker = null;
            _legalDestinations.Clear();
        }

        /// <summary>
        /// Try to get checker from pointer position
        /// </summary>
        private bool TryGetCheckerFromPointer(PointerEventData eventData, out GameObject checker, out int point, out PlayerColor color)
        {
            checker = null;
            point = -1;
            color = PlayerColor.White;

            Ray ray = _gameCamera.ScreenPointToRay(eventData.position);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, _boardLayerMask))
            {
                // Check if hit a checker
                CheckerVisual visual = hit.collider.GetComponent<CheckerVisual>();
                if (visual != null)
                {
                    checker = visual.gameObject;
                    point = visual.CurrentPoint;
                    color = visual.PlayerColor;
                    return true;
                }

                // Alternative: check parent for checker component
                visual = hit.collider.GetComponentInParent<CheckerVisual>();
                if (visual != null)
                {
                    checker = visual.gameObject;
                    point = visual.CurrentPoint;
                    color = visual.PlayerColor;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Get board point from world position
        /// </summary>
        private int GetPointFromPosition(Vector3 position)
        {
            // Find closest point transform
            float closestDistance = float.MaxValue;
            int closestPoint = -1;

            for (int i = 1; i <= 24; i++)
            {
                // Get point position from board view
                Vector3 pointPos = GetPointPosition(i);
                float distance = Vector3.Distance(new Vector3(position.x, 0, position.z), 
                                                   new Vector3(pointPos.x, 0, pointPos.z));

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPoint = i;
                }
            }

            // Threshold for valid drop
            if (closestDistance < 1.5f)
                return closestPoint;

            return -1;
        }

        /// <summary>
        /// Get position of a board point
        /// </summary>
        private Vector3 GetPointPosition(int point)
        {
            // This would ideally come from BoardView
            // For now, use raycast to find point transforms
            return Vector3.zero;
        }

        /// <summary>
        /// Execute the move
        /// </summary>
        private void ExecuteMove(int from, int to)
        {
            bool success = _gameController.TryMoveChecker(from, to);

            if (!success)
            {
                // Shouldn't happen if validation passed, but handle gracefully
                StartCoroutine(SnapBackWithShake(_draggedChecker, _originalPosition));
            }
        }

        /// <summary>
        /// Animate checker lift
        /// </summary>
        private System.Collections.IEnumerator AnimateLift(GameObject checker, Vector3 targetPos)
        {
            Vector3 startPos = checker.transform.position;
            float elapsed = 0f;
            float duration = 0.1f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                checker.transform.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }

            checker.transform.position = targetPos;
        }

        /// <summary>
        /// Snap back with shake animation for invalid moves
        /// </summary>
        private System.Collections.IEnumerator SnapBackWithShake(GameObject checker, Vector3 targetPos)
        {
            // Shake phase
            float elapsed = 0f;
            Vector3 shakeCenter = checker.transform.position;

            while (elapsed < _shakeDuration)
            {
                elapsed += Time.deltaTime;
                float shakeX = Mathf.Sin(elapsed * 50f) * _shakeAmount;
                checker.transform.position = shakeCenter + new Vector3(shakeX, 0, 0);
                yield return null;
            }

            // Snap back phase
            Vector3 startPos = checker.transform.position;
            elapsed = 0f;

            while (elapsed < _snapBackDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / _snapBackDuration;
                // Ease out
                t = 1f - Mathf.Pow(1f - t, 3f);
                checker.transform.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }

            checker.transform.position = targetPos;
        }

        /// <summary>
        /// Enable/disable dragging
        /// </summary>
        public void SetDraggingEnabled(bool enabled)
        {
            this.enabled = enabled;
        }
    }

    /// <summary>
    /// Visual component attached to checker prefabs
    /// </summary>
    public class CheckerVisual : MonoBehaviour
    {
        public int CurrentPoint { get; set; }
        public PlayerColor PlayerColor { get; set; }
        public bool IsDraggable { get; set; } = true;
    }
}
