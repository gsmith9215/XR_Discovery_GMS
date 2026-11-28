using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine;

namespace XRDiscovery.Vocabulary.Tests
{
    public abstract class VocabularyGameFixture : VocabularyFlowFixture
    {
        protected Rigidbody CreateFeedbackTestHammer()
        {
            var hammer = new GameObject("Feedback test hammer");
            hammer.transform.SetParent(host.transform);
            hammer.transform.position = Vector3.up * 10f;
            var trigger = hammer.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = .025f;
            var body = hammer.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            var logger = hammer.AddComponent<HammerHitLogger>();
            typeof(HammerHitLogger).GetField("spawner",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(logger, spawner);
            return body;
        }

        protected IEnumerator Answer(bool correct, Rigidbody hammer = null, string choiceId = null)
        {
            TestQuestion question = app.Session.CurrentQuestion;
            Assert.That(spawner.ActiveObjects.Count, Is.EqualTo(question.ChoiceIds.Count));
            Assert.That(question.ChoiceIds.Count, Is.EqualTo(3));
            int choice = question.ChoiceIds.ToList().FindIndex(id => choiceId != null ? id == choiceId :
                correct ? id == question.TargetId : id != question.TargetId);
            Assert.That(choice, Is.GreaterThanOrEqualTo(0));
            string context = app.Library.Get(question.ChoiceIds[choice]).Name + (correct ? " (correct)" : " (incorrect)");
            Collider collider = spawner.ActiveObjects[choice].GetComponent<Collider>();
            Assert.That(collider, Is.Not.Null);
            var shell = spawner.ActiveObjects[choice].transform.Find("BoxVisual").GetComponent<Renderer>();
            var intactMaterial = shell.sharedMaterial;
            Color original = intactMaterial.GetColor("_BaseColor");
            int before = app.Session.AnsweredCount;
            int correctBefore = app.Session.CorrectCount;
            if (hammer != null) hammer.position = Vector3.up * 10f;
            yield return new WaitForSecondsRealtime(.4f);
            if (hammer == null) spawner.SelectBox(collider);
            else
            {
                // Let PhysX deliver OnTriggerEnter to the production HammerHitLogger.
                hammer.position = collider.bounds.center;
                float hitDeadline = Time.realtimeSinceStartup + .5f;
                yield return new WaitUntil(() => app.Session.AnsweredCount > before || Time.realtimeSinceStartup >= hitDeadline);
            }
            Assert.That(app.Session.AnsweredCount, Is.EqualTo(before + 1), context + ": Hammer contact must submit the answer.");
            // A second contact must not score again or restart the animation.
            spawner.SelectBox(collider);
            Assert.That(app.Session.AnsweredCount, Is.EqualTo(before + 1), context);
            Assert.That(app.Session.CorrectCount, Is.EqualTo(correctBefore + (correct ? 1 : 0)), context);
            var feedback = new MaterialPropertyBlock();
            shell.GetPropertyBlock(feedback);
            Color tint = feedback.GetColor("_BaseColor");
            Assert.That(tint.a, Is.EqualTo(original.a).Within(.0001f));
            Assert.That(correct ? tint.g > tint.r : tint.r > tint.g, Is.True);
            Assert.That(shell.sharedMaterial.GetColor("_BaseColor"), Is.EqualTo(original));
            foreach (var other in spawner.ActiveObjects.Where((box, index) => index != choice))
                Assert.That(other.transform.Find("BoxVisual").GetComponent<Renderer>().HasPropertyBlock(), Is.False);
            float deadline = Time.realtimeSinceStartup + 2f;
            yield return new WaitUntil(() => shell == null || shell.sharedMaterial != intactMaterial || Time.realtimeSinceStartup >= deadline);
            Assert.That(shell != null && shell.enabled, Is.True, context + ": The selected shell should switch to visible shards during feedback.");
            Assert.That(shell.sharedMaterial.shader.name, Is.EqualTo("XR Discovery/Vocabulary Glass Shards"));
            shell.GetPropertyBlock(feedback);
            Assert.That(feedback.GetFloat("_Burst"), Is.EqualTo(correct ? 1f : 0f));
            Assert.That(feedback.GetColor("_BaseColor"), Is.EqualTo(tint));
            Assert.That(shell.GetComponent<MeshFilter>().sharedMesh.vertexCount, Is.GreaterThan(24));
            Assert.That(spawner.ActiveObjects[choice].GetComponentsInChildren<Renderer>().Any(r => r != shell && r.enabled), Is.True);
            deadline = Time.realtimeSinceStartup + 2f;
            yield return new WaitUntil(() => shell == null || Time.realtimeSinceStartup >= deadline);
            Assert.That(shell == null, Is.True, context + ": Feedback must finish and release the old question.");
            yield return null;
        }
    }
}
