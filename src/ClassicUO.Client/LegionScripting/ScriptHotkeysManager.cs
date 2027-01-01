using System;
using System.IO;
using System.Linq;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers.Hotkeys;

namespace ClassicUO.LegionScripting
{
    /// <summary>
    /// Bridges Legion scripts onto the central <see cref="HotKeys"/> registry. Each bound script is a
    /// normal <see cref="HotKeyEntry"/> (id <c>lscript:&lt;relativePath&gt;</c>) so dispatch, conflict
    /// detection and binding persistence are all handled by the shared hotkey system (and the binding
    /// shows up in the Hotkeys window). Keyboard, mouse-button and controller-button bindings all
    /// fire the entry's OnPressed callback, dispatched centrally by <see cref="HotKeys"/>.
    ///
    /// Which scripts have a hotkey is recorded per-profile in <see cref="Profile.ScriptHotkeys"/> (by
    /// relative path, or by <see cref="LibraryEntry.Id"/> for a shared script) so the entries can be re-registered each session; the key binding itself lives in
    /// the hotkey system's hotkeys.json.
    /// </summary>
    internal static class ScriptHotkeysManager
    {
        private const string IdPrefix = "lscript:";
        /// <summary>The name of their group in the list of hotkeys.</summary>
        internal const string Category = "Scripts";

        /// <summary>
        /// Re-register a hotkey entry for every tracked script, pruning any whose script no longer
        /// exists. Call after <see cref="HotKeys.Load"/> so saved bindings are re-applied.
        /// </summary>
        public static void RegisterAll()
        {
            // Registrations live for the process lifetime, so drop the previous profile's script
            // hotkeys before re-applying the active one — otherwise they keep participating in
            // conflicts and get written into the next profile's hotkeys.json.
            foreach (string id in HotKeys.AllRegistered()
                         .Where(e => e.Id.StartsWith(IdPrefix, StringComparison.Ordinal))
                         .Select(e => e.Id)
                         .ToArray())
            {
                HotKeys.Unregister(id);
            }

            Profile profile = ProfileManager.CurrentProfile;
            if (profile?.ScriptHotkeys == null)
                return;

            // Drop hotkeys whose target script is gone so they don't linger or get re-saved.
            // The shared scripts are still on their way, so nothing can be said about those.
            profile.ScriptHotkeys.RemoveAll(id => !ScriptLibrary.IsShared(id) && LegionScripting.LoadedScripts.All(s => s.RelativePath != id));

            foreach (string id in profile.ScriptHotkeys)
                Register(id);
        }

        /// <summary>Current binding for a script, or an empty binding when unset.</summary>
        /// <param name="id">The script's relative path, or its <see cref="LibraryEntry.Id"/> if it's shared.</param>
        public static HotkeyBinding GetBinding(string id) => HotKeys.Get(IdPrefix + id)?.Binding?.Clone() ?? new HotkeyBinding();

        /// <summary>
        /// Set the hotkey for a script (or clear it when <paramref name="binding"/> isn't toggleable).
        /// Registers the entry with the central hotkey system and records the script in the profile.
        /// </summary>
        /// <param name="id">The script's relative path, or its <see cref="LibraryEntry.Id"/> if it's shared.</param>
        /// <param name="binding">The hotkey.</param>
        public static void SetBinding(string id, HotkeyBinding binding)
        {
            // Only bindings we can actually toggle are accepted; anything else (empty, wheel,
            // modifier-only) can't reliably toggle a script, so treat it as a clear.
            if (binding?.IsTriggerable != true)
            {
                ClearBinding(id);
                return;
            }

            Profile profile = ProfileManager.CurrentProfile;
            if (profile?.ScriptHotkeys != null && !profile.ScriptHotkeys.Contains(id))
                profile.ScriptHotkeys.Add(id);

            HotKeyEntry entry = Register(id);
            // The just-captured binding should win over any stale value loaded from hotkeys.json.
            entry.Binding = binding.Clone();
        }

        /// <summary>Remove the hotkey bound to a script.</summary>
        /// <param name="id">The script's relative path, or its <see cref="LibraryEntry.Id"/> if it's shared.</param>
        public static void ClearBinding(string id)
        {
            ProfileManager.CurrentProfile?.ScriptHotkeys?.Remove(id);
            HotKeys.Unregister(IdPrefix + id);
        }

        private static HotKeyEntry Register(string id)
        {
            string name = ScriptLibrary.IsShared(id) ? ScriptLibrary.GetName(id) : Path.GetFileName(id);

            return HotKeys.Register(IdPrefix + id, name, new HotkeyBinding(), Category, () => Toggle(id));
        }

        private static void Toggle(string id)
        {
            if (ScriptLibrary.IsShared(id))
            {
                ScriptLibrary.Toggle(id);
                return;
            }

            ScriptFile script = LegionScripting.LoadedScripts.FirstOrDefault(s => s.RelativePath == id);
            if (script == null)
                return;

            if (script.IsPlaying)
                LegionScripting.StopScript(script);
            else
                LegionScripting.PlayScript(script);
        }
    }
}
