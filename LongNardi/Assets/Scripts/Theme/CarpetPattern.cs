using UnityEngine;

namespace LongNardi.Theme
{
    /// <summary>
    /// Azerbaijani carpet pattern material generator
    /// Task W6-001: Create Carpet Pattern Materials
    /// SKILL-004: AzerbaijaniTheme
    /// </summary>
    [CreateAssetMenu(fileName = "CarpetPattern", menuName = "Long Nardi/Carpet Pattern")]
    public class CarpetPattern : ScriptableObject
    {
        [Header("Pattern Identity")]
        public string PatternName;
        public CarpetRegion Region;
        
        [Header("Visual Properties")]
        public Texture2D BaseTexture;
        public Color PrimaryColor = new Color(0.72f, 0.29f, 0.34f);  // Deep burgundy
        public Color SecondaryColor = new Color(0.83f, 0.65f, 0.28f);  // Warm gold
        public Color AccentColor = new Color(0.25f, 0.88f, 0.82f);  // Turquoise
        
        [Header("Material Settings")]
        [Range(0f, 1f)] public float Smoothness = 0.3f;
        [Range(0f, 1f)] public float Metallic = 0.0f;
        public float TilingX = 1f;
        public float TilingY = 1f;
        
        [Header("Cultural Details")]
        [TextArea(3, 6)]
        public string CulturalDescription;

        /// <summary>
        /// Create material from this carpet pattern
        /// </summary>
        public Material CreateMaterial()
        {
            Material mat = new Material(Shader.Find("Standard"));
            
            if (BaseTexture != null)
            {
                mat.mainTexture = BaseTexture;
            }
            
            mat.color = PrimaryColor;
            mat.SetFloat("_Glossiness", Smoothness);
            mat.SetFloat("_Metallic", Metallic);
            mat.mainTextureScale = new Vector2(TilingX, TilingY);
            
            return mat;
        }

        /// <summary>
        /// Apply pattern to renderer
        /// </summary>
        public void ApplyToRenderer(Renderer renderer)
        {
            if (renderer != null)
            {
                renderer.material = CreateMaterial();
            }
        }
    }

    /// <summary>
    /// Carpet regions of Azerbaijan
    /// </summary>
    public enum CarpetRegion
    {
        Guba,       // Northern - dense geometric medallions, blues and reds
        Karabakh,   // Southern - large floral motifs, earth tones
        Shirvan,    // Eastern - stylized animals, diagonal stripes
        Tabriz      // Cross-cultural - intricate arabesques, cream and gold
    }

    /// <summary>
    /// Predefined Azerbaijani carpet patterns
    /// </summary>
    public static class AzerbaijaniCarpets
    {
        /// <summary>
        /// Guba pattern - Northern Azerbaijan
        /// </summary>
        public static CarpetPattern CreateGubaPattern()
        {
            var pattern = ScriptableObject.CreateInstance<CarpetPattern>();
            pattern.PatternName = "Guba";
            pattern.Region = CarpetRegion.Guba;
            pattern.PrimaryColor = new Color(0.15f, 0.25f, 0.45f);  // Deep blue
            pattern.SecondaryColor = new Color(0.75f, 0.15f, 0.15f);  // Rich red
            pattern.AccentColor = new Color(0.95f, 0.90f, 0.80f);  // Cream
            pattern.Smoothness = 0.25f;
            pattern.TilingX = 2f;
            pattern.TilingY = 2f;
            pattern.CulturalDescription = 
                "Guba carpets from Northern Azerbaijan feature dense geometric medallions " +
                "with intricate borders. Known for bold blues and reds with precise symmetry.";
            
            return pattern;
        }

        /// <summary>
        /// Karabakh pattern - Southern Azerbaijan
        /// </summary>
        public static CarpetPattern CreateKarabakhPattern()
        {
            var pattern = ScriptableObject.CreateInstance<CarpetPattern>();
            pattern.PatternName = "Karabakh";
            pattern.Region = CarpetRegion.Karabakh;
            pattern.PrimaryColor = new Color(0.55f, 0.35f, 0.25f);  // Earth brown
            pattern.SecondaryColor = new Color(0.65f, 0.50f, 0.35f);  // Warm tan
            pattern.AccentColor = new Color(0.80f, 0.60f, 0.40f);  // Golden ochre
            pattern.Smoothness = 0.3f;
            pattern.TilingX = 1.5f;
            pattern.TilingY = 1.5f;
            pattern.CulturalDescription = 
                "Karabakh carpets feature large floral motifs in earth tones. " +
                "Renowned for organic designs inspired by nature with flowing patterns.";
            
            return pattern;
        }

        /// <summary>
        /// Shirvan pattern - Eastern Azerbaijan
        /// </summary>
        public static CarpetPattern CreateShirvanPattern()
        {
            var pattern = ScriptableObject.CreateInstance<CarpetPattern>();
            pattern.PatternName = "Shirvan";
            pattern.Region = CarpetRegion.Shirvan;
            pattern.PrimaryColor = new Color(0.72f, 0.29f, 0.34f);  // Burgundy
            pattern.SecondaryColor = new Color(0.25f, 0.35f, 0.50f);  // Navy
            pattern.AccentColor = new Color(0.85f, 0.75f, 0.60f);  // Beige
            pattern.Smoothness = 0.35f;
            pattern.TilingX = 2.5f;
            pattern.TilingY = 2.5f;
            pattern.CulturalDescription = 
                "Shirvan carpets from Eastern Azerbaijan feature stylized animals and diagonal stripes. " +
                "Distinctive for geometric animal motifs and bold contrasting colors.";
            
            return pattern;
        }

        /// <summary>
        /// Tabriz pattern - Cross-cultural influence
        /// </summary>
        public static CarpetPattern CreateTabrizPattern()
        {
            var pattern = ScriptableObject.CreateInstance<CarpetPattern>();
            pattern.PatternName = "Tabriz";
            pattern.Region = CarpetRegion.Tabriz;
            pattern.PrimaryColor = new Color(0.95f, 0.90f, 0.85f);  // Cream
            pattern.SecondaryColor = new Color(0.83f, 0.65f, 0.28f);  // Gold
            pattern.AccentColor = new Color(0.40f, 0.30f, 0.25f);  // Dark brown
            pattern.Smoothness = 0.4f;
            pattern.TilingX = 1.8f;
            pattern.TilingY = 1.8f;
            pattern.CulturalDescription = 
                "Tabriz carpets showcase intricate arabesques in cream and gold. " +
                "Known for sophisticated Persian-influenced designs with fine detail.";
            
            return pattern;
        }

        /// <summary>
        /// Get all carpet patterns
        /// </summary>
        public static CarpetPattern[] GetAllPatterns()
        {
            return new CarpetPattern[]
            {
                CreateGubaPattern(),
                CreateKarabakhPattern(),
                CreateShirvanPattern(),
                CreateTabrizPattern()
            };
        }
    }

    /// <summary>
    /// Manages carpet pattern application
    /// </summary>
    public class CarpetManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Renderer _backgroundRenderer;
        
        [Header("Available Patterns")]
        [SerializeField] private CarpetPattern[] _patterns;

        private int _currentPatternIndex = 0;

        private void Start()
        {
            // Load patterns if not assigned
            if (_patterns == null || _patterns.Length == 0)
            {
                _patterns = AzerbaijaniCarpets.GetAllPatterns();
            }

            // Load saved pattern
            int savedIndex = PlayerPrefs.GetInt("CarpetIndex", 0);
            SetPattern(savedIndex);
        }

        /// <summary>
        /// Set carpet pattern by index
        /// </summary>
        public void SetPattern(int index)
        {
            if (index < 0 || index >= _patterns.Length)
            {
                Debug.LogWarning($"Invalid carpet index: {index}");
                return;
            }

            _currentPatternIndex = index;
            CarpetPattern pattern = _patterns[index];
            
            if (_backgroundRenderer != null)
            {
                pattern.ApplyToRenderer(_backgroundRenderer);
                Debug.Log($"Applied carpet pattern: {pattern.PatternName}");
            }

            // Save preference
            PlayerPrefs.SetInt("CarpetIndex", index);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Set carpet pattern by region
        /// </summary>
        public void SetPatternByRegion(CarpetRegion region)
        {
            for (int i = 0; i < _patterns.Length; i++)
            {
                if (_patterns[i].Region == region)
                {
                    SetPattern(i);
                    return;
                }
            }
        }

        /// <summary>
        /// Get current pattern
        /// </summary>
        public CarpetPattern GetCurrentPattern()
        {
            if (_currentPatternIndex >= 0 && _currentPatternIndex < _patterns.Length)
            {
                return _patterns[_currentPatternIndex];
            }
            return null;
        }

        /// <summary>
        /// Get all available patterns
        /// </summary>
        public CarpetPattern[] GetAllPatterns()
        {
            return _patterns;
        }

        /// <summary>
        /// Cycle to next pattern
        /// </summary>
        public void NextPattern()
        {
            int nextIndex = (_currentPatternIndex + 1) % _patterns.Length;
            SetPattern(nextIndex);
        }

        /// <summary>
        /// Cycle to previous pattern
        /// </summary>
        public void PreviousPattern()
        {
            int prevIndex = (_currentPatternIndex - 1 + _patterns.Length) % _patterns.Length;
            SetPattern(prevIndex);
        }
    }
}
