using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the buff bar.</summary>
internal static class BuffsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(BuffBar());

    private static OptionFragment BuffBar()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_buffs_buffbar", "Buff Bar") },
            Option.Button(TazLang.Get("options_buffs_open", "Open Buff Bar"), () => GameActions.OpenBuffBar(World.Instance)),
            Option.HuePicker(
                TazLang.Get("mog_gumpstab_buffgumphue"),
                new Accessor<ushort>(() => profile.ImprovedBuffBarHue),
                new SearchMetadata(TazLang.Get("mog_gumpstab_buffgumphue"), Keywords: [TazLang.Get("mog_kw_buff"), TazLang.Get("mog_kw_buffbar"), TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_colour")])
            )
        );
    }
}
