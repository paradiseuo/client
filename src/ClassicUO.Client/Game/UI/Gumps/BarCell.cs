// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows;
using ClassicUO.Input;
using ClassicUO.LegionScripting;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Gumps
{
    /// <summary>
    /// The owning gump of a set of <see cref="BarCell"/>s: supplies the world, the cell's position and
    /// its hotkey binding, so one cell implementation can serve the counter bar and every action bar.
    /// </summary>
    public interface IBarCellHost
    {
        /// <summary>The owning gump (used as the context-menu owner and world source).</summary>
        Gump OwnerGump { get; }

        /// <summary>Position of <paramref name="cell"/> among the gump's cells, matching save order and hotkey ids.</summary>
        int IndexOf(BarCell cell);

        /// <summary>Current binding for the cell at <paramref name="index"/>, or an empty binding when unset.</summary>
        HotkeyBinding GetCellHotkey(int index);

        /// <summary>Registers (or clears) the hotkey binding for the cell at <paramref name="index"/>.</summary>
        void SetCellHotkey(int index, HotkeyBinding binding);
    }

    /// <summary>
    /// A single slot shared by the counter bar and the action bars: shows an item counter or an action
    /// icon, and handles use, drag-drop, its context menu and its hotkey. The owning gump supplies the
    /// world/hotkey plumbing through <see cref="IBarCellHost"/> and may add its own context-menu items.
    /// </summary>
    public class BarCell : Control
    {
        private int _amount;
        private readonly ImageWithText _image;
        private uint _time;
        private const uint HIGHLIGHT_DURATION = 1000;
        private const uint HOTKEY_FLASH_DURATION = 500;
        private const ushort SCRIPT_RUNNING_HUE = 0x0044;
        private const int SPELLS_PER_CIRCLE = 8;
        private uint _endHighlight;
        private uint _hotkeyFlashEnd;
        private bool _highlight;
        private readonly Gump _gump;
        private readonly IBarCellHost _host;
        private readonly Label _hotkeyLabel;

        private CounterBarSlot _slot = CounterBarSlot.Empty();
        public BarCell(IBarCellHost host, int x, int y, int w, int h)
        {
            _host = host;
            _gump = host.OwnerGump;

            AcceptMouseInput = true;
            WantUpdateSize = false;
            CanMove = true;
            CanCloseWithRightClick = false;

            X = x;
            Y = y;
            Width = w;
            Height = h;

            _image = new ImageWithText();
            Add(_image);

            // Optional keybind label shown at the top of the cell (hidden until a hotkey is set and the option is on).
            Add(_hotkeyLabel = new Label(string.Empty, true, 0x35, 0, 1, FontStyle.BlackBorder)
            {
                X = 2,
                Y = 1,
                AcceptMouseInput = false,
                IsVisible = false
            });
        }

        /// <summary>
        /// Builds the cell's menu. It's rebuilt on every right-click, so it lists new macros and outfits, and only has
        /// entries that can do something.
        /// </summary>
        private ContextMenuControl BuildMenu()
        {
            var menu = new ContextMenuControl(_gump);

            menu.Add(TazLang.Get("spellbar_setspell"), ListCircles());
            menu.Add(TazLang.Get("spellbar_setskill"), ListSkills());
            AddIfAny(menu, TazLang.Get("spellbar_setmacro"), ListMacros());
            menu.Add(TazLang.Get("actionbar_setscript", "Set script"), ListScripts());
            AddIfAny(menu, TazLang.Get("counterbar_setdressagent"), ListOutfits());
            menu.Add(TazLang.Get("counterbar_sethotkey"), SetHotkey);
            menu.Add(TazLang.Get("counterbar_setcellcolor"), () => RGBColorPickerGump.Open(CellColor, SetCellColor));

            if (HasAction || Graphic != 0)
                menu.Add(TazLang.Get("counterbar_clearcell"), RemoveItem);

            AddBarEntries(menu);

            return menu;
        }

        /// <summary>Adds the settings of the whole bar below the cell's own.</summary>
        /// <param name="menu">The cell's menu.</param>
        protected virtual void AddBarEntries(ContextMenuControl menu) { }

        private static void AddIfAny(ContextMenuControl menu, string text, List<ContextMenuItemEntry> entries)
        {
            if (entries.Count > 0)
                menu.Add(text, entries);
        }

        /// <summary>Refreshes the keybind labels on every open counter/action bar after the toggle changed.</summary>
        internal static void RefreshAllHotkeyLabels()
        {
            foreach (IGui gui in UIManager.Gumps)
            {
                switch (gui)
                {
                    case CounterBarGump counter:
                        counter.RefreshHotkeyLabels();
                        break;

                    case ActionBarGump action:
                        action.RefreshHotkeyLabels();
                        break;
                }
            }
        }

        public ushort Graphic { get; private set; }

        public ushort Hue { get; private set; }

        /// <summary>Color of the cell's border; the default is the gray outline used by every bar.</summary>
        public static readonly Color DefaultCellColor = Color.Gray;

        /// <summary>Border color for this cell; defaults to <see cref="DefaultCellColor"/>.</summary>
        public Color CellColor { get; private set; } = DefaultCellColor;

        /// <summary>Sets this cell's border color (see <see cref="CellColor"/>).</summary>
        public void SetCellColor(Color color) => CellColor = color;

        /// <summary>The action assigned to this cell, or an empty slot for a plain item counter.</summary>
        public CounterBarSlot Slot => _slot;

        /// <summary>True when this cell holds an action instead of an item to count.</summary>
        public bool HasAction => _slot != null && !_slot.IsEmpty;

        public void SetGraphic(ushort graphic, ushort hue, bool isGumpIcon = false)
        {
            _image.ChangeGraphic(graphic, hue, isGumpIcon);

            if (graphic == 0)
                return;

            Graphic = graphic;
            Hue = hue;
        }

        /// <summary>Assigns an action to this cell (or clears it when the slot is empty) and refreshes its icon/label/tooltip.</summary>
        public void SetSlot(CounterBarSlot slot)
        {
            _slot = slot ?? CounterBarSlot.Empty();

            // An action slot replaces any item-counting graphic on this cell.
            _amount = 0;
            Graphic = 0;
            Hue = 0;

            RefreshSlotVisual();
        }

        /// <summary>Re-applies the cell's visual after its size changed, preserving action or item icon.</summary>
        public void OnCellResized()
        {
            if (HasAction)
                RefreshSlotVisual();
            else
                SetGraphic(Graphic, Hue);
        }

        /// <summary>Resolves the icon/label/tooltip for the currently assigned action slot.</summary>
        private void RefreshSlotVisual()
        {
            if (!HasAction)
            {
                _image.ChangeGraphic(0, 0);
                ClearTooltip();
                return;
            }

            ushort graphic = _slot.GetIconGraphic(_gump.World);
            if (graphic != 0)
            {
                // Spells, macros and abilities resolve to a gump icon; tint it red while the action
                // is active (a toggled-on weapon ability or a toggle-move spell), like the spell bar.
                _image.ChangeGraphic(graphic, _slot.GetActiveHue(_gump.World), true);
            }
            else
            {
                // Icon-less actions (and graphic-less macros) fall back to a short text label.
                _image.ChangeGraphic(0, 0, true);
                _image.SetCaption(StringHelper.AbbreviateToInitials(_slot.SlotLabel));
            }

            if (_slot.TryGetTooltip(_gump.World, out string tip) && !string.IsNullOrEmpty(tip))
                SetTooltip(tip);
            else
                ClearTooltip();
        }

        public void RemoveItem()
        {
            _image?.ChangeGraphic(0, 0);
            _image?.SetAmount(string.Empty);
            _amount = 0;
            Graphic = 0;
            Hue = 0;
            _slot = CounterBarSlot.Empty();
            ClearTooltip();
        }

        public void Use()
        {
            if (HasAction)
            {
                _slot.Activate(_gump.World);
                return;
            }

            if (Graphic == 0)
                return;

            Item backpack = _gump.World.Player.Backpack;

            if (backpack == null)
                return;

            Item item = backpack.FindItem(Graphic, Hue);

            if (item != null)
                GameActions.DoubleClick(_gump.World, item);
        }

        /// <summary>Opens the shared hotkey capture window to bind (or clear) a hotkey that triggers this cell.</summary>
        private void SetHotkey()
        {
            int index = _host.IndexOf(this);
            if (index < 0)
                return;

            // The universal capture window adds itself to the UI and commits on Save; the binding is
            // registered with the central hotkey system and persisted with the cell on the next gump save.
            _ = new HotkeyCaptureWindow(
                prompt: TazLang.Get("counterbar_slot", new[] { (index + 1).ToString() }),
                existing: _host.GetCellHotkey(index),
                onSaved: binding =>
                {
                    _host.SetCellHotkey(index, binding);
                    UpdateHotkeyLabel();
                });
        }

        /// <summary>Refreshes the optional keybind label from the cell's current binding and the profile toggle.</summary>
        public void UpdateHotkeyLabel()
        {
            if (_hotkeyLabel == null)
                return;

            int index = _host.IndexOf(this);
            HotkeyBinding binding = index >= 0 ? _host.GetCellHotkey(index) : null;
            bool hasBinding = binding is { IsEmpty: false };

            // The keybind heads the cell's tooltip regardless of the on-cell label toggle.
            TooltipPrefix = hasBinding ? $"[ {binding.Describe()} ]" : null;

            if (ProfileManager.CurrentProfile.CounterBarShowHotkeys && hasBinding)
            {
                string hotkey = binding.Describe();
                FitText(_hotkeyLabel, hotkey, ShortenHotkey(hotkey), Width);
                _hotkeyLabel.X = Math.Max(0, (Width - _hotkeyLabel.Width) / 2);
                _hotkeyLabel.Y = 1;
                _hotkeyLabel.IsVisible = true;
            }
            else
            {
                _hotkeyLabel.IsVisible = false;
            }
        }

        /// <summary>
        /// Shows a text in a label, or a shorter one when it's too wide. The size never changes, since the UO font is
        /// made of whole pixels and any other size drops some of them or draws them twice.
        /// </summary>
        /// <param name="label">The label.</param>
        /// <param name="text">The text to show when it fits.</param>
        /// <param name="shortText">The text to show otherwise, cut at the end if it's still too wide.</param>
        /// <param name="space">The width the text has to fit in.</param>
        private static void FitText(Label label, string text, string shortText, int space)
        {
            label.Text = text;

            if (label.Width <= space)
                return;

            label.Text = shortText;

            while (label.Width > space && label.Text.Length > 1)
                label.Text = label.Text[..^1];
        }

        /// <summary>Shortens a hotkey's modifiers to a letter each, so "Ctrl + Shift + F1" becomes "CSF1".</summary>
        private static string ShortenHotkey(string hotkey)
        {
            string letters = hotkey.Replace("Ctrl", "C").Replace("Shift", "S").Replace("Alt", "A").Replace(" ", string.Empty);

            // The last character may be the plus key itself.
            return letters.Length > 1 ? letters[..^1].Replace("+", string.Empty) + letters[^1] : letters;
        }

        /// <summary>Triggers the cell from its hotkey: shows a brief warn-colored flash, then performs the action.</summary>
        public void ActivateFromHotkey()
        {
            _hotkeyFlashEnd = Time.Ticks + HOTKEY_FLASH_DURATION;
            Use();
        }

        /// <summary>Lists the circles of Magery, each holding its spells.</summary>
        private List<ContextMenuItemEntry> ListCircles()
        {
            var circles = new List<ContextMenuItemEntry>();

            foreach (string name in SpellsMagery.CircleNames)
                circles.Add(new ContextMenuItemEntry(name));

            foreach ((int number, SpellDefinition spell) in SpellsMagery.GetAllSpells)
            {
                int circle = (number - 1) / SPELLS_PER_CIRCLE;

                if (circle >= 0 && circle < circles.Count)
                    circles[circle].Add(new ContextMenuItemEntry(spell.GetLocalizedName(), () => SetSlot(CounterBarSlot.FromSpell(spell))));
            }

            return circles;
        }

        /// <summary>Lists the macros made in the Macros window.</summary>
        private List<ContextMenuItemEntry> ListMacros()
        {
            var list = new List<ContextMenuItemEntry>();

            foreach (Macro macro in _gump.World.Macros.GetAllMacros())
                list.Add(new ContextMenuItemEntry(macro.Name, () => SetSlot(CounterBarSlot.FromMacro(macro))));

            return list;
        }

        /// <summary>Lists the shared scripts in the same groups as the Scripts window, then the player's own.</summary>
        private List<ContextMenuItemEntry> ListScripts()
        {
            var list = new List<ContextMenuItemEntry>();

            if (ScriptLibrary.Entries is { } shared)
            {
                (List<(string Name, List<LibraryEntry> Entries)> skills, List<(string Name, List<LibraryEntry> Entries)> others) =
                    LibraryCategories.Sort(shared);

                if (skills.Count > 0)
                    list.Add(new ContextMenuItemEntry(TazLang.Get("scriptlibrary_skill_training", "Skill Training")) { Items = ListCategories(skills) });

                list.AddRange(ListCategories(others));
            }

            var own = new ContextMenuItemEntry(TazLang.Get("scriptmanager_nogroup", "My Scripts"));

            // By path, so two with the same name can be told apart.
            foreach (ScriptFile script in ClassicUO.LegionScripting.LegionScripting.LoadedScripts)
                own.Add(new ContextMenuItemEntry(script.RelativePath, () => SetSlot(CounterBarSlot.FromScript(script))));

            if (own.Items.Count > 0)
                list.Add(own);

            if (list.Count == 0)
            {
                ScriptLibrary.Preload();
                list.Add(new ContextMenuItemEntry(TazLang.Get("scriptlibrary_loading", "Loading scripts...")));
            }

            return list;
        }

        private List<ContextMenuItemEntry> ListCategories(List<(string Name, List<LibraryEntry> Entries)> categories)
        {
            var list = new List<ContextMenuItemEntry>();

            foreach ((string name, List<LibraryEntry> entries) in categories)
            {
                var category = new ContextMenuItemEntry(name);

                foreach (LibraryEntry entry in entries)
                    category.Add(new ContextMenuItemEntry(entry.Name, () => SetSlot(CounterBarSlot.FromLibrary(entry))));

                list.Add(category);
            }

            return list;
        }

        /// <summary>Lists the skills the character has any of, then the rest under Others.</summary>
        private List<ContextMenuItemEntry> ListSkills()
        {
            var list = new List<ContextMenuItemEntry>();
            var others = new ContextMenuItemEntry(TazLang.Get("actionbar_otherskills", "Others"));
            Skill[] known = _gump.World.Player?.Skills ?? [];

            // Only skills that have a usable action can be invoked.
            foreach (var skill in Client.Game.UO.FileManager.Skills.SortedSkills)
            {
                if (!skill.HasAction)
                    continue;

                var entry = new ContextMenuItemEntry(skill.Name, () => SetSlot(CounterBarSlot.FromSkill(skill.Index)));

                // The real skill, without what items add to it.
                if (skill.Index < known.Length && known[skill.Index]?.BaseFixed > 0)
                    list.Add(entry);
                else
                    others.Add(entry);
            }

            if (others.Items.Count > 0)
                list.Add(others);

            return list;
        }

        private List<ContextMenuItemEntry> ListOutfits()
        {
            var list = new List<ContextMenuItemEntry>();

            foreach (DressConfig config in DressAgentManager.Instance.CurrentPlayerConfigs)
            {
                if (config == null)
                    continue;

                var outfit = new ContextMenuItemEntry(config.Name ?? string.Empty);
                outfit.Add(new ContextMenuItemEntry(TazLang.Get("dressagent_dress", "Dress"), () => SetSlot(CounterBarSlot.FromDressAgent(config, false))));
                outfit.Add(new ContextMenuItemEntry(TazLang.Get("dressagent_undress", "Undress"), () => SetSlot(CounterBarSlot.FromDressAgent(config, true))));
                list.Add(outfit);
            }

            return list;
        }

        /// <summary>Ctrl+Alt+click toggles the owning gump's lock. Overridable so a host can also persist the state.</summary>
        protected virtual void ToggleLock(Gump gump) => gump.IsLocked = !gump.IsLocked;

        public override void OnMouseUp(int x, int y, MouseButtonType button)
        {
            if (button == MouseButtonType.Right)
                ContextMenu = BuildMenu();

            if (button == MouseButtonType.Left)
            {
                if (Keyboard.Alt && Keyboard.Ctrl && Parent is Gump pg)
                    ToggleLock(pg);

                if (Client.Game.UO.GameCursor.ItemHold.Enabled)
                {
                    // Dropping an item onto the cell turns it back into a plain item counter.
                    _slot = CounterBarSlot.Empty();
                    ClearTooltip();

                    SetGraphic(
                        Client.Game.UO.GameCursor.ItemHold.Graphic,
                        Client.Game.UO.GameCursor.ItemHold.Hue
                    );

                    GameActions.DropItem(
                        Client.Game.UO.GameCursor.ItemHold.Serial,
                        Client.Game.UO.GameCursor.ItemHold.X,
                        Client.Game.UO.GameCursor.ItemHold.Y,
                        0,
                        Client.Game.UO.GameCursor.ItemHold.Container
                    );
                }
                else if (ProfileManager.GlobalSettings.SingleClickIconUse)
                {
                    Use();
                    return;
                }
            }
            else if (button == MouseButtonType.Right && Keyboard.Alt && (Graphic != 0 || HasAction))
            {
                RemoveItem();

                return;
            }

            base.OnMouseUp(x, y, button);
        }

        public override bool OnMouseDoubleClick(int x, int y, MouseButtonType button)
        {
            if (button == MouseButtonType.Left && !ProfileManager.GlobalSettings.SingleClickIconUse)
                Use();

            return true;
        }

        public override void PreDraw()
        {
            base.PreDraw();

            if (Parent != null && Parent.IsEnabled && _time < Time.Ticks)
            {
                _time = Time.Ticks + 100;

                if (HasAction)
                {
                    // Ability slots follow the equipped weapon, so keep the icon/label/tooltip current.
                    RefreshSlotVisual();
                    return;
                }

                if (Graphic == 0)
                {
                    _image.SetAmount(string.Empty);
                }
                else
                {
                    _amount = 0;

                    for (
                        var item = (Item)_gump.World.Player.Items;
                        item != null;
                        item = (Item)item.Next
                    )
                    {
                        if (
                            item.ItemData.IsContainer
                            && !item.IsEmpty
                            && item.Layer >= Layer.OneHanded
                            && item.Layer <= Layer.Legs
                        )
                        {
                            GetAmount(item, Graphic, Hue, ref _amount);
                        }
                    }

                    if (ProfileManager.CurrentProfile.CounterBarDisplayAbbreviatedAmount)
                    {
                        if (_amount >= ProfileManager.CurrentProfile.CounterBarAbbreviatedAmount)
                        {
                            _image.SetAmount(StringHelper.IntToAbbreviatedString(_amount));
                            return;
                        }
                    }

                    if (ProfileManager.CurrentProfile.CounterBarHighlightOnUse)
                    {
                        if (int.TryParse(_image.GetText(), out int cAmt) && cAmt > _amount)
                        {
                            _highlight = true;
                            _endHighlight = Time.Ticks + HIGHLIGHT_DURATION;
                        }
                    }

                    _image.SetAmount(_amount.ToString());
                }
            }
        }

        private void GetAmount(Item parent, ushort graphic, ushort hue, ref int amount)
        {
            if (parent == null)
                return;

            for (LinkedObject i = parent.Items; i != null; i = i.Next)
            {
                var item = (Item)i;

                GetAmount(item, graphic, hue, ref amount);

                if (item.Graphic == graphic && item.Hue == hue && item.Exists)
                {
                    amount += item.Amount;
                    SetTooltip(item);
                }
            }
        }

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            // Tint the cell green while a script slot is running, matching the spell bar.
            if (_slot != null && _slot.IsScriptRunning)
            {
                Vector3 runningHue = ShaderHueTranslator.GetHueVector(SCRIPT_RUNNING_HUE, false, 0.5f);
                batcher.Draw(SolidColorTextureCache.GetTexture(Color.Green), new Rectangle(x, y, Width, Height), runningHue);
            }

            base.Draw(batcher, x, y);

            Texture2D color = SolidColorTextureCache.GetTexture(
                MouseIsOver
                    ? Color.Yellow
                    : ProfileManager.CurrentProfile.CounterBarHighlightOnAmount
                    && _amount < ProfileManager.CurrentProfile.CounterBarHighlightAmount
                    && Graphic != 0
                        ? Color.Red
                        : CellColor
            );

            Vector3 hueVector = ShaderHueTranslator.GetHueVector(0);

            if (_highlight && Time.Ticks > _endHighlight)
                _highlight = false;

            if (_highlight)
            {
                hueVector.Z = ((float)_endHighlight - (float)Time.Ticks) / (float)HIGHLIGHT_DURATION;
                batcher.Draw(SolidColorTextureCache.GetTexture(Color.Yellow), new Rectangle(x, y, Width, Height), hueVector);
            }

            // Brief warn-colored flash when this cell's hotkey fires, fading out over its duration.
            if (Time.Ticks < _hotkeyFlashEnd)
            {
                Vector3 flashHue = ShaderHueTranslator.GetHueVector(0);
                flashHue.Z = (float)(_hotkeyFlashEnd - Time.Ticks) / HOTKEY_FLASH_DURATION;
                batcher.Draw(SolidColorTextureCache.GetTexture(Constants.Warn), new Rectangle(x, y, Width, Height), flashHue);
            }

            hueVector.Z = 1;

            batcher.DrawRectangle(color, x, y, Width, Height, hueVector);

            return true;
        }

        private class ImageWithText : Control
        {
            private const ushort AMOUNT_HUE = 0x0481;
            private const int AMOUNT_X = 1;

            /// <summary>Names an action that has no icon.</summary>
            private readonly Label _caption;

            /// <summary>How many of the item the player has, drawn where a grid container draws a stack's size.</summary>
            private readonly Label _amount;

            /// <summary>The count itself, which the label may show shortened.</summary>
            private string _amountText = string.Empty;
            private ushort _graphic;
            private ushort _hue;
            private bool _partial;
            private bool _isGumpGraphic;

            public ImageWithText()
            {
                CanMove = true;
                WantUpdateSize = true;
                AcceptMouseInput = false;

                Add(_caption = new Label(string.Empty, true, 0x35, 0, 1, FontStyle.BlackBorder));
                Add(_amount = new Label(string.Empty, true, AMOUNT_HUE) { X = AMOUNT_X });
            }

            public void ChangeGraphic(ushort graphic, ushort hue, bool isGumpGraphic = false)
            {
                _isGumpGraphic = isGumpGraphic;
                _caption.Text = string.Empty;

                if (graphic != 0)
                {
                    _graphic = graphic;
                    _hue = hue;
                    _partial = isGumpGraphic ? false : Client.Game.UO.FileManager.TileData.StaticData[graphic].IsPartialHue;
                }
                else
                {
                    _graphic = 0;
                }

                if (_isGumpGraphic)
                    SetAmount(string.Empty);
            }

            public override void Update()
            {
                base.Update();

                if (Parent != null)
                {
                    bool resized = Width != Parent.Width;
                    Width = Parent.Width;
                    Height = Parent.Height;

                    if (resized)
                        FitAmount();

                    _caption.X = Math.Max(0, (Width - _caption.Width) / 2);
                    _caption.Y = Height - 15;
                    _amount.Y = Height - _amount.Height;
                }
            }

            public override bool Draw(UltimaBatcher2D batcher, int x, int y)
            {
                if (_graphic != 0)
                {
                    ref readonly SpriteInfo artInfo = ref Client.Game.UO.Arts.GetArt(_graphic);
                    if (_isGumpGraphic)
                        artInfo = ref Client.Game.UO.Gumps.GetGump(_graphic);

                    if (artInfo.Texture == null)
                        return base.Draw(batcher, x, y);

                    Rectangle rect = _isGumpGraphic ? artInfo.UV : Client.Game.UO.Arts.GetRealArtBounds(_graphic);

                    Vector3 hueVector = ShaderHueTranslator.GetHueVector(_hue, _partial, 1f, _isGumpGraphic);

                    // Scale the icon to fill the cell while preserving its aspect ratio, then center it.
                    // With scaling disabled for its kind (spell/ability icons vs item counters), it only ever shrinks.
                    var originalSize = new Point(Width, Height);
                    var point = new Point();

                    bool disableScaling = _isGumpGraphic
                        ? ProfileManager.CurrentProfile.CounterBarDisableIconScaling
                        : ProfileManager.CurrentProfile.CounterBarDisableItemScaling;

                    if (rect.Width > 0 && rect.Height > 0)
                    {
                        float scale = Math.Min((float)Width / rect.Width, (float)Height / rect.Height);

                        if (disableScaling)
                            scale = Math.Min(scale, 1f);

                        originalSize.X = Math.Max(1, (int)(rect.Width * scale));
                        originalSize.Y = Math.Max(1, (int)(rect.Height * scale));

                        point.X = (Width - originalSize.X) >> 1;
                        point.Y = (Height - originalSize.Y) >> 1;
                    }

                    if (_isGumpGraphic)
                        batcher.Draw(
                            artInfo.Texture,
                            new Rectangle(x + point.X, y + point.Y, originalSize.X, originalSize.Y),
                            new Rectangle(artInfo.UV.X, artInfo.UV.Y, rect.Width, rect.Height),
                            hueVector
                        );
                    else
                        batcher.Draw(
                            artInfo.Texture,
                            new Rectangle(x + point.X, y + point.Y, originalSize.X, originalSize.Y),
                            new Rectangle(artInfo.UV.X + rect.X, artInfo.UV.Y + rect.Y, rect.Width, rect.Height),
                            hueVector
                        );
                }

                return base.Draw(batcher, x, y);
            }

            public void SetCaption(string caption) => _caption.Text = caption;

            public void SetAmount(string amount)
            {
                if (_amountText == amount)
                    return;

                _amountText = amount;
                FitAmount();
            }

            public string GetText() => _amountText;

            private void FitAmount()
            {
                string shortText = int.TryParse(_amountText, out int amount)
                    ? StringHelper.IntToAbbreviatedString(amount)
                    : _amountText;

                FitText(_amount, _amountText, shortText, Width - AMOUNT_X);
            }
        }
    }
}
