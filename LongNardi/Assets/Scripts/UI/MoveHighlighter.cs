using System.Collections.Generic;
using UnityEngine;

namespace LongNardi.UI
{
    /// <summary>
    /// Handles highlighting of legal move destinations
    /// Task W4-003: Implement Move Highlighting
    /// </summary>
    public class MoveHighlighter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private BoardView _boardView;
        [SerializeField] private LegalMoveGenerator _moveGenerator;

        [Header("Highlight Settings")]
        [SerializeField] private Material _validMoveMaterial;
        [SerializeField] private Material _invalidMoveMaterial;
        [SerializeField] private Material _selectedPointMaterial;
        [SerializeField] private float _highlightHeight = 0.05f;
        [SerializeField] private float _pulseSpeed = 2f;
        [SerializeField] private float _pulseMin = 0.5f;
        [SerializeField] private float _pulseMax = 1f;

        [Header("Colors")]
        [SerializeField] private Color _validMoveColor = new Color(0f, 1f, 0f, 0.4f);
        [SerializeField] private Color _validMoveColorAlt = new Color(0.2f, 1f, 0.2f, 0.5f);
        [SerializeField] private Color _invalidMoveColor = new Color(1f, 0f, 0f, 0.3f);
        [SerializeField] private Color _selectedColor = new Color(1f, 1f, 0f, 0.5f);

        // State
        private GameObject[] _highlightObjects = new GameObject[24];
        private int _selectedPoint = -1;
        private List<int> _currentLegalMoves = new List<int>();
        private bool _isPulsing = false;

        private void Awake()
        {
            if (_boardView == null)
                _boardView = FindObjectOfType<BoardView>();

            if (_moveGenerator == null)
                _moveGenerator = FindObjectOfType<LegalMoveGenerator>();
        }

        private void Update()
        {
            if (_isPulsing)
            {
                UpdatePulseEffect();
            }
        }

        /// <summary>
        /// Highlight legal moves from a selected point
        /// </summary>
        public void HighlightMovesFromPoint(int fromPoint, PlayerColor playerColor, GameState gameState)
        {
            ClearHighlights();
            _selectedPoint = fromPoint;

            // Highlight selected point
            HighlightPoint(fromPoint, _selectedColor, HighlightType.Selected);

            // Get legal destinations
            _currentLegalMoves = GetLegalDestinations(fromPoint, playerColor, gameState);

            // Highlight each legal destination
            foreach (int toPoint in _currentLegalMoves)
            {
                Color highlightColor = toPoint == fromPoint ? _invalidMoveColor : _validMoveColor;
                HighlightPoint(toPoint, highlightColor, HighlightType.ValidMove);
            }

            // Dim invalid points (optional visual feedback)
            DimInvalidPoints();

            _isPulsing = true;
        }

        /// <summary>
        /// Highlight multiple legal destinations (for general turn indication)
        /// </summary>
        public void HighlightAllLegalMoves(List<int> destinations, PlayerColor playerColor)
        {
            ClearHighlights();

            foreach (int point in destinations)
            {
                if (point > 0 && point <= 24)
                {
                    HighlightPoint(point, _validMoveColor, HighlightType.ValidMove);
                }
            }

            _isPulsing = true;
        }

        /// <summary>
        /// Clear all highlights
        /// </summary>
        public void ClearHighlights()
        {
            for (int i = 0; i < _highlightObjects.Length; i++)
            {
                if (_highlightObjects[i] != null)
                {
                    Destroy(_highlightObjects[i]);
                    _highlightObjects[i] = null;
                }
            }

            _selectedPoint = -1;
            _currentLegalMoves.Clear();
            _isPulsing = false;
        }

        /// <summary>
        /// Highlight a specific point
        /// </summary>
        private void HighlightPoint(int point, Color color, HighlightType type)
        {
            int index = point - 1;
            if (index < 0 || index >= 24)
                return;

            // Remove existing highlight
            if (_highlightObjects[index] != null)
            {
                Destroy(_highlightObjects[index]);
            }

            // Create highlight object
            GameObject highlight = CreateHighlightObject(point, color, type);
            _highlightObjects[index] = highlight;
        }

        /// <summary>
        /// Create a highlight visual for a point
        /// </summary>
        private GameObject CreateHighlightObject(int point, Color color, HighlightType type)
        {
            // Get point position from board view
            Vector3 pointPosition = GetPointPosition(point);

            // Create highlight mesh
            GameObject highlight = new GameObject($"Highlight_{point}");
            highlight.transform.SetParent(transform);
            highlight.transform.position = pointPosition + Vector3.up * _highlightHeight;

            // Add visual based on type
            switch (type)
            {
                case HighlightType.ValidMove:
                    CreateValidMoveVisual(highlight, color);
                    break;
                case HighlightType.InvalidMove:
                    CreateInvalidMoveVisual(highlight, color);
                    break;
                case HighlightType.Selected:
                    CreateSelectedVisual(highlight, color);
                    break;
            }

            return highlight;
        }

        /// <summary>
        /// Create visual for valid move highlight
        /// </summary>
        private void CreateValidMoveVisual(GameObject highlight, Color color)
        {
            // Create a ring/circle highlight
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.transform.SetParent(highlight.transform);
            ring.transform.localPosition = Vector3.zero;
            ring.transform.localScale = new Vector3(0.9f, 0.02f, 0.9f);

            Renderer renderer = ring.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Transparent/Diffuse"));
            mat.color = color;
            mat.SetFloat("_Mode", 3); // Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            renderer.material = mat;

            // Add glow effect
            GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.transform.SetParent(highlight.transform);
            glow.transform.localPosition = Vector3.up * 0.1f;
            glow.transform.localScale = Vector3.one * 0.3f;

            Renderer glowRenderer = glow.GetComponent<Renderer>();
            Material glowMat = new Material(Shader.Find("Particles/Standard Unlit"));
            glowMat.color = new Color(color.r, color.g, color.b, 0.3f);
            glowRenderer.material = glowMat;

            // Remove colliders
            Destroy(ring.GetComponent<Collider>());
            Destroy(glow.GetComponent<Collider>());
        }

        /// <summary>
        /// Create visual for invalid move highlight
        /// </summary>
        private void CreateInvalidMoveVisual(GameObject highlight, Color color)
        {
            GameObject xMarker = GameObject.CreatePrimitive(PrimitiveType.Quad);
            xMarker.transform.SetParent(highlight.transform);
            xMarker.transform.localPosition = Vector3.up * 0.05f;
            xMarker.transform.localRotation = Quaternion.Euler(90f, 0, 45f);
            xMarker.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

            Renderer renderer = xMarker.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Transparent/Diffuse"));
            mat.color = color;
            renderer.material = mat;

            Destroy(xMarker.GetComponent<Collider>());
        }

        /// <summary>
        /// Create visual for selected point highlight
        /// </summary>
        private void CreateSelectedVisual(GameObject highlight, Color color)
        {
            // Create a filled circle
            GameObject circle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            circle.transform.SetParent(highlight.transform);
            circle.transform.localPosition = Vector3.zero;
            circle.transform.localScale = new Vector3(0.85f, 0.01f, 0.85f);

            Renderer renderer = circle.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Transparent/Diffuse"));
            mat.color = color;
            renderer.material = mat;

            Destroy(circle.GetComponent<Collider>());
        }

        /// <summary>
        /// Dim points that are not valid destinations
        /// </summary>
        private void DimInvalidPoints()
        {
            // This could modify the appearance of non-highlighted points
            // For now, we'll just leave them at normal brightness
        }

        /// <summary>
        /// Update pulse animation for highlights
        /// </summary>
        private void UpdatePulseEffect()
        {
            float pulse = Mathf.Lerp(_pulseMin, _pulseMax, 
                (Mathf.Sin(Time.time * _pulseSpeed) + 1f) / 2f);

            foreach (var highlight in _highlightObjects)
            {
                if (highlight != null)
                {
                    // Apply pulse to scale or opacity
                    Vector3 baseScale = Vector3.one;
                    highlight.transform.localScale = baseScale * pulse;
                }
            }
        }

        /// <summary>
        /// Get legal destination points for a checker
        /// </summary>
        private List<int> GetLegalDestinations(int fromPoint, PlayerColor playerColor, GameState gameState)
        {
            List<int> destinations = new List<int>();

            if (_moveGenerator != null && gameState != null)
            {
                var legalMoves = _moveGenerator.GetLegalMoves(gameState);

                foreach (var move in legalMoves)
                {
                    if (move.FromPoint == fromPoint)
                    {
                        destinations.Add(move.ToPoint);
                    }
                }
            }

            return destinations;
        }

        /// <summary>
        /// Get world position of a board point
        /// </summary>
        private Vector3 GetPointPosition(int point)
        {
            // This would ideally query BoardView for point positions
            // For now, return a placeholder
            return Vector3.zero;
        }

        /// <summary>
        /// Check if a point has a valid highlight
        /// </summary>
        public bool IsPointHighlighted(int point)
        {
            int index = point - 1;
            return index >= 0 && index < 24 && _highlightObjects[index] != null;
        }

        /// <summary>
        /// Get the currently selected point
        /// </summary>
        public int GetSelectedPoint()
        {
            return _selectedPoint;
        }

        private enum HighlightType
        {
            ValidMove,
            InvalidMove,
            Selected
        }
    }
}
