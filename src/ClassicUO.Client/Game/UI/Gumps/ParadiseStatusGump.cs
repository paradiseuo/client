using System.Collections.Generic;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Gumps
{
    /// <summary>
    /// The standard status gump. It holds only the stats the shard uses, in a grid of 4 columns and 3 rows cut from the
    /// original picture, which has 6 columns and 4 rows with the frame and icons painted in. The columns are widened and
    /// the icons moved, so that the space around each icon and number is even.
    /// </summary>
    public class ParadiseStatusGump : StatusGumpBase
    {
        private const ushort BACKGROUND = 0x2A6C;
        private const ushort BUFF_BUTTON_NORMAL = 0x7538;
        private const ushort BUFF_BUTTON_PRESSED = 0x7539;
        private const ushort TEXT_HUE = 0x0386;
        private const int REFRESH_DELAY = 250;

        // The original's cells repeat every 82 by 28 pixels. The new picture leaves out its last two columns and its
        // last row, which start here.
        private const int CELL_WIDTH = 82;
        private const int CELL_HEIGHT = 28;
        private const int CUT_X = 370;
        private const int CUT_Y = 151;
        private const int REMOVED_WIDTH = CELL_WIDTH * 2;
        private const int REMOVED_HEIGHT = CELL_HEIGHT;

        /// <summary>How much wider each column is than the original's, so a pair such as `100/100` fits on one line.</summary>
        private const int COLUMN_EXTRA = 14;

        private const int NEW_CELL_WIDTH = CELL_WIDTH + COLUMN_EXTRA;
        private const int COLUMNS = 4;
        private const int ROWS = 3;
        private const int ADDED_WIDTH = COLUMN_EXTRA * COLUMNS;

        private const int HEADER_Y = 50;
        private const int HEADER_CENTER = 202 + ADDED_WIDTH / 2;
        private const int NAME_MARGIN = 4;

        private const int CELLS_LEFT = 42;
        private const int CELLS_TOP = 69;
        private const int CELL_INNER_WIDTH = 78 + COLUMN_EXTRA;
        private const int CELL_INNER_HEIGHT = 24;

        /// <summary>How far down its cell a number starts, which puts the digits in the middle.</summary>
        private const int TEXT_TOP = 7;

        /// <summary>How far down its row a stat's arrow starts.</summary>
        private const int LOCK_TOP = 6;

        /// <summary>The part of an original cell that holds its icon, past the frame, and a blank part just as wide.</summary>
        private const int ICON_AREA_X = 1;

        private const int ICON_AREA_WIDTH = 30;
        private const int BLANK_AREA_X = 34;

        /// <summary>Past this, gold is shown in thousands, since its box holds six digits.</summary>
        private const int LARGEST_FULL_GOLD = 999_999;

        /// <summary>
        /// The middle of each column's icons and of its numbers, from the left of the cell. The gaps from the frame to the
        /// icon, to the number, and to the frame again are the same for the column's usual icon and number.
        /// </summary>
        private static readonly (int Icon, int Text)[] _centers = { (28, 66), (16, 59), (27, 66), (23, 64) };

        /// <summary>Where each original column is cut open to widen it, in the blank part to the right of its icon.</summary>
        private static readonly int[] _widenAt = { 100, 176, 262, 344 };

        /// <summary>Where each cell's icon is in the original picture, by column and row.</summary>
        private static readonly Rectangle[,] _icons =
        {
            { new(44, 71, 23, 20), new(44, 98, 29, 23), new(45, 128, 23, 20) },
            { new(126, 71, 15, 21), new(126, 101, 22, 20), new(126, 126, 16, 23) },
            // Armor is luck's cell in the original, and its shield is two columns over.
            { new(208, 71, 29, 18), new(454, 70, 20, 20), new(210, 126, 21, 22) },
            // Gold is damage increase's cell.
            { new(290, 70, 24, 23), new(455, 154, 18, 23), new(290, 126, 28, 22) }
        };

        private readonly HitBox _weightCell;

        public ParadiseStatusGump(World world) : base(world)
        {
            _labels = new Label[(int)MobileStats.NumStats];

            AddBackground();

            // The name stays centered in what the buff button and its text leave free.
            int nameLeft = AddBuffButton() + NAME_MARGIN;
            AddLabel(MobileStats.Name, nameLeft, HEADER_Y, (HEADER_CENTER - nameLeft) * 2);

            for (byte stat = 0; stat < _lockers.Length; stat++)
            {
                AddLock(stat, CELLS_TOP + LOCK_TOP + stat * CELL_HEIGHT);
            }

            AddCell(0, 0, "strength", MobileStats.Strength);
            AddCell(0, 1, "dexterity", MobileStats.Dexterity);
            AddCell(0, 2, "intelligence", MobileStats.Intelligence);

            AddCell(1, 0, "hit_points", MobileStats.HealthCurrent);
            AddCell(1, 1, "stamina", MobileStats.StaminaCurrent);
            AddCell(1, 2, "mana", MobileStats.ManaCurrent);

            AddCell(2, 0, "maximum_stats", MobileStats.StatCap);
            AddCell(2, 1, "armor", MobileStats.AR);
            _weightCell = AddCell(2, 2, "weight", MobileStats.WeightCurrent);

            AddCell(3, 0, "damage", MobileStats.Damage);
            AddCell(3, 1, "gold", MobileStats.Gold);
            AddCell(3, 2, "followers", MobileStats.Followers);

            AddMinimizeCorner();
            RefreshLabels();
        }

        public override void Update()
        {
            if (IsDisposed)
            {
                return;
            }

            if (_refreshTime < Time.Ticks)
            {
                _refreshTime = (long)Time.Ticks + REFRESH_DELAY;
                RefreshLabels();
            }

            base.Update();
        }

        /// <summary>Adds the button that opens the buff bar, with its name beside it, which can be clicked too.</summary>
        /// <returns>The right edge of the text.</returns>
        private int AddBuffButton()
        {
            const int buttonX = 40;
            const int textX = 58;
            const int textHeight = 16;

            Add(
                new Button((int)ButtonType.BuffIcon, BUFF_BUTTON_NORMAL, BUFF_BUTTON_PRESSED, BUFF_BUTTON_PRESSED)
                {
                    X = buttonX,
                    Y = HEADER_Y,
                    ButtonAction = ButtonAction.Activate
                }
            );

            var text = new Label(TazLang.Get("status_gump_buffs"), false, TEXT_HUE, font: 1) { X = textX, Y = HEADER_Y };
            Add(text);

            var textArea = new HitBox(textX, HEADER_Y, text.Width, textHeight, null, 0) { CanMove = true };

            textArea.MouseUp += (_, e) =>
            {
                if (e.Button == MouseButtonType.Left)
                {
                    GameActions.OpenBuffBar(World);
                }
            };

            Add(textArea);

            return textX + text.Width;
        }

        private void AddBackground()
        {
            ref readonly SpriteInfo original = ref Client.Game.UO.Gumps.GetGump(BACKGROUND);

            if (original.Texture == null)
            {
                return;
            }

            int width = original.UV.Width - REMOVED_WIDTH + ADDED_WIDTH;
            int height = original.UV.Height - REMOVED_HEIGHT;

            List<GumpPicMosaic.Piece> pieces = [];

            // The frame, closed up around the missing columns and row.
            AddFrame(pieces, width, 0, CUT_Y, 0);
            AddFrame(pieces, width, CUT_Y + REMOVED_HEIGHT, height - CUT_Y, CUT_Y);

            // The title, moved back to the middle, and blank banner over what's left of it to the right.
            pieces.Add(Cut(196, 25, 180, 17, 142, 25));
            pieces.Add(Cut(458, 25, 76, 17, 322, 25));
            pieces.Add(Cut(458, 25, 76, 17, 350, 25));

            for (int column = 0; column < COLUMNS; column++)
            {
                for (int row = 0; row < ROWS; row++)
                {
                    AddIcon(pieces, column, row);
                }
            }

            Add(new GumpPicMosaic(BACKGROUND, width, height, pieces.ToArray()));
        }

        /// <summary>Adds a band of the frame, with each column widened by repeating a strip of its blank part.</summary>
        private static void AddFrame(List<GumpPicMosaic.Piece> pieces, int width, int sourceY, int height, int targetY)
        {
            int sourceX = 0;
            int targetX = 0;

            foreach (int cut in _widenAt)
            {
                pieces.Add(Cut(sourceX, sourceY, cut - sourceX, height, targetX, targetY));
                targetX += cut - sourceX;
                pieces.Add(Cut(cut - COLUMN_EXTRA, sourceY, COLUMN_EXTRA, height, targetX, targetY));
                targetX += COLUMN_EXTRA;
                sourceX = cut;
            }

            pieces.Add(Cut(sourceX, sourceY, CUT_X - sourceX, height, targetX, targetY));
            targetX += CUT_X - sourceX;
            pieces.Add(Cut(CUT_X + REMOVED_WIDTH, sourceY, width - targetX, height, targetX, targetY));
        }

        /// <summary>Clears a cell's painted icon with a blank part of the same cell, then puts its icon where it belongs.</summary>
        private static void AddIcon(List<GumpPicMosaic.Piece> pieces, int column, int row)
        {
            int originalLeft = CELLS_LEFT + column * CELL_WIDTH;
            int left = CELLS_LEFT + column * NEW_CELL_WIDTH;
            int top = CELLS_TOP + row * CELL_HEIGHT;

            pieces.Add(Cut(originalLeft + BLANK_AREA_X, top, ICON_AREA_WIDTH, CELL_INNER_HEIGHT, left + ICON_AREA_X, top));

            Rectangle icon = _icons[column, row];
            int x = left + _centers[column].Icon - icon.Width / 2;
            int y = top + (CELL_INNER_HEIGHT - icon.Height) / 2;

            pieces.Add(Cut(icon.X, icon.Y, icon.Width, icon.Height, x, y));
        }

        private static GumpPicMosaic.Piece Cut(int x, int y, int width, int height, int targetX, int targetY) =>
            new(new Rectangle(x, y, width, height), targetX, targetY);

        /// <summary>Adds the text and tooltip of one cell.</summary>
        /// <returns>The part of the cell that shows its tooltip.</returns>
        private HitBox AddCell(int column, int row, string tooltipKey, MobileStats stat)
        {
            int left = CELLS_LEFT + column * NEW_CELL_WIDTH;
            int top = CELLS_TOP + row * CELL_HEIGHT;
            int center = _centers[column].Text;
            int halfWidth = CELL_INNER_WIDTH - center;

            AddLabel(stat, left + center - halfWidth, top + TEXT_TOP, halfWidth * 2);

            var cell = new HitBox(left, top, CELL_INNER_WIDTH, CELL_INNER_HEIGHT, TazLang.Get(tooltipKey), 0) { CanMove = true };
            Add(cell);

            return cell;
        }

        private void AddLabel(MobileStats stat, int x, int y, int width)
        {
            var label = new Label(string.Empty, false, TEXT_HUE, width, align: TEXT_ALIGN_TYPE.TS_CENTER, font: 1)
            {
                X = x,
                Y = y
            };

            _labels[(int)stat] = label;
            Add(label);
        }

        private void AddLock(byte stat, int y)
        {
            var picture = new GumpPic(28, y, GetStatLockGraphic(GetLock(stat)), 0);

            picture.MouseUp += (_, _) =>
            {
                var next = (Lock)(((byte)GetLock(stat) + 1) % 3);

                SetLock(stat, next);
                GameActions.ChangeStatLock(stat, next);
                picture.Graphic = GetStatLockGraphic(next);
            };

            _lockers[stat] = picture;
            Add(picture);
        }

        private Lock GetLock(byte stat) => stat switch
        {
            0 => World.Player.StrLock,
            1 => World.Player.DexLock,
            _ => World.Player.IntLock
        };

        private void SetLock(byte stat, Lock value)
        {
            switch (stat)
            {
                case 0: World.Player.StrLock = value; break;
                case 1: World.Player.DexLock = value; break;
                default: World.Player.IntLock = value; break;
            }
        }

        private void AddMinimizeCorner()
        {
            var corner = new Point(540 - REMOVED_WIDTH + ADDED_WIDTH, 180 - REMOVED_HEIGHT);
            string tooltip = ProfileManager.CurrentProfile.StatusGumpBarMutuallyExclusive
                ? TazLang.Get("minimize")
                : TazLang.Get("status_gump_open_bar");

            Add(new HitBox(corner.X, corner.Y, 16, 16, tooltip, 0) { CanMove = true });
            _point = ScaleHelper.Scaled(corner, GumpScale);
        }

        private void RefreshLabels()
        {
            var player = World.Player;

            if (player == null)
            {
                return;
            }

            SetLabel(MobileStats.Name, player.Name ?? string.Empty);
            SetLabel(MobileStats.Strength, player.Strength.ToString());
            SetLabel(MobileStats.Dexterity, player.Dexterity.ToString());
            SetLabel(MobileStats.Intelligence, player.Intelligence.ToString());
            SetLabel(MobileStats.HealthCurrent, $"{player.Hits}/{player.HitsMax}");
            SetLabel(MobileStats.StaminaCurrent, $"{player.Stamina}/{player.StaminaMax}");
            SetLabel(MobileStats.ManaCurrent, $"{player.Mana}/{player.ManaMax}");
            SetLabel(MobileStats.StatCap, player.StatsCap.ToString());
            SetLabel(MobileStats.AR, player.PhysicalResistance.ToString());
            SetWeight(player);
            SetLabel(MobileStats.Damage, $"{player.DamageMin}-{player.DamageMax}");
            SetLabel(MobileStats.Gold, player.Gold > LARGEST_FULL_GOLD ? $"{player.Gold / 1000}k" : player.Gold.ToString());
            SetLabel(MobileStats.Followers, $"{player.Followers}/{player.FollowersMax}");
        }

        /// <summary>Shows how much of what the player can carry is taken, with the stones themselves in the tooltip.</summary>
        private void SetWeight(PlayerMobile player)
        {
            int percent = player.WeightMax > 0 ? player.Weight * 100 / player.WeightMax : 0;

            SetLabel(MobileStats.WeightCurrent, $"{percent}%");

            string stones = TazLang.Get("status_gump_weight", [player.Weight.ToString(), player.WeightMax.ToString()]);

            if (_weightCell.Tooltip as string != stones)
            {
                _weightCell.SetTooltip(stones);
            }
        }

        private void SetLabel(MobileStats stat, string text)
        {
            Label label = _labels[(int)stat];

            if (label.Text != text)
            {
                label.Text = text;
            }
        }
    }
}
