# XR Discovery GMS

XR Discovery GMS is a Japanese vocabulary-learning app for Meta Quest. Learners study words alongside 3D objects and Japanese recordings, then use a virtual hammer to select the object that matches a prompt.

**[Download the v1.0.0 MVP for Meta Quest](Builds/XR_Discover_GMS_2026-11-27_v1.0.0.apk)**

The MVP ships the same APK as [v0.7.0](Builds/XR_Discover_GMS_2026-11-17_v0.7.0.apk). These READMEs describe the code refactor in `e05958a`, first packaged in release commit `1cfcb58`. Both APKs are stored with Git LFS.

## Start here

Open the repository in Unity **6000.3.11f1**, open [SampleScene](Assets/Scenes/SampleScene.unity), and enter Play mode. The scene contains the XR rig, the right-hand hammer and the vocabulary app. The app builds its menus at runtime. For Android builds, the project includes a [Meta Quest build profile](Assets/Settings/Build%20Profiles/Meta%20Quest.asset).

| From the main menu | What happens |
| --- | --- |
| **Study** | Choose **All items**, a premade set or a saved custom set. Select **Begin studying** to see one object and its English name. **Show Word** reveals the Japanese term and reading. **Say Word** plays it aloud. |
| **Games** | Choose a set and select **Begin test**. Read or listen to the prompt and hit the matching box. At the end of the round, review missed words, retry those words or retest the full set. |
| **Custom Sets** | Select **Create Custom Set**, name the set and open **Add Words**. Add individual words or members of another set. Use **Back**, then **Save set**. The saved set appears under **My custom sets** in Study and Games. |

The release includes 142 vocabulary items. The premade sets are Vehicles (7), Food (26) and Nature (17). **All items** includes the entire catalog. Japanese audio is bundled for both voices at 100%, 75% and 50% speed.

## Find the code

| To work on | Start here |
| --- | --- |
| Scene startup, set selection, Study or Games | [Runtime code map](Assets/Scripts/README.md) and [application controllers](Assets/Scripts/Vocabulary/Application/README.md) |
| Round rules, vocabulary records or saved custom sets | [Core rules](Assets/Scripts/Vocabulary/Core/README.md) and [data and storage](Assets/Scripts/Vocabulary/Data/README.md) |
| Quest controls, the virtual keyboard or desktop input | [Input](Assets/Scripts/Vocabulary/Input/README.md) |
| 3D objects, Japanese playback or hammer feedback | [Presentation](Assets/Scripts/Vocabulary/Presentation/README.md) and [glass shader](Assets/Materials/README.md) |
| Shared menu controls or a particular screen | [World-space UI](Assets/Scripts/Vocabulary/UI/README.md) and [screen layouts](Assets/Scripts/Vocabulary/UI/Screens/README.md) |
| Adding vocabulary, editing premade sets or rebuilding Japanese fonts | [Unity Editor tools](Assets/Editor/README.md) |
| Generating pronunciation clips | [Audio generation tool](Tools/README.md) |
| Finding existing EditMode and PlayMode coverage | [Test suite guide](Assets/Tests/README.md) |

The earlier [vocabulary design notes](Documentation/Vocabulary.md) include the history of the category sets and earlier menu rendering details. The [VOICEVOX reference](Documentation/VoiceVoxVocabulary.md) records the voice credits and audio format.
