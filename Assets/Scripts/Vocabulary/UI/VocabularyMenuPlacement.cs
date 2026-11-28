using TMPro;
using UnityEngine;
using static XRDiscovery.Vocabulary.VocabularyUiTheme;

namespace XRDiscovery.Vocabulary
{
    internal sealed class VocabularyMenuPlacement
    {
        private readonly Transform cameraTransform;
        private readonly Canvas menu;
        private readonly GameObject countdownRoot;
        private readonly GameObject recenterCountdownPanel;
        private readonly TMP_Text recenterCountdownText;

        public Vector3 PlacementOrigin { get; private set; }
        public Vector3 PlacementForward { get; private set; }

        public VocabularyMenuPlacement(Transform cameraTransform, Canvas menu, VocabularyUiFactory widgets)
        {
            this.cameraTransform = cameraTransform;
            this.menu = menu;
            // This canvas follows the headset; the menu itself stays anchored until the countdown ends.
            countdownRoot = new GameObject("Headset recenter countdown", typeof(RectTransform), typeof(Canvas));
            countdownRoot.transform.SetParent(cameraTransform, false);
            var countdownCanvas = countdownRoot.GetComponent<Canvas>();
            countdownCanvas.renderMode = RenderMode.WorldSpace;
            countdownCanvas.worldCamera = menu.worldCamera;
            countdownCanvas.sortingOrder = menu.sortingOrder + 1;
            var countdownCanvasRect = (RectTransform)countdownRoot.transform;
            countdownCanvasRect.sizeDelta = new Vector2(1200, 900);
            countdownCanvasRect.localScale = Vector3.one * .0013f;
            countdownCanvasRect.localPosition = Vector3.forward * 1.2f;
            var countdownRect = widgets.Area("RecenterCountdown", 365, 370, 470, 160, countdownCanvasRect);
            var countdownBackground = countdownRect.gameObject.AddComponent<UnityEngine.UI.Image>();
            RoundedUiSprite.Apply(countdownBackground, true);
            countdownBackground.color = Secondary;
            countdownBackground.raycastTarget = false;
            var countdownLabel = VocabularyUiFactory.Rect("Label", countdownRect, Vector2.zero, Vector2.one);
            countdownLabel.offsetMin = new Vector2(20, 10);
            countdownLabel.offsetMax = new Vector2(-20, -10);
            recenterCountdownText = widgets.Label(countdownLabel, "", 42, ButtonInk);
            recenterCountdownText.alignment = TextAlignmentOptions.Center;
            recenterCountdownPanel = countdownRect.gameObject;
            recenterCountdownPanel.SetActive(false);
        }

        public void Recenter()
        {
            var forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .001f) forward = Vector3.forward;
            PlacementOrigin = cameraTransform.position;
            PlacementForward = forward;
            menu.transform.SetPositionAndRotation(PlacementOrigin + forward * 1.7f - Vector3.up * .06f,
                Quaternion.LookRotation(forward, Vector3.up));
        }

        public void ShowRecenterCountdown(int remaining)
        {
            recenterCountdownText.text = "recentering in\n" + remaining;
            recenterCountdownPanel.SetActive(true);
        }

        public void HideRecenterCountdown() => recenterCountdownPanel.SetActive(false);

        // The overlay is parented to the camera, which can outlive the menu.
        public void DestroyOverlay() => Object.Destroy(countdownRoot);
    }
}
