using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine.TestTools;
using UnityEngine;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyNavigationTests : VocabularyFlowFixture
    {
        [UnityTest]
        public IEnumerator ExplicitInitializationAndStartDoNotCreateDuplicateServices()
        {
            var originalView = app.View;
            var originalRepository = app.CustomSets;
            app.enabled = true;
            yield return null;
            app.enabled = false;
            Assert.That(app.View, Is.SameAs(originalView));
            Assert.That(app.CustomSets, Is.SameAs(originalRepository));
            Assert.That(app.CustomSets.FilePath, Is.EqualTo(savePath));
            Assert.That(host.GetComponents<VocabularyApp>().Length, Is.EqualTo(1));
            Assert.That(host.GetComponents<VocabularyView>().Length, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator MainMenuLabelsRenderFullyAndButtonTextAlignsAfterNavigation()
        {
            AssertMainMenuLayout();
            Click("Study");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Sets));
            Click("Back");
            yield return null;
            AssertMainMenuLayout();
            Click("Test");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Sets));
            Click("Back");
            yield return null;
            AssertMainMenuLayout();
        }

        [UnityTest]
        public IEnumerator RoundedButtonsKeepTheirLabelsVisibleAcrossScreens()
        {
            void CheckButtons()
            {
                Canvas.ForceUpdateCanvases();
                foreach (var button in app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>())
                {
                    var image = button.GetComponent<UnityEngine.UI.Image>();
                    Assert.That(image, Is.Not.Null, button.name);
                    Assert.That(image.sprite, Is.Not.Null, button.name);
                    Assert.That(image.type, Is.EqualTo(UnityEngine.UI.Image.Type.Sliced), button.name);
                    foreach (var label in button.GetComponentsInChildren<TMP_Text>())
                        if (!string.IsNullOrEmpty(label.text)) AssertFullyRendered(label);
                }
            }

            CheckButtons();
            Click("Study");
            CheckButtons();
            Click("Set_premade:all");
            CheckButtons();
            Click("StartSet");
            CheckButtons();
            Click("Back");
            Click("Back");
            Click("Back");
            Click("CustomSets");
            CheckButtons();
            Click("CreateCustomSet");
            CheckButtons();
            app.View.Keyboard.Show(Input("SetName"));
            Canvas.ForceUpdateCanvases();
            foreach (var key in app.View.Keyboard.GetComponentsInChildren<UnityEngine.UI.Button>())
            {
                var image = key.GetComponent<UnityEngine.UI.Image>();
                Assert.That(image.sprite, Is.Not.Null, key.name);
                Assert.That(image.type, Is.EqualTo(UnityEngine.UI.Image.Type.Sliced), key.name);
                foreach (var label in key.GetComponentsInChildren<TMP_Text>())
                    AssertFullyRendered(label);
            }
            yield return null;
        }

        private void AssertMainMenuLayout()
        {
            Canvas.ForceUpdateCanvases();
            var titles = new TMP_Text[2];
            var descriptions = new TMP_Text[2];
            string[] names = { "Study", "Test" };
            string[] expectedTitles = { "Study", "Games" };
            for (int i = 0; i < names.Length; i++)
            {
                var button = Button(names[i]);
                var rect = (RectTransform)button.transform;
                titles[i] = button.transform.Find("Title").GetComponent<TMP_Text>();
                descriptions[i] = button.transform.Find("Description").GetComponent<TMP_Text>();
                Assert.That(titles[i].text, Is.EqualTo(expectedTitles[i]));
                foreach (var label in new[] { titles[i], descriptions[i] })
                {
                    AssertFullyRendered(label);
                    foreach (var character in label.textInfo.characterInfo.Take(label.textInfo.characterCount)
                                 .Where(character => character.isVisible))
                    {
                        Vector3 bottom = rect.InverseTransformPoint(label.transform.TransformPoint(character.bottomLeft));
                        Vector3 top = rect.InverseTransformPoint(label.transform.TransformPoint(character.topRight));
                        Assert.That(bottom.x, Is.GreaterThanOrEqualTo(rect.rect.xMin), label.name);
                        Assert.That(bottom.y, Is.GreaterThanOrEqualTo(rect.rect.yMin), label.name);
                        Assert.That(top.x, Is.LessThanOrEqualTo(rect.rect.xMax), label.name);
                        Assert.That(top.y, Is.LessThanOrEqualTo(rect.rect.yMax), label.name);
                    }
                }
                Assert.That(titles[i].textInfo.lineCount, Is.EqualTo(1));
                var titleBottom = MenuTextY(titles[i], titles[i].textBounds.min.y);
                var descriptionTop = MenuTextY(descriptions[i], descriptions[i].textBounds.max.y);
                Assert.That(titleBottom - descriptionTop, Is.GreaterThan(20f), "Leave a visible gap below each title.");
            }
            Assert.That(MenuTextY(titles[0], titles[0].textInfo.lineInfo[0].baseline),
                Is.EqualTo(MenuTextY(titles[1], titles[1].textInfo.lineInfo[0].baseline)).Within(.1f));
            Assert.That(MenuTextY(descriptions[0], descriptions[0].textInfo.lineInfo[0].baseline),
                Is.EqualTo(MenuTextY(descriptions[1], descriptions[1].textInfo.lineInfo[0].baseline)).Within(.1f));
            Assert.That(Text("Heading").text, Is.EqualTo("Vocabulary Learning Center"));
            foreach (var label in app.View.Page.GetComponentsInChildren<TMP_Text>()
                         .Where(label => !string.IsNullOrEmpty(label.text)))
                AssertFullyRendered(label);
        }

        private float MenuTextY(TMP_Text text, float localY) => app.View.Page.InverseTransformPoint(
            text.transform.TransformPoint(new Vector3(0, localY, 0))).y;

        [UnityTest]
        public IEnumerator NavigationKeepsMenuPoseUntilRecenterIsClicked()
        {
            Transform menu = app.View.Canvas.transform;
            Vector3 position = menu.position;
            Quaternion rotation = menu.rotation;

            void Navigate(string button)
            {
                cameraObject.transform.position += new Vector3(.1f, .02f, .05f);
                cameraObject.transform.rotation *= Quaternion.Euler(0, 7, 0);
                Click(button);
                Assert.That(Vector3.Distance(menu.position, position), Is.LessThan(.0001f), button + " moved the menu.");
                Assert.That(Quaternion.Angle(menu.rotation, rotation), Is.LessThan(.001f), button + " rotated the menu.");
            }

            Navigate("Study");
            Navigate("Back");
            Navigate("Study");
            Navigate("Set_premade:all");
            Navigate("StartSet");
            Vector3 studyCenter = spawner.ActiveObjects[0].transform.parent.position;
            Assert.That(Vector3.Distance(studyCenter, position - menu.forward * .2f - Vector3.up * .07f),
                Is.LessThan(.001f), "Study objects should use the menu's placement pose.");
            Navigate("NextItem");
            Navigate("PreviousItem");
            Navigate("Back");
            Navigate("Back"); // Set preview to set list.
            Navigate("Back"); // Set list to main menu.
            Navigate("Test");
            Navigate("Set_premade:all");
            Navigate("StartSet");
            Vector3 testCenter = spawner.ActiveObjects[0].transform.parent.position;
            Assert.That(Vector3.Distance(testCenter, position - menu.forward * .7f - Vector3.up * .19f),
                Is.LessThan(.001f), "Test objects should stay centered below the scoreboard.");
            Navigate("Back");
            Navigate("Cancel");
            Navigate("Back");
            Navigate("Confirm");
            Navigate("Back"); // Set preview to set list.
            Navigate("Back"); // Set list to main menu.
            Navigate("CustomSets");
            Navigate("CreateCustomSet");
            Navigate("Back");
            Navigate("Confirm");
            Navigate("Back");

            int promptLanguage = PlayerPrefs.GetInt("Vocabulary.JapanesePrompts", 1);
            bool hadPromptLanguage = PlayerPrefs.HasKey("Vocabulary.JapanesePrompts");
            try
            {
                Navigate("PromptLanguage");
                Navigate("PromptLanguage");
            }
            finally
            {
                if (hadPromptLanguage) PlayerPrefs.SetInt("Vocabulary.JapanesePrompts", promptLanguage);
                else PlayerPrefs.DeleteKey("Vocabulary.JapanesePrompts");
                PlayerPrefs.Save();
            }

            Click("Recenter");
            Assert.That(Vector3.Distance(menu.position, position), Is.LessThan(.0001f), "The menu moved before the countdown ended.");
            yield return new WaitForSecondsRealtime(3.1f);
            Assert.That(Vector3.Distance(menu.position, position), Is.GreaterThan(.1f));
            Assert.That(Quaternion.Angle(menu.rotation, rotation), Is.GreaterThan(1f));
            Assert.That(Vector3.Angle(menu.forward, Vector3.ProjectOnPlane(cameraObject.transform.forward, Vector3.up)), Is.LessThan(.001f));
            position = menu.position;
            rotation = menu.rotation;
            Navigate("Study");
            Navigate("Back");
            yield return null;
            Assert.That(Vector3.Distance(menu.position, position), Is.LessThan(.0001f));
            Assert.That(Quaternion.Angle(menu.rotation, rotation), Is.LessThan(.001f));
        }
    }
}
