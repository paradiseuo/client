// SPDX-License-Identifier: BSD-2-Clause


using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Network;
using ClassicUO.Utility;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using ClassicUO.Game.UI.MyraWindows;

namespace ClassicUO.Game.UI.Gumps
{
    public class TopBarGump : Gump
    {
        /// <summary>
        /// Shows the "More +" menu, which holds the entries players don't need: Help, Radar Map, the extra tools, and
        /// the developer windows. To bring back a single entry, move its line into the Tools or Info menu.
        /// </summary>
        private static readonly bool _showMoreMenu = false;

        private RighClickableButton XmlGumps;

        private TopBarGump(World world) : base(world, 0, 0)
        {
            CanMove = true;
            AcceptMouseInput = true;
            CanCloseWithRightClick = false;

            // little
            Add(new ResizePic(0x13BE) { Width = 30, Height = 27 }, 2);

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
            int smallWidth = 50;
            ref readonly Renderer.SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(0x098B);
            if (gumpInfo.Texture != null)
            {
                smallWidth = gumpInfo.UV.Width;
            }

            int largeWidth = 100;

            gumpInfo = ref Client.Game.UO.Gumps.GetGump(0x098D);
            if (gumpInfo.Texture != null)
            {
                largeWidth = gumpInfo.UV.Width;
            }

            int[][] textTable =
            {
                new[] { 1, (int) Buttons.Paperdoll },
                new[] { 1, (int) Buttons.Status },
                new[] { 1, (int) Buttons.Inventory },
                new[] { 1, (int) Buttons.Buffs },
                new[] { 1, (int) Buttons.Journal },
            };

            ClilocLoader cliloc = Client.Game.UO.FileManager.Clilocs;

            string[] texts =
            {
                TazLang.Get("topbargump_paperdoll", "Paperdoll"),
                TazLang.Get("topbargump_status", "Status"),
                cliloc.GetString(3000431, TazLang.Get("inventory")),
                TazLang.Get("topbargump_buffs", "Buffs"),
                cliloc.GetString(3000129, TazLang.Get("journal")),
            };

            ResizePic background;

            Add(background = new ResizePic(0x13BE) { Height = 27 }, 1);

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

            RighClickableButton journalButton = null;

            for (int i = 0; i < textTable.Length; i++)
            {
                ushort graphic = (ushort)(textTable[i][0] != 0 ? 0x098D : 0x098B);

                RighClickableButton button = new RighClickableButton(
                    textTable[i][1],
                    graphic,
                    graphic,
                    graphic,
                    texts[i],
                    1,
                    true,
                    0,
                    0x0036
                )
                {
                    ButtonAction = ButtonAction.Activate,
                    X = startX,
                    Y = 1,
                    FontCenter = true
                };

                Add(button, 1);

                if (textTable[i][1] == (int)Buttons.Journal)
                {
                    journalButton = button;
                }

                startX += (textTable[i][0] != 0 ? largeWidth : smallWidth) + 1;
                background.Width = startX;
            }

            if (journalButton != null)
            {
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
            }

            AddActionButton(
                ref startX,
                largeWidth,
                TazLang.Get("topbargump_map", "Map"),
                () => GameActions.OpenWorldMap(World)
            );
            AddMenuButton(ref startX, largeWidth, TazLang.Get("topbargump_tools", "Tools"), BuildToolsMenu());
            AddMenuButton(ref startX, largeWidth, TazLang.Get("topbargump_info", "Info"), BuildInfoMenu());

            if (_showMoreMenu)
            {
                AddMenuButton(ref startX, largeWidth, TazLang.Get("topbargump_more", "More +"), BuildMoreMenu());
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
                        1,
                        true,
                        0,
                        0x0036
                    )
                    {
                        ButtonAction = ButtonAction.Activate,
                        X = startX,
                        Y = 1,
                        FontCenter = true
                    },
                    1
                );

                XmlGumps.MouseUp += (s, e) => { XmlGumps.ContextMenu?.Show(); };

                RefreshXmlGumps();

                startX += largeWidth + 1;
            }

            background.Width = startX + 1;

            //layer
            LayerOrder = UILayer.Over;
        }

        public bool IsMinimized { get; private set; }

        /// <summary>Adds a full-width bar button at <paramref name="startX"/> that runs <paramref name="onClick"/>, then advances <paramref name="startX"/>.</summary>
        /// <param name="startX">Left edge for the new button; moved past it on return.</param>
        /// <param name="width">Width of the large button graphic.</param>
        /// <param name="text">Button label.</param>
        /// <param name="onClick">Action run when the button is clicked.</param>
        private void AddActionButton(ref int startX, int width, string text, System.Action onClick)
        {
            var button = new RighClickableButton(998877, 0x098D, 0x098D, 0x098D, text, 1, true, 0, 0x0036)
            {
                ButtonAction = ButtonAction.Activate,
                X = startX,
                Y = 1,
                FontCenter = true
            };
            button.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtonType.Left)
                    onClick();
            };
            Add(button, 1);
            startX += width + 1;
        }

        /// <summary>Adds a full-width bar button that opens <paramref name="menu"/>, then advances <paramref name="startX"/>.</summary>
        /// <param name="startX">Left edge for the new button; moved past it on return.</param>
        /// <param name="width">Width of the large button graphic.</param>
        /// <param name="text">Button label.</param>
        /// <param name="menu">Menu shown when the button is clicked.</param>
        private void AddMenuButton(ref int startX, int width, string text, ContextMenuControl menu) =>
            AddActionButton(ref startX, width, text, menu.Show);

        private ContextMenuControl BuildToolsMenu()
        {
            var menu = new ContextMenuControl(this);
            menu.Add(TazLang.Get("topbargump_loothelper", "Loot Helper"), () => UIManager.Add(new NearbyLootGump(World)));
            menu.Add(TazLang.Get("topbargump_assistant", "Automation"), AssistantWindow.Show);
            menu.Add(TazLang.Get("topbargump_macros", "Macros"), ScriptManagerWindow.Show);
            menu.Add(TazLang.Get("topbargump_actionbars", "Action Bars"), PromptNewActionBar);
            menu.Add(TazLang.Get("topbargump_objectlookup", "Object Lookup"), TargetObjectLookup);

            return menu;
        }

        private ContextMenuControl BuildInfoMenu()
        {
            var menu = new ContextMenuControl(this);
            menu.Add(TazLang.Get("topbargump_fps", "FPS"), ToggleDebugGump);
            menu.Add(TazLang.Get("topbargump_ping", "Ping"), ToggleNetworkStatsGump);
            menu.Add(TazLang.Get("topbargump_togglenameplates", "Nameplates"), () => World.NameOverHeadManager.ToggleOverheads());
            menu.Add(TazLang.Get("topbargump_commandsentry", "Commands"), () => UIManager.Add(new CommandsGump(World)));

            return menu;
        }

        private ContextMenuControl BuildMoreMenu()
        {
            var menu = new ContextMenuControl(this);
            menu.Add(Client.Game.UO.FileManager.Clilocs.GetString(3000134, TazLang.Get("help")), () => GameActions.RequestHelp());
            menu.Add(TazLang.Get("topbargump_radarmap", "Radar Map"), () => GameActions.OpenMiniMap(World));

            var submenu = new ContextMenuItemEntry(TazLang.Get("topbargump_tools", "Tools"));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_spellquickcast", "Spell quick cast"), () => { UIManager.Add(new SpellQuickSearch(World, 200, 200, (sp) => {if (sp != null) GameActions.CastSpell(sp.ID);})); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_openboatcontrol", "Open boat control"), () => { UIManager.Add(new BoatControl(World) { X = 200, Y = 200 }); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("healthbarcollector_title", "Healthbar Collector"), () => { UIManager.Add(new HealthbarCollectorGump(World) { X = 100, Y = 100 }); }));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_gumppositions", "Gump Positions"), MyraWindows.GumpPositionManagerWindow.Show));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_xmleditor", "XML Gump Editor"), () => XmlGumpEditorWindow.Show(World)));
            submenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_retrievegumps", "Retrieve gumps"), () =>
            {
                for (LinkedListNode<IGui> last = UIManager.Gumps.Last; last != null; last = last.Previous)
                {
                    IGui c = last.Value;

                    if (c.IsDisposed)
                        continue;

                    switch (c)
                    {
                        case Gump g:
                            g.SetInScreen();
                            break;
                        case MyraControl m:
                            m.SetInScreen();
                            break;
                    }
                }
            }));
            menu.Add(submenu);

            var devSubmenu = new ContextMenuItemEntry(TazLang.Get("topbargump_developer", "Developer"));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_tinkerer", "Tinkerer"), TinkererWindow.Show));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_profiler", "Profiler"), MyraWindows.ProfilerWindow.Show));
            devSubmenu.Add(new ContextMenuItemEntry(TazLang.Get("topbargump_loghistory", "Log History"), MyraWindows.LogHistoryWindow.Show));
            menu.Add(devSubmenu);

            return menu;
        }

        private void PromptNewActionBar() =>
            new PromptPopupWindow(
                TazLang.Get("actionbar_newtitle", "New action bar"),
                TazLang.Get("actionbar_newmessage", "Name for the new action bar:"),
                name => ActionBarGump.Create(World, name),
                TazLang.Get("uicommons_create", "Create"),
                TazLang.Get("uicommons_cancel", "Cancel")
            );

        private void TargetObjectLookup()
        {
            if (World.TargetManager.IsTargeting)
            {
                World.TargetManager.CancelTarget();
            }

            World.TargetManager.SetTargeting(CursorTarget.SetTargetClientSide, CursorType.Target, TargetType.Neutral);
        }

        private void ToggleDebugGump()
        {
            DebugGump debugGump = UIManager.GetGump<DebugGump>();

            if (debugGump == null)
            {
                UIManager.Add(new DebugGump(World, 100, 100));
            }
            else
            {
                debugGump.IsVisible = !debugGump.IsVisible;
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
            else
            {
                netStatsGump.IsVisible = !netStatsGump.IsVisible;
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

                ProfileManager.CurrentProfile.TopbarGumpPosition = Location;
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
            ProfileManager.CurrentProfile.TopbarGumpPosition = Location;
        }

        public override void OnButtonClick(int buttonID)
        {
            switch ((Buttons)buttonID)
            {
                case Buttons.Paperdoll:
                    GameActions.OpenPaperdoll(World, World.Player);

                    break;

                case Buttons.Status:
                    GameActions.ShowStatusWindow(World);

                    break;

                case Buttons.Inventory:
                    GameActions.OpenBackpack(World);

                    break;

                case Buttons.Buffs:
                    GameActions.OpenBuffBar(World);

                    break;

                case Buttons.Journal:
                    GameActions.OpenJournal(World);

                    break;

            }
        }

        private enum Buttons
        {
            Paperdoll,
            Inventory,
            Journal,
            Chat,
            Help,
            WorldMap,
            Info,
            Debug,
            NetStats,
            UOStore,
            Buffs,
            Status,
        }

        private class RighClickableButton : Button
        {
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

            public override void OnMouseUp(int x, int y, MouseButtonType button)
            {
                base.OnMouseUp(x, y, button);
                Parent?.InvokeMouseUp(new Point(x, y), button);
            }
        }
    }
}
