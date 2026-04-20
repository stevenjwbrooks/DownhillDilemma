using UnityEngine;

namespace DownhillDilemma.Data
{
    /// <summary>Types of cosmetic items available in the store.</summary>
    public enum CosmeticType
    {
        RiderSkin,
        TrailTheme,
        ChairliftStyle
    }

    /// <summary>ScriptableObject holding cosmetic item data for the store.</summary>
    [CreateAssetMenu(fileName = "NewCosmetic", menuName = "Downhill Dilemma/Cosmetic Definition")]
    public class CosmeticDefinition : ScriptableObject
    {
        public string CosmeticId;
        public string DisplayName;
        public Sprite PreviewSprite;
        public CosmeticType Type;
    }
}
