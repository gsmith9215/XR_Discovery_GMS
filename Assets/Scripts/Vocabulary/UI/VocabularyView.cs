using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace XRDiscovery.Vocabulary
{
    // A single world-space canvas, shared by mouse input in the Editor and controller rays on Quest.
    public sealed class VocabularyView : MonoBehaviour
    {
        public static Color Ink => VocabularyUiTheme.Ink;
        public static Color Muted => VocabularyUiTheme.Muted;
        public static Color Accent => VocabularyUiTheme.Accent;
        public static Color Secondary => VocabularyUiTheme.Secondary;
        public static Color Highlight => VocabularyUiTheme.Highlight;
        public static Color ButtonInk => VocabularyUiTheme.ButtonInk;
        public static Color Surface => VocabularyUiTheme.Surface;
        private RectTransform page;
        private UnityEngine.UI.Image background;
        private VocabularyUiFactory widgets;
        private VocabularyMenuPlacement placement;
        public Canvas Canvas { get; private set; }
        public VocabularyKeyboard Keyboard { get; private set; }
        public RectTransform Page => page;
        // Reuse the menu's last placement pose when presenting study and test objects.
        public Vector3 PlacementOrigin => placement.PlacementOrigin;
        public Vector3 PlacementForward => placement.PlacementForward;

        public void Initialize(Transform cameraAnchor, Transform rightHand)
        {
            var font = Resources.Load<TMP_FontAsset>(VocabularyLibrary.FontResourcePath) ?? TMP_Settings.defaultFontAsset;
            var root = new GameObject("Vocabulary menu", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            root.transform.SetParent(transform, false);
            Canvas = root.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.WorldSpace;
            Canvas.worldCamera = cameraAnchor.GetComponent<Camera>();
            Canvas.sortingOrder = 20;
            var rect = (RectTransform)root.transform;
            rect.sizeDelta = new Vector2(1200, 900);
            rect.localScale = Vector3.one * .0013f;
            root.GetComponent<UnityEngine.UI.CanvasScaler>().dynamicPixelsPerUnit = 2;
            // Draw the backdrop first on the same canvas so stereo rendering cannot
            // alternate between closely layered transparent canvases.
            var backdrop = VocabularyUiFactory.Rect("MenuBackground", rect, Vector2.zero, Vector2.one);
            background = backdrop.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(background, true);
            background.color = Surface;
            background.raycastTarget = false;
            page = VocabularyUiFactory.Rect("Page", rect, Vector2.zero, Vector2.one);
            var keyboardHost = VocabularyUiFactory.Rect("Keyboard", rect, new Vector2(0, 0), new Vector2(1, 0));
            keyboardHost.pivot = new Vector2(.5f, 0);
            keyboardHost.sizeDelta = new Vector2(-40, 300);
            keyboardHost.anchoredPosition = new Vector2(0, 12);
            Keyboard = VocabularyKeyboard.Build(keyboardHost, font);
            Keyboard.Hide();

            widgets = new VocabularyUiFactory(page, font, Keyboard);
            placement = new VocabularyMenuPlacement(cameraAnchor, Canvas, widgets);

            var system = EventSystem.current;
            if (system == null)
            {
                var eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                eventObject.transform.SetParent(transform, false);
                eventObject.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            var left = FindAnchor(cameraAnchor.root, "LeftHandAnchor");
            var pointer = gameObject.AddComponent<VocabularyPointerInput>();
            pointer.Configure(Canvas, rightHand, left, Canvas.worldCamera);
            Recenter();
        }

        private static Transform FindAnchor(Transform root, string name)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child;
            return null;
        }

        public void Recenter() => placement.Recenter();
        public void ShowRecenterCountdown(int remaining) => placement.ShowRecenterCountdown(remaining);
        public void HideRecenterCountdown() => placement.HideRecenterCountdown();
        private void OnDestroy() => placement?.DestroyOverlay();

        public void Clear(bool solidBackground = true)
        {
            Keyboard.Hide();
            SetBackgroundBottomExtension(0);
            for (int i = page.childCount - 1; i >= 0; i--)
            {
                var child = page.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
            background.enabled = solidBackground;
        }

        public void SetBackgroundBottomExtension(float extraHeight)
        {
            var backdrop = (RectTransform)background.transform;
            backdrop.offsetMin = new Vector2(0, -extraHeight);
        }

        public RectTransform Area(string name, float x, float y, float width, float height, Transform parent = null) =>
            widgets.Area(name, x, y, width, height, parent);

        public TMP_Text Text(string name, string value, float x, float y, float width, float height,
            float size = 30, Color? color = null, Transform parent = null) =>
            widgets.Text(name, value, x, y, width, height, size, color, parent);

        public static void FitSingleLine(TMP_Text label, string value) =>
            VocabularyUiFactory.FitSingleLine(label, value);

        public UnityEngine.UI.Button SetButton(string name, string setName, string details,
            float x, float y, float width, float height, Action clicked, Transform parent = null) =>
            widgets.SetButton(name, setName, details, x, y, width, height, clicked, parent);

        public void Panel(string name, float x, float y, float width, float height) =>
            widgets.Panel(name, x, y, width, height);

        public UnityEngine.UI.ScrollRect ScrollArea(string name, float x, float y, float width, float height,
            out RectTransform content, Transform parent = null) =>
            widgets.ScrollArea(name, x, y, width, height, out content, parent);

        public TMP_Text Label(RectTransform rect, string value, float size = 30, Color? color = null) =>
            widgets.Label(rect, value, size, color);

        public UnityEngine.UI.Button Button(string name, string label, float x, float y, float width, float height,
            Action clicked, bool primary = false, bool enabled = true, Transform parent = null) =>
            widgets.Button(name, label, x, y, width, height, clicked, primary, enabled, parent);

        public void UpdateButton(UnityEngine.UI.Button button, string label, bool primary = false, bool enabled = true) =>
            widgets.UpdateButton(button, label, primary, enabled);

        public UnityEngine.UI.Button MenuButton(string name, string title, string description,
            float x, float y, float width, float height, Action clicked) =>
            widgets.MenuButton(name, title, description, x, y, width, height, clicked);

        public TMP_InputField Input(string name, string value, string placeholder, float x, float y,
            float width, Action<string> changed, int characterLimit = 80) =>
            widgets.Input(name, value, placeholder, x, y, width, changed, characterLimit);
    }
}
