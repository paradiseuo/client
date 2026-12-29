using System;
using System.Net.Http;
using System.Threading.Tasks;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.SpellVisualRange;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Tabs;

/// <summary>Options tab source for spell overhead format and visual-range display settings</summary>
public static class SpellsTab
{

    internal static void OpenConfigDownloadModal() =>
        UIManager.Add
        (
            new PromptPopupWindow
            (
                TazLang.Get("mog_spellstab_importindicatorsfromurl"),
                TazLang.Get("mog_spellstab_spellindicatorsdownloadprompt"),
                url => _ = OnDownloadConfirmed(url),
                TazLang.Get("uicommons_download"),
                TazLang.Get("uicommons_cancel"),
                null,
                "https://github.com/paradiseuo/client/raw/refs/heads/main/src/ClassicUO.Client/Game/Managers/DefaultSpellIndicatorConfig.json"
            ) { X = (ScaleHelper.LogicalWindowWidth >> 1) - 50, Y = (ScaleHelper.LogicalWindowHeight >> 1) - 50 }
        );

    private static async Task OnDownloadConfirmed(string url)
    {

        if (string.IsNullOrWhiteSpace(url))
            return;

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
            return;

        GameActions.Print(World.Instance, TazLang.Get("mog_tazuo_attemptingtodownloadspellconfig"));

        try
        {
            // ReSharper disable once ShortLivedHttpClient
            using var httpClient = new HttpClient();
            string fetchResult = await httpClient.GetStringAsync(uri);

            if (SpellVisualRangeManager.Instance.LoadFromString(fetchResult))
                GameActions.Print(World.Instance, TazLang.Get("mog_tazuo_succesfullydownloadednewspellconfig"));
            else
            {
                string message = TazLang.Get("mog_tazuo_failedtodownloadthespellconfigexmessage", [TazLang.Get("mog_tazuo_failedtoloadspellconfigmessage")]);
                GameActions.Print(World.Instance, message, Constants.HUE_WARN);
            }
        }
        catch (Exception ex)
        {
            GameActions.Print(World.Instance, TazLang.Get("mog_tazuo_failedtodownloadthespellconfigexmessage", [ex.Message]));
        }
    }
}
