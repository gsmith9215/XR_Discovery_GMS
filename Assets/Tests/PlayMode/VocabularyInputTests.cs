using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;
using NUnit.Framework;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace XRDiscovery.Vocabulary.Tests
{
    public sealed class VocabularyInputTests : VocabularyFlowFixture
    {
        [UnityTest]
        public IEnumerator WorldKeyboardPreservesSelectionAndDeletesWholeUnicodeTextElements()
        {
            Click("CustomSets");
            Click("CreateCustomSet");
            TMP_InputField field = Input("SetName");
            VocabularyKeyboard keyboard = app.View.Keyboard;
            var visibility = new List<bool>();
            keyboard.VisibilityChanged += visibility.Add;
            keyboard.Bind(field); // Binding an already-bound field must remain harmless.
            EventSystem.current.SetSelectedGameObject(field.gameObject);
            yield return null;
            Assert.That(keyboard.IsVisible, Is.True);
            Assert.That(keyboard.Target, Is.SameAs(field));
            keyboard.Show(field);

            field.text = "abcdef";
            field.selectionStringAnchorPosition = 2;
            field.selectionStringFocusPosition = 4;
            keyboard.Insert("XY");
            Assert.That(field.text, Is.EqualTo("abXYef"));
            field.selectionStringAnchorPosition = 4;
            field.selectionStringFocusPosition = 2;
            keyboard.Insert("Z");
            Assert.That(field.text, Is.EqualTo("abZef"), "Reverse selections must also replace only the selected substring.");

            field.text = "A\U0001F642か\u3099";
            field.stringPosition = field.text.Length;
            keyboard.Backspace();
            Assert.That(field.text, Is.EqualTo("A\U0001F642"), "The combining dakuten must leave with its base kana.");
            keyboard.Backspace();
            Assert.That(field.text, Is.EqualTo("A"), "A surrogate-pair emoji must be removed as one text element.");

            keyboard.GetComponentsInChildren<UnityEngine.UI.Button>().Single(button => button.name == "DoneKey").onClick.Invoke();
            Assert.That(keyboard.IsVisible, Is.False);
            Assert.That(keyboard.Target, Is.Null);
            Assert.That(visibility, Is.EqualTo(new[] { true, false }));
            Assert.That(Button("SaveSet").gameObject.activeInHierarchy, Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ChangingScreenClosesKeyboardAndClearsItsInputTarget()
        {
            Click("CustomSets");
            Click("CreateCustomSet");
            TMP_InputField field = Input("SetName");
            app.View.Keyboard.Show(field);
            Assert.That(app.View.Keyboard.IsVisible, Is.True);
            Assert.That(app.View.Page.GetComponentsInChildren<UnityEngine.UI.Button>()
                .Any(button => button.name == "SaveSet"), Is.False, "The keyboard hides the underlying item controls.");

            app.ShowMainMenu();
            yield return null;
            Assert.That(app.View.Keyboard.IsVisible, Is.False);
            Assert.That(app.View.Keyboard.Target, Is.Null);
            Assert.That(app.Screen, Is.EqualTo(VocabularyScreen.MainMenu));
            Assert.That(Button("Study").interactable, Is.True);
        }

        [UnityTest]
        public IEnumerator ControllerPointerFiltersOnlyRuntimeXrBindingsAndRestoresDesktopActions()
        {
            var pointer = host.GetComponent<VocabularyPointerInput>();
            var module = EventSystem.current.GetComponent<InputSystemUIInputModule>();
            Assert.That(pointer, Is.Not.Null);
            Assert.That(module, Is.Not.Null);
            pointer.enabled = false;
            InputActionAsset original = module.actionsAsset;
            string originalJson = original.ToJson();
            string originalOverrides = original.SaveBindingOverridesAsJson();
            string[] mousePaths = original.actionMaps.SelectMany(map => map.bindings)
                .Select(binding => binding.effectivePath).Where(path => path != null && path.Contains("<Mouse>"))
                .ToArray();
            Assert.That(mousePaths, Is.Not.Empty);
            Assert.That(original.actionMaps.SelectMany(map => map.bindings).Any(IsXrBinding), Is.True);

            pointer.enabled = true;
            pointer.Configure(app.View.Canvas, null, null, cameraObject.GetComponent<Camera>());
            InputActionAsset runtime = module.actionsAsset;
            Assert.That(runtime, Is.Not.SameAs(original));
            foreach (InputBinding binding in runtime.actionMaps.SelectMany(map => map.bindings))
                if (IsXrBinding(binding))
                    Assert.That(binding.effectivePath, Is.Null.Or.Empty, "The desktop module must not also consume controller triggers.");
            string[] runtimeMousePaths = runtime.actionMaps.SelectMany(map => map.bindings)
                .Select(binding => binding.effectivePath).Where(path => path != null && path.Contains("<Mouse>"))
                .ToArray();
            Assert.That(runtimeMousePaths, Is.EquivalentTo(mousePaths));
            Assert.That(original.ToJson(), Is.EqualTo(originalJson));
            Assert.That(original.SaveBindingOverridesAsJson(), Is.EqualTo(originalOverrides));

            pointer.enabled = false;
            Assert.That(module.actionsAsset, Is.SameAs(original));
            yield return null;
            Assert.That(runtime == null, Is.True, "The temporary action asset must be destroyed when the pointer is disabled.");

            pointer.enabled = true;
            pointer.Configure(app.View.Canvas, null, null, cameraObject.GetComponent<Camera>());
            Object.Destroy(pointer);
            yield return null;
            Assert.That(module.actionsAsset, Is.SameAs(original));
        }

        private static bool IsXrBinding(InputBinding binding)
        {
            string groups = ";" + binding.groups + ";";
            string path = binding.path ?? "";
            return groups.IndexOf(";XR;", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.IndexOf("XRController", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.IndexOf("TrackedDevice", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
