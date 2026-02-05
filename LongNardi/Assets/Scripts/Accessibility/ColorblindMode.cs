using UnityEngine;

namespace LongNardi.Accessibility
{
    /// <summary>
    /// Colorblind mode implementation
    /// Task W6-005: Implement Colorblind Mode
    /// </summary>
    public class ColorblindMode : MonoBehaviour
    {
        [Header("Checker Materials")]
        [SerializeField] private Material _whiteCheckerMaterial;
        [SerializeField] private Material _blackCheckerMaterial;

        [Header("Pattern Textures")]
        [SerializeField] private Texture2D _stripePattern;  // For white checkers
        [SerializeField] private Texture2D _dotPattern;     // For black checkers

        [Header("Alternative Colors")]
        [SerializeField] private Color _whiteColorblindColor = new Color(0.2f, 0.5f, 0.9f);  // Blue
        [SerializeField] private Color _blackColorblindColor = new Color(0.9f, 0.6f, 0.2f);  // Orange

        private bool _colorblindModeEnabled = false;
        private Material _whiteOriginalMaterial;
        private Material _blackOriginalMaterial;

        private void Start()
        {
            // Store original materials
            if (_whiteCheckerMaterial != null)
            {
                _whiteOriginalMaterial = new Material(_whiteCheckerMaterial);
            }
            if (_blackCheckerMaterial != null)
            {
                _blackOriginalMaterial = new Material(_blackCheckerMaterial);
            }

            // Load saved preference
            bool enabled = PlayerPrefs.GetInt("ColorblindEnabled", 0) == 1;
            SetColorblindMode(enabled);
        }

        /// <summary>
        /// Enable or disable colorblind mode
        /// </summary>
        public void SetColorblindMode(bool enabled)
        {
            _colorblindModeEnabled = enabled;
            PlayerPrefs.SetInt("ColorblindEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (enabled)
            {
                ApplyColorblindPatterns();
            }
            else
            {
                RestoreOriginalMaterials();
            }

            // Apply to all existing checkers
            UpdateAllCheckers();
        }

        /// <summary>
        /// Apply colorblind patterns to checker materials
        /// </summary>
        private void ApplyColorblindPatterns()
        {
            // White checkers: Blue with stripes
            if (_whiteCheckerMaterial != null)
            {
                _whiteCheckerMaterial.color = _whiteColorblindColor;
                
                if (_stripePattern != null)
                {
                    _whiteCheckerMaterial.SetTexture("_MainTex", _stripePattern);
                }
            }

            // Black checkers: Orange with dots
            if (_blackCheckerMaterial != null)
            {
                _blackCheckerMaterial.color = _blackColorblindColor;
                
                if (_dotPattern != null)
                {
                    _blackCheckerMaterial.SetTexture("_MainTex", _dotPattern);
                }
            }
        }

        /// <summary>
        /// Restore original checker materials
        /// </summary>
        private void RestoreOriginalMaterials()
        {
            if (_whiteCheckerMaterial != null && _whiteOriginalMaterial != null)
            {
                _whiteCheckerMaterial.color = _whiteOriginalMaterial.color;
                _whiteCheckerMaterial.SetTexture("_MainTex", _whiteOriginalMaterial.GetTexture("_MainTex"));
            }

            if (_blackCheckerMaterial != null && _blackOriginalMaterial != null)
            {
                _blackCheckerMaterial.color = _blackOriginalMaterial.color;
                _blackCheckerMaterial.SetTexture("_MainTex", _blackOriginalMaterial.GetTexture("_MainTex"));
            }
        }

        /// <summary>
        /// Update all existing checkers in scene
        /// </summary>
        private void UpdateAllCheckers()
        {
            // Find all checker renderers
            Renderer[] renderers = FindObjectsOfType<Renderer>();
            
            foreach (var renderer in renderers)
            {
                // Check if this is a checker (by tag or name)
                if (renderer.gameObject.CompareTag("WhiteChecker"))
                {
                    renderer.material = _whiteCheckerMaterial;
                }
                else if (renderer.gameObject.CompareTag("BlackChecker"))
                {
                    renderer.material = _blackCheckerMaterial;
                }
            }
        }

        /// <summary>
        /// Generate stripe pattern texture programmatically
        /// </summary>
        public static Texture2D GenerateStripePattern(int width, int height, int stripeWidth, Color color1, Color color2)
        {
            Texture2D texture = new Texture2D(width, height);
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Diagonal stripes
                    bool isStripe = ((x + y) / stripeWidth) % 2 == 0;
                    texture.SetPixel(x, y, isStripe ? color1 : color2);
                }
            }
            
            texture.Apply();
            return texture;
        }

        /// <summary>
        /// Generate dot pattern texture programmatically
        /// </summary>
        public static Texture2D GenerateDotPattern(int width, int height, int dotRadius, int spacing, Color bgColor, Color dotColor)
        {
            Texture2D texture = new Texture2D(width, height);
            
            // Fill background
            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = bgColor;
            }
            texture.SetPixels(pixels);
            
            // Draw dots
            for (int cy = dotRadius; cy < height; cy += spacing)
            {
                for (int cx = dotRadius; cx < width; cx += spacing)
                {
                    DrawCircle(texture, cx, cy, dotRadius, dotColor);
                }
            }
            
            texture.Apply();
            return texture;
        }

        /// <summary>
        /// Draw circle on texture
        /// </summary>
        private static void DrawCircle(Texture2D texture, int centerX, int centerY, int radius, Color color)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    if (x * x + y * y <= radius * radius)
                    {
                        int px = centerX + x;
                        int py = centerY + y;
                        
                        if (px >= 0 && px < texture.width && py >= 0 && py < texture.height)
                        {
                            texture.SetPixel(px, py, color);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Check if colorblind mode is enabled
        /// </summary>
        public bool IsEnabled => _colorblindModeEnabled;

        /// <summary>
        /// Get colorblind material for player color
        /// </summary>
        public Material GetCheckerMaterial(PlayerColor color)
        {
            return color == PlayerColor.White ? _whiteCheckerMaterial : _blackCheckerMaterial;
        }

        /// <summary>
        /// Initialize colorblind patterns on first load
        /// </summary>
        [RuntimeInitializeOnLoadMethod]
        private static void Initialize()
        {
            // Generate default patterns if needed
            var instance = FindObjectOfType<ColorblindMode>();
            if (instance != null)
            {
                if (instance._stripePattern == null)
                {
                    instance._stripePattern = GenerateStripePattern(
                        128, 128, 8, 
                        Color.white, new Color(0.9f, 0.9f, 0.9f)
                    );
                }

                if (instance._dotPattern == null)
                {
                    instance._dotPattern = GenerateDotPattern(
                        128, 128, 4, 16,
                        new Color(0.3f, 0.25f, 0.2f), new Color(0.5f, 0.45f, 0.4f)
                    );
                }
            }
        }
    }
}
