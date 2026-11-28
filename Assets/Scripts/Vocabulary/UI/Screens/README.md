# Screen layouts

The application controllers pass data and callbacks into these classes. The screens arrange controls using `VocabularyView`. For example, the Study screen renders **Say Word**, while the Study controller decides which recording plays.

| Screen class | Pages and controls |
| --- | --- |
| [VocabularyScreens](VocabularyScreens.cs) | Main menu, shared header, Back and Recenter controls, pagination, confirmation dialogs and load errors. The main menu displays the VOICEVOX credits. |
| [SetBrowserScreen](SetBrowserScreen.cs) | Premade and custom tabs, paged set lists and bilingual set previews. Shows **Begin studying** or **Begin test** according to the entry point. In management mode it shows edit, duplicate and delete actions. |
| [SetEditorScreen](SetEditorScreen.cs) | The named draft, word search, category filters and the **Add/Remove By** switch. Set previews show which words are already in the draft before a bulk add or removal. |
| [StudyScreen](StudyScreen.cs) | Object-centered layout with English, Japanese and reading labels. Updates reveal, voice, audio speed and item progress in place. |
| [TestScreen](TestScreen.cs) | Game prompt, round and score counters, hit feedback and results. Each missed-word row has a replay control. The results page offers missed-only practice when a round has misses. |

Several screens keep references to individual controls. Changing a Study setting updates those controls in place. Changing voice in a set preview also preserves the word list's scroll position. For a navigation or scoring change, follow the callback into its application controller.

[World-space UI](../README.md) · [Application controllers](../../Application/README.md) · [Runtime code map](../../../README.md)
