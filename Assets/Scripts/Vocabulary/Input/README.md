# Controller, keyboard and hammer input

Menu buttons use Unity UI events. Hammer answers use physics contact with a displayed box. Both input paths identify what the learner selected, then pass control to the application.

| Action | Code path |
| --- | --- |
| Point at a menu and press/release the trigger | [VocabularyPointerInput](VocabularyPointerInput.cs) raycasts the world-space canvas and dispatches pointer events. It prefers the tracked right controller and can use the left controller when the right is unavailable. |
| Scroll a word list | The same pointer supports trigger dragging and vertical thumbstick scrolling while pointing at the list with the trigger released. It filters overlapping XR bindings from a runtime copy of the desktop UI actions to avoid double clicks. |
| Enter a set name or search term | [VocabularyKeyboard](VocabularyKeyboard.cs) binds to a TextMeshPro input field. It supports Latin, hiragana and katakana layouts, small kana and voiced marks. **Done** dismisses the keyboard. **System** requests the native keyboard on supported platforms. |
| Answer with the hammer | [HammerHitLogger](HammerHitLogger.cs) forwards a trigger contact to the presenter's `SelectBox` method. The release scene attaches the hammer to the right-hand anchor. The presenter resolves the collider to the active item. |
| Navigate in the Editor | [VocabularyDesktopInput](VocabularyDesktopInput.cs) handles left/right arrows in Study and mouse clicks or the 1/2/3 keys for game choices when XR is inactive. Desktop game answers use the same presenter as hammer hits. |

[Runtime code map](../../README.md) · [Object selection](../Presentation/README.md) · [UI controls](../UI/README.md)
