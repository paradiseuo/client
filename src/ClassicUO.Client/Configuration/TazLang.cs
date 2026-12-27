using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClassicUO.Utility;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Configuration
{
    public static class TazLang
    {
        private static Dictionary<string, string> _strings = new(StringComparer.Ordinal);

        /// <summary>
        /// Returns the localized string for <paramref name="key"/>, or
        /// <paramref name="fallback"/> if the key is not found.
        /// </summary>
        public static string Get(string key, string fallback = "") => _strings.GetValueOrDefault(key, fallback.NotNullNotEmpty() ? fallback : key);

        /// <summary>
        /// Returns the localized string for <paramref name="key"/> with formatted values, or an empty
        /// string if the key is not found. Prefer the overload taking a fallback template.
        /// </summary>
        public static string Get(string key, string[] replace) => Format(key, _strings.TryGetValue(key, out string v) ? v : string.Empty, replace);

        /// <summary>
        /// Returns the localized string for <paramref name="key"/> with formatted values, falling back to
        /// <paramref name="fallback"/> when the key is not found. The fallback is a template too, so it
        /// carries the same <c>{0}</c> placeholders as the localized string.
        /// </summary>
        /// <remarks>
        /// This overload is named differently to avoid ambiguity when providing nulls (since the file is not currently #nullable enable)
        /// </remarks>
        public static string GetEx(string key, string fallback, string[] replace) => Format(key, _strings.GetValueOrDefault(key, fallback), replace);

        /// <summary>
        /// Applies <paramref name="replace"/> to <paramref name="template"/>, returning the unformatted
        /// template if it is malformed. <paramref name="key"/> is only used to name the offender in the log.
        /// </summary>
        private static string Format(string key, string template, string[] replace)
        {
            try
            {
                return string.Format(template, replace);
            }
            catch (FormatException ex)
            {
                // A malformed localization template (stray braces or a placeholder
                // index beyond the supplied args) must never crash the client.
                Log.Warn($"TazLang: invalid format string for key '{key}': {ex.Message}");
                return template;
            }
        }

        /// <summary>
        /// Loads language strings from <c>Data/language.{langCode}.ini</c> into <see cref="Get(string, string)"/>.
        /// Falls back to English if the requested file does not exist. English always comes from the client itself, and
        /// <c>Data/language.EN.ini</c> is only a copy for translators, rewritten whenever the client's text changes.
        /// Keys missing from a translation are appended from the English.
        /// </summary>
        /// <param name="langCode">Language code matching a <c>language.{code}.ini</c> filename (e.g. <c>"EN"</c>, <c>"DE"</c>). Defaults to <c>"EN"</c>.</param>
        public static void Load(string langCode = "EN")
        {
            if (string.IsNullOrWhiteSpace(langCode))
                langCode = "EN";

            string dataDir = Path.Combine(CUOEnviroment.ExecutablePath, "Data");
            Directory.CreateDirectory(dataDir);

            string enPath = Path.Combine(dataDir, "language.EN.ini");
            LangIniSerializer.RefreshEnglish(enPath);

            string target = Path.Combine(dataDir, $"language.{langCode}.ini");
            bool isEnglish = langCode.Equals("EN", StringComparison.OrdinalIgnoreCase);

            if (!isEnglish && !File.Exists(target))
            {
                Log.Warn($"TazLang: language file not found: '{target}', falling back to EN");
                isEnglish = true;
            }

            Dictionary<string, string> dict;

            if (isEnglish)
            {
                dict = LangIniSerializer.ReadEmbedded();
            }
            else
            {
                dict = LangIniSerializer.Parse(FileSystemHelper.ReadAllTextShared(target));
                LangIniSerializer.MergeIfStale(target, dict);
            }

            dict.Remove("_version");
            _strings = dict;
        }

        /// <summary>
        /// Returns the language codes available in the <c>Data/</c> directory,
        /// derived from files matching <c>language.*.ini</c>.
        /// </summary>
        /// <returns>Sorted array of language codes (e.g. <c>["DE", "EN", "FR"]</c>). Returns <c>["EN"]</c> if no files are found.</returns>
        public static string[] GetAvailableLanguages()
        {
            string dataDir = Path.Combine(CUOEnviroment.ExecutablePath, "Data");
            if (!Directory.Exists(dataDir))
                return new[] { "EN" };

            string[] codes = Directory.GetFiles(dataDir, "language.*.ini")
                .Select(f =>
                {
                    string name = Path.GetFileNameWithoutExtension(f);
                    string[] parts = name.Split('.');
                    return parts.Length == 2 ? parts[1] : null;
                })
                .Where(c => c != null)
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToArray();

            return codes.Length > 0 ? codes : new[] { "EN" };
        }
    }
}
