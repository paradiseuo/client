// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml;
using ClassicUO.Configuration;
using ClassicUO.Game.Scenes;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.Managers
{
    [JsonSerializable(typeof(LastCharacterInfo))]
    [JsonSerializable(typeof(List<LastCharacterInfo>))]
    sealed partial class LastCharacterJsonContext : JsonSerializerContext { }

    public static class LastCharacterManager
    {
        // Asked for each time, since a launch option uses this class before the account is known.
        private static string LastCharacterFile => Path.Combine(CUOEnviroment.IsLauncherAccount ? SettingsFolders.Account : SettingsFolders.Shared, "last_character.json");

        private static List<LastCharacterInfo> LastCharacters { get; set; }

        private static string LastCharacterNameOverride { get; set; }

        public static void Load()
        {
            LastCharacters = new List<LastCharacterInfo>();

            if (!File.Exists(LastCharacterFile))
            {
                ConfigurationResolver.Save(LastCharacters, LastCharacterFile, LastCharacterJsonContext.Default.ListLastCharacterInfo);
            }

            try
            {
                LastCharacters = ConfigurationResolver.Load<List<LastCharacterInfo>>(LastCharacterFile, LastCharacterJsonContext.Default.ListLastCharacterInfo);
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }

            // safety check
            if (LastCharacters == null)
            {
                LastCharacters = new List<LastCharacterInfo>();
            }
        }

        public static void Save(string account, string server, string name)
        {
            account = GetKey(account);
            LastCharacterInfo lastChar = LastCharacters.FirstOrDefault(c => c.AccountName.Equals(account) && c.ServerName == server);

            // Check to see if they passed in -lastcharactername but picked another character, clear override then
            if (!string.IsNullOrEmpty(LastCharacterNameOverride) && !LastCharacterNameOverride.Equals(name))
            {
                LastCharacterNameOverride = string.Empty;
            }

            if (lastChar != null)
            {
                lastChar.LastCharacterName = name;
            }
            else
            {
                LastCharacters.Add(new LastCharacterInfo
                {
                    ServerName = server,
                    LastCharacterName = name,
                    AccountName = account
                });
            }

            ConfigurationResolver.Save(LastCharacters, LastCharacterFile, LastCharacterJsonContext.Default.ListLastCharacterInfo);
        }

        public static string GetLastCharacter(string account, string server)
        {
            if (LastCharacters == null)
            {
                Load();
            }

            // If they passed in a -lastcharactername param, ignore json value, use that value instead
            if (!string.IsNullOrEmpty(LastCharacterNameOverride))
            {
                return LastCharacterNameOverride;
            }

            account = GetKey(account);
            LastCharacterInfo lastChar = LastCharacters.FirstOrDefault(c => c.AccountName.Equals(account) && c.ServerName == server);

            return lastChar != null ? lastChar.LastCharacterName : string.Empty;
        }

        /// <summary>The launcher keeps account names hidden, and its file only ever holds one account.</summary>
        private static string GetKey(string account) => CUOEnviroment.IsLauncherAccount ? string.Empty : account;

        public static void OverrideLastCharacter(string name) => LastCharacterNameOverride = name;
    }

    public class LastCharacterInfo
    {
        public string AccountName { get; set; }
        public string ServerName { get; set; }
        public string LastCharacterName { get; set; }
    }
}