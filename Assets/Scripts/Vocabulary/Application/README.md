# Application controllers

This folder connects learner actions to session rules, storage, sound and screens. Start here when changing what happens after a button press or a hammer hit.

| Controller | Responsibility |
| --- | --- |
| [VocabularyApp](VocabularyApp.cs) | Initializes services, opens the main menu, changes pages, handles recentering and enables the hammer during questions. `NewPage` cancels pending feedback and recentering, stops audio, clears displayed objects and resets the page UI. |
| [SetBrowserController](SetBrowserController.cs) | Handles browsing for Study, Games and custom-set management. Builds **All items** from the catalog, resolves available members for the preview, and supplies the callback that returns the learner to the selected set. |
| [SetEditorController](SetEditorController.cs) | Keeps a draft name and selected IDs while the learner searches or adds words by set. **Save set** writes through the repository. The Back action on the editor asks whether to discard the draft. |
| [StudyController](StudyController.cs) | Moves through the ordered set, replaces the displayed object and controls Japanese text reveal, automatic audio, replay, voice and speed. |
| [VocabularyTestController](VocabularyTestController.cs) | Starts a shuffled round, presents each prompt and its choices, scores one accepted hit, and handles missed-only practice and full retests. |

## Which settings carry over?

The main menu's **Test prompts** language is stored in `PlayerPrefs`. It selects the language of game text prompts. Recordings always speak Japanese. Study and Games share the voice choice during the app session and keep separate playback speeds. Opening Study from the main menu resets **Word Immediately** and **Audio Immediately** to off.

The home button is labeled **Games**. In the code, `BrowsePurpose.Test`, `VocabularyScreen.Test` and `TestSession` refer to the hammer game.

[Runtime code map](../../README.md) · [Session rules](../Core/README.md) · [Screen layouts](../UI/Screens/README.md)
