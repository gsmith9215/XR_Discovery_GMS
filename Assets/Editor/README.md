# Unity Editor tools

Use these tools to change the vocabulary shipped with the app. Players create their own device-local sets through the in-app editor. The authoring tools here write the catalog, curated set definitions and Japanese font assets that Unity packages with a build.

## Add a vocabulary item

1. Place a vocabulary box prefab in the appropriate category under [VocabularyBoxes](../Resources/VocabularyBoxes). Keep its Unity `.meta` file when moving or renaming an existing prefab. Its GUID is the item ID.
2. Choose **Tools → Vocabulary → Rebuild Library**. [VocabularyLibraryBuilder](VocabularyLibraryBuilder.cs) derives English names, categories and resource paths from the prefabs. It retains existing Japanese terms and readings by GUID.
3. Review the new entry in [Library.json](../Resources/VocabularyData/Library.json), including its Japanese term and kana reading. Use **Tools → Vocabulary → Rebuild Japanese Font** to include updated text in the TextMeshPro atlas.
4. Use the [audio generator](../../Tools/README.md) to produce the voice clips for the new ID. Add the item to a curated set if it belongs there. **All items** includes it automatically after the catalog rebuild.

## Edit a shipped set

Open **Tools → Vocabulary → Premade Set Editor**. The [editor window](PremadeSetEditorWindow.cs) supports creating or duplicating a set, searching for members and reordering the selected words for Study. **Save** writes a definition under [PremadeSets](../Resources/VocabularyData/PremadeSets). **Validate all** checks the collection and catalog prefab references. [PremadeSetAuthoring](PremadeSetAuthoring.cs) validates the proposed definition against the other sets before replacing a file.

The pre-build callback rebuilds the catalog, validates the premade definitions and refreshes the Japanese font. Rebuilding the catalog preserves manually curated membership and order.

## Existing Editor QA helpers

[MenuQaRunner](MenuQaRunner.cs) listens for a request file under `Temp` and writes Unity Test Runner results to `Logs/MenuQa`. [LocalBoxRepairChecks](LocalBoxRepairChecks.cs) handles the targeted glass-effect checks and a local Android build used in box repair work. The [test suite guide](../Tests/README.md) maps each feature to its existing coverage.

[Project README](../../README.md) · [Runtime data and storage](../Scripts/Vocabulary/Data/README.md)
