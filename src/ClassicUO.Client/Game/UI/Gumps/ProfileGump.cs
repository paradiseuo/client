// SPDX-License-Identifier: BSD-2-Clause

using System;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Assets;
using ClassicUO.Network;

namespace ClassicUO.Game.UI.Gumps
{
    public class ProfileGump : Gump
    {
        private const int _diffY = 22;
        private readonly DataBox _databox;
        private readonly GumpPic _gumpPic;
        private readonly HitBox _hitBox;
        private bool _isMinimized;
        private readonly ExpandableScroll _scroll;
        private readonly bool _canEdit;

        /// <summary>The story as the server last had it.</summary>
        private string _savedText;
        private long _nextSave;

        /// <summary>The scroll's height when it was last fitted to the text, so dragging it by hand ends the fitting.</summary>
        private int _fittedHeight;

        private int _lastCaretY;

        private const int SCROLL_HEIGHT = 300;

        /// <summary>How many lines a long story may add to the scroll before it scrolls instead.</summary>
        private const int MAX_EXTRA_LINES = 5;

        /// <summary>Milliseconds between saves while a story is being written.</summary>
        private const int SAVE_INTERVAL = 15_000;
        private readonly ScrollArea _scrollArea;
        private readonly StoryTextBox _textBox;

        public ProfileGump(World world, uint serial, string header, string footer, string body, bool canEdit) : base(world, serial, 0)
        {
            _canEdit = canEdit;
            Height = SCROLL_HEIGHT + _diffY;
            CanMove = true;
            AcceptKeyboardInput = true;
            CanCloseWithRightClick = true;

            Add(_gumpPic = new GumpPic(143, 0, 0x82D, 0));
            _gumpPic.MouseDoubleClick += _picBase_MouseDoubleClick;

            Add(_scroll = new ExpandableScroll(0, _diffY, SCROLL_HEIGHT, 0x0820));
            _fittedHeight = SCROLL_HEIGHT;

            _scrollArea = new ScrollArea
            (
                22,
                32 + _diffY,
                272 - 22,
                Height - (96 + _diffY),
                false
            );

            var topText = new Label
            (
                header,
                true,
                0,
                font: 1,
                maxwidth: 140
            )
            {
                X = 53,
                Y = 6
            };

            _scrollArea.Add(topText);

            int offsetY = topText.Height - 15;

            _scrollArea.Add(new GumpPic(4, offsetY, 0x005C, 0));

            _scrollArea.Add
            (
                new GumpPicTiled
                (
                    56,
                    offsetY,
                    138,
                    0,
                    0x005D
                )
            );

            _scrollArea.Add(new GumpPic(194, offsetY, 0x005E, 0));

            offsetY += 44;

            _textBox = new StoryTextBox(1, 220)
            {
                X = 4,
                Y = offsetY,
                IsEditable = canEdit
            };

            _textBox.TextChanged += _textBox_TextChanged;
            _textBox.SetStory(body);
            _savedText = _textBox.Text;
            _nextSave = Time.Ticks + SAVE_INTERVAL;
            _scrollArea.Add(_textBox);


            _databox = new DataBox(4, _textBox.Height + 3, 1, 1);
            _databox.WantUpdateSize = true;

            _databox.Add(new GumpPic(4, 0, 0x005F, 0));

            _databox.Add
            (
                new GumpPicTiled
                (
                    13,
                    0 + 9,
                    197,
                    0,
                    0x0060
                )
            );

            _databox.Add(new GumpPic(210, 0, 0x0061, 0));

            _databox.Add
            (
                new Label
                (
                    footer,
                    true,
                    0,
                    font: 1,
                    maxwidth: 220
                )
                {
                    X = 2,
                    Y = 26
                }
            );

            Add(_scrollArea);
            _scrollArea.Add(_databox);

            _lastCaretY = _textBox.CaretY;

            Add(_hitBox = new HitBox(143, 0, 23, 24));
            _hitBox.MouseUp += _hitBox_MouseUp;
        }

        public bool IsMinimized
        {
            get => _isMinimized;
            set
            {
                if (_isMinimized != value)
                {
                    _isMinimized = value;

                    _gumpPic.Graphic = value ? (ushort) 0x9D4 : (ushort) 0x82D;

                    if (value)
                    {
                        _gumpPic.X = 0;
                    }
                    else
                    {
                        _gumpPic.X = 143;
                    }

                    foreach (Control c in Children)
                    {
                        c.IsVisible = !value;
                    }

                    _gumpPic.IsVisible = true;
                    WantUpdateSize = true;
                }
            }
        }


        public override void Update()
        {
            FitToText();

            if (Time.Ticks >= _nextSave)
                SaveStory();

            _scrollArea.Height = Height - (96 + _diffY);
            _databox.Y = _textBox.Bounds.Bottom + 3;
            _databox.WantUpdateSize = true;
            WantUpdateSize = true;
            base.Update();
            FollowCaret();
        }

        /// <summary>Scrolls to the typing cursor whenever it moves to another line.</summary>
        private void FollowCaret()
        {
            if (!_canEdit || IsMinimized || _textBox.CaretY == _lastCaretY)
                return;

            _lastCaretY = _textBox.CaretY;
            int top = _textBox.Y + _lastCaretY;
            _scrollArea.ScrollIntoView(top, top + LineHeight);
        }

        private void _textBox_TextChanged(object sender, EventArgs e) => _textBox.Height = Math.Max
            (
                Client.Game.UO.FileManager.Fonts.GetHeightUnicode
                (
                    1,
                    _textBox.Text,
                    220,
                    TEXT_ALIGN_TYPE.TS_LEFT,
                    0x0
                ) + 5,
                20
            );

        private void _hitBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtonType.Left && !IsMinimized)
            {
                IsMinimized = true;
            }
        }

        private void _picBase_MouseDoubleClick(object sender, MouseDoubleClickEventArgs e)
        {
            if (e.Button == MouseButtonType.Left && IsMinimized)
            {
                IsMinimized = false;
            }
        }

        public override void OnButtonClick(int buttonID)
        {
            // necessary to avoid closing
        }

        /// <summary>Sends the story to the server if it has changed since the last time.</summary>
        private void SaveStory()
        {
            _nextSave = Time.Ticks + SAVE_INTERVAL;

            if (!_canEdit || _savedText == _textBox.Text)
                return;

            if (World.Player == null || World.Player.IsDestroyed || !AsyncNetClient.Socket.IsConnected)
                return;

            _savedText = _textBox.Text;
            AsyncNetClient.Socket.Send_ProfileUpdate(LocalSerial, _savedText);
        }

        private static int LineHeight =>
            Client.Game.UO.FileManager.Fonts.GetHeightUnicode(1, "A", 220, TEXT_ALIGN_TYPE.TS_LEFT, 0x0);

        /// <summary>
        /// Makes the scroll taller for a story that doesn't fit, by at most <see cref="MAX_EXTRA_LINES"/> lines.
        /// </summary>
        private void FitToText()
        {
            if (IsMinimized || _scroll.SpecialHeight != _fittedHeight)
                return;

            int room = SCROLL_HEIGHT - 96;
            int needed = _textBox.Bounds.Bottom + 3 + _databox.Height;
            int height = SCROLL_HEIGHT + Math.Clamp(needed - room, 0, LineHeight * MAX_EXTRA_LINES);

            if (height == _fittedHeight)
                return;

            _scroll.Resize(height);
            _fittedHeight = _scroll.SpecialHeight;
        }

        public override void Dispose()
        {
            if (!IsDisposed)
                SaveStory();

            base.Dispose();
        }
    }
}