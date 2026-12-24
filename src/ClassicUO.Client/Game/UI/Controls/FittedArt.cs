#nullable enable

using System;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Controls
{
    /// <summary>
    /// Item art centered in a box by its visible pixels, since most art has uneven empty space around it.
    /// </summary>
    internal sealed class FittedArt : Control
    {
        private readonly ushort _graphic;

        /// <param name="graphic">Item art to draw.</param>
        /// <param name="width">Width of the box.</param>
        /// <param name="height">Height of the box.</param>
        public FittedArt(ushort graphic, int width, int height)
        {
            _graphic = graphic;
            Width = width;
            Height = height;
            WantUpdateSize = false;
            AcceptMouseInput = false;
        }

        /// <summary>
        /// Where art of a given size goes in a box. Art too big for it shrinks. Small art is only doubled,
        /// since anything between would make its pixels uneven.
        /// </summary>
        internal static Rectangle Fit(int artWidth, int artHeight, int boxWidth, int boxHeight)
        {
            float room = Math.Min(boxWidth / (float)artWidth, boxHeight / (float)artHeight);
            float scale = room >= 2f ? 2f : Math.Min(1f, room);
            int width = Math.Max(1, (int)(artWidth * scale));
            int height = Math.Max(1, (int)(artHeight * scale));

            return new Rectangle((boxWidth - width) / 2, (boxHeight - height) / 2, width, height);
        }

        /// <inheritdoc/>
        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            ref readonly SpriteInfo art = ref Client.Game.UO.Arts.GetArt(_graphic);
            Rectangle visible = Client.Game.UO.Arts.GetRealArtBounds(_graphic);

            if (art.Texture != null && visible.Width > 0 && visible.Height > 0)
            {
                Rectangle target = Fit(visible.Width, visible.Height, Width, Height);
                target.Offset(x, y);

                batcher.Draw
                (
                    art.Texture,
                    target,
                    new Rectangle(art.UV.X + visible.X, art.UV.Y + visible.Y, visible.Width, visible.Height),
                    ShaderHueTranslator.GetHueVector(0, false, Alpha)
                );
            }

            return base.Draw(batcher, x, y);
        }
    }
}
