using System;
using System.Collections.Generic;
using UnityEngine;

namespace LongNardi.UI
{
    /// <summary>
    /// Game board view with checkers and points
    /// Task W4-002: Create Game Board UI
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        [Header("Board References")]
        [SerializeField] private Transform[] _pointTransforms = new Transform[24];  // 1-indexed
        [SerializeField] private Transform _whiteBarTransform;
        [SerializeField] private Transform _blackBarTransform;
        [SerializeField] private Transform _whiteBearOffTransform;
        [SerializeField] private Transform _blackBearOffTransform;

        [Header("Checker Prefab")]
        [SerializeField] private GameObject _checkerPrefab;
        [SerializeField] private float _checkerScale = 1f;

        [Header("Visual Settings")]
        [SerializeField] private float _checkerStackSpacing = 0.15f;
        [SerializeField] private float _checkerMoveSpeed = 5f;

        // Checker pools (one per player)
        private readonly List<GameObject> _whiteCheckers = new List<GameObject>();
        private readonly List<GameObject> _blackCheckers = new List<GameObject>();

        // Active checkers on board (indexed by position 1-24)
        private readonly List<GameObject>[] _whiteCheckersOnPoints = new List<GameObject>[24];
        private readonly List<GameObject>[] _blackCheckersOnPoints = new List<GameObject>[24];

        // Highlight objects
        private GameObject[] _highlightObjects = new GameObject[24];

        private void Awake()
        {
            InitializePointArrays();
        }

        private void InitializePointArrays()
        {
            for (int i = 0; i < 24; i++)
            {
                _whiteCheckersOnPoints[i] = new List<GameObject>();
                _blackCheckersOnPoints[i] = new List<GameObject>();
            }
        }

        /// <summary>
        /// Create checker on a specific point
        /// </summary>
        public GameObject CreateChecker(int position, PlayerColor color, int stackIndex)
        {
            if (position < 1 || position > 24)
            {
                Debug.LogError($"Invalid point position: {position}");
                return null;
            }

            int arrayIndex = position - 1;
            Transform pointTransform = _pointTransforms[arrayIndex];

            if (pointTransform == null)
            {
                Debug.LogError($"No transform found for point {position}");
                return null;
            }

            // Get or create checker from pool
            GameObject checker = GetCheckerFromPool(color);
            Transform checkerTransform = checker.transform;

            // Position on point
            Vector3 basePosition = pointTransform.position;
            Vector3 stackOffset = Vector3.up * (stackIndex * _checkerStackSpacing);
            checkerTransform.position = basePosition + stackOffset;
            checkerTransform.rotation = pointTransform.rotation;

            // Track on point
            if (color == PlayerColor.White)
            {
                _whiteCheckersOnPoints[arrayIndex].Add(checker);
            }
            else
            {
                _blackCheckersOnPoints[arrayIndex].Add(checker);
            }

            checker.SetActive(true);
            return checker;
        }

        /// <summary>
        /// Animate checker moving from one point to another
        /// </summary>
        public System.Collections.IEnumerator MoveCheckerAnimation(
            GameObject checker, int fromPosition, int toPosition, PlayerColor color)
        {
            // Animate to destination
            int toIndex = toPosition - 1;
            if (toPosition > 0 && toIndex >= 0 && toIndex < 24)
            {
                Transform destTransform = _pointTransforms[toIndex];
                Vector3 targetPos = destTransform.position;

                // Calculate stack offset
                int stackCount = color == PlayerColor.White
                    ? _whiteCheckersOnPoints[toIndex].Count
                    : _blackCheckersOnPoints[toIndex].Count;
                Vector3 stackOffset = Vector3.up * (stackCount * _checkerStackSpacing);
                targetPos += stackOffset;

                // Move animation
                float elapsed = 0f;
                Vector3 startPos = checker.transform.position;
                while (elapsed < 1f)
                {
                    elapsed += Time.deltaTime * _checkerMoveSpeed;
                    checker.transform.position = Vector3.Lerp(startPos, targetPos, elapsed);
                    yield return null;
                }
            }
            else if (toPosition == 0)
            {
                // Bear off animation
                Transform bearOffTransform = color == PlayerColor.White
                    ? _whiteBearOffTransform
                    : _blackBearOffTransform;

                Vector3 startPos = checker.transform.position;
                Vector3 targetPos = bearOffTransform.position +
                    Vector3.right * UnityEngine.Random.Range(-1f, 1f) +
                    Vector3.up * UnityEngine.Random.Range(0f, 2f);

                float elapsed = 0f;
                while (elapsed < 1f)
                {
                    elapsed += Time.deltaTime * _checkerMoveSpeed;
                    checker.transform.position = Vector3.Lerp(startPos, targetPos, elapsed);
                    yield return null;
                }

                // Deactivate checker
                checker.SetActive(false);
            }

            // Remove from old point
            if (fromPosition > 0 && fromPosition <= 24)
            {
                int fromIndex = fromPosition - 1;
                if (color == PlayerColor.White)
                {
                    _whiteCheckersOnPoints[fromIndex].Remove(checker);
                }
                else
                {
                    _blackCheckersOnPoints[fromIndex].Remove(checker);
                }
            }

            // Add to new point (if not bear off)
            if (toPosition > 0)
            {
                int toIndex = toPosition - 1;
                if (color == PlayerColor.White)
                {
                    _whiteCheckersOnPoints[toIndex].Add(checker);
                }
                else
                {
                    _blackCheckersOnPoints[toIndex].Add(checker);
                }
            }
        }

        /// <summary>
        /// Remove checker from board
        /// </summary>
        public void RemoveChecker(GameObject checker, int position, PlayerColor color)
        {
            int arrayIndex = position - 1;
            if (color == PlayerColor.White)
            {
                _whiteCheckersOnPoints[arrayIndex].Remove(checker);
                _whiteCheckers.Add(checker);
            }
            else
            {
                _blackCheckersOnPoints[arrayIndex].Remove(checker);
                _blackCheckers.Add(checker);
            }

            checker.SetActive(false);
        }

        /// <summary>
        /// Highlight legal move destinations
        /// </summary>
        public void HighlightLegalMoves(List<int> positions, PlayerColor color)
        {
            ClearHighlights();

            foreach (int pos in positions)
            {
                if (pos > 0 && pos <= 24)
                {
                    int index = pos - 1;
                    if (_pointTransforms[index] != null)
                    {
                        // Create highlight effect
                        GameObject highlight = CreateHighlight(pos);
                        _highlightObjects[index] = highlight;
                    }
                }
            }
        }

        /// <summary>
        /// Clear all move highlights
        /// </summary>
        public void ClearHighlights()
        {
            foreach (var highlight in _highlightObjects)
            {
                if (highlight != null)
                {
                    Destroy(highlight);
                }
            }

            for (int i = 0; i < _highlightObjects.Length; i++)
            {
                _highlightObjects[i] = null;
            }
        }

        private GameObject CreateHighlight(int position)
        {
            int index = position - 1;
            Transform pointTransform = _pointTransforms[index];

            GameObject highlight = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            highlight.transform.position = pointTransform.position + Vector3.up * 0.5f;
            highlight.transform.localScale = new Vector3(0.8f, 0.1f, 0.8f);
            highlight.transform.rotation = pointTransform.rotation;

            // Highlight material
            Renderer renderer = highlight.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"))
            {
                color = new Color(0f, 1f, 0f, 0.3f)  // Green glow
            };

            return highlight;
        }

        /// <summary>
        /// Get checker from pool or instantiate
        /// </summary>
        private GameObject GetCheckerFromPool(PlayerColor color)
        {
            List<GameObject> pool = color == PlayerColor.White ? _whiteCheckers : _blackCheckers;

            foreach (var checker in pool)
            {
                if (!checker.activeInHierarchy)
                {
                    return checker;
                }
            }

            // Create new checker
            GameObject checker = Instantiate(_checkerPrefab, transform);
            checker.SetActive(false);
            checker.transform.localScale = Vector3.one * _checkerScale;

            // Set color
            Renderer renderer = checker.GetComponent<Renderer>();
            Material material = new Material(Shader.Find("Standard"));

            if (color == PlayerColor.White)
            {
                material.color = new Color(0.95f, 0.95f, 0.95f);  // Ivory-white
            }
            else
            {
                material.color = new Color(0.3f, 0.25f, 0.2f);  // Walnut brown
            }

            renderer.material = material;
            pool.Add(checker);

            return checker;
        }

        /// <summary>
        /// Get number of checkers at a point
        /// </summary>
        public int GetCheckerCount(int position, PlayerColor color)
        {
            if (position < 1 || position > 24) return 0;

            int index = position - 1;
            return color == PlayerColor.White
                ? _whiteCheckersOnPoints[index].Count
                : _blackCheckersOnPoints[index].Count;
        }

        /// <summary>
        /// Reset board to initial position
        /// </summary>
        public void ResetToInitialState()
        {
            ClearBoard();
            CreateInitialSetup();
        }

        private void ClearBoard()
        {
            foreach (var checker in _whiteCheckers)
            {
                if (checker != null) Destroy(checker);
            }
            foreach (var checker in _blackCheckers)
            {
                if (checker != null) Destroy(checker);
            }

            _whiteCheckers.Clear();
            _blackCheckers.Clear();

            for (int i = 0; i < 24; i++)
            {
                _whiteCheckersOnPoints[i].Clear();
                _blackCheckersOnPoints[i].Clear();
            }

            ClearHighlights();
        }

        private void CreateInitialSetup()
        {
            // White: 15 checkers on point 24
            for (int i = 0; i < 15; i++)
            {
                CreateChecker(24, PlayerColor.White, i);
            }

            // Black: 15 checkers on point 12
            for (int i = 0; i < 15; i++)
            {
                CreateChecker(12, PlayerColor.Black, i);
            }
        }
    }
}
