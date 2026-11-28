# Existing test suites

The tests are organized by the behavior they describe. The EditMode suites cover rules, persistence and project assets. The PlayMode suites exercise the same screens, callbacks and prefabs used by the app.

## EditMode

The [EditMode assembly](Editor/XRDiscovery.Vocabulary.Core.EditorTests.asmdef) contains the following suites.

| Suite | Coverage |
| --- | --- |
| [VocabularyCoreTests](Editor/VocabularyCoreTests.cs) | Round construction, duplicate answer labels, scoring and retries. Also covers custom-set persistence, duplicate names, missing items, recovery and failed writes. |
| [PremadeSetTests](Editor/PremadeSetTests.cs) | Curated membership and order, schema validation, references to packaged prefabs, independent custom copies and startup wiring in the release scene. |

## PlayMode

The [PlayMode assembly](PlayMode/XRDiscovery.Vocabulary.PlayModeTests.asmdef) groups the suites by feature.

| Suite | Coverage |
| --- | --- |
| [Navigation](PlayMode/VocabularyNavigationTests.cs) | Initialization, main-menu labels, control layout and recentering. |
| [Custom sets](PlayMode/VocabularyCustomSetTests.cs) | Create, edit, duplicate, delete, save and restore a set. Also covers word-picker scroll and search state. |
| [Study](PlayMode/VocabularyStudyTests.cs) | Premade Study order, Previous/Next wrapping, word reveal and in-place setting changes. |
| [Games](PlayMode/VocabularyGameTests.cs) | Prompt modes, voice speed, hammer answers, scoring, missed-only rounds, full retests and leaving an active round. |
| [Catalog](PlayMode/VocabularyCatalogTests.cs) | Object clearance above the Study labels and correct/incorrect glass feedback across the catalog. |
| [Input](PlayMode/VocabularyInputTests.cs) | Keyboard selection and Unicode editing, input cleanup on navigation and runtime filtering of XR bindings. |

The [flow fixture](PlayMode/VocabularyFlowFixture.cs) creates an isolated camera, presenter and application with a temporary custom-set save. The [game fixture](PlayMode/VocabularyGameFixture.cs) adds answer helpers and a kinematic hammer for trigger-based interactions.

[Project README](../../README.md) · [Runtime code map](../Scripts/README.md) · [Editor QA helpers](../Editor/README.md)
