# World-space UI

[VocabularyView](VocabularyView.cs) creates a world-space uGUI canvas at runtime and connects it to the player camera. The menu backdrop is the first child on the same canvas as the page controls. The reusable keyboard has its own host. Clearing the page closes the keyboard and removes the previous screen's controls.

| File | What to change here |
| --- | --- |
| [VocabularyUiFactory](VocabularyUiFactory.cs) | Reusable TextMeshPro labels, buttons, input fields, panels and scroll areas. Also handles single-line text fitting and updates to existing buttons. |
| [VocabularyUiTheme](VocabularyUiTheme.cs) | Shared colors for surfaces, text and button states. |
| [RoundedUiSprite](RoundedUiSprite.cs) | The generated sprites used for rounded controls and capsule shapes. |
| [VocabularyMenuPlacement](VocabularyMenuPlacement.cs) | The menu's position and horizontal heading, plus the countdown overlay attached to the camera. The application owns the three-second timer and cancels it on navigation. |
| [Screens](Screens/README.md) | Per-page layout, labels and callback wiring for the main menu, set editors, Study and Games. |

For a change to every button, start in the factory or theme. For a change to **Show Word** alone, start in the Study screen. The view supplies shared controls to both places.

[Runtime code map](../../README.md) · [Controller and keyboard input](../Input/README.md)
