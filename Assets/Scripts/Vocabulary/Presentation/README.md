# Object display, pronunciation and hit feedback

[VocabularyObjectPresenter](VocabularyObjectPresenter.cs) instantiates box prefabs for the current page. Study presents one object. Games presents the answer choices side by side. The presenter keeps each instance paired with its catalog ID so a collider on the box or a child can identify a selection.

## Scene placement

The release [SampleScene](../../../Scenes/SampleScene.unity) stores the placement values on the presenter. Study places its object 1.5 m forward and 0.13 m below eye level. Games places choices 1 m forward and 0.25 m below eye level, with 0.5 m between adjacent centers. The application passes the menu's saved origin and horizontal heading to the presenter so the objects and menu recenter together.

## A hammer answer

After a brief delay for newly displayed boxes, the presenter accepts one hit and raises `BoxSelected`. The controller scores the answer, then asks the presenter to tint the selected prefab's `BoxVisual` green or red. [VocabularyGlassBreak](VocabularyGlassBreak.cs) swaps the shell to its shard mesh and animates the [glass shader](../../../Materials/README.md). [VocabularyFeedbackTiming](VocabularyFeedbackTiming.cs) supplies the tint and shatter durations and the delay before the next question. Scoring still works on a box without the glass effect.

## Japanese playback

[VocabularyAudioPlayer](VocabularyAudioPlayer.cs) loads one bundled clip by item ID, voice and speed. Loading a clip stops the previous one. Replay starts the selected clip from the beginning. The 75% and 50% options load separately synthesized recordings and keep the AudioSource pitch at 1. Study and Games use the same player, including missed-word replay on the results page.

[Runtime code map](../../README.md) · [Application controllers](../Application/README.md) · [Audio generator](../../../../Tools/README.md)
