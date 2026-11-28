# Vocabulary runtime

[SampleScene](../Scenes/SampleScene.unity) starts the app through [VocabularyApp](Vocabulary/Application/VocabularyApp.cs). Its serialized references connect the object presenter and the hammer. During initialization the app loads the catalog and custom saves, creates the world-space menu and audio player, and opens the main menu.

| Folder | Responsibility |
| --- | --- |
| [Application](Vocabulary/Application/README.md) | Owns navigation, settings, custom-set drafts and the current Study or Games session. |
| [Core](Vocabulary/Core/README.md) | Defines set identity, Study order, question generation and scoring. |
| [Data](Vocabulary/Data/README.md) | Reads packaged catalog data, loads prefabs and persists custom sets on the device. |
| [Input](Vocabulary/Input/README.md) | Turns controller input, keyboard edits and hammer contact into UI or object selections. |
| [Presentation](Vocabulary/Presentation/README.md) | Places objects, plays Japanese audio and shows hammer-hit feedback. |
| [UI](Vocabulary/UI/README.md) | Builds the canvas and reusable controls. [Screens](Vocabulary/UI/Screens/README.md) compose those controls into individual pages. |

## Follow one hammer hit

1. The hammer head's trigger calls `VocabularyObjectPresenter.SelectBox` with the collider it touched.
2. The presenter matches the collider to an active vocabulary ID and raises `BoxSelected` once.
3. `VocabularyTestController` submits that ID to `TestSession`, displays the result and advances after the feedback interval. The last answer opens the results page.

The [game assembly](XRDiscovery.Game.asmdef) references the [core assembly](Vocabulary/Core/XRDiscovery.Vocabulary.Core.asmdef), uGUI, TextMeshPro and the Input System. Core can be read independently of the scene because it has no Unity engine references.

[Project README](../../README.md)
