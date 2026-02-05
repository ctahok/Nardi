using UnityEngine;

namespace LongNardi.Theme
{
    /// <summary>
    /// Azerbaijani board skin (wood carvings and motifs)
    /// Task W6-002: Create Board Skins
    /// SKILL-004: AzerbaijaniTheme
    /// </summary>
    [CreateAssetMenu(fileName = "BoardSkin", menuName = "Long Nardi/Board Skin")]
    public class BoardSkin : ScriptableObject
    {
        [Header("Skin Identity")]
        public string SkinName;
        public BoardMotif Motif;
        
        [Header("Wood Material")]
        public Texture2D WoodTexture;
        public Texture2D NormalMap;
        public Color WoodTint = new Color(0.55f, 0.35f, 0.20f);  // Walnut brown
        
        [Header("Carving Details")]
        public Texture2D CarvingPattern;
        [Range(0f, 1f)] public float CarvingDepth = 0.3f;
        
        [Header("Material Properties")]
        [Range(0f, 1f)] public float Smoothness = 0.6f;
        [Range(0f, 1f)] public float Metallic = 0.1f;
        
        [Header("Point Visuals")]
        public Color PointColor1 = new Color(0.72f, 0.29f, 0.34f);  // Burgundy
        public Color PointColor2 = new Color(0.83f, 0.65f, 0.28f);  // Gold
        
        [Header("Cultural Details")]
        [TextArea(3, 6)]
        public string CulturalDescription;

        /// <summary>
        /// Create material for the board
        /// </summary>
        public Material CreateBoardMaterial()
        {
            Material mat = new Material(Shader.Find("Standard"));
            
            if (WoodTexture != null)
            {
                mat.mainTexture = WoodTexture;
            }
            
            if (NormalMap != null)
            {
                mat.SetTexture("_BumpMap", NormalMap);
                mat.EnableKeyword("_NORMALMAP");
            }
            
            mat.color = WoodTint;
            mat.SetFloat("_Glossiness", Smoothness);
            mat.SetFloat("_Metallic", Metallic);
            
            return mat;
        }

        /// <summary>
        /// Apply skin to board renderer
        /// </summary>
        public void ApplyToBoard(Renderer boardRenderer)
        {
            if (boardRenderer != null)
            {
                boardRenderer.material = CreateBoardMaterial();
            }
        }
    }

    /// <summary>
    /// Board motif types inspired by Azerbaijani architecture
    /// </summary>
    public enum BoardMotif
    {
        OldBaku,        // Stone fortress texture, medieval motifs
        MaidenTower,    // Iconic tower carving with mystical symbols
        FlamesTowers,   // Modern sleek design with flame patterns
        ShekiPalace     // Ornate colorful palace-inspired carvings
    }

    /// <summary>
    /// Predefined Azerbaijani board skins
    /// </summary>
    public static class AzerbaijaniBoardSkins
    {
        /// <summary>
        /// Old Baku - Medieval fortress aesthetic
        /// </summary>
        public static BoardSkin CreateOldBakuSkin()
        {
            var skin = ScriptableObject.CreateInstance<BoardSkin>();
            skin.SkinName = "Old Baku";
            skin.Motif = BoardMotif.OldBaku;
            skin.WoodTint = new Color(0.50f, 0.45f, 0.40f);  // Stone gray
            skin.Smoothness = 0.3f;
            skin.Metallic = 0.0f;
            skin.PointColor1 = new Color(0.35f, 0.30f, 0.28f);  // Dark stone
            skin.PointColor2 = new Color(0.65f, 0.60f, 0.55f);  // Light stone
            skin.CulturalDescription = 
                "Inspired by the ancient stone fortresses of Old Baku. " +
                "Features weathered stone texture with medieval fortress motifs.";
            
            return skin;
        }

        /// <summary>
        /// Maiden Tower - Iconic Baku landmark
        /// </summary>
        public static BoardSkin CreateMaidenTowerSkin()
        {
            var skin = ScriptableObject.CreateInstance<BoardSkin>();
            skin.SkinName = "Maiden Tower";
            skin.Motif = BoardMotif.MaidenTower;
            skin.WoodTint = new Color(0.60f, 0.50f, 0.40f);  // Aged sandstone
            skin.Smoothness = 0.4f;
            skin.Metallic = 0.0f;
            skin.CarvingDepth = 0.4f;
            skin.PointColor1 = new Color(0.72f, 0.29f, 0.34f);  // Burgundy
            skin.PointColor2 = new Color(0.40f, 0.35f, 0.30f);  // Bronze
            skin.CulturalDescription = 
                "Features carvings inspired by Baku's Maiden Tower (Qız Qalası). " +
                "Mystical symbols and ancient astronomical patterns adorn the board.";
            
            return skin;
        }

        /// <summary>
        /// Flames Towers - Modern Baku skyline
        /// </summary>
        public static BoardSkin CreateFlamesTowersSkin()
        {
            var skin = ScriptableObject.CreateInstance<BoardSkin>();
            skin.SkinName = "Flames Towers";
            skin.Motif = BoardMotif.FlamesTowers;
            skin.WoodTint = new Color(0.20f, 0.20f, 0.25f);  // Modern dark
            skin.Smoothness = 0.8f;
            skin.Metallic = 0.3f;
            skin.PointColor1 = new Color(0.95f, 0.40f, 0.10f);  // Flame orange
            skin.PointColor2 = new Color(0.90f, 0.75f, 0.20f);  // Flame yellow
            skin.CulturalDescription = 
                "Modern aesthetic inspired by Baku's iconic Flame Towers. " +
                "Sleek design with stylized flame patterns representing Azerbaijan's 'Land of Fire'.";
            
            return skin;
        }

        /// <summary>
        /// Sheki Palace - Ornate traditional design
        /// </summary>
        public static BoardSkin CreateShekiPalaceSkin()
        {
            var skin = ScriptableObject.CreateInstance<BoardSkin>();
            skin.SkinName = "Sheki Palace";
            skin.Motif = BoardMotif.ShekiPalace;
            skin.WoodTint = new Color(0.65f, 0.45f, 0.30f);  // Rich walnut
            skin.Smoothness = 0.7f;
            skin.Metallic = 0.2f;
            skin.CarvingDepth = 0.5f;
            skin.PointColor1 = new Color(0.85f, 0.65f, 0.25f);  // Gold
            skin.PointColor2 = new Color(0.25f, 0.60f, 0.75f);  // Turquoise
            skin.CulturalDescription = 
                "Inspired by the Khan's Palace in Sheki with intricate shebeke (stained glass). " +
                "Features ornate geometric carvings and vibrant colors reflecting traditional craftsmanship.";
            
            return skin;
        }

        /// <summary>
        /// Get all board skins
        /// </summary>
        public static BoardSkin[] GetAllSkins()
        {
            return new BoardSkin[]
            {
                CreateOldBakuSkin(),
                CreateMaidenTowerSkin(),
                CreateFlamesTowersSkin(),
                CreateShekiPalaceSkin()
            };
        }
    }

    /// <summary>
    /// Manages board skin application
    /// </summary>
    public class BoardSkinManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Renderer _boardRenderer;
        [SerializeField] private Renderer[] _pointRenderers = new Renderer[24];
        
        [Header("Available Skins")]
        [SerializeField] private BoardSkin[] _skins;

        private int _currentSkinIndex = 0;

        private void Start()
        {
            // Load skins if not assigned
            if (_skins == null || _skins.Length == 0)
            {
                _skins = AzerbaijaniBoardSkins.GetAllSkins();
            }

            // Load saved skin
            int savedIndex = PlayerPrefs.GetInt("BoardIndex", 0);
            SetSkin(savedIndex);
        }

        /// <summary>
        /// Set board skin by index
        /// </summary>
        public void SetSkin(int index)
        {
            if (index < 0 || index >= _skins.Length)
            {
                Debug.LogWarning($"Invalid board skin index: {index}");
                return;
            }

            _currentSkinIndex = index;
            BoardSkin skin = _skins[index];
            
            // Apply to board
            if (_boardRenderer != null)
            {
                skin.ApplyToBoard(_boardRenderer);
            }

            // Apply point colors
            ApplyPointColors(skin);

            Debug.Log($"Applied board skin: {skin.SkinName}");

            // Save preference
            PlayerPrefs.SetInt("BoardIndex", index);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Apply point colors from skin
        /// </summary>
        private void ApplyPointColors(BoardSkin skin)
        {
            for (int i = 0; i < _pointRenderers.Length; i++)
            {
                if (_pointRenderers[i] == null) continue;

                // Alternate colors
                Color pointColor = (i % 2 == 0) ? skin.PointColor1 : skin.PointColor2;
                
                Material pointMat = new Material(Shader.Find("Standard"));
                pointMat.color = pointColor;
                pointMat.SetFloat("_Glossiness", skin.Smoothness);
                pointMat.SetFloat("_Metallic", skin.Metallic);
                
                _pointRenderers[i].material = pointMat;
            }
        }

        /// <summary>
        /// Set skin by motif
        /// </summary>
        public void SetSkinByMotif(BoardMotif motif)
        {
            for (int i = 0; i < _skins.Length; i++)
            {
                if (_skins[i].Motif == motif)
                {
                    SetSkin(i);
                    return;
                }
            }
        }

        /// <summary>
        /// Get current skin
        /// </summary>
        public BoardSkin GetCurrentSkin()
        {
            if (_currentSkinIndex >= 0 && _currentSkinIndex < _skins.Length)
            {
                return _skins[_currentSkinIndex];
            }
            return null;
        }

        /// <summary>
        /// Get all available skins
        /// </summary>
        public BoardSkin[] GetAllSkins()
        {
            return _skins;
        }

        /// <summary>
        /// Cycle to next skin
        /// </summary>
        public void NextSkin()
        {
            int nextIndex = (_currentSkinIndex + 1) % _skins.Length;
            SetSkin(nextIndex);
        }

        /// <summary>
        /// Cycle to previous skin
        /// </summary>
        public void PreviousSkin()
        {
            int prevIndex = (_currentSkinIndex - 1 + _skins.Length) % _skins.Length;
            SetSkin(prevIndex);
        }
    }
}
