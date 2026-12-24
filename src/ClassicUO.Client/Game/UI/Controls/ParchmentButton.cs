#nullable enable

using System;
using ClassicUO.Assets;
using ClassicUO.Input;
using ClassicUO.Renderer;

namespace ClassicUO.Game.UI.Controls
{
    /// <summary>
    /// A clickable parchment box, with an optional centered caption. Controls added on top of it must not
    /// accept mouse input, or they take the click themselves.
    /// </summary>
    internal sealed class ParchmentButton : Control
    {
        private const ushort BACKGROUND_GRAPHIC = 0x0BB8;
        private const float HOVER_ALPHA = 0.75f;

        private readonly ResizePic _background;

        /// <summary>
        /// Raised on a left click. A fast second click counts as another click, not a double-click.
        /// </summary>
        public event Action? Clicked;

        /// <param name="width">Width of the box.</param>
        /// <param name="height">Height of the box.</param>
        /// <param name="caption">Text centered in the box, or empty for none.</param>
        public ParchmentButton(int width, int height, string caption = "")
        {
            Width = width;
            Height = height;
            WantUpdateSize = false;
            CanMove = false;

            Add(_background = new ResizePic(BACKGROUND_GRAPHIC) { Width = width, Height = height, AcceptMouseInput = false });

            if (caption.Length == 0)
            {
                return;
            }

            var label = new Label(caption, true, 0, width, 1, FontStyle.Cropped, TEXT_ALIGN_TYPE.TS_CENTER);
            label.Y = (height - label.Height) >> 1;
            Add(label);
        }

        /// <inheritdoc/>
        public override void OnMouseUp(int x, int y, MouseButtonType button)
        {
            if (button != MouseButtonType.Left)
            {
                base.OnMouseUp(x, y, button);

                return;
            }

            if (!MouseIsOver)
            {
                return;
            }

            Mouse.LastLeftButtonClickTime = 0;
            Mouse.CancelDoubleClick = true;
            Clicked?.Invoke();
        }

        /// <inheritdoc/>
        protected override void OnMouseEnter(int x, int y) => _background.Alpha = HOVER_ALPHA;

        /// <inheritdoc/>
        protected override void OnMouseExit(int x, int y) => _background.Alpha = 1f;
    }
}
