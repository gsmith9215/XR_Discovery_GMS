using System.Collections.Generic;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyCatalogTests : VocabularyGameFixture
    {
        [UnityTest]
        [Category("FullCatalog")]
        public IEnumerator EveryStudyObjectClearsTheWordArea()
        {
            app.StartStudy("Layout check", app.Library.Entries.Select(entry => entry.Id), true);
            Camera camera = cameraObject.GetComponent<Camera>();
            float minimumClearance = float.PositiveInfinity;
            string closestObject = "";
            for (int i = 0; i < app.Library.Entries.Count; i++)
            {
                yield return null;
                Canvas.ForceUpdateCanvases();
                var corners = new Vector3[4];
                Text("EnglishWord").rectTransform.GetWorldCorners(corners);
                float textTop = corners.Max(point => camera.WorldToViewportPoint(point).y);
                foreach (var renderer in spawner.ActiveObjects[0].GetComponentsInChildren<Renderer>())
                {
                    if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                    Bounds bounds = renderer.bounds;
                    for (int corner = 0; corner < 8; corner++)
                    {
                        Vector3 point = bounds.center + Vector3.Scale(bounds.extents, new Vector3(
                            (corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                        float clearance = camera.WorldToViewportPoint(point).y - textTop;
                        if (clearance < minimumClearance)
                        {
                            minimumClearance = clearance;
                            closestObject = spawner.ActiveObjects[0].name + "/" + renderer.name;
                        }
                    }
                }
                foreach (string label in new[] { "EnglishWord", "JapaneseWord", "Reading" })
                    AssertFullyRendered(Text(label));
                Vector3 englishPosition = Text("EnglishWord").transform.position;
                Click("RevealJapaneseWord");
                Click("RevealJapaneseWord");
                Assert.That(Text("EnglishWord").transform.position, Is.EqualTo(englishPosition));
                app.CycleStudy(1);
            }
            Assert.That(minimumClearance, Is.GreaterThan(.005f), closestObject + " is too close to the word area.");
        }

        [UnityTest]
        [Category("HitFeedback")]
        [Timeout(300000)] // 142 real-time question/feedback cycles exceed Unity's default three minutes.
        [Category("FullCatalog")]
        public IEnumerator EveryCatalogCorrectPhysicalHammerHitShatters()
        {
            var hammer = CreateFeedbackTestHammer();
            app.StartTest("All vocabulary", app.Library.AllItemIds);
            while (!app.Session.IsRoundComplete)
                yield return Answer(true, hammer);
            Assert.That(app.Session.CorrectCount, Is.EqualTo(app.Library.Entries.Count));
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Results));
        }

        [UnityTest]
        [Category("HitFeedback")]
        [Timeout(300000)]
        [Category("FullCatalog")]
        public IEnumerator EveryCatalogIncorrectPhysicalHammerHitShatters()
        {
            var hammer = CreateFeedbackTestHammer();
            var remaining = app.Library.Entries.ToList();
            var hitIds = new HashSet<string>();
            while (remaining.Count > 0)
            {
                var first = remaining[0];
                var second = remaining.FirstOrDefault(entry => entry.Prompt != first.Prompt && entry.Name != first.Name) ??
                    app.Library.Entries.First(entry => entry.Prompt != first.Prompt && entry.Name != first.Name);
                // Selected-set distractors guarantee both objects appear, regardless of question order.
                app.StartTest("Incorrect feedback", new[] { first.Id, second.Id });
                while (!app.Session.IsRoundComplete)
                {
                    string choice = app.Session.CurrentQuestion.TargetId == first.Id ? second.Id : first.Id;
                    yield return Answer(false, hammer, choice);
                    hitIds.Add(choice);
                }
                Assert.That(app.Session.CorrectCount, Is.Zero);
                Assert.That(app.Session.AnsweredCount, Is.EqualTo(2));
                remaining.Remove(first);
                remaining.Remove(second);
            }
            Assert.That(hitIds, Is.EquivalentTo(app.Library.AllItemIds));
        }

        [UnityTest]
        [Category("HitFeedback")]
        [Category("FullCatalog")]
        public IEnumerator EveryCatalogBoxPlaysBothGlassAnimations()
        {
            // Exercise the actual resource prefabs, including boxes with independently authored shells.
            const int batchSize = 12;
            var entries = app.Library.Entries;
            var failures = new List<string>();
            var properties = new MaterialPropertyBlock();
            foreach (bool correct in new[] { false, true })
            {
                for (int start = 0; start < entries.Count; start += batchSize)
                {
                    var batch = entries.Skip(start).Take(batchSize).ToArray();
                    spawner.ShowItems(batch, true);
                    var shells = spawner.ActiveObjects.Select(box =>
                        box.transform.Find("BoxVisual").GetComponent<MeshRenderer>()).ToArray();
                    var originalMeshes = shells.Select(shell => shell.GetComponent<MeshFilter>().sharedMesh).ToArray();
                    foreach (var entry in batch)
                        spawner.ShowAnswerFeedback(entry.Id, correct);

                    var observedFlight = new bool[batch.Length];
                    float deadline = Time.realtimeSinceStartup + 2f;
                    do
                    {
                        yield return null;
                        for (int i = 0; i < shells.Length; i++)
                        {
                            var shell = shells[i];
                            if (observedFlight[i] || !shell.enabled) continue;
                            shell.GetPropertyBlock(properties);
                            var color = properties.GetColor("_BaseColor");
                            float flight = properties.GetFloat("_Flight");
                            observedFlight[i] = shell.sharedMaterial.shader.name == "XR Discovery/Vocabulary Glass Shards" &&
                                shell.GetComponent<MeshFilter>().sharedMesh != originalMeshes[i] &&
                                flight > 0f && flight < 1f && properties.GetFloat("_Burst") == (correct ? 1f : 0f) &&
                                (correct ? color.g > color.r : color.r > color.g);
                        }
                    } while (Time.realtimeSinceStartup < deadline && shells.Any(shell => shell.enabled));
                    for (int i = 0; i < shells.Length; i++)
                        if (!observedFlight[i] || shells[i].enabled)
                            failures.Add(batch[i].Name + (correct ? " (green burst)" : " (red break)"));
                }
            }
            Assert.That(failures, Is.Empty, string.Join(", ", failures));
        }
    }
}
