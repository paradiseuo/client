using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows;
using ClassicUO.Input;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using ClassicUO.Game.UI.Gumps.GridHighLight;
using ClassicUO.Utility;
using ClassicUO.Game.UI.Gumps.GridContainers;

namespace ClassicUO.Game.UI.Gumps
{
public partial class GridContainer : ResizableGump
    {
        #region CONSTANTS
        public const int X_SPACING = 1, Y_SPACING = 1;
        internal const int TOP_BAR_HEIGHT = 20;
        #endregion

        #region private static vars
        private static int _lastX = 100, _lastY = 100, _lastCorpseX = 100, _lastCorpseY = 100;
        public static int GridItemSize => (int)Math.Round(50 * (ProfileManager.CurrentProfile.GridContainersScale / 100f));
        private const int DEFAULT_BORDER_WIDTH = 4;
        // Per-instance so containers can't stomp each other's border width; the static size
        // helpers derive the current width from the profile via GetCurrentBorderWidth().
        private int _borderWidth = DEFAULT_BORDER_WIDTH;

        private static readonly Dictionary<BorderStyle, (int graphic, int borderSize)> _borderStyleConfig = new()
        {
            { BorderStyle.Style1, (3500, 26) },
            { BorderStyle.Style2, (5054, 12) },
            { BorderStyle.Style3, (5120, 10) },
            { BorderStyle.Style4, (9200, 7) },
            { BorderStyle.Style5, (9270, 10) },
            { BorderStyle.Style6, (9300, 4) },
            { BorderStyle.Style7, (9260, 17) }
        };
        #endregion

        #region private readonly vars
        // These UI controls are created once (in the Build* helpers invoked from the constructor)
        // and never reassigned; they are non-readonly only because they are assigned from helper
        // methods rather than inline in the constructor body.
        private AlphaBlendControl _background;
        private Label _containerNameLabel;
        private GumpPic _openRegularGump;
        private GumpPicTiled _backgroundTexture;
        private NiceButton _setLootBag;
        private readonly bool _isCorpse;
        #endregion

        #region hotkeys
        // Cached refs to the centrally-registered grid hotkeys (registered in HotKeyRegistrar) so the
        // per-frame IsPressed checks skip the registry dictionary lookup.
        private HotKeyEntry _hkMultiMove;
        private HotKeyEntry _hkAutoLoot;
        private HotKeyEntry _hkLockSlot;
        private HotKeyEntry _hkCompare;

        public bool IsMultiMove => (_hkMultiMove ??= HotKeys.Get(HotKeyRegistrar.GridMultiMoveId))?.IsPressed() ?? false;
        public bool IsAutoLoot => (_hkAutoLoot ??= HotKeys.Get(HotKeyRegistrar.GridAutoLootId))?.IsPressed() ?? false;
        public bool IsLockSlot => (_hkLockSlot ??= HotKeys.Get(HotKeyRegistrar.GridLockSlotId))?.IsPressed() ?? false;
        public bool IsCompare => (_hkCompare ??= HotKeys.Get(HotKeyRegistrar.GridCompareId))?.IsPressed() ?? false;
        public bool QuickLootThisContainer => _quickLootThisContainer;
        #endregion

        #region private vars
        private Item Container => World.Items.Get(LocalSerial);
        private int _lastGridItemSize = GridItemSize;
        private int _lastWidth, _lastHeight;
        private bool _quickLootThisContainer;
        public bool? UseOldContainerStyle;
        private bool _autoSortContainer;
        private bool _bandsDisabledForContainer;
        private bool _highlightsDisabledForContainer;
        private GridSortMode _sortMode = GridSortMode.GraphicAndHue;

        private readonly bool _skipSave;
        private readonly ushort _originalContainerItemGraphic;

        private GridScrollArea _scrollArea;
        private bool _isMinimized;
        private int _heightBeforeMinimize;

        // The window keeps to these as its contents, the scale, and the border change its size in pixels.
        private GridCells _cells = GridCells.Smallest;
        #endregion

        /// <summary>The sort modes' names, in the order of <see cref="GridSortMode"/>.</summary>
        private static string[] SortModeNames =>
        [
            TazLang.Get("gridcontainer_sort_type", "Type"),
            TazLang.Get("gridcontainer_sort_name", "Name"),
            TazLang.Get("gridcontainer_sort_slot", "Slot")
        ];

        #region save data
        private readonly GridContainerEntry _gridContainerEntry;
        #endregion

        #region public vars
        public GridContainerEntry GridContainerEntry => _gridContainerEntry;
        public readonly bool IsPlayerBackpack;
        public bool AutoSortContainer => _autoSortContainer;

        /// <summary>Per-container override that disables band layout for this container even when bands are enabled globally.</summary>
        public bool BandsDisabledForContainer => _bandsDisabledForContainer;

        /// <summary>Per-container override that suppresses grid-highlight rules in this container.</summary>
        public bool HighlightsDisabledForContainer => _highlightsDisabledForContainer;

        public GridSortMode SortMode => _sortMode;
        public readonly GridSlotManager SlotManager;
        public bool IsCorpse => _isCorpse;

        public bool IsMinimized
        {
            get => _isMinimized;
            set
            {
                if (_isMinimized != value)
                {
                    _isMinimized = value;
                    UpdateMinimizedState();
                }
            }
        }

        public int HeightBeforeMinimize => _heightBeforeMinimize;

        /// <summary>How many cells the window shows at once.</summary>
        public int CellCount => _cells.Count;
        #endregion

        #region Helper Methods
        /// <summary>
        /// Sets the visibility of all UI controls (used during minimize/maximize)
        /// </summary>
        /// <param name="visible">True to show controls, false to hide them</param>
        private void SetControlsVisibility(bool visible)
        {
            // A minimized container always shows its name, since there's nothing else to tell it by.
            if (_containerNameLabel != null) UpdateContainerNameLabel();
            if (_openRegularGump != null) _openRegularGump.IsVisible = visible;
            if (_scrollArea != null) _scrollArea.IsVisible = visible;
            if (_setLootBag != null) _setLootBag.IsVisible = visible && _isCorpse;

            if (ResizeButton != null) ResizeButton.IsVisible = visible;
        }

        /// <summary>
        /// Switches between minimized and maximized position states
        /// </summary>
        /// <param name="fromMinimized">True if switching from minimized to maximized, false otherwise</param>
        private void SwitchPositionState(bool fromMinimized)
        {
            if (_gridContainerEntry == null) return;

            // Save current position for current state
            _gridContainerEntry.SetPositionForState(X, Y, fromMinimized);

            // Load position for new state
            Point newPos = _gridContainerEntry.GetPositionForState(!fromMinimized);
            X = newPos.X;
            Y = newPos.Y;
        }

        /// <summary>
        /// Event handler for double-clicking to toggle minimize/maximize state
        /// </summary>
        private void OnMinimizeToggleDoubleClick(object sender, MouseDoubleClickEventArgs e)
        {
            if (e.Button == MouseButtonType.Left)
            {
                IsMinimized = !IsMinimized;
                e.Result = true;
            }
        }

        /// <summary>
        /// Updates both background and backgroundTexture dimensions
        /// </summary>
        private void UpdateBackgroundDimensions(int width, int height)
        {
            _background.Width = _backgroundTexture.Width = width;
            _background.Height = _backgroundTexture.Height = height;
        }

        /// <summary>
        /// Updates both background and backgroundTexture style properties (hue and alpha)
        /// </summary>
        private void UpdateBackgroundStyle(ushort hue, float alpha)
        {
            _background.Hue = _backgroundTexture.Hue = hue;
            _background.Alpha = _backgroundTexture.Alpha = alpha;
        }
        #endregion

        public GridContainer(World world, uint local, ushort originalContainerGraphic, bool? useGridStyle = null) : base(world, DefaultSize.X, DefaultSize.Y, SmallestSize.X, SmallestSize.Y, local, 0, handle: GEM_HANDLE, handlePressed: GEM_HANDLE_PRESSED)
        {
            if (Container == null || world == null || world.Player == null)
            {
                Dispose();
                return;
            }

            #region SET VARS
            _isCorpse = Container.IsCorpse || Container.Graphic == 0x0009;
            if (useGridStyle != null)
                UseOldContainerStyle = !useGridStyle;

            IsPlayerBackpack = LocalSerial == World.Player?.Backpack?.Serial;

            _gridContainerEntry = GridContainerSaveData.Instance.GetContainer(local);

            _autoSortContainer = _gridContainerEntry.AutoSort;
            _bandsDisabledForContainer = _gridContainerEntry.BandsDisabled;
            _highlightsDisabledForContainer = _gridContainerEntry.HighlightsDisabled;
            _sortMode = Enum.IsDefined((GridSortMode)_gridContainerEntry.SortMode) ? (GridSortMode)_gridContainerEntry.SortMode : GridSortMode.GraphicAndHue;

            // Load minimized state from save data
            bool loadMinimized = _gridContainerEntry.IsMinimized;

            Point lastPos = IsPlayerBackpack ? ProfileManager.CurrentProfile.BackpackGridPosition : _isCorpse ? ProfileManager.CurrentProfile.CoprseContainerPosition : _gridContainerEntry.GetPositionForState(loadMinimized);
            if (lastPos == Point.Zero || (lastPos.X == 100 && lastPos.Y == 100)) //Default positions, use last static position
            {
                lastPos.X = _lastX;
                lastPos.Y = _lastY;
            }

            Point savedSize = IsPlayerBackpack ? ProfileManager.CurrentProfile.BackpackGridSize : _gridContainerEntry.GetSize();
            if (savedSize == Point.Zero)
            {
                savedSize = DefaultSize;
            }

            _cells = CurrentFrame.Within(savedSize);

            IsLocked = IsPlayerBackpack && ProfileManager.CurrentProfile.BackPackLocked;

            _lastWidth = Width = savedSize.X;
            _lastHeight = Height = savedSize.Y;

            if (_isCorpse)
            {
                X = _lastCorpseX = lastPos.X;
                Y = _lastCorpseY = lastPos.Y;
            }
            else
            {
                X = _lastX = lastPos.X;
                Y = _lastY = lastPos.Y;
            }

            if (_isCorpse)
            {
                World.Player?.ManualOpenedCorpses.Remove(LocalSerial);
            }

            AnchorType = ProfileManager.CurrentProfile.EnableGridContainerAnchor ? ANCHOR_TYPE.NONE : ANCHOR_TYPE.DISABLED;
            _originalContainerItemGraphic = originalContainerGraphic;

            CanMove = true;
            AcceptMouseInput = true;
            #endregion

            BuildBackground();
            BuildTopBar();
            BuildScrollArea();
            BuildLootBag();
            AddControls();

            SlotManager = new GridSlotManager(world, LocalSerial, this, _scrollArea); //Must come after scroll area
            InitializeListView();

            UpdateContainerNameLabel();

            if (ShouldUseOldContainerStyle())
            {
                _skipSave = true; //Avoid unsaving item slots because they have not be set up yet
                OpenOldContainer(local);
                return;
            }

            ApplyHandleCorner();
            BuildBorder();
            ResizeWindow(savedSize);

            // Populate and lay out the grid immediately. Content updates are otherwise only
            // triggered when the server sends item packets (see ItemHelpers), so without this
            // an empty container would leave its empty slots stacked at (0,0), and switching
            // from the old container style back to the grid (where the items already exist in
            // the world and no packet arrives) would render an empty grid.
            RequestUpdateContents();

            // Apply minimized state after all controls are created
            if (loadMinimized)
            {
                // Store the current (full) height from savedSize before minimizing
                _heightBeforeMinimize = savedSize.Y > 0 ? savedSize.Y : Height;
                _isMinimized = true;
                // Don't call UpdateMinimizedState here - just apply the minimized dimensions directly
                // to avoid overwriting _heightBeforeMinimize
                ApplyMinimizedDimensions();
            }
        }

        #region Control construction
        private void BuildBackground()
        {
            _background = new AlphaBlendControl()
            {
                Width = Width - (_borderWidth * 2),
                Height = Height - (_borderWidth * 2),
                X = _borderWidth,
                Y = _borderWidth,
                Alpha = (float)ProfileManager.CurrentProfile.ContainerOpacity / 100,
                Hue = ProfileManager.CurrentProfile.Grid_UseContainerHue ? Container.Hue : ProfileManager.CurrentProfile.AltGridContainerBackgroundHue,
                AcceptMouseInput = true,
                CanMove = true
            };
            _background.MouseDoubleClick += OnMinimizeToggleDoubleClick;
            _background.MouseUp += OnBackgroundMouseUp;

            _backgroundTexture = new GumpPicTiled(0) { CanMove = true };
            _backgroundTexture.MouseDoubleClick += OnMinimizeToggleDoubleClick;
        }

        private void BuildTopBar()
        {
            _containerNameLabel = new Label(GetContainerName(), true, 0x0481, 0, ishtml: true)
            {
                X = _borderWidth,
                Y = _borderWidth,
                AcceptMouseInput = true,
                CanMove = true,
                IsVisible = false
            };
            _containerNameLabel.MouseDoubleClick += OnMinimizeToggleDoubleClick;
            _containerNameLabel.MouseUp += OnBackgroundMouseUp;

            Texture2D regularGumpIcon = Client.Game.UO.Gumps.GetGump(5839).Texture;
            _openRegularGump = new GumpPic(_background.Width - 25 - _borderWidth, _borderWidth, regularGumpIcon == null ? (ushort)1209 : (ushort)5839, 0);

            // The menu lists what's in the container, so it can't be built until there are slots to hold it.
            _openRegularGump.MouseUp += (sender, e) =>
            {
                if (e.Button == MouseButtonType.Left)
                {
                    // Rebuild every open so content-driven entries (item layers/graphics)
                    // reflect the container's current contents.
                    _openRegularGump.ContextMenu = GenContextMenu();
                    _openRegularGump.ContextMenu?.Show();
                }
            };
            _openRegularGump.MouseEnter += (sender, e) => { _openRegularGump.Graphic = regularGumpIcon == null ? (ushort)1210 : (ushort)5840; };
            _openRegularGump.MouseExit += (sender, e) => { _openRegularGump.Graphic = regularGumpIcon == null ? (ushort)1209 : (ushort)5839; };
            _openRegularGump.SetTooltip(TazLang.Get("gridcontainer_controls_tooltip_v3",
                "/c[orange]Container Options/cd\n" +
                "Ctrl + Click an item to lock it in place\n" +
                "Alt + Click an item to select it for moving\n" +
                "Alt + Double Click an item to select all like it\n" +
                "Shift + Click an item to add it to your auto loot list"));
        }

        private void BuildScrollArea()
        {
            _scrollArea = new GridScrollArea(
                _background.X,
                TOP_BAR_HEIGHT + _background.Y,
                _background.Width,
                _background.Height - TOP_BAR_HEIGHT
                );

            _scrollArea.MouseUp += ScrollArea_MouseUp;
            _scrollArea.MouseDoubleClick += (sender, e) =>
            {
                if (e.Button == MouseButtonType.Left)
                {
                    // Only toggle if clicking on empty space (not on grid items)
                    IGui clickedControl = UIManager.MouseOverControl;
                    if (clickedControl == _scrollArea)
                    {
                        OnMinimizeToggleDoubleClick(sender, e);
                    }
                }
            };
        }

        private void BuildLootBag()
        {
            _setLootBag = new NiceButton(0, Height - 20, 100, 20, ButtonAction.Default, TazLang.Get("gridcontainer_setlootbag", "Set loot bag")) { IsSelectable = false };
            _setLootBag.IsVisible = _isCorpse;
            _setLootBag.SetTooltip(TazLang.Get("gridcontainer_setlootbag_tooltip", "For double click looting only"));
            _setLootBag.MouseUp += (s, e) =>
            {
                GameActions.Print(World, TazLang.Get("target_container_to_grab_items_into"));
                World.TargetManager.SetTargeting(CursorTarget.SetGrabBag, 0, TargetType.Neutral);
            };
        }

        private void AddControls()
        {
            Add(_background);
            Add(_backgroundTexture);
            Add(_containerNameLabel);
            Add(_openRegularGump);
            Add(_scrollArea);
            Add(_setLootBag);

            // Over the rest, which reach into its corner when the border is thin.
            Add(ResizeButton);
        }
        #endregion

        /// <summary>
        ///     Checks whether the container should be opened in the 'old' style.
        ///     <br />
        ///     Container style is determined, in order, by:
        ///     <list type="number">
        ///         <item>Explicit open request (such as when clicking the `Return to grid container view` button</item>
        ///         <item>The value of the container's <see cref="GridContainerEntry.UseOriginalContainer" /> (if exists)</item>
        ///         <item>The global preference in <see cref="Profile.GridContainersDefaultToOldStyleView" /></item>
        ///     </list>
        /// </summary>
        /// <returns></returns>
        private bool ShouldUseOldContainerStyle()
        {
            // If the container has no stored preference and was not opened in a specific mode, use the global default
            if (_gridContainerEntry.UseOriginalContainer == null && UseOldContainerStyle == null)
            {
                // Corpses can override the global "open all containers in original style" preference
                // via their own dedicated setting.
                if (_isCorpse)
                {
                    switch (ProfileManager.CurrentProfile.CorpseContainerStyle)
                    {
                        case CorpseContainerStyle.Grid: return false;
                        case CorpseContainerStyle.Original: return true;
                        // CorpseContainerStyle.OldGridLoot falls through to the global default
                    }
                }

                return ProfileManager.CurrentProfile.GridContainersDefaultToOldStyleView;
            }

            // Next, if the open request was made with a specific mode (i.e., useGridStyle != nul), use that,
            // otherwise, fallback to the stored preference (which, if we got here is *not* null, or we'd fall into the default case above)
            return UseOldContainerStyle ?? _gridContainerEntry.UseOriginalContainer.Value;
        }

        public override GumpType GumpType => GumpType.GridContainer;

        /// <summary>Height of the container when minimized (just the label area plus borders).</summary>
        private int MinimizedHeight => TOP_BAR_HEIGHT + (_borderWidth * 2);

        /// <summary>
        /// Collapses the window to <see cref="MinimizedHeight"/> and shrinks the background to the
        /// label strip. Shared by the runtime minimize toggle and the initial-load path.
        /// </summary>
        private void ApplyMinimizedHeight()
        {
            ResizeWindow(new Point(Width, MinimizedHeight));
            Height = MinimizedHeight;

            if (_background != null) _background.Height = TOP_BAR_HEIGHT;
            if (_backgroundTexture != null) _backgroundTexture.Height = TOP_BAR_HEIGHT;

            OnResize();
        }

        private void UpdateMinimizedState()
        {
            if (_isMinimized)
            {
                // Store current height before minimizing
                _heightBeforeMinimize = Height;

                SwitchPositionState(false);
                SetControlsVisibility(false);
                ApplyMinimizedHeight();
            }
            else
            {
                SwitchPositionState(true);
                SetControlsVisibility(true);

                // Restore original height (fallback to a reasonable default if not set)
                int restoredHeight = _heightBeforeMinimize > 0 ? _heightBeforeMinimize : DefaultSize.Y;

                ResizeWindow(new Point(Width, restoredHeight));
                Height = restoredHeight;

                if (_background != null) _background.Height = Height - (_borderWidth * 2);
                if (_backgroundTexture != null) _backgroundTexture.Height = Height - (_borderWidth * 2);

                OnResize();
                FitToCells();
            }

            WantUpdateSize = true;

            _gridContainerEntry?.UpdateSaveDataEntry(this);
        }

        /// <summary>
        /// Applies minimized dimensions without storing height (used on initial load)
        /// </summary>
        private void ApplyMinimizedDimensions()
        {
            // Hide all controls except container name, background, and border
            SetControlsVisibility(false);
            ApplyMinimizedHeight();
            WantUpdateSize = true;
        }

        /// <summary>Builds the container's options. The menu is built again every time it opens.</summary>
        private ContextMenuControl GenContextMenu()
        {
            var control = new ContextMenuControl(this);

            control.Add(new ContextMenuItemEntry(
                TazLang.Get("gridcontainer_view_label", "View:"),
                [
                    TazLang.Get("gridcontainer_view_default", "Default"),
                    TazLang.Get("gridcontainer_view_grid_short", "Grid"),
                    TazLang.Get("gridcontainer_view_list_short", "List")
                ],
                GetContainerViewModeOverrideIndex(),
                SetContainerViewModeOverrideIndex
            ));

            control.Add(new ContextMenuItemEntry(
                TazLang.Get("gridcontainer_sort_label", "Sort:"),
                SortModeNames,
                (int)_sortMode,
                index => SetSortMode((GridSortMode)index)
            ));

            control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_keepsorted", "Keep Sorted"), () =>
            {
                _autoSortContainer = !_autoSortContainer;
                _gridContainerEntry.UpdateSaveDataEntry(this);
                UpdateItems();
            }, true, _autoSortContainer));

            AddMovingEntries(control);

            if (Container != World.Player?.Backpack)
            {
                control.Add(new ContextMenuItemEntry(
                    TazLang.Get("gridcontainer_autolootthis", "Auto Loot Now"),
                    () => AutoLootManager.Instance.ForceLootContainer(LocalSerial)
                ));
            }

            control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_showname", "Show Name"), () =>
            {
                _gridContainerEntry.ShowName = !_gridContainerEntry.ShowName;
                _gridContainerEntry.UpdateSaveDataEntry(this);
                UpdateContainerNameLabel();
            }, true, _gridContainerEntry.ShowName));

            control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_renamecontainer", "Rename"), ShowRenamePrompt));

            var coloring = new ContextMenuItemEntry(TazLang.Get("gridcontainer_coloring", "Highlights and Bands"));
            AddColoringEntries(coloring);
            control.Add(coloring);

            var handle = new ContextMenuItemEntry(TazLang.Get("gridcontainer_resizehandle", "Handle Position"));
            AddHandleCornerEntries(handle);
            control.Add(handle);

            control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_openoriginal", "Open Original View"), () =>
            {
                UseOldContainerStyle = true;
                OpenOldContainer(LocalSerial);
            }));

            return control;
        }

        /// <summary>Adds the corners that the resize handle can sit in. Every container uses the same one.</summary>
        private void AddHandleCornerEntries(ContextMenuItemEntry parent)
        {
            void AddCorner(ResizeCorner corner, string name) => parent.Add(new ContextMenuItemEntry(name, () =>
            {
                ProfileManager.CurrentProfile.GridContainerResizeCorner = (int)corner;
                UpdateAllGridContainers();
            }, true, HandleCorner == corner));

            AddCorner(ResizeCorner.TopLeft, TazLang.Get("gridcontainer_corner_topleft", "Top Left"));
            AddCorner(ResizeCorner.TopRight, TazLang.Get("gridcontainer_corner_topright", "Top Right"));
            AddCorner(ResizeCorner.BottomLeft, TazLang.Get("gridcontainer_corner_bottomleft", "Bottom Left"));
            AddCorner(ResizeCorner.BottomRight, TazLang.Get("gridcontainer_corner_bottomright", "Bottom Right"));
        }

        private void ApplyHandleCorner() =>
            SetHandleCorner((ResizeCorner)Math.Clamp(ProfileManager.CurrentProfile.GridContainerResizeCorner, 0, 3));

        private void AddColoringEntries(ContextMenuItemEntry parent)
        {
            parent.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_showhighlights", "Show Highlights Here"), () =>
            {
                _highlightsDisabledForContainer = !_highlightsDisabledForContainer;
                _gridContainerEntry.UpdateSaveDataEntry(this);
            }, true, !_highlightsDisabledForContainer));

            parent.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_showbands", "Show Bands Here"), () =>
            {
                _bandsDisabledForContainer = !_bandsDisabledForContainer;
                _gridContainerEntry.UpdateSaveDataEntry(this);
                RequestUpdateContents();
            }, true, !_bandsDisabledForContainer));

            parent.Add(new ContextMenuItemEntry(
                TazLang.Get("gridcontainer_openhighlightsettings", "Edit Highlights"),
                () => GridHighlightMenu.Open(World)
            ));

            parent.Add(new ContextMenuItemEntry(
                TazLang.Get("gridcontainer_editbands", "Edit Bands"),
                () => GridContainerBandsMenu.Open(World)
            ));
        }

        private void ShowRenamePrompt() =>
            new PromptPopupWindow(
                TazLang.Get("gridcontainer_rename_title", "Rename Container"),
                TazLang.Get("gridcontainer_rename_desc", "Type in a custom name for this container."),
                SetCustomName,
                TazLang.Get("gridcontainer_save", "Save"),
                TazLang.Get("gridcontainer_reset", "Reset"),
                () => SetCustomName(null),
                GetContainerName(true)
            );

        /// <summary>Changes what the container is sorted by, and sorts it right away.</summary>
        private void SetSortMode(GridSortMode mode)
        {
            _sortMode = mode;
            UpdateItems(true);
            _gridContainerEntry.UpdateSaveDataEntry(this);
        }

#nullable enable
        private void SetCustomName(string? name)
        {
            _gridContainerEntry?.CustomName = name;

            Item cont = Container;

            if (cont != null){
                cont?.CustomName = name;
                ItemDatabaseManager.Instance.AddOrUpdateItem(cont, World.Instance);
            }

            UpdateContainerNameLabel();
        }
    #nullable disable

        /// <summary>Adds the ways to choose items to move, and to loot them with one click.</summary>
        private void AddMovingEntries(ContextMenuControl control)
        {
            control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_multimove_selectall", "Select All"), () => SelectItemsForMultiMove(_ => true)));

            var selectByName = new ContextMenuItemEntry(TazLang.Get("gridcontainer_multimove_selectbyname", "Select by Name"));
            PopulateMultiMoveNameEntries(selectByName);
            control.Add(selectByName);

            var selectByLayer = new ContextMenuItemEntry(TazLang.Get("gridcontainer_multimove_selectbylayer", "Select by Slot"));
            PopulateMultiMoveLayerEntries(selectByLayer);
            control.Add(selectByLayer);

            // Taking an item out of the backpack would only put it back.
            if (!IsPlayerBackpack)
            {
                bool isOn = _isCorpse ? ProfileManager.CurrentProfile.CorpseSingleClickLoot : _quickLootThisContainer;
                control.Add(new ContextMenuItemEntry(TazLang.Get("gridcontainer_singleclickloot", "Loot with One Click"), ToggleSingleClickLoot, true, isOn));
            }
        }

        private void ToggleSingleClickLoot()
        {
            if (_isCorpse)
                ProfileManager.CurrentProfile.CorpseSingleClickLoot ^= true;
            else
                _quickLootThisContainer ^= true;
        }

        /// <summary>
        /// Selects the items currently displayed in this container that match <paramref name="predicate"/>
        /// for the multi-move system, then reveals the multi-move gump.
        /// </summary>
        private void SelectItemsForMultiMove(Func<Item, bool> predicate)
        {
            bool selected = false;

            foreach (GridItem gridItem in SlotManager.GridSlots.Values)
            {
                Item item = gridItem.SlotItem;

                if (item == null || !predicate(item))
                    continue;

                if (gridItem.SelectForMultiMove())
                    selected = true;
            }

            if (selected)
                MultiItemMoveGump.ShowNextTo(this);
        }

        /// <summary>
        /// The layer used to categorize an item for multi-move layer selection. Container items have no
        /// live layer, so the item graphic's equip slot from tiledata is used instead.
        /// </summary>
        private static Layer GetItemMultiMoveLayer(Item item) => (Layer)item.ItemData.Layer;

        /// <summary>Adds one entry per item layer present in this container to <paramref name="parent"/>.</summary>
        private void PopulateMultiMoveLayerEntries(ContextMenuItemEntry parent)
        {
            var layers = new HashSet<Layer>();

            foreach (GridItem gridItem in SlotManager.GridSlots.Values)
            {
                Item item = gridItem.SlotItem;

                if (item == null)
                    continue;

                Layer layer = GetItemMultiMoveLayer(item);
                if (layer != Layer.Invalid)
                    layers.Add(layer);
            }

            foreach (Layer layer in layers.OrderBy(l => l))
            {
                parent.Add(new ContextMenuItemEntry(GetLayerName(layer), () => SelectItemsForMultiMove(item => GetItemMultiMoveLayer(item) == layer)));
            }
        }

        /// <summary>Adds one entry per distinct item name present in this container to <paramref name="parent"/>.</summary>
        private void PopulateMultiMoveNameEntries(ContextMenuItemEntry parent)
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (GridItem gridItem in SlotManager.GridSlots.Values)
            {
                Item item = gridItem.SlotItem;
                if (item == null)
                    continue;

                string name = item.GetNormalizedName(false);
                if (string.IsNullOrEmpty(name))
                    continue;

                if (!names.ContainsKey(name))
                    names[name] = name;
            }

            foreach (string name in names.Values.OrderBy(n => n))
            {
                parent.Add(new ContextMenuItemEntry(name, () => SelectItemsForMultiMove(item => string.Equals(name, item.GetNormalizedName(false), StringComparison.OrdinalIgnoreCase)))
                {
                    IsHtml = true
                });
            }
        }

        private static string GetLayerName(Layer layer) =>
            _layerNames.TryGetValue(layer, out string name) ? name : layer.ToString();

        private static readonly Dictionary<Layer, string> _layerNames = new()
        {
            { Layer.OneHanded, "One-Handed" },
            { Layer.TwoHanded, "Two-Handed" },
            { Layer.Shoes, "Shoes" },
            { Layer.Pants, "Pants" },
            { Layer.Shirt, "Shirt" },
            { Layer.Helmet, "Helmet" },
            { Layer.Gloves, "Gloves" },
            { Layer.Ring, "Ring" },
            { Layer.Talisman, "Talisman" },
            { Layer.Neck, "Necklace" },
            { Layer.Waist, "Waist" },
            { Layer.Torso, "Torso" },
            { Layer.Bracelet, "Bracelet" },
            { Layer.Face, "Face" },
            { Layer.Tunic, "Tunic" },
            { Layer.Earrings, "Earrings" },
            { Layer.Arms, "Arms" },
            { Layer.Cloak, "Cloak" },
            { Layer.Backpack, "Backpack" },
            { Layer.Robe, "Robe" },
            { Layer.Skirt, "Skirt" },
            { Layer.Legs, "Legs" },
            { Layer.Mount, "Mount" }
        };

        /// <summary>
        /// Border width implied by the profile's current border style. Used by the static size
        /// helpers, which run before an instance exists and so can't read <see cref="_borderWidth"/>.
        /// </summary>
        private static int GetCurrentBorderWidth()
        {
            var style = (BorderStyle)ProfileManager.CurrentProfile.Grid_BorderStyle;

            if (style != BorderStyle.Default && _borderStyleConfig.TryGetValue(style, out (int graphic, int borderSize) config))
                return config.borderSize;

            return DEFAULT_BORDER_WIDTH;
        }

        /// <summary>The frame that the profile's scale and border give a container, before an instance exists.</summary>
        private static GridFrame CurrentFrame => new(GridItemSize, GetCurrentBorderWidth());

        private static Point SmallestSize => CurrentFrame.SizeOf(GridCells.Smallest, false);

        private static Point DefaultSize => CurrentFrame.SizeOf
        (
            new GridCells(ProfileManager.CurrentProfile.Grid_DefaultColumns, ProfileManager.CurrentProfile.Grid_DefaultRows),
            false
        );

        /// <summary>Snaps the window to whole cells while it's dragged. A list fills any width, so it's left alone.</summary>
        protected override Point ConstrainSize(Point size)
        {
            if (IsListView)
                return size;

            GridCells cells = CurrentFrame.Nearest(size, SlotManager.NeedsScrollBar);

            return CurrentFrame.SizeOf(cells, SlotManager.NeedsScrollBar(cells));
        }

        /// <summary>
        /// Sizes the window to its cells, and to the scroll bar while there is one, so nothing is left over when its
        /// contents, the scale, or the border change.
        /// </summary>
        private void FitToCells()
        {
            MinSize = SmallestSize;

            if (_isMinimized || IsResizing || IsListView)
                return;

            Point size = CurrentFrame.SizeOf(_cells, SlotManager.NeedsScrollBar(_cells));

            if (size.X == Width && size.Y == Height)
                return;

            ResizeWindow(size);
            Width = size.X;
            Height = size.Y;
            OnResize();
            LayoutControls();
            SlotManager.SetGridPositions();
        }

        public override void Save(XmlTextWriter writer)
        {
            base.Save(writer);

            if (!_skipSave)
            {
                _gridContainerEntry.UpdateSaveDataEntry(this);
            }

            if (IsPlayerBackpack && ProfileManager.CurrentProfile != null)
            {
                ProfileManager.CurrentProfile.BackpackGridPosition = Home;
                ProfileManager.CurrentProfile.BackpackGridSize = new Point(Width, _isMinimized ? _heightBeforeMinimize : Height);
            }
            else if (_isCorpse && ProfileManager.CurrentProfile != null)
            {
                ProfileManager.CurrentProfile.CoprseContainerPosition = Home;
            }

            Item item = World.Items.Get(LocalSerial);
            if (item is not null)
            {
                writer.WriteAttributeString("parent", item.Container.ToString());
            }

            writer.WriteAttributeString("ogContainer", _originalContainerItemGraphic.ToString());
        }
        public override void Restore(XmlElement xml)
        {
            base.Restore(xml);
            GameActions.DoubleClickQueued(LocalSerial);
        }

        private void ScrollArea_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtonType.Left && _scrollArea.MouseIsOver)
            {
                if (Client.Game.UO.GameCursor.ItemHold.Enabled)
                    GameActions.DropItem(Client.Game.UO.GameCursor.ItemHold.Serial, 0xFFFF, 0xFFFF, 0, LocalSerial);
                else if (World.TargetManager.IsTargeting && !ProfileManager.CurrentProfile.DisableTargetingGridContainers)
                    World.TargetManager.Target(LocalSerial);
            }
            else if (e.Button == MouseButtonType.Right)
            {
                InvokeMouseCloseGumpWithRClick();
            }
        }

        private void OpenOldContainer(uint serial)
        {
            UIManager.GetGump<ContainerGump>(serial)?.Dispose();

            ushort graphic = _originalContainerItemGraphic;

            if (Client.Game.UO.Version >= Utility.ClientVersion.CV_706000 &&
                ProfileManager.CurrentProfile?.UseLargeContainerGumps == true)
            {
                switch (graphic)
                {
                    case 0x0048 when Client.Game.UO.Gumps.GetGump(0x06E8).Texture != null:
                        graphic = 0x06E8;
                        break;
                    case 0x0049 when Client.Game.UO.Gumps.GetGump(0x9CDF).Texture != null:
                        graphic = 0x9CDF;
                        break;
                    case 0x0051 when Client.Game.UO.Gumps.GetGump(0x06E7).Texture != null:
                        graphic = 0x06E7;
                        break;
                    case 0x003E when Client.Game.UO.Gumps.GetGump(0x06E9).Texture != null:
                        graphic = 0x06E9;
                        break;
                    case 0x004D when Client.Game.UO.Gumps.GetGump(0x06EA).Texture != null:
                        graphic = 0x06EA;
                        break;
                    case 0x004E when Client.Game.UO.Gumps.GetGump(0x06E6).Texture != null:
                        graphic = 0x06E6;
                        break;
                    case 0x004F when Client.Game.UO.Gumps.GetGump(0x06E5).Texture != null:
                        graphic = 0x06E5;
                        break;
                    case 0x004A when Client.Game.UO.Gumps.GetGump(0x9CDD).Texture != null:
                        graphic = 0x9CDD;
                        break;
                    case 0x0044 when Client.Game.UO.Gumps.GetGump(0x9CE3).Texture != null:
                        graphic = 0x9CE3;
                        break;
                }
            }

            World.ContainerManager.CalculateContainerPosition(serial, graphic);

            var container = new ContainerGump(World, this.Container.Serial, graphic, true, true)
            {
                X = World.ContainerManager.X,
                Y = World.ContainerManager.Y,
                InvalidateContents = true
            };

            UIManager.Add(container);
            Dispose();
        }

        private void UpdateItems(bool overrideSort = false)
        {
            if (Container == null)
            {
                Dispose();
                return;
            }

            if (_autoSortContainer)
                overrideSort = true;

            SlotManager.RebuildContainer(GridSlotManager.GetItemsInContainer(World, Container, _sortMode, overrideSort), overrideSort);

            FitToCells();

            // Update name AFTER slot manager rebuild, or we get stale data
            UpdateContainerNameLabel();
            InvalidateContents = false;
        }

        protected override void UpdateContents()
        {
            if (InvalidateContents && !IsDisposed)
                UpdateItems();
        }

        /// <summary>
        /// Occurs when a mouse up even is issued on the background pane.
        /// The background panel is the one holding the container's name and is
        /// the only visible part when minimized.
        /// </summary>
        /// <param name="sender">The event's sender. May be the background, title label, etc.</param>
        /// <param name="e">The mouse event's arguments</param>
        private void OnBackgroundMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtonType.Left)
                return;

            // Verify the sender is actually what we expect it to be
            if (sender is not Control { MouseIsOver: true })
                return;

            if (Client.Game.UO.GameCursor.ItemHold.Enabled)
            {
                // Issue a direct drop item command and let the underlying `UpdateContainerItem`
                // mechanisms take care of actual placement
                GameActions.DropItem(
                    Client.Game.UO.GameCursor.ItemHold.Serial,
                    0xFFFF,
                    0xFFFF,
                    0,
                    LocalSerial
                );
            }
            else if (World.TargetManager.IsTargeting && !ProfileManager.CurrentProfile.DisableTargetingGridContainers)
            {
                // Let a target cursor pick the bag itself, matching how an empty grid slot behaves
                World.TargetManager.Target(LocalSerial);
            }
        }

        protected override void OnMouseExit(int x, int y)
        {
            if (_isCorpse && Container != null && Container == SelectedObject.CorpseObject)
                SelectedObject.CorpseObject = null;
        }

        public override bool Contains(int x, int y)
        {
            if (_isMinimized)
            {
                // When minimized, only accept mouse input within the minimized bounds
                return x >= 0 && x < Width && y >= 0 && y < (TOP_BAR_HEIGHT + (_borderWidth * 2));
            }
            return base.Contains(x, y);
        }

        protected override void OnMove(int x, int y)
        {
            base.OnMove(x, y);

            _gridContainerEntry?.SetPositionForState(X, Y, IsMinimized);

            // Backpack special handling
            if (IsPlayerBackpack)
                ProfileManager.CurrentProfile?.BackpackGridPosition = new Point(X, Y);

            if (_isCorpse)
                ProfileManager.CurrentProfile?.CoprseContainerPosition = new Point(X, Y);
        }

        public override void Dispose()
        {
            if (_isCorpse)
            {
                _lastCorpseX = X;
                _lastCorpseY = Y;
            }
            else
            {
                _lastX = X;
                _lastY = Y;
            }

            Item currentContainer = Container;

            if (currentContainer != null)
            {
                if (currentContainer == SelectedObject.CorpseObject)
                    SelectedObject.CorpseObject = null;

                Item bank = World.Player?.FindItemByLayer(Layer.Bank);

                // Containers carried by another mobile (a player vendor's shop, a pack animal): when the main one is
                // closed its inner containers are closed too, like the bank. The player's own bags stay open.
                uint root = currentContainer.RootContainer;
                bool onOtherMobile = SerialHelper.IsMobile(root) && root != World.Player?.Serial;

                if (onOtherMobile || (bank != null && (currentContainer.Serial == bank.Serial || currentContainer.Container == bank.Serial)))
                {
                    for (LinkedObject i = currentContainer.Items; i != null; i = i.Next)
                    {
                        var child = (Item)i;

                        if (child.Container == currentContainer)
                        {
                            UIManager.GetGump<GridContainer>(child)?.Dispose();
                            UIManager.GetGump<ContainerGump>(child)?.Dispose();
                        }
                    }
                }
            }

            if (SlotManager != null && !_skipSave && SlotManager.ItemPositions.Count > 0 && !_isCorpse)
                _gridContainerEntry.UpdateSaveDataEntry(this);

            // Dispose of the event handlers
            if (_background != null)
            {
                _background.MouseDoubleClick -= OnMinimizeToggleDoubleClick;
                _background.MouseUp -= OnBackgroundMouseUp;
            }

            if (_backgroundTexture != null)
                _backgroundTexture.MouseDoubleClick -= OnMinimizeToggleDoubleClick;

            if (_containerNameLabel != null)
                _containerNameLabel.MouseUp -= OnBackgroundMouseUp;

            DisposeListView();
            base.Dispose();
        }

        public override void PreDraw()
        {
            base.PreDraw();

            if (IsDisposed)
                return;

            Item item = Container;

            if (item == null || item.IsDestroyed)
            {
                Dispose();
                return;
            }

            if (item.IsCorpse && item.OnGround && item.Distance > 3)
            {
                Dispose();
                return;
            }

            // Maintain minimized height when minimized
            if (_isMinimized && Height != MinimizedHeight)
            {
                Height = MinimizedHeight;
                _background.Height = TOP_BAR_HEIGHT;
                _backgroundTexture.Height = TOP_BAR_HEIGHT;
                BorderControl.Width = Width;
                BorderControl.Height = Height;

                // Manually reposition the resize button since we're bypassing ResizeWindow's min height
                PlaceHandle();

                WantUpdateSize = true;
            }

            if (!_isMinimized && (_lastWidth != Width || _lastHeight != Height || _lastGridItemSize != GridItemSize))
            {
                if (IsResizing)
                    _cells = CurrentFrame.Within(new Point(Width, Height));

                _lastGridItemSize = GridItemSize;
                LayoutControls();
                _lastHeight = Height;
                _lastWidth = Width;

                if (IsPlayerBackpack)
                    ProfileManager.CurrentProfile.BackpackGridSize = new Point(Width, Height);
                else
                    _gridContainerEntry?.UpdateSaveDataEntry(this); // Save size for non-backpack containers

                RequestUpdateContents();
            }

            if (IsPlayerBackpack && Location != ProfileManager.CurrentProfile.BackpackGridPosition)
                ProfileManager.CurrentProfile.BackpackGridPosition = Home;

            if (UIManager.MouseOverControl != null &&
                (UIManager.MouseOverControl == this || UIManager.MouseOverControl.RootParent == this))
            {
                SelectedObject.Object = item;
                if (item.IsCorpse)
                    SelectedObject.CorpseObject = item;
            }
        }

        /// <summary>
        /// Resolves the container's display name: custom name if set, otherwise the item's name,
        /// falling back to "a container".
        /// </summary>
        private string ResolveRawName() =>
            GridContainerEntry?.CustomName.NotNullNotEmpty() == true ? GridContainerEntry.CustomName :
            !string.IsNullOrEmpty(Container.Name) ? Container.Name : "a container";

        private void UpdateContainerNameLabel()
        {
            _containerNameLabel.IsVisible = _isMinimized || _gridContainerEntry.ShowName;
            _containerNameLabel.X = _borderWidth + (_isMinimized ? 0 : GetHandleRoom(ResizeCorner.TopLeft));
            _containerNameLabel.Y = _borderWidth;

            string rawName = ResolveRawName();

            string countSuffix = SlotManager != null ? $" ({SlotManager.ContainerContents.Count})" : "";

            // The name has the whole bar while the container is minimized, and stops at the options button otherwise.
            int availableWidth = (_isMinimized ? Width - _borderWidth : _openRegularGump.X) - _containerNameLabel.X;

            // Start with the standard 21-char truncation
            string displayName = rawName.Truncate(21);
            _containerNameLabel.Text = displayName + countSuffix;

            // If the rendered text is too wide, trim the name char by char until it fits
            if (_containerNameLabel.Width > availableWidth)
            {
                string baseName = displayName.EndsWith("...") ? displayName[..^3] : displayName;

                while (_containerNameLabel.Width > availableWidth && baseName.Length > 0)
                {
                    baseName = baseName[..^1];
                    _containerNameLabel.Text = (baseName.Length > 0 ? baseName + "..." : "") + countSuffix;
                }
            }

            _containerNameLabel.SetTooltip(rawName);
        }

        private string GetContainerName(bool skipCount = false, bool truncate = true)
        {
            string containerName = ResolveRawName();

            if (truncate)
                containerName = containerName.Truncate(21);

            if (!skipCount && SlotManager != null)
            {
                containerName += $" ({SlotManager.ContainerContents.Count})";
            }

            return containerName;
        }

        public void OptionsUpdated()
        {
            float newAlpha = ProfileManager.CurrentProfile.ContainerOpacity / 100f;
            ushort newHue = ProfileManager.CurrentProfile.Grid_UseContainerHue
                ? Container.Hue
                : ProfileManager.CurrentProfile.AltGridContainerBackgroundHue;

            UpdateBackgroundStyle(newHue, newAlpha);
            BorderControl.Hue = newHue;
            BorderControl.Alpha = newAlpha;

            AnchorType = ProfileManager.CurrentProfile.EnableGridContainerAnchor
                ? ANCHOR_TYPE.NONE
                : ANCHOR_TYPE.DISABLED;

            ApplyHandleCorner();
            BuildBorder();
            RequestUpdateContents();
        }

        public static void UpdateAllGridContainers() => UIManager.ForEach<GridContainer>(c => c.OptionsUpdated());

        public void HandleObjectMessage(Entity parent, string text, ushort hue)
        {
            if (parent != null)
            {
                SlotManager.FindItem(parent.Serial)?.AddText(text, hue);
            }
        }

        public void BuildBorder()
        {
            int graphic = 0, borderSize = 0;
            var currentStyle = (BorderStyle)ProfileManager.CurrentProfile.Grid_BorderStyle;

            if (currentStyle == BorderStyle.Default)
            {
                BorderControl.DefaultGraphics();
                _backgroundTexture.IsVisible = false;
                _background.IsVisible = true;
                _borderWidth = 4;
            }
            else if (_borderStyleConfig.TryGetValue(currentStyle, out (int graphic, int borderSize) config))
            {
                graphic = config.graphic;
                borderSize = config.borderSize;

                // Apply border graphics for non-default styles
                BorderControl.T_Left = (ushort)graphic;
                BorderControl.H_Border = (ushort)(graphic + 1);
                BorderControl.T_Right = (ushort)(graphic + 2);
                BorderControl.V_Border = (ushort)(graphic + 3);

                _backgroundTexture.Graphic = (ushort)(graphic + 4);
                _backgroundTexture.IsVisible = true;
                _backgroundTexture.Hue = _background.Hue;
                BorderControl.Hue = _background.Hue;
                BorderControl.Alpha = _background.Alpha;
                _background.IsVisible = false;

                BorderControl.V_Right_Border = (ushort)(graphic + 5);
                BorderControl.B_Left = (ushort)(graphic + 6);
                BorderControl.H_Bottom_Border = (ushort)(graphic + 7);
                BorderControl.B_Right = (ushort)(graphic + 8);
                BorderControl.BorderSize = borderSize;
                _borderWidth = borderSize;
            }
            LayoutControls();
            OnResize();

            BorderControl.IsVisible = !ProfileManager.CurrentProfile.Grid_HideBorder;
        }

        /// <summary>
        /// Positions and sizes every child control from the current <see cref="Control.Width"/>,
        /// <see cref="Control.Height"/>, and <see cref="_borderWidth"/>. Shared by initial layout
        /// (via <see cref="BuildBorder"/>) and the resize path in <see cref="PreDraw"/>; every
        /// assignment is idempotent so calling it repeatedly is safe.
        /// </summary>
        private void LayoutControls()
        {
            int adjustedWidth = Width - (_borderWidth * 2);
            int adjustedHeight = Height - (_borderWidth * 2);

            // Background + tiled texture
            _background.X = _background.Y = _borderWidth;
            _backgroundTexture.X = _background.X;
            _backgroundTexture.Y = _background.Y;
            UpdateBackgroundDimensions(adjustedWidth, adjustedHeight);
            UpdateBackgroundStyle(_background.Hue, _background.Alpha);

            // Options button, on the right of the top bar
            _openRegularGump.X = Width - _openRegularGump.Width - _borderWidth - GetHandleRoom(ResizeCorner.TopRight);
            _openRegularGump.Y = _borderWidth;

            // Scroll area (below the top bar)
            _scrollArea.X = _background.X;
            _scrollArea.Y = TOP_BAR_HEIGHT + _background.Y;
            _scrollArea.Width = adjustedWidth;
            _scrollArea.Height = adjustedHeight - TOP_BAR_HEIGHT;

            // Set-loot-bag button (corpses only, pinned to the bottom)
            _setLootBag.X = HandleCorner == ResizeCorner.BottomLeft ? ResizeButton.Width : 0;
            _setLootBag.Y = Height - 20;
        }

        /// <summary>How far in from the border something has to start to be clear of the resize handle, if it's in this corner.</summary>
        private int GetHandleRoom(ResizeCorner corner) =>
            HandleCorner == corner ? Math.Max(0, ResizeButton.Width - HANDLE_OVERHANG - _borderWidth) : 0;

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            if (CUOEnviroment.Debug)
                batcher.DrawString(Renderer.Fonts.Bold, LocalSerial.ToString(), x, y - 40, ShaderHueTranslator.GetHueVector(32));
            return base.Draw(batcher, x, y);
        }

        public static void OpenOrUpdate(uint serial, ushort graphic)
        {
            GridContainer gridContainer = UIManager.GetGump<GridContainer>(serial);
            if (gridContainer != null)
            {
                if (gridContainer.IsMinimized)
                    gridContainer.IsMinimized = false;
                gridContainer.BringOnTop();
                gridContainer.RequestUpdateContents();
            }
            else
                UIManager.Add(new GridContainer(World.Instance, serial, graphic));
        }
   }
}
