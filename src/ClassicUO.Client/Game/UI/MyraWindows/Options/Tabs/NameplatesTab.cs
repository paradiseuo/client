using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq.Expressions;
using ClassicUO.Common;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Game.UI.MyraWindows.Options.Editors.Profile;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.HotkeyInput;
using ClassicUO.Utility;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;
using Myra.Graphics2D.UI.WrapPanel;
using SDL3;

namespace ClassicUO.Game.UI.MyraWindows.Options.Tabs;

/// <summary>Options tab source for nameplate display settings and profile-based nameplate configuration</summary>
public static class NameplatesTab
{

    #region Profiles

    /// <summary>The editor for which nameplates show, and the hotkey for each choice.</summary>
    internal static OptionFragment GetContent() =>
        // The editor is too large and too dependent on its own surroundings to host in a result row,
        // so it is findable but navigate-only - which is Option.Custom's default.
        OptionsUi.Vertical(
            Option.Custom(
                GetProfilesSubTabContent,
                new SearchMetadata(TazLang.Get("mog_buttonprofiles"), Keywords: [TazLang.Get("mog_kw_profile"), TazLang.Get("mog_kw_preset")])
            )
        );

    private static Widget GetProfilesSubTabContent()
    {
        var profileEditor = new ProfileEditor<NameOverheadOption>(
            GetEditorForProfile,
            (name, source) =>
            {
                NameOverheadOption newProfile = source?.Clone(name) ?? new NameOverheadOption(name);
                World.Instance.NameOverHeadManager.AddOption(newProfile);
                return newProfile;
            },
            profile =>
            {
                World.Instance.NameOverHeadManager.RemoveOption(profile);
            },
            NameOverHeadManager.GetAllOptions(),
            profile =>
            {
                World.Instance.NameOverHeadManager.HandleRenamedOption(profile);
            }
        );
        return profileEditor;
    }

    private static VerticalStackPanel GetEditorForProfile(NameOverheadOption profile)
    {

        WrapPanel settingsPanel = OptionTabCommons.StyledHorizontalWrapPanel(
            GetItemsBoxesPanel(profile),
            GetCorpseBoxesPanel(profile),
            GetMobilesByTypeBoxesPanel(profile),
            GetMobilesByNotorietyBoxesPanel(profile)
        );
        settingsPanel.HorizontalAlignment = HorizontalAlignment.Left;
        settingsPanel.Aligned = false;
        settingsPanel.UniformSizing = false;


        // Note that these coalesce both left and right mod keys. Might want to improve specifically later.
        SDL.SDL_Keymod mods = profile.Alt ? SDL.SDL_Keymod.SDL_KMOD_ALT : 0;
        mods |= profile.Ctrl ? SDL.SDL_Keymod.SDL_KMOD_CTRL : 0;
        mods |= profile.Shift ? SDL.SDL_Keymod.SDL_KMOD_SHIFT : 0;

        var currentHotkey = new HotkeyBinding(profile.Key, mods);

        return OptionTabCommons.StyledColumn(
            OptionTabCommons.StyledHorizontalSpaceBetween(
                [
                    new HotkeyInput(
                        existingSelection: currentHotkey,
                        onSelectionChanged: e => OnProfileHotkeyChanged(profile, e),
                        capturesMouseEvents: false,
                        bindingValidator: ValidateNameplateHotkey
                    )
                    {
                        Padding = new Thickness(MyraStyle.STANDARD_SPACING, 0, 0, 0),
                        Tooltip = TazLang.Get("mog_nameplates_optionstab_hotkeyinputtooltip")
                    }
                ],
                [
                    OptionTabCommons.StyledVerticalSeparator(),
                    new MyraButton(
                        TazLang.Get("mog_nameplates_optionstab_checkall"),
                        () => profile.NameOverheadOptionFlags = ByteFlagHelper.AllBits<NameOverheadOptions>()
                    ),
                    new MyraButton(
                        TazLang.Get("mog_nameplates_optionstab_uncheckall"),
                        () => profile.NameOverheadOptionFlags = NameOverheadOptions.None
                    )
                ]
            ),
            settingsPanel,
            GetSearchFieldsPanel(profile)
        );
    }

    /// <summary>
    ///     Builds the search / negative-search input rows for a nameplate profile. The values are stored on
    ///     the profile so they persist per nameplate option (see <see cref="NameOverheadOption.Search" />).
    /// </summary>
    private static VerticalStackPanel GetSearchFieldsPanel(NameOverheadOption profile)
    {
        WrapPanel searchRow = MyraInputBox.LabeledHorizontalStackPanel(
            "Search:",
            out MyraInputBox searchInput,
            width: 200,
            text: profile.Search,
            hintText: "Only show matching",
            tooltip: "Only show nameplates matching this text.\nSeparate multiple terms with ';'"
        );
        // Commit on focus loss so the editor isn't rebuilt on every keystroke (which would drop focus).
        searchInput.LostFocus = () => profile.Search = searchInput.Text;

        WrapPanel negativeSearchRow = MyraInputBox.LabeledHorizontalStackPanel(
            "Hide search:",
            out MyraInputBox negativeSearchInput,
            width: 200,
            text: profile.NegativeSearch,
            hintText: "Hide matching",
            tooltip: "Hide nameplates matching this text (opposite of search).\nSeparate multiple terms with ';'"
        );
        negativeSearchInput.LostFocus = () => profile.NegativeSearch = negativeSearchInput.Text;

        VerticalStackPanel panel = OptionTabCommons.StyledColumn(searchRow, negativeSearchRow);
        panel.Margin = new Thickness(0, MyraStyle.STANDARD_SPACING, 0, 0);
        return panel;
    }

    private static void OnProfileHotkeyChanged(NameOverheadOption profile, SelectionChangedEventArgs e)
    {
        HotkeyBinding value = e.NewValue;

        // Nameplate dispatch is keyboard-only (a concrete key, or modifiers alone); a mouse, wheel or
        // controller binding could never fire here, so it must not overwrite an existing assignment.
        // Empty bindings (Clear) are how a hotkey is removed.
        if (value.HasMouseButton || value.WheelScroll || value.HasController)
            return;

        // We have to check for hotkey conflicts first.
        NameOverheadOption option = NameOverHeadManager.FindOptionByHotkey(value.Key, value.Alt, value.Ctrl, value.Shift);

        // If there are none, simply update the profile with the new hotkey.
        if (option == null || option == profile || value.IsEmpty)
        {
            profile.Key = value.Key;
            profile.Alt = value.Alt;
            profile.Ctrl = value.Ctrl;
            profile.Shift = value.Shift;
            return;
        }

        // Otherwise, raise a notice
        UIManager.Add(new MessageBoxGump(
                World.Instance,
                250,
                150,
                string.Format(TazLang.Get("this_key_combination_already_exists"), option.Name),
                null
            )
        );
    }

    /// <summary>
    ///     Rejects hotkey bindings the nameplate system can never trigger. Profile hotkeys are matched
    ///     against the keyboard only - a concrete key in <see cref="NameOverHeadManager.RegisterKeyDown"/>,
    ///     or held modifiers alone in <see cref="NameOverHeadManager.UpdateHeldHotkeys"/> - so a mouse,
    ///     wheel or controller capture would be saved yet never fire. Empty bindings are allowed - they
    ///     are how a hotkey is cleared.
    /// </summary>
    private static bool ValidateNameplateHotkey(HotkeyBinding binding)
    {
        if (!binding.HasMouseButton && !binding.WheelScroll && !binding.HasController)
            return true;

        GameActions.Print(
            World.Instance,
            TazLang.Get("mog_nameplates_optionstab_hotkeykeyboardonly"),
            Constants.HUE_ERROR
        );

        return false;
    }

    private static VisualContainer GetItemsBoxesPanel(NameOverheadOption profile) =>
        new(
            new VisualContainerProps { LabelText = TazLang.Get("mog_nameplates_optionstab_items") },
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_containers"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Containers
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_stackable"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Stackable
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_moveable"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Moveable
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_otheritems"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Other
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_gold"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Gold
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_lockeddown"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.LockedDown
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_immovable"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Immoveable
            )
        );

    private static VisualContainer GetCorpseBoxesPanel(NameOverheadOption profile) =>
        new(
            new VisualContainerProps { LabelText = TazLang.Get("mog_nameplates_optionstab_corpses") },
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_monster"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.MonsterCorpses
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_humanoid"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.HumanoidCorpses
            )
        );

    private static VisualContainer GetMobilesByTypeBoxesPanel(NameOverheadOption profile) =>
        new(
            new VisualContainerProps { LabelText = TazLang.Get("mog_nameplates_optionstab_mobilesbytype") },
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_humanoid"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Humanoid
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_yourfollowers"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.OwnFollowers
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_excludeyourself"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.ExcludeSelf
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_monster"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Monster
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_yourself"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Self
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_warmode"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Warmode
            )
        );

    private static VisualContainer GetMobilesByNotorietyBoxesPanel(NameOverheadOption profile) =>
        new(
            new VisualContainerProps { LabelText = TazLang.Get("mog_nameplates_optionstab_mobilesbynotoriety") },
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_innocent"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Innocent
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_attackable"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Gray
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_enemy"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Enemy
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_invulnerable"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Invulnerable
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_allied"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Ally
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_criminal"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Criminal
            ),
            OptionsFactory.CreatePropBoundBitFlagCheckBox(
                TazLang.Get("mog_nameplates_optionstab_murderer"),
                new Accessor<NameOverheadOptions>(() => profile.NameOverheadOptionFlags),
                NameOverheadOptions.Murderer
            )
        );

    #endregion Profiles

    #region General Sub-Tab

    #endregion General Sub-Tab

    internal static OptionEntry WithTooltip(OptionEntry entry, string tooltip) => new(() =>
    {
        Widget widget = entry.Render();
        widget.Tooltip = tooltip;
        return widget;
    }, entry.Search);

    internal static Accessor<T> NameplateSetting<T>(Expression<Func<T>> expression)
    {
        var accessor = new Accessor<T>(expression);
        Profile profile = ProfileManager.CurrentProfile;
        return new Accessor<T>(accessor.Get, value =>
        {
            accessor.Set(value);
            NamePlatePresets.SetCustom(profile);
        });
    }

    internal sealed class PresetSelector : ComboView
    {
        private readonly Profile _profile;
        private readonly IReadOnlyList<NamePlatePresets.Entry> _entries;
        private bool _updatingSelection;

        public PresetSelector(Profile profile)
        {
            _profile = profile;
            _entries = NamePlatePresets.GetEntries();
            MinWidth = 200;
            VerticalAlignment = VerticalAlignment.Center;
            foreach (NamePlatePresets.Entry entry in _entries)
                ListView.Widgets.Add(new Label { Text = entry.Name });

            ListView.SelectedIndex = NamePlatePresets.GetSelectedIndex(profile, _entries);
            ListView.SelectedIndexChanged += (_, _) =>
            {
                if (_updatingSelection || ListView.SelectedIndex is not int index)
                    return;

                NamePlatePresets.Apply(profile, _entries[index]);
                MainThreadQueue.EnqueueAction(RefreshOptions);
            };
        }

        protected override void OnPlacedChanged()
        {
            base.OnPlacedChanged();
            _profile.PropertyChanged -= OnProfileChanged;
            if (Desktop != null)
                _profile.PropertyChanged += OnProfileChanged;
        }

        private void OnProfileChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(Profile.NamePlatePreset) && e.PropertyName != nameof(Profile.NamePlateSavedPresetName))
                return;

            _updatingSelection = true;
            try
            {
                ListView.SelectedIndex = NamePlatePresets.GetSelectedIndex(_profile, _entries);
            }
            finally
            {
                _updatingSelection = false;
            }
        }
    }

    internal static void RefreshOptions()
    {
        OptionsWindow window = UIManager.GetGump<OptionsWindow>();
        if (window != null && !window.IsDisposed)
            window.RefreshCurrentContent();
    }
}
