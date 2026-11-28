using System;
using TMPro;
using UnityEngine;
using static XRDiscovery.Vocabulary.VocabularyUiTheme;

namespace XRDiscovery.Vocabulary
{
    internal sealed class VocabularyUiFactory
    {
        private readonly TMP_FontAsset font;
        private readonly RectTransform page;
        private readonly VocabularyKeyboard keyboard;

        public VocabularyUiFactory(RectTransform page, TMP_FontAsset font, VocabularyKeyboard keyboard)
        {
            this.page = page;
            this.font = font;
            this.keyboard = keyboard;
        }

        // Positions are measured from the top left in the 1200 x 900 design canvas.
        public RectTransform Area(string name, float x, float y, float width, float height, Transform parent = null)
        {
            var rect = Rect(name, parent ?? page, new Vector2(0, 1), new Vector2(0, 1));
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        public TMP_Text Text(string name, string value, float x, float y, float width, float height,
            float size = 30, Color? color = null, Transform parent = null)
        {
            return Label(Area(name, x, y, width, height, parent), value, size, color ?? Ink);
        }

        // Measure actual glyphs, preserving text elements (including surrogate pairs) at the cut.
        public static void FitSingleLine(TMP_Text label, string value)
        {
            value = (value ?? "").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
            label.enableAutoSizing = false;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
            float width = label.rectTransform.rect.width - label.margin.x - label.margin.z;
            if (label.GetPreferredValues(value, float.PositiveInfinity, float.PositiveInfinity).x <= width)
            {
                label.text = value;
                return;
            }
            var starts = System.Globalization.StringInfo.ParseCombiningCharacters(value);
            int low = 0, high = starts.Length;
            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                int end = mid == starts.Length ? value.Length : starts[mid];
                string candidate = value.Substring(0, end).TrimEnd() + "...";
                if (label.GetPreferredValues(candidate, float.PositiveInfinity, float.PositiveInfinity).x <= width) low = mid;
                else high = mid - 1;
            }
            label.text = value.Substring(0, low == starts.Length ? value.Length : starts[low]).TrimEnd() + "...";
        }

        public UnityEngine.UI.Button SetButton(string name, string setName, string details,
            float x, float y, float width, float height, Action clicked, Transform parent = null)
        {
            var button = Button(name, "", x, y, width, height, clicked, parent: parent);
            var label = button.GetComponentInChildren<TMP_Text>();
            label.rectTransform.anchorMin = new Vector2(0, .5f);
            label.rectTransform.offsetMin = new Vector2(18, 0);
            label.rectTransform.offsetMax = new Vector2(-18, -5);
            FitSingleLine(label, setName);
            var detail = Text("Details", details, 18, height / 2, width - 36, height / 2 - 5, 24, ButtonInk, button.transform);
            detail.alignment = TextAlignmentOptions.Midline;
            detail.textWrappingMode = TextWrappingModes.NoWrap;
            return button;
        }

        public void Panel(string name, float x, float y, float width, float height)
        {
            var image = Area(name, x, y, width, height).gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(image, true);
            image.color = new Color32(244, 233, 201, 248);
            image.raycastTarget = false;
        }

        public UnityEngine.UI.ScrollRect ScrollArea(string name, float x, float y, float width, float height,
            out RectTransform content, Transform parent = null)
        {
            var viewport = Area(name + "Viewport", x, y, width, height, parent);
            var image = viewport.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(image, true);
            image.color = new Color32(255, 249, 228, 245);
            image.raycastTarget = true;
            viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();

            content = Rect("Content", viewport, new Vector2(0, 1), new Vector2(1, 1));
            content.pivot = new Vector2(.5f, 1);
            content.sizeDelta = new Vector2(0, 0);
            content.anchoredPosition = Vector2.zero;

            var scroll = viewport.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;

            var scrollbarRect = Rect("Scrollbar", viewport, new Vector2(1, 0), new Vector2(1, 1));
            scrollbarRect.pivot = new Vector2(1, .5f);
            scrollbarRect.sizeDelta = new Vector2(36, -64);
            scrollbarRect.anchoredPosition = new Vector2(-8, 0);
            var scrollbarImage = scrollbarRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.ApplyCapsule(scrollbarImage);
            scrollbarImage.color = new Color32(203, 190, 172, 230);
            scrollbarImage.raycastTarget = false;

            var handleRect = Rect("Handle", scrollbarRect, Vector2.zero, Vector2.one);
            handleRect.offsetMin = new Vector2(2, 0);
            handleRect.offsetMax = new Vector2(-2, 0);
            var handleHitArea = handleRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            handleHitArea.color = Color.clear;
            handleHitArea.raycastTarget = true;

            var thumbRect = Rect("Thumb", handleRect, new Vector2(0, 0), new Vector2(1, .7f));
            var thumbImage = thumbRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.ApplyCapsule(thumbImage);
            thumbImage.color = Secondary;
            thumbImage.raycastTarget = false;

            var scrollbar = scrollbarRect.gameObject.AddComponent<UnityEngine.UI.Scrollbar>();
            scrollbar.direction = UnityEngine.UI.Scrollbar.Direction.BottomToTop;
            scrollbar.targetGraphic = thumbImage;
            scrollbar.handleRect = handleRect;
            scrollbar.onValueChanged.AddListener(value =>
            {
                thumbRect.anchorMin = new Vector2(0, .3f * value);
                thumbRect.anchorMax = new Vector2(1, .7f + .3f * value);
            });
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = UnityEngine.UI.ScrollRect.ScrollbarVisibility.AutoHide;
            return scroll;
        }

        public TMP_Text Label(RectTransform rect, string value, float size = 30, Color? color = null)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = size;
            text.color = color ?? Ink;
            text.text = value;
            text.richText = false;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            return text;
        }

        public UnityEngine.UI.Button Button(string name, string label, float x, float y, float width, float height,
            Action clicked, bool primary = false, bool enabled = true, Transform parent = null)
        {
            var rect = Area(name, x, y, width, height, parent);
            var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(image);
            image.color = Color.white;
            var button = rect.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = image;
            button.colors = VocabularyUiTheme.ButtonColors(button.colors, primary);
            button.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            button.interactable = enabled;
            button.onClick.AddListener(() => clicked?.Invoke());
            var labelRect = Rect("Label", rect, Vector2.zero, Vector2.one);
            labelRect.offsetMin = new Vector2(18, 5);
            labelRect.offsetMax = new Vector2(-18, -5);
            var text = Label(labelRect, System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(label), 28, ButtonInk);
            text.alignment = TextAlignmentOptions.Midline;
            text.enableAutoSizing = true;
            text.fontSizeMin = 20;
            text.fontSizeMax = 28;
            return button;
        }

        public void UpdateButton(UnityEngine.UI.Button button, string label, bool primary = false, bool enabled = true)
        {
            button.GetComponentInChildren<TMP_Text>().text = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(label);
            var colors = button.colors;
            colors.normalColor = primary ? Accent : Secondary;
            button.colors = colors;
            button.interactable = enabled;
        }

        public UnityEngine.UI.Button MenuButton(string name, string title, string description,
            float x, float y, float width, float height, Action clicked)
        {
            var button = Button(name, "", x, y, width, height, clicked, true);
            // Noto Sans JP needs more than 60 units of line height at this size.
            var titleText = Text("Title", System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(title), 20, 20, width - 40, 80, 42, ButtonInk, button.transform);
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.textWrappingMode = TextWrappingModes.NoWrap;
            var descriptionText = Text("Description", description, 20, 120, width - 40, 75, 24,
                ButtonInk, button.transform);
            descriptionText.alignment = TextAlignmentOptions.Top;
            return button;
        }

        public TMP_InputField Input(string name, string value, string placeholder, float x, float y,
            float width, Action<string> changed, int characterLimit = 80)
        {
            var rect = Area(name, x, y, width, 60);
            var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(image);
            image.color = new Color32(255, 249, 228, 255);
            var field = rect.gameObject.AddComponent<TMP_InputField>();
            field.targetGraphic = image;
            var viewport = Rect("Text viewport", rect, Vector2.zero, Vector2.one);
            viewport.offsetMin = new Vector2(18, 8);
            viewport.offsetMax = new Vector2(-18, -8);
            viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            var textRect = Rect("Value", viewport, Vector2.zero, Vector2.one);
            var text = (TextMeshProUGUI)Label(textRect, "", 29);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            var placeholderText = Label(Rect("Placeholder", viewport, Vector2.zero, Vector2.one), placeholder, 27, Muted);
            field.textViewport = viewport;
            field.textComponent = text;
            field.placeholder = placeholderText;
            field.fontAsset = font;
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.characterLimit = characterLimit;
            field.richText = false;
            field.text = value;
            field.onValueChanged.AddListener(s => changed?.Invoke(s));
            keyboard.Bind(field);
            return field;
        }

        internal static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }
    }
}
