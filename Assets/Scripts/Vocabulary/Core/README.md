# Vocabulary and session rules

These classes operate on stable item IDs. The [assembly definition](XRDiscovery.Vocabulary.Core.asmdef) sets `noEngineReferences`, so the rules can be exercised without a camera, scene, prefab or audio source.

| Class | Rule it owns |
| --- | --- |
| [VocabularySet](VocabularySet.cs) | Stores a set ID, trimmed display name and ordered list of unique item IDs. Two sets can have the same name. An empty set is valid for storage. |
| [StudySession](StudySession.cs) | Takes a snapshot of the selected IDs and starts on the first item. Moving past either end wraps around. Starting a session requires at least one item. |
| [TestSession](TestSession.cs) | Shuffles the selected IDs and asks for each target once per round. Each question has up to three distinct choices. The session prefers distractors from the selected set and fills remaining slots from the catalog. |

## How scoring works

The controller supplies an answer key based on the displayed prompt so two choices with the same label do not compete in a question. `SubmitAnswer` checks the question sequence and the chosen ID. A wrong answer records the **target** as missed. For example, if the prompt asks for an apple and the learner hits a truck, the apple is the item that returns in a missed-only round.

`StartNextMissedRound` takes the previous round's missed IDs as its targets. `Retest` restores the complete original set and resets the round counter to one.

[Runtime code map](../../README.md) · [Game controller](../Application/README.md) · [Existing tests](../../../Tests/README.md)
