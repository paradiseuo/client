// SPDX-License-Identifier: BSD-2-Clause


using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Network;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using ClassicUO.Game.UI.MyraWindows;
using OptionsWindow = ClassicUO.Game.UI.MyraWindows.Options.OptionsWindow;

namespace ClassicUO.Game.UI.Gumps
{
    public class TopBarGump : Gump
    {
        /// <summary>
        /// Shows the "More +" menu, which holds the entries players don't need: Radar Map, the extra tools, and
        /// the developer windows. To bring one back, give it its own button.
        /// </summary>
        private static readonly bool _showMoreMenu = false;

        private const byte LABEL_FONT = 1;

        /// <summary>How bright the label's hue is, the same as <see cref="RenderedText" /> uses.</summary>
        private const byte LABEL_CELL = 30;

        /// <summary>Space on each side of a button's label.</summary>
        private const int LABEL_PADDING = 10;

        /// <summary>Space between buttons.</summary>
        private const int BUTTON_GAP = 5;

        private const int BAR_HEIGHT = 27;

        /// <summary>Where buttons sit in the bar. Their picture is 21 pixels tall, below one empty row.</summary>
        private const int BUTTON_Y = 2;

        /// <summary>How far the bar's stone is darkened, from 0 to 1.</summary>
        private const float BAR_SHADE = 0.7f;

        /// <summary>Gold, for the character: from the paperdoll to the journal.</summary>
        private const ushort CHARACTER_HUE = 0x0035;

        /// <summary>Light blue, for the map and the tools that help with playing.</summary>
        private const ushort TOOLS_HUE = 0x005A;

        /// <summary>Green, for the client itself: its readouts, hotkeys, help, options, and quitting.</summary>
        private const ushort CLIENT_HUE = 0x0044;

        /// <summary>Nearly white, so it stands out from all three colors.</summary>
        private const ushort LABEL_HOVER_HUE = 0x0481;

        /// <summary>
        /// The letters of a label with none that hang below the line. Every label is as high as this one, so they stay level.
        /// </summary>
        private readonly Rectangle _capitalInk = MeasureInk("S");

        /// <summary>How often the FPS and ping buttons change, in milliseconds, slow enough to read.</summary>
        private const int READOUT_INTERVAL = 500;

        private readonly RighClickableButton _fpsButton;
        private readonly RighClickableButton _pingButton;
        private uint _nextReadout;

        private RighClickableButton XmlGumps;

        private TopBarGump(World world) : base(world, 0, 0)
        {
            CanMove = true;
            AcceptMouseInput = true;
            CanCloseWithRightClick = false;

            // little
            Add(new ResizePic(0x13BE) { Width = 30, Height = BAR_HEIGHT }, 2);
            Add(new AlphaBlendControl(BAR_SHADE) { Width = 30, Height = BAR_HEIGHT }, 2);

            Add(
                new Button(0, 0x15A1, 0x15A1, 0x15A1)
                {
                    X = 5,
                    Y = 3,
                    ToPage = 1
                },
                2
            );

            // big
            ClilocLoader cliloc = Client.Game.UO.FileManager.Clilocs;
            ResizePic background;

            Add(background = new ResizePic(0x13BE) { Height = BAR_HEIGHT }, 1);

            AlphaBlendControl shade;
            Add(shade = new AlphaBlendControl(BAR_SHADE) { Height = BAR_HEIGHT }, 1);

            Add(
                new Button(0, 0x15A4, 0x15A4, 0x15A4)
                {
                    X = 5,
                    Y = 3,
                    ToPage = 2
                },
                1
            );

            int startX = 30;

            AddActionButton(ref startX, TazLang.Get("topbargump_paperdoll", "Paperdoll"), TogglePaperdoll, CHARACTER_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_status", "Status"), ToggleStatus, CHARACTER_HUE);
            AddActionButton(ref startX, cliloc.GetString(3000431, TazLang.Get("inventory")), ToggleBackpack, CHARACTER_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_skills", "Skills"), ToggleSkills, CHARACTER_HUE);

            AddActionButton(ref startX, TazLang.Get("topbargump_quests", "Quests"), () => GameActions.ToggleQuestMenu(World), CHARACTER_HUE);

            RighClickableButton journalButton = AddActionButton(
                ref startX,
                cliloc.GetString(3000129, TazLang.Get("journal")),
                ToggleJournal,
                CHARACTER_HUE
            );
            journalButton.ContextMenu = new ContextMenuControl(this);
            journalButton.ContextMenu.Add(
                TazLang.Get("topbargump_openoriginaljournal", "Open original journal"),
                () => UIManager.Add(new JournalGump(world))
            );
            journalButton.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtonType.Right)
                {
                    journalButton.ContextMenu?.Show();
                }
            };

            AddActionButton(ref startX, TazLang.Get("topbargump_map", "Map"), () => Toggle(UIManager.GetGump<WorldMapGump>(), () => GameActions.OpenWorldMap(World)), TOOLS_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_looter", "Looter"), () => Toggle(UIManager.GetGump<NearbyLootGump>(), () => UIManager.Add(new NearbyLootGump(World))), TOOLS_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_scripts", "Scripts"), () => Toggle(UIManager.GetGump<ScriptManagerWindow>(), ScriptManagerWindow.Show), TOOLS_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_macros", "Macros"), () => Toggle(UIManager.GetGump<MacrosWindow>(), MacrosWindow.Show), TOOLS_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_agents", "Agents"), () => Toggle(UIManager.GetGump<AgentsWindow>(), AgentsWindow.Show), TOOLS_HUE);
            _fpsButton = AddReadoutButton(ref startX, "topbargump_fps", ToggleDebugGump, CLIENT_HUE);
            _pingButton = AddReadoutButton(ref startX, "topbargump_ping", ToggleNetworkStatsGump, CLIENT_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_hotkeys", "Hotkeys"), () => Toggle(UIManager.GetGump<HotkeysWindow>(), HotkeysWindow.Show), CLIENT_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_help", "Help"), GameActions.RequestHelp, CLIENT_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_options", "Options"), () => Toggle(UIManager.GetGump<OptionsWindow>(), () => GameActions.OpenSettings(World)), CLIENT_HUE);
            AddActionButton(ref startX, TazLang.Get("topbargump_logout", "Quit"), () => Client.Game.GetScene<GameScene>()?.RequestQuitGame(), CLIENT_HUE);

            if (_showMoreMenu)
            {
                AddMenuButton(ref startX, TazLang.Get("topbargump_more", "More +"), BuildMoreMenu());
            }

            string[] xmls = XmlGumpHandler.GetAllXmlGumps();
            if (xmls.Length > 0)
            {
                Add
                (XmlGumps =
                    new RighClickableButton
                    (
                        998877,
                        0x098D,
                        0x098D,
                        0x098D,
                        TazLang.Get("topbargump_xmlgumps", "Xml Gumps"),
                        LABEL_FONT,
                        true,
                        CLIENT_HUE,
                        LABEL_HOVER_HUE
                    )
                    {
                        ButtonAction = ButtonAction.Activate,
                        X = startX,
                        Y = BUTTON_Y,
                        FontCenter = true,
                        CaptionInk = GetLabelInk(TazLang.Get("topbargump_xmlgumps", "Xml Gumps"))
                    },
                    1
                );

                XmlGumps.MouseUp += (s, e) => { XmlGumps.ContextMenu?.Show(); };

                RefreshXmlGumps();

                startX += XmlGumps.Width + BUTTON_GAP;
            }

            background.Width = shade.Width = startX + 1;

            // A drag that starts on a button moves the bar, the same as one between buttons.
            foreach (IGui child in Children)
                child.CanMove = true;

            //layer
            LayerOrder = UILayer.Over;
        }

        public bool IsMinimized { get; private set; }

        /// <summary>
        /// Adds a bar button at <paramref name="startX"/>, just wide enough for its label, then advances
        /// <paramref name="startX"/>.
        /// </summary>
        /// <param name="startX">Left edge for the new button; moved past it on return.</param>
        /// <param name="text">Button label.</param>
        /// <param name="onClick">Action run when the button is clicked.</param>
        /// <param name="hue">Color of the label.</param>
        /// <returns>The new button.</returns>
        private RighClickableButton AddActionButton(ref int startX, string text, System.Action onClick, ushort hue)
        {
            Rectangle ink = GetLabelInk(text);
            var button = new RighClickableButton(998877, 0x098D, 0x098D, 0x098D, text, LABEL_FONT, true, hue, LABEL_HOVER_HUE)
            {
                ButtonAction = ButtonAction.Activate,
                X = startX,
                Y = BUTTON_Y,
                Width = ink.Width + LABEL_PADDING * 2,
                FontCenter = true,
                CaptionInk = ink,
                ContainsByBounds = true
            };
            button.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtonType.Left && button.MouseIsOver)
                    onClick();
            };
            Add(button, 1);
            startX += button.Width + BUTTON_GAP;

            return button;
        }

        /// <summary>
        /// Adds a bar button that shows a number, wide enough for three digits so the buttons after it hold still.
        /// </summary>
        /// <param name="startX">Left edge for the new button; moved past it on return.</param>
        /// <param name="labelKey">Language key of the label, with the number's place in it.</param>
        /// <param name="onClick">Action run when the button is clicked.</param>
        /// <param name="hue">Color of the label.</param>
        private RighClickableButton AddReadoutButton(ref int startX, string labelKey, System.Action onClick, ushort hue) =>
            AddActionButton(ref startX, TazLang.Get(labelKey, ["888"]), onClick, hue);

        private void UpdateReadouts()
        {
            if (Time.Ticks < _nextReadout)
                return;

            _nextReadout = Time.Ticks + READOUT_INTERVAL;
            NetStatistics network = AsyncNetClient.Socket.Statistics;
            string ping = network.CurrentPingSource == PingSource.Disabled
                ? "-"
                : TazLang.Get("topbargump_ping", [System.Math.Min(network.Ping, 999).ToString()]);

            SetLabel(_fpsButton, TazLang.Get("topbargump_fps", [System.Math.Min(CUOEnviroment.CurrentRefreshRate, 999).ToString()]));
            SetLabel(_pingButton, ping);
        }

        private void SetLabel(RighClickableButton button, string text)
        {
            if (button.Caption == text)
                return;

            button.Caption = text;
            button.CaptionInk = GetLabelInk(text);
        }

        /// <summary>Returns what a label is centered by: as wide as its own letters, and as high as a capital.</summary>
        private Rectangle GetLabelInk(string text)
        {
            Rectangle ink = MeasureInk(text);

            return new Rectangle(ink.X, _capitalInk.Y, ink.Width, _capitalInk.Height);
        }

        /// <summary>Finds the letters within the picture of a label, without the empty space around them.</summary>
        private static Rectangle MeasureInk(string text)
        {
            FontsLoader.FontInfo picture = Client.Game.UO.FileManager.Fonts.GenerateUnicode(
                LABEL_FONT, text, LABEL_HOVER_HUE, LABEL_CELL, 0, TEXT_ALIGN_TYPE.TS_LEFT, 0, false, 0
            );

            if (picture.Data == null)
                return Rectangle.Empty;

            int left = picture.Width, top = picture.Height, right = -1, bottom = -1;

            for (int i = 0; i < picture.Width * picture.Height; i++)
            {
                if (picture.Data[i] == 0)
                    continue;

                left = System.Math.Min(left, i % picture.Width);
                right = System.Math.Max(right, i % picture.Width);
                top = System.Math.Min(top, i / picture.Width);
                bottom = i / picture.Width;
            }

            return right < 0 ? Rectangle.Empty : new Rectangle(left, top, right - left + 1, bottom - top + 1);
        }

        /// <summary>Closes a window that's open, or opens it.</summary>
        /// <param name="window">The open window, or null when it's closed.</param>
        /// <param name="open">Opens the window.</param>
        private static void Toggle(IGui window, System.Action open)
        {
            if (window == null)
                open();
            else
                window.Dispose();
        }

        // A minimized window counts as closed, so its button brings it back instead.

        private void TogglePaperdoll()
        {
            uint player = World.Player;
            IGui paperdoll = UIManager.GetGump<ModernPaperdoll>(player);

            if (paperdoll == null && UIManager.GetGump<PaperDollGump>(player) is { IsMinimized: false } standard)
                paperdoll = standard;

            Toggle(paperdoll, () => GameActions.OpenPaperdoll(World, player));
        }

        private void ToggleStatus() => Toggle(StatusGumpBase.GetStatusGump(), () => GameActions.ShowStatusWindow(World));

        private void ToggleBackpack()
        {
            if (World.Player.Backpack is not { } backpack)
                return;

            IGui window = UIManager.GetGump<GridContainer>(backpack.Serial);

            if (window == null && UIManager.GetGump<ContainerGump>(backpack.Serial) is { IsMinimized: false } container)
                window = container;

            Toggle(window, () => GameActions.OpenBackpack(World));
        }

        private void ToggleSkills()
        {
            IGui skills = UIManager.GetGump<SkillGumpAdvanced>();

            if (skills == null && UIManager.GetGump<StandardSkillsGump>() is { IsMinimized: false } standard)
                skills = standard;

            Toggle(skills, () => GameActions.OpenSkills(World));
        }

        private void ToggleJournal()
        {
            if (!GameActions.CloseAllJournals())
                GameActions.OpenJournal(World);
        }

        /// <inheritdoc/>
        public override void Update()
        {
            base.Update();

            if (!IsDisposed)
                UpdateReadouts();

            // Whatever moved it off, such as a smaller game window or an old saved spot, the bar always comes back.
            if (!IsDisposed && UIManager.DraggingControl != this)
                WindowSpots.Fit(this);
        }

        /// <inheritdoc/>
        protected override void OnDragBegin(int x, int y)
        {
            base.OnDragBegin(x, y);

            // The button a drag starts on never hears that the mouse was let go, so it would stay pressed.
            foreach (IGui child in Children)
            {
                if (child is Button button)
                    button.IsClicked = false;
            }
        }

        /// <summary>Adds a bar button that opens <paramref name="menu"/>, then advances <paramref name="startX"/>.</summary>
        /// <param name="startX">Left edge for the new button; moved past it on return.</param>
        /// <param name="text">Button label.</param>
        /// <param name="menu">Menu shown when the button is clicked.</param>
        private void AddMenuButton(ref int startX, string text, ContextMenuControl menu) =>
            AddActionButton(ref startX, text, menu.Show, CLIENT_HUE);

        private ContextMenuControl BuildMoreMenu()
        {
            var menu = new ContextMenuControl(this);
            menu.Add(TazLang.Get("topbargump_radarmap", "Radar Map"), () => GameActions.OpenMiniMap(World));

            var submenu = new ContextMenuItemEntry(TazLang.Get("topbargump_tools", "Tools"));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_spellquickcast", "Spell quick cast"), () => { UIManager.Add(new SpellQuickSearch(World, 200, 200, (sp) => {if (sp != null) GameActions.CastSpell(sp.ID);})); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_openboatcontrol", "Open boat control"), () => { UIManager.Add(new BoatControl(World) { X = 200, Y = 200 }); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("healthbarcollector_title", "Healthbar Collector"), () => { UIManager.Add(new HealthbarCollectorGump(World) { X = 100, Y = 100 }); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_gumppositions", "Gump Positions"), MyraWindows.GumpPositionManagerWindow.Show));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_xmleditor", "XML Gump Editor"), () => XmlGumpEditorWindow.Show(World)));
            menu.Add(submenu);

            var devSubmenu = new ContextMenuItemEntry(TazLang.Get("topbargump_developer", "Developer"));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_tinkerer", "Tinkerer"), TinkererWindow.Show));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_profiler", "Profiler"), MyraWindows.ProfilerWindow.Show));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_loghistory", "Log History"), MyraWindows.LogHistoryWindow.Show));
            menu.Add(devSubmenu);

            return menu;
        }

        private void ToggleDebugGump()
        {
            DebugGump debugGump = UIManager.GetGump<DebugGump>();

            if (debugGump == null)
            {
                UIManager.Add(new DebugGump(World, 100, 100));
            }
            else if (debugGump.IsVisible)
            {
                // Closed, not hidden: a hidden window is still saved as open, and comes back at the next login.
                debugGump.Dispose();
            }
            else
            {
                debugGump.IsVisible = true;
                debugGump.SetInScreen();
            }
        }

        private void ToggleNetworkStatsGump()
        {
            NetworkStatsGump netStatsGump = UIManager.GetGump<NetworkStatsGump>();

            if (netStatsGump == null)
            {
                UIManager.Add(new NetworkStatsGump(World, 100, 100));
            }
            else if (netStatsGump.IsVisible)
            {
                // Closed, not hidden: a hidden window is still saved as open, and comes back at the next login.
                netStatsGump.Dispose();
            }
            else
            {
                netStatsGump.IsVisible = true;
                netStatsGump.SetInScreen();
            }
        }

        public void RefreshXmlGumps()
        {
            XmlGumps.ContextMenu?.Dispose();
            if (XmlGumps.ContextMenu == null)
            {
                XmlGumps.ContextMenu = new ContextMenuControl(this);
            }

            string[] xmls = XmlGumpHandler.GetAllXmlGumps();

            ContextMenuItemEntry ci = null;
            foreach (string xml in xmls)
            {
                XmlGumps.ContextMenu.Add(ci = new ContextMenuItemEntry(xml, () =>
                {
                    if (Keyboard.Ctrl)
                    {
                        if (ProfileManager.CurrentProfile.AutoOpenXmlGumps.Contains(xml))
                        {
                            ProfileManager.CurrentProfile.AutoOpenXmlGumps.Remove(xml);
                        }
                        else
                        {
                            ProfileManager.CurrentProfile.AutoOpenXmlGumps.Add(xml);
                        }
                    }
                    else
                    {
                        UIManager.Add(XmlGumpHandler.CreateGumpFromFile(World, System.IO.Path.Combine(XmlGumpHandler.XmlGumpPath, xml + ".xml")));
                    }
                    RefreshXmlGumps();
                }, false, ProfileManager.CurrentProfile.AutoOpenXmlGumps.Contains(xml)));
            }

            var editor = new ContextMenuItemEntry(TazLang.Get("topbargump_xmleditor", "XML Gump Editor"), () => XmlGumpEditorWindow.Show(World));
            XmlGumps.ContextMenu.Add(editor);

            var reload = new ContextMenuItemEntry(TazLang.Get("topbargump_reload", "Reload"), RefreshXmlGumps);
            XmlGumps.ContextMenu.Add(reload);
        }

        public static void Create(World world)
        {
            TopBarGump gump = UIManager.GetGump<TopBarGump>();

            if (gump == null)
            {
                if (
                    ProfileManager.CurrentProfile.TopbarGumpPosition.X < 0
                    || ProfileManager.CurrentProfile.TopbarGumpPosition.Y < 0
                )
                {
                    ProfileManager.CurrentProfile.TopbarGumpPosition = Point.Zero;
                }

                UIManager.Add(
                    gump = new TopBarGump(world)
                    {
                        X = ProfileManager.CurrentProfile.TopbarGumpPosition.X,
                        Y = ProfileManager.CurrentProfile.TopbarGumpPosition.Y
                    }
                );

                if (ProfileManager.CurrentProfile.TopbarGumpIsMinimized)
                {
                    gump.ChangePage(2);
                }
            }
            else
            {
                Log.Error(TazLang.Get("top_bar_gump_already_exists"));
            }
        }

        public override void OnMouseUp(int x, int y, MouseButtonType button)
        {
            if (button == MouseButtonType.Right && (X != 0 || Y != 0))
            {
                X = 0;
                Y = 0;

                ProfileManager.CurrentProfile.TopbarGumpPosition = Home;
            }
        }

        public override void OnPageChanged()
        {
            ProfileManager.CurrentProfile.TopbarGumpIsMinimized = IsMinimized = ActivePage == 2;
            WantUpdateSize = true;
        }

        protected override void OnDragEnd(int x, int y)
        {
            base.OnDragEnd(x, y);
            ProfileManager.CurrentProfile.TopbarGumpPosition = Home;
        }

        /// <summary>Does nothing: each button runs its own action when it's clicked.</summary>
        public override void OnButtonClick(int buttonID) { }

        private class RighClickableButton : Button
        {
            /// <summary>Thickness of the art's gold frame on the top, and on the other three sides.</summary>
            private const int FRAME_TOP = 2;
            private const int FRAME = 3;

            /// <summary>Width of the art's left and right ends, rounded corners included.</summary>
            private const int END = 8;

            private static readonly Color _backing = new(34, 28, 26);

            public RighClickableButton(
                int buttonID,
                ushort normal,
                ushort pressed,
                ushort over = 0,
                string caption = "",
                byte font = 0,
                bool isunicode = true,
                ushort normalHue = ushort.MaxValue,
                ushort hoverHue = ushort.MaxValue
            ) : base(buttonID, normal, pressed, over, caption, font, isunicode, normalHue, hoverHue)
            { }

            public RighClickableButton(List<string> parts) : base(parts) { }

            /// <summary>Stretches only the middle of the art, so the gold frame looks the same on a button of any width.</summary>
            protected override void DrawArt(UltimaBatcher2D batcher, Texture2D texture, Rectangle source, int x, int y, Vector3 hue)
            {
                var left = new Rectangle(source.X, source.Y, END, source.Height);
                var middle = new Rectangle(source.X + END, source.Y, source.Width - END * 2, source.Height);
                var right = new Rectangle(source.Right - END, source.Y, END, source.Height);

                batcher.Draw(texture, new Rectangle(x, y, END, Height), left, hue);
                batcher.Draw(texture, new Rectangle(x + END, y, Width - END * 2, Height), middle, hue);
                batcher.Draw(texture, new Rectangle(x + Width - END, y, END, Height), right, hue);
            }

            /// <summary>Covers the art's marble with a plain dark color, so the label is easy to read.</summary>
            protected override void DrawBehindCaption(UltimaBatcher2D batcher, int x, int y) =>
                batcher.Draw
                (
                    SolidColorTextureCache.GetTexture(_backing),
                    new Rectangle(x + FRAME, y + FRAME_TOP, Width - FRAME * 2, Height - FRAME_TOP - FRAME),
                    ShaderHueTranslator.GetHueVector(0, false, Alpha)
                );

            public override void OnMouseUp(int x, int y, MouseButtonType button)
            {
                base.OnMouseUp(x, y, button);
                Parent?.InvokeMouseUp(new Point(x, y), button);
            }
        }
    }
}
