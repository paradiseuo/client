using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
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
    /// original picture, which has 6 columns and 4 rows with the frame and icons painted in.
    /// </summary>
    public class ParadiseStatusGump : StatusGumpBase
    {
        private const ushort BACKGROUND = 0x2A6C;
        private const ushort BUFF_BUTTON_NORMAL = 0x7538;
        private const ushort BUFF_BUTTON_PRESSED = 0x7539;
        private const ushort TEXT_HUE = 0x0386;
        private const uint LINE_COLOR = 0xFF383838;
        private const int REFRESH_DELAY = 250;

        // The original's cells repeat every 82 by 28 pixels. The new picture leaves out its last two columns and its
        // last row, which start here.
        private const int CELL_WIDTH = 82;
        private const int CELL_HEIGHT = 28;
        private const int CUT_X = 370;
        private const int CUT_Y = 151;
        private const int REMOVED_WIDTH = CELL_WIDTH * 2;
        private const int REMOVED_HEIGHT = CELL_HEIGHT;

        private const int HEADER_Y = 50;
        private const int HEADER_CENTER = 202;
        private const int NAME_MARGIN = 4;

        private const int CELLS_LEFT = 42;
        private const int CELLS_TOP = 69;
        private const int CELL_INNER_WIDTH = 79;
        private const int CELL_INNER_HEIGHT = 24;

        /// <summary>Past this, gold is shown in thousands, since its box holds six digits.</summary>
        private const int LARGEST_FULL_GOLD = 999_999;

        /// <summary>Where each column's text starts, past the widest icon in it, and how much room it has.</summary>
        private static readonly (int X, int Width)[] _textColumns = { (75, 46), (145, 40), (231, 46), (312, 56) };

        public ParadiseStatusGump(World world) : base(world)
        {
            _labels = new Label[(int)MobileStats.NumStats];

            AddBackground();

            // The name stays centered in what the buff button and its text leave free.
            int nameLeft = AddBuffButton() + NAME_MARGIN;
            AddLabel(MobileStats.Name, nameLeft, HEADER_Y, (HEADER_CENTER - nameLeft) * 2);

            AddLock(0, 76);
            AddLock(1, 102);
            AddLock(2, 132);

            AddCell(0, 0, "strength", MobileStats.Strength);
            AddCell(0, 1, "dexterity", MobileStats.Dexterity);
            AddCell(0, 2, "intelligence", MobileStats.Intelligence);

            AddCell(1, 0, "hit_points", MobileStats.HealthCurrent, MobileStats.HealthMax);
            AddCell(1, 1, "stamina", MobileStats.StaminaCurrent, MobileStats.StaminaMax);
            AddCell(1, 2, "mana", MobileStats.ManaCurrent, MobileStats.ManaMax);

            AddCell(2, 0, "maximum_stats", MobileStats.StatCap);
            AddCell(2, 1, "armor", MobileStats.AR);
            AddCell(2, 2, "weight", MobileStats.WeightCurrent, MobileStats.WeightMax);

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

            int width = original.UV.Width - REMOVED_WIDTH;
            int height = original.UV.Height - REMOVED_HEIGHT;
            const int right = CUT_X + REMOVED_WIDTH;
            const int bottom = CUT_Y + REMOVED_HEIGHT;

            Add(
                new GumpPicMosaic(
                    BACKGROUND,
                    width,
                    height,
                    // The four corners, closed up around the missing columns and row.
                    Cut(0, 0, CUT_X, CUT_Y, 0, 0),
                    Cut(right, 0, width - CUT_X, CUT_Y, CUT_X, 0),
                    Cut(0, bottom, CUT_X, height - CUT_Y, 0, CUT_Y),
                    Cut(right, bottom, width - CUT_X, height - CUT_Y, CUT_X, CUT_Y),
                    // The title, moved back to the middle, and blank banner over where its end was.
                    Cut(196, 25, 180, 17, 114, 25),
                    Cut(458, 25, 76, 17, 294, 25),
                    // Gold goes in damage increase's cell, and the armor shield covers luck's clover.
                    Cut(452, 153, 78, 25, 288, 97),
                    Cut(454, 70, 20, 20, 211, 99)
                )
            );
        }

        private static GumpPicMosaic.Piece Cut(int x, int y, int width, int height, int targetX, int targetY) =>
            new(new Rectangle(x, y, width, height), targetX, targetY);

        /// <summary>Adds the text and tooltip of one cell: a single value, or a value over its maximum.</summary>
        private void AddCell(int column, int row, string tooltipKey, MobileStats stat, MobileStats? maximum = null)
        {
            (int textX, int textWidth) = _textColumns[column];
            int top = row * CELL_HEIGHT;

            if (maximum is { } maximumStat)
            {
                AddLabel(stat, textX, 70 + top, textWidth);
                Add(new Line(textX + 5, 82 + top, textWidth - 5, 1, LINE_COLOR));
                AddLabel(maximumStat, textX, 83 + top, textWidth);
            }
            else
            {
                AddLabel(stat, textX, 77 + top, textWidth);
            }

            Add(
                new HitBox(
                    CELLS_LEFT + column * CELL_WIDTH,
                    CELLS_TOP + top,
                    CELL_INNER_WIDTH,
                    CELL_INNER_HEIGHT,
                    TazLang.Get(tooltipKey),
                    0
                )
                { CanMove = true }
            );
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
            var corner = new Point(540 - REMOVED_WIDTH, 180 - REMOVED_HEIGHT);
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
            SetLabel(MobileStats.HealthCurrent, player.Hits.ToString());
            SetLabel(MobileStats.HealthMax, player.HitsMax.ToString());
            SetLabel(MobileStats.StaminaCurrent, player.Stamina.ToString());
            SetLabel(MobileStats.StaminaMax, player.StaminaMax.ToString());
            SetLabel(MobileStats.ManaCurrent, player.Mana.ToString());
            SetLabel(MobileStats.ManaMax, player.ManaMax.ToString());
            SetLabel(MobileStats.StatCap, player.StatsCap.ToString());
            SetLabel(MobileStats.AR, player.PhysicalResistance.ToString());
            SetLabel(MobileStats.WeightCurrent, player.Weight.ToString());
            SetLabel(MobileStats.WeightMax, player.WeightMax.ToString());
            SetLabel(MobileStats.Damage, $"{player.DamageMin}-{player.DamageMax}");
            SetLabel(MobileStats.Gold, player.Gold > LARGEST_FULL_GOLD ? $"{player.Gold / 1000}k" : player.Gold.ToString());
            SetLabel(MobileStats.Followers, $"{player.Followers}/{player.FollowersMax}");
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
