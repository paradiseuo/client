using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: the names over creatures and items.</summary>
internal static class NameplatesPage
{
    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Show(),
            Look(),
            Bars(),
            Which()
        );

    private static OptionFragment Show()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_nameplates_show", "Show") },
            Option.Checkbox(
                TazLang.Get("assistant_shownameplates"),
                new Accessor<bool>(
                    () => NameOverHeadManager.IsPermaToggled,
                    World.Instance.NameOverHeadManager.SetOverheadToggled
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_incomingmobiles"),
                NameplatesTab.NameplateSetting<bool>(() => profile.ShowNewMobileNameIncoming),
                search: new SearchMetadata(TazLang.Get("mog_general_incomingmobiles"), Keywords: [TazLang.Get("mog_kw_incoming"), TazLang.Get("mog_kw_mobile")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_general_incomingcorpses"),
                NameplatesTab.NameplateSetting<bool>(() => profile.ShowNewCorpseNameIncoming),
                search: new SearchMetadata(TazLang.Get("mog_general_incomingcorpses"), Keywords: [TazLang.Get("mog_kw_incoming"), TazLang.Get("mog_kw_corpse")])
            )
        );
    }

    private static OptionFragment Look()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_nameplates_look", "Look") },
            Option.Slider(
                TazLang.Get("mog_kw_size"),
                5,
                50,
                NameplatesTab.NameplateSetting<int>(() => profile.NamePlateFontSize),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_sharedsize"), Keywords: [TazLang.Get("mog_kw_size")])
            ),
            Option.Checkbox(
                TazLang.Get("nameplate_notorietytext"),
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateUseNotorietyText),
                search: new SearchMetadata(
                    TazLang.Get("nameplate_notorietytext"),
                    Keywords: [TazLang.Get("mog_kw_notoriety"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_name")]
                )
            ),
            NameplatesTab.WithTooltip(Option.Slider(
                TazLang.Get("mog_tazuo_backgroundopacity"),
                0,
                100,
                NameplatesTab.NameplateSetting<byte>(() => profile.NamePlateOpacity),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_backgroundopacity"), Keywords: [TazLang.Get("mog_kw_background"), TazLang.Get("mog_kw_opacity")])
            ), TazLang.Get("nameplate_backgroundopacity_tooltip"))
        );
    }

    private static OptionFragment Bars()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string splitHealthBarLabel = TazLang.Get("nameplate_splithealthbar", TazLang.Get("mog_tazuo_splithealthbar"));

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_nameplates_bars", "Bars") },
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateHealthBar), TazLang.Get("mog_tazuo_nameplatesalsoactashealthbars")),
                Option.Checkbox(
                    TazLang.Get("mog_tazuo_hidenameplatesiffullhealth"),
                    NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateHideAtFullHealth),
                    search: new SearchMetadata(TazLang.Get("mog_tazuo_hidenameplatesiffullhealth"), Tags: [TazLang.Get("mog_kw_nameplate")], Keywords: [TazLang.Get("mog_kw_hide"), TazLang.Get("mog_kw_health")])
                )
            ).WithSearch(new SearchMetadata(Tags: [TazLang.Get("mog_kw_nameplate")], Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_hp")])),
            Option.Checkbox(
                splitHealthBarLabel,
                NameplatesTab.NameplateSetting<bool>(() => profile.NamePlateSplitHealthBar),
                search: new SearchMetadata(splitHealthBarLabel, Keywords: [TazLang.Get("mog_kw_healthbar"), TazLang.Get("mog_kw_split")])
            )
        );
    }

    private static OptionFragment Which()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_nameplates_which", "Which Nameplates to Show") },
            NameplatesTab.GetContent()
        );
    }
}
