// SPDX-License-Identifier: BSD-2-Clause

using System;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Assets;
using ClassicUO.Renderer;

namespace ClassicUO.Game.UI.Gumps
{
    public class QuestionGump : Gump
    {
        public QuestionType Type = QuestionType.Unknown;

        /// <summary>The space inside the frame that holds the message.</summary>
        private const int MESSAGE_X = 27;
        private const int MESSAGE_WIDTH = 120;
        private const int MESSAGE_CENTER_Y = 46;

        private readonly Action<bool> _result;

        public QuestionGump(World world, string message, Action<bool> result) : base(world, 0, 0)
        {
            CanCloseWithRightClick = true;
            var ab = new AlphaBlendControl(0.15f) { Width = ScaleHelper.LogicalWindowWidth, Height = ScaleHelper.LogicalWindowHeight };
            Add(ab);

            Add(new GumpPic(0, 0, 0x0816, 0));

            ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(0x0816);

            Width = gumpInfo.UV.Width;
            Height = gumpInfo.UV.Height;

            var label = new Label(message, false, 0x0386, MESSAGE_WIDTH, font: 1, align: TEXT_ALIGN_TYPE.TS_CENTER) { X = MESSAGE_X };
            label.Y = MESSAGE_CENTER_Y - label.Height / 2;
            Add(label);

            Add(
                new Button((int)Buttons.Cancel, 0x817, 0x818, 0x0819)
                {
                    X = 37,
                    Y = 75,
                    ButtonAction = ButtonAction.Activate
                }
            );

            Add(
                new Button((int)Buttons.Ok, 0x81A, 0x81B, 0x081C)
                {
                    X = 100,
                    Y = 75,
                    ButtonAction = ButtonAction.Activate
                }
            );

            CanMove = false;
            IsModal = true;

            CenterXInScreen();
            CenterYInScreen();

            ab.X = -X;
            ab.Y = -Y;

            WantUpdateSize = false;
            _result = result;
        }

        public override void OnButtonClick(int buttonID)
        {
            switch (buttonID)
            {
                case 0:
                    _result(false);
                    Dispose();

                    break;

                case 1:
                    _result(true);
                    Dispose();

                    break;
            }
        }

        private enum Buttons
        {
            Cancel,
            Ok
        }

        public enum QuestionType
        {
            Unknown,
            Attack
        }
    }
}
