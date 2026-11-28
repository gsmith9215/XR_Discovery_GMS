# Japanese audio generation

[generate-voicevox-vocabulary.mjs](generate-voicevox-vocabulary.mjs) generates the Japanese recordings bundled with the app. It reads each item's `reading` from the [vocabulary catalog](../Assets/Resources/VocabularyData/Library.json). The prefab GUID supplies the filename, so a renamed item can keep its existing recordings.

## Generate clips

Start a VOICEVOX engine with the normal styles for 四国めたん (speaker 2) and 玄野武宏 (speaker 11). The generator uses Node.js with built-in `fetch` and contacts `http://127.0.0.1:50021` by default. Set `VOICEVOX_URL` to use a different engine address. Run the generator from the repository root.

```sh
node Tools/generate-voicevox-vocabulary.mjs
```

For each item, the generator produces a WAV for each voice at 100%, 75% and 50%. The full-speed files sit directly under `VocabularyAudio/Female` and `VocabularyAudio/Male`. The slower files sit in each voice's `75` and `50` subfolders. The generator rewrites the [audio manifest](../Assets/Resources/VocabularyAudio/manifest.json) with all six paths per item.

An interrupted run can resume because the generator reuses files with WAV headers. When a reading changes, remove the six WAVs for that item before rerunning so both voices and all speeds reflect the correction. The [recording checklist](../Documentation/JapaneseAudioRecordings.json) lists the full-speed paths and is maintained by hand.

v0.7.0 contains 852 clips for 142 items. The app loads the bundled recordings directly. VOICEVOX is needed only when generating audio.

[VOICEVOX credits and recording details](../Documentation/VoiceVoxVocabulary.md) · [Runtime playback](../Assets/Scripts/Vocabulary/Presentation/README.md) · [Project README](../README.md)
