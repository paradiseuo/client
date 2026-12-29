using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs.CooldownBars;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the buff bar and cooldown bars.</summary>
internal static class BuffsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            BuffBar(),
            Cooldowns()
        );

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

    private static OptionFragment Cooldowns()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_buffs_cooldowns", "Cooldown Bars") },
            CooldownBarsTab.GetContent()
        );
    }
}
