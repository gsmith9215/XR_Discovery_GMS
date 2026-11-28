using System.Collections.Generic;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine.TestTools;
using UnityEngine;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyGameTests : VocabularyGameFixture
    {
        [UnityTest]
        public IEnumerator GamePreviewSelectsAudioWordsOrBothAndUsesTheSelectedVoiceSpeed()
        {
            Click("Test");
            Click("Set_premade:all");
            var previewMode = Button("GamePromptMode");
            Assert.That(previewMode.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Prompt: Words"));
            Click("GamePromptMode");
            Assert.That(previewMode.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Prompt: Audio"));
            Click("GamePromptMode");
            Assert.That(previewMode.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Prompt: Both"));
            Click("GamePromptMode");
            Click("GamePromptMode");
            Assert.That(Button("GamePromptMode"), Is.SameAs(previewMode));
            Click("JapaneseVoice");
            Click("GameVoiceSpeed");
            Click("StartSet");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Test));
            var audio = Pronunciation;
            Assert.That(audio.clip, Is.Not.Null);
            Assert.That(audio.pitch, Is.EqualTo(1f));
            Assert.That(Text("TargetWord").text, Does.Not.StartWith("Find: "));
            Click("GamePromptMode");
            Assert.That(Text("TargetWord").text, Does.StartWith("Find: "));
            Click("GamePromptMode");
            Assert.That(Button("GamePromptMode").GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Prompt: Words"));
            float slowerDuration = audio.clip.length;
            Click("GameVoiceSpeed");
            Assert.That(audio.clip.length, Is.GreaterThan(slowerDuration));
            Click("PlayJapaneseAudio");
            Assert.That(audio.isPlaying, Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator HammerTestScoresFourTargetsThenMissedOnlyRoundAndFullRetest()
        {
            string[] targets = FourDistinctTargets();
            app.StartTest("Four-item integration test", targets);
            string missedTarget = app.Session.CurrentQuestion.TargetId;
            var asked = new List<string>();
            while (app.Screen == VocabularyScreen.Test)
            {
                TestQuestion question = app.Session.CurrentQuestion;
                asked.Add(question.TargetId);
                yield return Answer(question.TargetId != missedTarget);
            }
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Results));
            Assert.That(asked, Is.EquivalentTo(targets));
            Assert.That(app.Session.AnsweredCount, Is.EqualTo(4));
            Assert.That(app.Session.CorrectCount, Is.EqualTo(3));
            Assert.That(app.Session.MissedItemIds, Is.EqualTo(new[] { missedTarget }));
            Assert.That(spawner.ActiveObjects, Is.Empty);
            Assert.That(Text("Title").text, Is.EqualTo("Score: 3/4"));
            Assert.That(Text("MissedWord_" + missedTarget).text,
                Does.Contain(app.Library.Get(missedTarget).Japanese));
            Assert.That(app.View.Page.Find("MissedWordsViewport").GetComponent<UnityEngine.UI.ScrollRect>().vertical, Is.True);
            Click("MissedAudio_" + missedTarget);
            var resultAudio = Pronunciation;
            Assert.That(resultAudio.clip, Is.SameAs(Resources.Load<AudioClip>(
                "VocabularyAudio/Female/75/" + missedTarget)));
            Assert.That(resultAudio.isPlaying, Is.True);

            Click("NextMissedRound");
            Assert.That(resultAudio.isPlaying, Is.False);
            Assert.That(app.Session.RoundNumber, Is.EqualTo(2));
            Assert.That(app.Session.RoundItemIds, Is.EqualTo(new[] { missedTarget }));
            Assert.That(spawner.ActiveObjects.Count, Is.EqualTo(3));
            yield return Answer(true);
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Results));
            Assert.That(app.Session.CorrectCount, Is.EqualTo(1));
            Assert.That(app.Session.MissedItemIds, Is.Empty);
            Assert.That(Button("NextMissedRound").interactable, Is.False);

            Click("Retest");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Test));
            Assert.That(app.Session.RoundNumber, Is.EqualTo(1));
            Assert.That(app.Session.RoundItemIds, Is.EquivalentTo(targets));
            Assert.That(app.Session.AnsweredCount, Is.Zero);
            Assert.That(app.Session.CorrectCount, Is.Zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LeavingTestSuspendsHitsAndFeedbackCannotRestartAfterReturningToPreview()
        {
            Click("Test");
            Click("Set_premade:all");
            Click("StartSet");
            yield return new WaitForSecondsRealtime(.4f);
            Collider oldBox = spawner.ActiveObjects[0].GetComponent<Collider>();
            Click("Back");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Confirmation));
            Assert.That(spawner.ActiveObjects.All(box => !box.activeInHierarchy), Is.True);
            spawner.SelectBox(oldBox);
            Assert.That(app.Session.AnsweredCount, Is.Zero);
            Click("Cancel");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Test));
            Assert.That(app.Session.AnsweredCount, Is.Zero);

            yield return new WaitForSecondsRealtime(.4f);
            TestQuestion question = app.Session.CurrentQuestion;
            int choice = question.ChoiceIds.ToList().IndexOf(question.TargetId);
            Collider answer = spawner.ActiveObjects[choice].GetComponent<Collider>();
            spawner.SelectBox(answer);
            spawner.SelectBox(answer);
            Assert.That(app.Session.AnsweredCount, Is.EqualTo(1), "Repeated trigger entries cannot score twice.");
            Click("Back"); // Leave while the 1.1-second answer feedback coroutine is running.
            Click("Confirm");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.SetDetails));
            Assert.That(Text("Title").text, Is.EqualTo("All items"));
            yield return new WaitForSecondsRealtime(1.3f);
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.SetDetails));
            Assert.That(app.Session, Is.Null);
            Assert.That(spawner.ActiveObjects, Is.Empty);
        }

        [UnityTest]
        [Category("HitFeedback")]
        public IEnumerator TruckCorrectHammerHitShatters()
        {
            var truck = app.Library.Entries.Single(entry => entry.ResourcePath == "VocabularyBoxes/Traffic/Truck");
            var other = app.Library.Entries.First(entry => entry.Prompt != truck.Prompt && entry.Name != truck.Name);
            var hammer = CreateFeedbackTestHammer();
            for (int repeat = 0; repeat < 3; repeat++)
            {
                app.StartTest("Truck", new[] { truck.Id, other.Id });
                while (!app.Session.IsRoundComplete)
                    yield return Answer(app.Session.CurrentQuestion.TargetId == truck.Id, hammer, truck.Id);
                Assert.That(app.Session.CorrectCount, Is.EqualTo(1));
                Assert.That(app.Session.AnsweredCount, Is.EqualTo(2));
            }
        }

        [UnityTest]
        public IEnumerator ABoxWithoutGlassStillScoresAndAdvances()
        {
            app.StartTest("Single word", new[] { app.Library.AllItemIds[0] });
            string target = app.Session.CurrentQuestion.TargetId;
            int choice = app.Session.CurrentQuestion.ChoiceIds.ToList().IndexOf(target);
            var box = spawner.ActiveObjects[choice];
            var glass = box.transform.Find("BoxVisual").GetComponent<VocabularyGlassBreak>();
            Assert.That(glass, Is.Not.Null);
            Object.Destroy(glass);
            yield return new WaitForSecondsRealtime(.4f);

            spawner.SelectBox(box.GetComponent<Collider>());
            Assert.That(app.Session.CorrectCount, Is.EqualTo(1));
            float deadline = Time.realtimeSinceStartup + 2f;
            yield return new WaitUntil(() => app.Screen == VocabularyScreen.Results || Time.realtimeSinceStartup >= deadline);
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Results));
        }

        private string[] FourDistinctTargets() => app.Library.Entries
            .GroupBy(entry => entry.Prompt).Select(group => group.First().Id).Take(4).ToArray();
    }
}
