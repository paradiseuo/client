using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Options: how people, pets, and ghosts look.</summary>
internal static class CharactersPage
{
    /// <summary>The size of a pet beside its usual size.</summary>
    private const float PET_SCALE = 0.6f;

    /// <summary>Returns every section of the page.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Pets(),
            HiddenEquipment(),
            Dying()
        );

    private static OptionFragment Pets()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_characters_pets", "Pets") },
            Option.Checkbox(
                TazLang.Get("assistant_petscaling"),
                new Accessor<bool>(() => profile.EnablePetScaling, SetPetScaling),
                TazLang.Get("assistant_petscaling_tooltip")
            )
        );
    }

    private static OptionFragment HiddenEquipment()
    {
        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_characters_hiddenequipment", "Hidden Equipment") },
            LayerHidingTab.GetContent()
        );
    }

    private static OptionFragment Dying()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_characters_dying", "Dying") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_bwdead"),
                new Accessor<bool>(() => profile.EnableBlackWhiteEffect),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_bwdead"), Keywords: [TazLang.Get("mog_kw_dead"), TazLang.Get("mog_kw_bw")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_screenshotondeath"),
                new Accessor<bool>(() => profile.ScreenshotOnDeath),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_screenshotondeath"), Keywords: [TazLang.Get("mog_kw_death")])
            )
        );
    }

    private static void SetPetScaling(bool enabled)
    {
        ProfileManager.CurrentProfile.EnablePetScaling = enabled;

        foreach (Mobile mobile in World.Instance.Mobiles.Values)
        {
            if (mobile is { IsRenamable: true })
                mobile.Scale = enabled ? PET_SCALE : 1f;
        }
    }
}
