// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.ComponentModel;
using System.IO;
using ClassicUO.Game;
using ClassicUO.Game.Managers;
using ClassicUO.Network;
using ClassicUO.Game.UI.Gumps.GridHighLight;
using Microsoft.Xna.Framework;

namespace ClassicUO.Configuration
{
    internal static class ProfileManager
    {
        /// <summary>
        /// Occurs when the current <see cref="Profile"/> has changed.
        /// Currently, this happens only during world creation/destruction, i.e., once per login.
        /// </summary>
        public static event EventHandler CurrentProfileChanged;

        /// <summary>
        /// Occurs when a property of the current <see cref="Profile"/> has changed.
        /// </summary>
        public static event PropertyChangedEventHandler CurrentProfilePropertyChanged;

        public static Profile CurrentProfile
        {
            get;
            private set
            {
                if (field == value)
                    return;

                // If we had a profile, unregister the event first
                if (field != null)
                    field.PropertyChanged -= OnCurrentProfilePropertyChanged;

                field = value;

                // Register the event on the new value
                if (field != null)
                    field.PropertyChanged += OnCurrentProfilePropertyChanged;

                // Notify that the profile itself has changed (as opposed to a profile 'setting'
                CurrentProfileChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static string ProfilePath { get; private set; }

        /// <summary>
        /// True on a character's first login: it had no saved profile, or its saved windows belong to an earlier character
        /// with the same name, which <see cref="Profile.ReadGumps"/> finds out.
        /// </summary>
        public static bool IsNewCharacter { get; internal set; }

        /// <summary>Settings needed before a character is chosen, loaded once at startup.</summary>
        public static GlobalSettingsSave GlobalSettings { get; private set; }

        /// <summary>Settings for the currently selected server. Loaded once the server is known.</summary>
        public static ServerSettingsSave ServerSettings { get; private set; }

        /// <summary>Settings for the currently logged-in account. Loaded once the server and account are known.</summary>
        public static AccountSettingsSave AccountSettings { get; private set; }

        public static void LoadGlobalSettings()
        {
            string data = SettingsFolders.GameData;
            OldSettings.CopyShared(data, SettingsFolders.Shared, SettingsFolders.Scripts);
            OldSettings.CopyGeneral(data, CUOEnviroment.IsLauncherAccount ? SettingsFolders.Account : SettingsFolders.Shared);

            GlobalSettings = GlobalSettingsSave.Load();

            // The crashreporter caches its opt-out setting, as the global config is nulled
            // during some operations - have to track separately.
            CrashReporter.RefreshReportingPreference();
        }

        /// <summary>
        /// Loads the settings for the currently selected server.
        /// </summary>
        public static void LoadServerSettings() => ServerSettings = ServerSettingsSave.Load();

        /// <summary>
        /// Loads the settings for the account that is logging in. Call this once the account and server are both known,
        /// since an account that last played on an older version is brought over first.
        /// </summary>
        public static void LoadAccountSettings()
        {
            string oldProfiles = Settings.GlobalSettings.ProfilesPath;
            string server = World.Instance?.ServerName;

            if (!string.IsNullOrEmpty(server) && !string.IsNullOrEmpty(LoginHandshake.Account))
                OldSettings.CopyAccount(SettingsFolders.GameData, string.IsNullOrWhiteSpace(oldProfiles) ? null : oldProfiles, LoginHandshake.Account, server, SettingsFolders.Account);

            AccountSettings = AccountSettingsSave.Load();
        }

        public static void SaveGlobalSettings()
        {
            GlobalSettings?.Save();

            // Must happen before the instance is dropped, or a crash during shutdown loses the opt-out.
            CrashReporter.RefreshReportingPreference();

            GlobalSettings = null;
        }

        public static void SaveServerSettings()
        {
            ServerSettings?.Save();
            ServerSettings = null;
        }

        public static void SaveAccountSettings()
        {
            AccountSettings?.Save();
            AccountSettings = null;
        }

        public static void Load(string servername, string username, string charactername, uint serial)
        {
            string account = SettingsFolders.Account;

            ProfilePath = SettingsFolders.Character(charactername);
            Directory.CreateDirectory(ProfilePath);

            IsNewCharacter = !File.Exists(Path.Combine(ProfilePath, SettingsFolders.CHARACTER_FILE));
            CurrentProfile = IsNewCharacter ? Profile.NewCharacter() : Profile.LoadCharacter();

            CurrentProfile.Username = username;
            CurrentProfile.ServerName = servername;
            CurrentProfile.CharacterName = charactername;
            CurrentProfile.Serial = serial;

            // Load (or migrate from the in-profile GridHighlightSetup / legacy per-list storage) the grid highlights.
            if (GridHighlightsConfig.LoadForProfile(account, CurrentProfile))
            {
                CurrentProfile.Save();
            }

            // Load (or migrate from the legacy per-list profile storage) the cooldown-bar rules.
            if (CooldownBarsConfig.LoadForProfile(account, CurrentProfile))
            {
                CurrentProfile.Save();
            }

            GridContainerBandsConfig.LoadForProfile(account);

            // Load the screen overlay effects and their profiles.
            FeatureConfigs.ScreenDecorations.ScreenDecorations.LoadForProfile(account);

            TooltipOverridesConfig.Load();

            ValidateFields(CurrentProfile);

            CurrentProfile.AfterLoad();

            Client.Game?.SetVSync(CurrentProfile.EnableVSync);
        }

        private static void ValidateFields(Profile profile)
        {
            if (profile == null)
                return;

            if (string.IsNullOrEmpty(profile.ServerName))
                throw new InvalidDataException("The current profile has no stored server name");

            if (string.IsNullOrEmpty(profile.Username))
                throw new InvalidDataException("The current profile has no stored username");

            if (string.IsNullOrEmpty(profile.CharacterName))
                throw new InvalidDataException("The current profile has no stored character name");

            if (profile.WindowClientBounds.X < 600)
                profile.WindowClientBounds = new Point(600, profile.WindowClientBounds.Y);

            if (profile.WindowClientBounds.Y < 480)
                profile.WindowClientBounds = new Point(profile.WindowClientBounds.X, 480);
        }

        public static void UnLoadProfile()
        {
            CurrentProfile = null;
            // Drop profile-scoped caches so edits can't be saved against the previous profile's path.
            GridContainerBandsConfig.Reset();
            // Leaving the world means leaving the server/account too, so persist their scoped settings.
            SaveServerSettings();
            SaveAccountSettings();
        }

        private static void OnCurrentProfilePropertyChanged(object sender, PropertyChangedEventArgs e) => CurrentProfilePropertyChanged?.Invoke(sender, e);
    }
}
