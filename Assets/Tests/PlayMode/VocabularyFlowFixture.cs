using System.Collections;
using System.IO;
using System.Linq;
using System;
using NUnit.Framework;
using TMPro;
using UnityEngine.TestTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace XRDiscovery.Vocabulary.Tests
{
    public abstract class VocabularyFlowFixture
    {
        protected GameObject host;
        protected GameObject cameraObject;
        protected VocabularyObjectPresenter spawner;
        protected VocabularyApp app;
        private string testDirectory;
        protected string savePath;
        protected AudioSource Pronunciation => app.GetComponents<AudioSource>().Single();

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            Assert.That(Object.FindObjectsByType<VocabularyApp>(FindObjectsSortMode.None), Is.Empty,
                "Run these tests in the Test Runner's isolated scene, not alongside a live game.");
            testDirectory = Path.Combine(Path.GetTempPath(), "XRDiscovery-FlowTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(testDirectory);
            savePath = Path.Combine(testDirectory, "custom-sets.json");

            cameraObject = new GameObject("Vocabulary test camera", typeof(Camera));
            cameraObject.transform.position = new Vector3(0, 1.6f, 0);
            host = new GameObject("Vocabulary test app");
            spawner = host.AddComponent<VocabularyObjectPresenter>();
            spawner.Initialize(cameraObject.transform);
            app = host.AddComponent<VocabularyApp>();
            app.enabled = false; // Physical desktop input must not interfere with deterministic UI callbacks.
            app.Initialize(spawner, savePath);
            int firstFrame = Time.frameCount;
            yield return null;
            yield return null;
            Assert.That(Time.frameCount, Is.GreaterThan(firstFrame), "Play mode must actually advance frames.");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.MainMenu));
            Assert.That(app.Library.Entries.Count, Is.GreaterThanOrEqualTo(4));
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (host != null) Object.Destroy(host);
            if (cameraObject != null) Object.Destroy(cameraObject);
            yield return null;
            yield return null;
            if (!string.IsNullOrEmpty(testDirectory) && Directory.Exists(testDirectory))
                Directory.Delete(testDirectory, true);
        }

        protected static void AssertFullyRendered(TMP_Text label)
        {
            label.ForceMeshUpdate();
            string visible = new string(label.textInfo.characterInfo.Take(label.textInfo.characterCount)
                .Where(character => character.isVisible).Select(character => character.character).ToArray());
            string expected = new string(label.text.Where(character => !char.IsWhiteSpace(character)).ToArray());
            Assert.That(visible, Is.EqualTo(expected), label.transform.parent.name + "/" + label.name + " must render every letter.");
            Assert.That(label.isTextOverflowing, Is.False, label.name + " must fit its rectangle.");
        }

        protected UnityEngine.UI.Button Button(string name)
        {
            var matches = app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>()
                .Where(button => button.name == name && button.gameObject.activeInHierarchy).ToArray();
            Assert.That(matches.Length, Is.EqualTo(1), "Expected one active button named " + name + " on " + app.Screen);
            return matches[0];
        }

        protected void Click(string name)
        {
            UnityEngine.UI.Button button = Button(name);
            Assert.That(button.interactable, Is.True, "Button is disabled: " + name);
            button.onClick.Invoke();
        }

        protected TMP_InputField Input(string name) => app.View.Page.GetComponentsInChildren<TMP_InputField>()
            .Single(field => field.name == name && field.gameObject.activeInHierarchy);

        protected TMP_Text Text(string name) => app.View.Page.GetComponentsInChildren<TMP_Text>()
            .Single(text => text.name == name && text.gameObject.activeInHierarchy);
    }
}
