using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyStudyTests : VocabularyFlowFixture
    {
        [UnityTest]
        public IEnumerator EveryPremadeSetCanStartStudyInItsAuthoredOrder()
        {
            foreach (var definition in app.PremadeSets.Sets)
            {
                var set = definition.Set;
                app.ShowMainMenu();
                Click("Study");
                while (!app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>().Any(b => b.name == "Set_" + set.Id))
                    Click("NextPage");
                Click("Set_" + set.Id);
                Click("StartSet");
                Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Study));
                Assert.That(spawner.ActiveObjects.Single().name, Is.EqualTo(app.Library.Get(set.ItemIds[0]).Name));
                if (set.ItemIds.Count > 1)
                {
                    Click("NextItem");
                    Assert.That(spawner.ActiveObjects.Single().name, Is.EqualTo(app.Library.Get(set.ItemIds[1]).Name));
                }
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator MainMenuAndStudyUseRealPremadeSetAndWrapInBothDirections()
        {
            Assert.That(spawner.ActiveObjects, Is.Empty);
            Assert.That(Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            Assert.That(app.View.Canvas.renderMode, Is.EqualTo(RenderMode.WorldSpace));
            Assert.That(app.View.Canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>(), Is.Not.Null);

            Click("Study");
            Click("Set_premade:all");
            Click("ShowJapaneseImmediately"); // This presentation test opts in; Study now defaults to hidden words.
            Click("StartSet");
            yield return null;
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Study));
            Assert.That(app.StudyIndex, Is.Zero);
            Assert.That(spawner.ActiveObjects.Count, Is.EqualTo(1));
            Assert.That(spawner.ActiveObjects[0].name, Is.EqualTo(app.Library.Entries[0].Name));
            Assert.That(Text("JapaneseWord").text, Is.EqualTo(app.Library.Entries[0].Japanese));
            AssertStudyPresentationVisible();

            Click("PreviousItem");
            yield return null;
            Assert.That(app.StudyIndex, Is.EqualTo(app.Library.Entries.Count - 1));
            Assert.That(spawner.ActiveObjects[0].name, Is.EqualTo(app.Library.Entries.Last().Name));
            AssertStudyPresentationVisible();
            Click("NextItem");
            yield return null;
            Assert.That(app.StudyIndex, Is.Zero);
            AssertStudyPresentationVisible();

            // The same collider callback used by the hammer must not answer in study mode.
            yield return new WaitForSecondsRealtime(.4f);
            spawner.SelectBox(spawner.ActiveObjects[0].GetComponent<Collider>());
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Study));
            Assert.That(app.Session, Is.Null);
            Click("Back");
            yield return null;
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.SetDetails));
            Assert.That(Text("Title").text, Is.EqualTo("All items"));
            Assert.That(spawner.ActiveObjects, Is.Empty);
        }

        [UnityTest]
        public IEnumerator StudySettingsAndRevealKeepControlsAndBackdropStable()
        {
            Click("Study");
            Click("Set_premade:all");
            var previewWord = Button("ShowJapaneseImmediately");
            var previewAudio = Button("JapaneseAudio");
            Assert.That(previewWord.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Word Immediately: Off"));
            Assert.That(previewAudio.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Audio Immediately: Off"));
            Click("ShowJapaneseImmediately");
            Click("JapaneseAudio");
            Click("ShowJapaneseImmediately");
            Click("JapaneseAudio");
            Assert.That(Button("ShowJapaneseImmediately"), Is.SameAs(previewWord));
            Assert.That(Button("JapaneseAudio"), Is.SameAs(previewAudio));

            Click("StartSet");
            var controls = app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>()
                .ToDictionary(button => button.name);
            var backdrop = app.View.Canvas.transform.Find("MenuBackground");
            Assert.That(backdrop, Is.Not.Null);
            var backgroundImage = backdrop.GetComponent<UnityEngine.UI.Image>();
            Assert.That(backdrop.GetComponent<Canvas>(), Is.Null);
            Assert.That(backdrop.GetSiblingIndex(), Is.LessThan(app.View.Page.GetSiblingIndex()));
            Assert.That(backgroundImage.color.a, Is.EqualTo(1f));
            var japanese = app.View.Page.Find("JapaneseWord").gameObject;
            Assert.That(japanese.activeSelf, Is.False);
            Assert.That(Button("RevealJapaneseWord").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Show Word"));
            Click("RevealJapaneseWord");
            Assert.That(japanese.activeSelf, Is.True);
            Assert.That(Button("RevealJapaneseWord").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Hide Word"));
            Click("RevealJapaneseWord");
            Assert.That(japanese.activeSelf, Is.False);
            Click("ShowJapaneseImmediately");
            Assert.That(japanese.activeSelf, Is.True);
            Click("JapaneseAudio");
            Click("JapaneseVoice");
            var audioSource = Pronunciation;
            var normalClip = audioSource.clip;
            Assert.That(Button("VoiceSpeed").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("Voice Speed: 100%"));
            Assert.That(audioSource.pitch, Is.EqualTo(1f));
            Click("VoiceSpeed");
            Assert.That(Button("VoiceSpeed").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("Voice Speed: 75%"));
            Assert.That(audioSource.pitch, Is.EqualTo(1f));
            Assert.That(audioSource.clip, Is.Not.SameAs(normalClip));
            Assert.That(audioSource.clip.length, Is.GreaterThan(normalClip.length));
            var slowerClip = audioSource.clip;
            Click("VoiceSpeed");
            Assert.That(audioSource.pitch, Is.EqualTo(1f));
            Assert.That(audioSource.clip.length, Is.GreaterThan(slowerClip.length));
            Click("NextItem");
            yield return null;
            Assert.That(Button("VoiceSpeed").GetComponentInChildren<TMP_Text>().text,
                Is.EqualTo("Voice Speed: 50%"));
            Assert.That(audioSource.pitch, Is.EqualTo(1f));

            foreach (var control in controls)
                Assert.That(Button(control.Key), Is.SameAs(control.Value), "Study must retain " + control.Key);
            Assert.That(app.View.Canvas.transform.Find("MenuBackground"), Is.SameAs(backdrop));
            Assert.That(backgroundImage.enabled, Is.True);
            Click("Back");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.SetDetails));
            Click("Back");
            Click("Back");
            Click("Study");
            Click("Set_premade:all");
            Assert.That(Button("ShowJapaneseImmediately").GetComponentInChildren<TMP_Text>().text, Does.EndWith(": Off"));
            Assert.That(Button("JapaneseAudio").GetComponentInChildren<TMP_Text>().text, Does.EndWith(": Off"));
        }

        private void AssertStudyPresentationVisible()
        {
            Canvas.ForceUpdateCanvases();
            TMP_Text japanese = Text("JapaneseWord");
            japanese.ForceMeshUpdate();
            Assert.That(japanese.textInfo.characterInfo.Take(japanese.textInfo.characterCount)
                    .Any(character => character.isVisible && character.character != '\u2026'), Is.True,
                "The Japanese word must render readable glyphs, not disappear because its font line height exceeds the label.");

            Camera camera = cameraObject.GetComponent<Camera>();
            Renderer model = spawner.ActiveObjects[0].GetComponentsInChildren<Renderer>()
                .Where(renderer => renderer.enabled && renderer.gameObject.activeInHierarchy &&
                    renderer.name != "BoxVisual" && renderer.bounds.size.sqrMagnitude > 0)
                .OrderByDescending(renderer => renderer.bounds.size.sqrMagnitude).FirstOrDefault();
            Assert.That(model, Is.Not.Null, "A study box must contain a visible object model.");
            Assert.That(GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(camera), model.bounds),
                Is.True, "The object model must lie in the player's camera frustum.");
            Vector3 viewport = camera.WorldToViewportPoint(model.bounds.center);
            Assert.That(viewport.z, Is.GreaterThan(camera.nearClipPlane));
            Assert.That(viewport.x, Is.InRange(0f, 1f));
            Assert.That(viewport.y, Is.InRange(0f, 1f), "The object must not spawn above the player's field of view.");
        }
    }
}
