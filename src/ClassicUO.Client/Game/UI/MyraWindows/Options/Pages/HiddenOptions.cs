using System.Collections.Generic;
using System.Linq;
using System;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.Managers.EnhancedMap;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.Gumps.GridContainers;
using ClassicUO.Game.UI.Gumps.GridHighLight;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Tabs;
using ClassicUO.Game.UI.MyraWindows.Widgets.Search;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.MyraWindows.Options.Pages;

/// <summary>Settings the shard has no use for. No page shows them.</summary>
/// <remarks>
/// <see cref="Profile"/>, <see cref="Settings"/>, and <see cref="ServerSettingsSave"/> mark what these set as
/// <c>[JsonIgnore]</c>, so everyone has the default. To bring one back, move it to a page and drop that mark.
/// </remarks>
internal static partial class HiddenOptions
{
    /// <summary>Returns every hidden setting, for a page to show again.</summary>
    internal static IOptionSource GetContent() =>
        OptionsUi.Page(
            Interface(),
            ClientSystem(),
            Looks(),
            WindowScales(),
            Chat(),
            NameplateIcon(),
            Counters(),
            Locked()
        );

    private static OptionFragment Interface()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_interface", "Interface") },
            Option.Checkbox(
                TazLang.Get("mog_gumpstab_originalskillsgump"),
                new Accessor<bool>(() => profile.StandardSkillsGump),
                null,
                new SearchMetadata(TazLang.Get("mog_gumpstab_originalskillsgump"), Keywords: [TazLang.Get("mog_kw_skill"), TazLang.Get("mog_kw_old"), TazLang.Get("mog_kw_original")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_combattab_combat_showbuffdurationonoldstylebuffbar"),
                new Accessor<bool>(() => profile.BuffBarTime),
                search: new SearchMetadata(TazLang.Get("mog_combattab_combat_showbuffdurationonoldstylebuffbar"), Keywords: [TazLang.Get("mog_kw_buff"), TazLang.Get("mog_kw_duration"), TazLang.Get("mog_kw_time")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(new Accessor<bool>(() => profile.UseImprovedBuffBar), TazLang.Get("mog_gumpstab_enableimprovedbuffgump")),
                Option.HuePicker(
                    TazLang.Get("mog_gumpstab_buffgumphue"),
                    new Accessor<ushort>(() => profile.ImprovedBuffBarHue),
                    new SearchMetadata(TazLang.Get("mog_gumpstab_buffgumphue"), Keywords: [TazLang.Get("mog_kw_buff"), TazLang.Get("mog_kw_buffbar"), TazLang.Get("mog_kw_hue"), TazLang.Get("mog_kw_color"), TazLang.Get("mog_kw_colour")])
                )
            ).WithSearch(new SearchMetadata(Tags: [TazLang.Get("mog_kw_gump")], Keywords: [TazLang.Get("mog_kw_buff"), TazLang.Get("mog_kw_buffbar")])),
            Option.Checkbox(
                TazLang.Get("mog_containers_uselargecontainergumps"),
                new Accessor<bool>(() => profile.UseLargeContainerGumps),
                search: new SearchMetadata(
                    TazLang.Get("mog_containers_uselargecontainergumps"),
                    Keywords: [TazLang.Get("mog_kw_container"), TazLang.Get("mog_kw_gump"), TazLang.Get("mog_kw_size")]
                )
            ),
            Option.Button(
                TazLang.Get("mog_containers_rebuildcontainerstxt"),
                () => World.Instance.ContainerManager.BuildContainerFile(true),
                new SearchMetadata(
                    TazLang.Get("mog_containers_rebuildcontainerstxt"),
                    Keywords: [TazLang.Get("mog_kw_rebuild"), TazLang.Get("mog_kw_container")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_swapequippedonpaperdolldropkr"),
                new Accessor<bool>(
                    () => ProfileManager.ServerSettings?.UseKrEquipSwap ?? false,
                    value =>
                    {
                        if (ProfileManager.ServerSettings != null)
                            ProfileManager.ServerSettings.UseKrEquipSwap = value;
                    }
                ),
                TazLang.Get("mog_tazuo_swapequippedonpaperdolldropkrtooltip"),
                new SearchMetadata(
                    TazLang.Get("mog_tazuo_swapequippedonpaperdolldropkr"),
                    Keywords: [TazLang.Get("mog_kw_paperdoll"), TazLang.Get("mog_kw_equipment"), TazLang.Get("mog_kw_item"), TazLang.Get("mog_kw_drop")]
                )
            )
        );
    }

    private static OptionFragment ClientSystem()
    {
        Profile profile = ProfileManager.CurrentProfile;
        string mobileDepthSlice = TazLang.Get("mobile_depth_slice_step", "Character wall clipping (lower = less feet through walls)");

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_clientsystem", "System") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_misc_mousethread"),
                new Accessor<bool>(() => Settings.GlobalSettings.RunMouseInASeparateThread),
                search: new SearchMetadata(TazLang.Get("mog_videotab_misc_mousethread"), Keywords: [TazLang.Get("mog_kw_mouse"), TazLang.Get("mog_kw_thread")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_tazuo_enableasyncmaploading"),
                new Accessor<bool>(
                    () => profile.EnableASyncMapLoading,
                    newValue =>
                    {
                        profile.EnableASyncMapLoading = newValue;
                        GameScene.Instance?.ASyncMapLoading = newValue;
                    }
                ),
                search: new SearchMetadata(
                    TazLang.Get("mog_tazuo_enableasyncmaploading"),
                    Keywords: [TazLang.Get("mog_kw_map"), TazLang.Get("mog_kw_thread"), TazLang.Get("mog_kw_advanced")]
                )
            ),
            Option.Checkbox(
                TazLang.Get("mog_misctab_enableautoresynconhangdetection"),
                new Accessor<bool>(() => profile.ForceResyncOnHang),
                TazLang.Get("mog_misctab_enableautoresynconhangdetectiontooltip"),
                new SearchMetadata(TazLang.Get("mog_misctab_enableautoresynconhangdetection"), Keywords: [TazLang.Get("mog_kw_resync"), TazLang.Get("mog_kw_hang")])
            ),
            Option.UIntegerInput(
                TazLang.Get("mog_misctab_sosgumpid"),
                new Accessor<uint>(() => profile.SOSGumpID),
                tooltip: TazLang.Get("mog_misctab_sosgumpidlabeltooltip"),
                search: new SearchMetadata(TazLang.Get("mog_misctab_sosgumpid"), Keywords: [TazLang.Get("mog_kw_sos"), TazLang.Get("mog_kw_gump")])
            ),
            Option.Slider(
                TazLang.Get("mog_tazuo_turndelay"),
                45,
                120,
                new Accessor<ushort>(() => ProfileManager.ServerSettings.TurnDelay),
                search: new SearchMetadata(TazLang.Get("mog_tazuo_turndelay"), Keywords: [TazLang.Get("mog_kw_turn"), TazLang.Get("mog_kw_delay")])
            ),
            Option.Slider(
                mobileDepthSlice,
                0,
                2,
                new Accessor<int>(() => profile.MobileDepthSliceStep, v => profile.MobileDepthSliceStep = v),
                search: new SearchMetadata(mobileDepthSlice, Keywords: [TazLang.Get("mog_kw_character"), TazLang.Get("mog_kw_mobile")])
            )
        );
    }

    private static OptionFragment Looks()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_looks", "Looks") },
            Option.Checkbox(
                TazLang.Get("mog_videotab_lighting_candleflicker"),
                new Accessor<bool>(() => profile.CandleFlickerLights),
                search: new SearchMetadata(TazLang.Get("mog_videotab_lighting_candleflicker"), Keywords: [TazLang.Get("mog_kw_light")])
            ),
            Option.Checkbox(
                TazLang.Get("mog_gameplaytab_terrain_applybordercavetiles"),
                new Accessor<bool>(() => profile.EnableCaveBorder, newValue =>
                {
                    profile.EnableCaveBorder = newValue;
                    if (newValue)
                        StaticFilters.ApplyCaveTileBorder();
                }),
                search: new SearchMetadata(TazLang.Get("mog_gameplaytab_terrain_applybordercavetiles"), Keywords: [TazLang.Get("mog_kw_cave"), TazLang.Get("mog_kw_border")])
            ),
            OptionsUi.CheckBoxGroup(
                new PropertyBinder(
                    new Accessor<bool>(() => profile.EnablePostProcessingEffects, b =>
                    {
                        profile.EnablePostProcessingEffects = b;
                        GameScene.Instance?.SetPostProcessingSettings();
                    }),
                    TazLang.Get("mog_videotab_misc_enablepostprocessing")
                ),
                Option.ComboBox(
                    TazLang.Get("mog_videotab_misc_postprocessingeffecttype"),
                    new Accessor<int>(
                        () => profile.PostProcessingType,
                        i =>
                        {
                            profile.PostProcessingType = (ushort)i;
                            GameScene.Instance?.SetPostProcessingSettings();
                        }
                    ),
                    ["point", "linear", "anisotropic", "xbr", "fsr"],
                    search: new SearchMetadata(TazLang.Get("mog_videotab_misc_postprocessingeffecttype"), Keywords: [TazLang.Get("mog_kw_type")])
                )
            ).WithSearch(new SearchMetadata(TazLang.Get("mog_videotab_misc_label"), [TazLang.Get("mog_kw_postprocessing")], [TazLang.Get("mog_kw_post"), TazLang.Get("mog_kw_process")]))
        );
    }

    private static OptionFragment WindowScales()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_windowscales", "Window Scales") },
            Option.Slider(
                TazLang.Get("mog_videotab_zoom_paperdollscaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.PaperdollScale * 100), newValue =>
                {
                    profile.PaperdollScale = Math.Clamp(newValue / 100, 0.5f, 3.0f);
                }),
                search: new SearchMetadata(TazLang.Get("mog_videotab_zoom_paperdollscaling"), Keywords: [TazLang.Get("mog_kw_paperdoll"), TazLang.Get("mog_kw_scale")])
            ),
            Option.Slider(
                TazLang.Get("gumpscaling_statusgumpscaling", "Status gump scaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.StatusGumpScale * 100), newValue =>
                {
                    profile.StatusGumpScale = Math.Clamp(newValue / 100, 0.5f, 3.0f);
                }),
                search: new SearchMetadata(TazLang.Get("gumpscaling_statusgumpscaling", "Status gump scaling"), Keywords: [TazLang.Get("mog_kw_scale")])
            ),
            Option.Slider(
                TazLang.Get("gumpscaling_skillgumpscaling", "Skills gump scaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.SkillsGumpScale * 100), newValue =>
                {
                    profile.SkillsGumpScale = Math.Clamp(newValue / 100, 0.5f, 3.0f);
                }),
                search: new SearchMetadata(TazLang.Get("gumpscaling_skillgumpscaling", "Skills gump scaling"), Keywords: [TazLang.Get("mog_kw_scale")])
            ),
            Option.Slider(
                TazLang.Get("gumpscaling_contextmenuscaling", "Context menu scaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.ContextMenuScale * 100), newValue =>
                {
                    profile.ContextMenuScale = newValue / 100;
                }),
                search: new SearchMetadata(TazLang.Get("gumpscaling_contextmenuscaling", "Context menu scaling"), Keywords: [TazLang.Get("mog_kw_scale")])
            ),
            Option.Slider(
                TazLang.Get("gumpscaling_tradegumpscaling", "Trade gump scaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.TradeGumpScale * 100), newValue =>
                {
                    profile.TradeGumpScale = Math.Clamp(newValue / 100, 0.5f, 3.0f);
                }),
                search: new SearchMetadata(TazLang.Get("gumpscaling_tradegumpscaling", "Trade gump scaling"), Keywords: [TazLang.Get("mog_kw_scale")])
            ),
            Option.Slider(
                TazLang.Get("gumpscaling_servergumpscaling", "Server gump scaling"),
                50,
                300,
                new Accessor<float>(() => (int)(profile.ServerGumpScale * 100), newValue =>
                {
                    profile.ServerGumpScale = Math.Clamp(newValue / 100, 0.5f, 3.0f);
                }),
                search: new SearchMetadata(TazLang.Get("gumpscaling_servergumpscaling", "Server gump scaling"), Keywords: [TazLang.Get("mog_kw_scale")])
            )
        );
    }

    private static OptionFragment Chat()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_chat", "Chat") },
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_hideguildchat"),
                new Accessor<bool>(() => profile.IgnoreGuildMessages),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_hideguildchat"))
            ),
            Option.HuePicker(TazLang.Get("mog_chattab_speech_guildcolor"), new Accessor<ushort>(() => profile.GuildMessageHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_guildcolor"))),
            Option.Checkbox(
                TazLang.Get("mog_chattab_speech_hidealliancechat"),
                new Accessor<bool>(() => profile.IgnoreAllianceMessages),
                search: new SearchMetadata(TazLang.Get("mog_chattab_speech_hidealliancechat"))
            ),
            Option.HuePicker(TazLang.Get("mog_chattab_speech_alliancecolor"), new Accessor<ushort>(() => profile.AllyMessageHue), new SearchMetadata(TazLang.Get("mog_chattab_speech_alliancecolor")))
        );
    }

    private static OptionFragment NameplateIcon()
    {
        Profile profile = ProfileManager.CurrentProfile;

        return OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_nameplateicon", "Nameplates") },
            Option.Checkbox(
                TazLang.Get("nameplate_showwordofdeathicon", "Show Word of Death icon"),
                new Accessor<bool>(() => profile.NamePlateShowWordOfDeathIcon)
            )
        );
    }

    private static OptionFragment Counters() =>
        OptionsUi.VisualContainer(
            new VisualContainerProps { LabelText = TazLang.Get("options_hiddenoptions_counters", "Counters") },
            CountersTab.GetContent()
        );
}
