using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: casting and spell icons.</summary>
internal static class SpellsPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Casting(),
            Icons()
        );

    private static OptionFragment Casting()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_spells_casting", "Casting") },
            Option.Checkbox(
                TazLang.Get("mog_combattab_spells_enableoverheadspellhue"),
                new Accessor<bool>(() => profile.EnabledSpellHue),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_enableoverheadspellhue"), Keywords: [TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_spells_enablespellindicators"),
                new Accessor<bool>(() => profile.EnableSpellIndicators),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_enablespellindicators"))
            )
        );
    }

    private static OptionFragment Icons()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_spells_icons", "Spell Icons") },
            Option.Checkbox(
                TazLang.Get("mog_combattab_spells_singleclickforspellicons"),
                new Accessor<bool>(() => ProfileManager.GlobalSettings.SingleClickIconUse),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_singleclickforspellicons"), Keywords: [TazLang.Get("mog_kw_click"), TazLang.Get("mog_kw_cast")])
            ),
            Option.Slider(
                TazLang.Get("mog_combattab_spells_spelliconscale"), 50, 300, new Accessor<float>(() => profile.SpellIconScale, f => profile.SpellIconScale = (int)f),
                search: new SearchMetadata(TazLang.Get("mog_combattab_spells_spelliconscale"), Keywords: [TazLang.Get("mog_kw_scale"), TazLang.Get("mog_kw_size")])
            )
        );
    }
}
