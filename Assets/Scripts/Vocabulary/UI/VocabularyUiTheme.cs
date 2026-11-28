using UnityEngine;
using UnityEngine.UI;

namespace XRDiscovery.Vocabulary
{
    internal static class VocabularyUiTheme
    {
        public static readonly Color Ink = new Color32(29, 45, 66, 255);
        public static readonly Color Muted = new Color32(82, 95, 111, 255);
        public static readonly Color Accent = new Color32(25, 55, 94, 255);
        public static readonly Color Secondary = new Color32(43, 75, 112, 255);
        public static readonly Color Highlight = new Color32(65, 108, 158, 255);
        public static readonly Color ButtonInk = new Color32(255, 252, 245, 255);
        public static readonly Color Surface = new Color32(244, 233, 201, 255);

        public static ColorBlock ButtonColors(ColorBlock colors, bool primary)
        {
            colors.normalColor = primary ? Accent : Secondary;
            colors.highlightedColor = Highlight;
            colors.pressedColor = new Color32(16, 38, 69, 255);
            colors.selectedColor = Highlight;
            colors.disabledColor = new Color32(139, 151, 161, 210);
            return colors;
        }
    }
}
