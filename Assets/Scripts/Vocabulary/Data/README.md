# Vocabulary data and custom saves

A vocabulary item's ID is the GUID of its box prefab. The catalog records the English name, Japanese spelling, reading, category and Unity resource path. Keeping a prefab's `.meta` file when it moves preserves the ID used by sets and audio clips.

| Source | What loads it | How it is used |
| --- | --- | --- |
| [Library.json](../../../Resources/VocabularyData/Library.json) | [VocabularyLibrary](VocabularyLibrary.cs) | Validates and indexes entries by ID, sorts the catalog by English name and exposes categories for filtering. **All items** draws from this catalog. |
| [Premade set definitions](../../../Resources/VocabularyData/PremadeSets) | [PremadeSetCatalog](PremadeSetCatalog.cs) | Loads the ordered member IDs for each shipped set. Validates the schema, set IDs and members, then orders sets for the menu. The reserved ID `premade:all` is created by the browser. |
| [Box prefabs](../../../Resources/VocabularyBoxes) | [VocabularyPrefabProvider](VocabularyPrefabProvider.cs) | Loads and caches the prefab at the catalog's resource path. The presenter instantiates a copy for display. |
| Device-local `Vocabulary/custom-sets.json` | [CustomSetRepository](CustomSetRepository.cs) | Saves named sets under `Application.persistentDataPath`. Each has a `custom:` ID independent of its name or any premade set. |

## What happens to a saved set?

The repository writes a temporary file before replacing the primary save and keeps the previous successful save as `.bak`. If it recovers from a damaged primary, the next successful save preserves the damaged copy. Unsupported schema versions block writes. An externally changed primary also blocks a stale write.

A saved set retains member IDs that are temporarily absent from the catalog. The application skips those members when starting Study or Games. An empty custom set can be saved and edited later.

[Runtime code map](../../README.md) · [Catalog and premade authoring](../../../Editor/README.md) · [Audio file naming](../../../../Tools/README.md)
