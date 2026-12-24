using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace ProjectZx.Core
{
    public static class EventSystemSetup
    {
        public static void EnsureExists()
        {
            var existing = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
            InputSystemUIInputModule module;
            if (existing == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                module = es.AddComponent<InputSystemUIInputModule>();
            }
            else
            {
                module = existing.GetComponent<InputSystemUIInputModule>();
                if (module == null)
                    module = UnityEngine.Object.FindAnyObjectByType<InputSystemUIInputModule>();
            }

            StripGamepadUiBindings(module);
        }

        /// <summary>
        /// AssignDefaultActions binds Navigate and Submit to the pad. Strip those even when the
        /// Controller toggle is off, without dropping keyboard, mouse, or touch.
        /// </summary>
        static void StripGamepadUiBindings(InputSystemUIInputModule module)
        {
            if (module == null) return;
            if (module.move == null || module.submit == null)
                module.AssignDefaultActions();

            StripAction(module.move);
            StripAction(module.submit);
            StripAction(module.cancel);
            EnsureNumpadEnter(module.submit);
        }

        static void StripAction(InputAction action)
        {
            if (action == null) return;
            var bindings = action.bindings;
            for (var i = 0; i < bindings.Count; i++)
            {
                var binding = bindings[i];
                if (ContainsPad(binding.path) || ContainsPad(binding.effectivePath))
                {
                    action.ApplyBindingOverride(i, "");
                    continue;
                }

                if (binding.path == "*/{Submit}")
                    action.ApplyBindingOverride(i, "<Keyboard>/enter");
                else if (binding.path == "*/{Cancel}")
                    action.ApplyBindingOverride(i, "<Keyboard>/escape");
            }
        }

        static void EnsureNumpadEnter(InputAction submit)
        {
            if (submit == null) return;
            var bindings = submit.bindings;
            for (var i = 0; i < bindings.Count; i++)
            {
                var binding = bindings[i];
                if (binding.path == "<Keyboard>/numpadEnter"
                    || binding.overridePath == "<Keyboard>/numpadEnter"
                    || binding.effectivePath == "<Keyboard>/numpadEnter")
                    return;
            }

            submit.AddBinding("<Keyboard>/numpadEnter");
        }

        static bool ContainsPad(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return path.IndexOf("<Gamepad>", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("<Joystick>", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
