using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;
using NUnit.Framework;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyCustomSetTests : VocabularyFlowFixture
    {
        [UnityTest]
        public IEnumerator CustomWordSelectionReusesRowsAndPreservesSearchAndScroll()
        {
            Click("CustomSets");
            Click("CreateCustomSet");
            Click("AddWords");
            var rows = app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>()
                .Where(button => button.name.StartsWith("Item_", StringComparison.Ordinal))
                .ToDictionary(button => button.name);
            var add = Button("AddFiltered");
            var remove = Button("RemoveFiltered");
            var search = Input("ItemSearch");
            var scroll = app.View.Page.GetComponentsInChildren<UnityEngine.UI.ScrollRect>().Single();
            Canvas.ForceUpdateCanvases();
            scroll.content.anchoredPosition = new Vector2(0, 160);
            string firstId = app.Library.Entries[0].Id;
            Click("Item_" + firstId);
            Assert.That(Text("SelectedCount").text, Is.EqualTo("1 selected"));
            Assert.That(Button("Item_" + firstId).GetComponentInChildren<TMP_Text>().text, Does.StartWith("✓"));
            Assert.That(scroll.content.anchoredPosition.y, Is.EqualTo(160).Within(.01f));
            Click("AddFiltered");
            Assert.That(Text("SelectedCount").text, Is.EqualTo(app.Library.Entries.Count + " selected"));
            Click("RemoveFiltered");
            Assert.That(Text("SelectedCount").text, Is.EqualTo("0 selected"));
            Assert.That(scroll.content.anchoredPosition.y, Is.EqualTo(160).Within(.01f));
            foreach (var row in rows)
                Assert.That(Button(row.Key), Is.SameAs(row.Value), "Membership edits must retain " + row.Key);
            Assert.That(Button("AddFiltered"), Is.SameAs(add));
            Assert.That(Button("RemoveFiltered"), Is.SameAs(remove));

            EventSystem.current.SetSelectedGameObject(search.gameObject);
            search.text = app.Library.Entries[0].Name;
            Assert.That(Input("ItemSearch"), Is.SameAs(search));
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.SameAs(search.gameObject));
            Assert.That(app.View.Keyboard.Target, Is.SameAs(search));
            search.text = "no-vocabulary-matches-this-filter";
            search.text = "";
            Assert.That(scroll.content.anchoredPosition.y, Is.EqualTo(0).Within(.01f));
            Assert.That(EventSystem.current.currentSelectedGameObject, Is.SameAs(search.gameObject));
            app.View.Keyboard.Hide();
            foreach (var row in rows)
                Assert.That(Button(row.Key), Is.SameAs(row.Value), "Search must reuse " + row.Key);
            Assert.That(Button("AddFiltered"), Is.SameAs(add));
            Assert.That(Button("RemoveFiltered"), Is.SameAs(remove));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CustomSetCreateDuplicateRenameMembershipAndDeletePersistThroughUi()
        {
            var premade = app.PremadeSets.Sets.First().Set;
            string category = premade.Name;
            string[] template = premade.ItemIds.ToArray();
            Assert.That(template.Length, Is.GreaterThan(0));

            Click("CustomSets");
            Assert.That(app.View.Page.Find("NewFromTemplate"), Is.Null);
            Click("CreateCustomSet");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Editor));
            Assert.That(app.View.Page.Find("SelectedCount").GetComponent<TMP_Text>().text, Is.EqualTo("0 words in this set"));
            Click("AddWords");
            foreach (string itemId in template) Click("Item_" + itemId);
            Click("Back");
            Input("SetName").text = category; // Same name as its premade template is explicitly allowed.
            Click("SaveSet");
            yield return null;
            VocabularySet original = app.CustomSets.Sets.Single();
            Assert.That(original.Name, Is.EqualTo(category));
            Assert.That(original.ItemIds, Is.EquivalentTo(template));
            Assert.That(app.PremadeSets.Sets.Single(s => s.Set.Id == premade.Id).Set.ItemIds, Is.EquivalentTo(template));

            Click("Set_" + original.Id);
            Click("DuplicateSet");
            Input("SetName").text = "私の練習セット";
            string removedId = template[0];
            Click("AddWords");
            Input("ItemSearch").text = app.Library.Get(removedId).Name;
            yield return null;
            Click("Item_" + removedId);
            Click("Back");
            Click("SaveSet");
            yield return null;
            VocabularySet duplicate = app.CustomSets.Sets.Single(set => set.Id != original.Id);
            Assert.That(duplicate.Name, Is.EqualTo("私の練習セット"));
            Assert.That(duplicate.ItemIds, Is.EquivalentTo(template.Where(id => id != removedId)));
            Assert.That(app.CustomSets.Sets.Single(set => set.Id == original.Id).ItemIds, Is.EquivalentTo(template));

            Click("Set_" + duplicate.Id);
            Click("EditSet");
            Input("SetName").text = category;
            string addedId = app.Library.AllItemIds.First(id => !template.Contains(id));
            Click("AddWords");
            Input("ItemSearch").text = app.Library.Get(addedId).Name;
            yield return null;
            Click("Item_" + addedId);
            Click("Back");
            Click("SaveSet");
            yield return null;
            IReadOnlyList<VocabularySet> reloaded = new CustomSetRepository(savePath).Load();
            Assert.That(reloaded.Count, Is.EqualTo(2));
            Assert.That(reloaded.All(set => set.Name == category), Is.True);
            Assert.That(reloaded.Single(set => set.Id == duplicate.Id).ItemIds,
                Is.EquivalentTo(template.Where(id => id != removedId).Concat(new[] { addedId })));

            // Custom sets are selectable separately for Study and Test.
            app.ShowMainMenu();
            Click("Study");
            Click("CustomTab");
            Click("Set_" + duplicate.Id);
            Click("StartSet");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Study));
            Assert.That(spawner.ActiveObjects.Count, Is.EqualTo(1));
            Click("Back");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.SetDetails));
            Click("Back");
            Click("Back");
            Click("Test");
            Click("CustomTab");
            Click("Set_" + duplicate.Id);
            Click("StartSet");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Test));
            Assert.That(app.Session.OriginalItemIds, Is.EquivalentTo(reloaded.Single(set => set.Id == duplicate.Id).ItemIds));

            app.ShowMainMenu();
            Click("CustomSets");
            Click("Set_" + duplicate.Id);
            Click("DeleteSet");
            Click("Confirm");
            yield return null;
            IReadOnlyList<VocabularySet> afterDelete = new CustomSetRepository(savePath).Load();
            Assert.That(afterDelete.Count, Is.EqualTo(1));
            Assert.That(afterDelete[0].Id, Is.EqualTo(original.Id));
            Assert.That(afterDelete[0].ItemIds, Is.EquivalentTo(template));
        }

        [UnityTest]
        public IEnumerator EmptyAndInvalidDraftsAreHandledWithoutDiscardingSavedItems()
        {
            Click("CustomSets");
            Click("CreateCustomSet");
            Input("SetName").text = "  ";
            Click("SaveSet");
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.Editor));
            Assert.That(Text("EditStatus").text, Does.StartWith("Could not save:"));
            Assert.That(app.CustomSets.Sets, Is.Empty);

            Input("SetName").text = "For later";
            Click("SaveSet");
            VocabularySet empty = app.CustomSets.Sets.Single();
            Assert.That(empty.ItemIds, Is.Empty);
            app.ShowMainMenu();
            Click("Test");
            Click("CustomTab");
            Click("Set_" + empty.Id);
            Assert.That(Button("StartSet").interactable, Is.False);

            app.ShowMainMenu();
            Click("CustomSets");
            Click("Set_" + empty.Id);
            Click("EditSet");
            Input("SetName").text = "Unsaved changes";
            Click("Back");
            Click("Confirm");
            Assert.That(new CustomSetRepository(savePath).Load().Single().Name, Is.EqualTo("For later"));
            yield return null;
        }
    }
}
