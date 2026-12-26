#nullable enable

using System;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Controls;

/// <summary>
/// Draws rectangles cut from one gump graphic, rearranged into a new picture. Lets a gump reuse art that the player's
/// own files hold as a single image, icons and frame together.
/// </summary>
public class GumpPicMosaic : GumpPicBase
{
    private readonly Piece[] _pieces;
    private readonly Point _size;

    /// <param name="graphic">The gump graphic the pieces are cut from.</param>
    /// <param name="width">Width of the finished picture, before scaling.</param>
    /// <param name="height">Height of the finished picture, before scaling.</param>
    /// <param name="pieces">What to cut and where it goes. Later pieces cover earlier ones.</param>
    public GumpPicMosaic(ushort graphic, int width, int height, params Piece[] pieces)
    {
        Graphic = graphic;
        _size = new Point(width, height);
        _pieces = pieces;
        Width = width;
        Height = height;
    }

    /// <summary>A click lands only where the piece on top has a visible pixel, as on a whole gump picture.</summary>
    /// <param name="x">Horizontal position inside the control.</param>
    /// <param name="y">Vertical position inside the control.</param>
    /// <returns>Whether the picture is drawn there.</returns>
    public override bool Contains(int x, int y)
    {
        int nativeX = (int)((x - Offset.X) / InternalScale);
        int nativeY = (int)((y - Offset.Y) / InternalScale);

        for (int i = _pieces.Length - 1; i >= 0; i--)
        {
            ref readonly Piece piece = ref _pieces[i];

            if (piece.Target.Contains(nativeX, nativeY))
            {
                return Client.Game.UO.Gumps.PixelCheck(
                    Graphic,
                    piece.Source.X + nativeX - piece.Target.X,
                    piece.Source.Y + nativeY - piece.Target.Y
                );
            }
        }

        return false;
    }

    /// <inheritdoc />
    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        if (IsDisposed)
        {
            return false;
        }

        ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(Graphic);

        if (gumpInfo.Texture == null)
        {
            return base.Draw(batcher, x, y);
        }

        Vector3 hueVector = ShaderHueTranslator.GetHueVector(Hue, IsPartialHue, Alpha, true);
        double scaleX = Width * Scale / _size.X;
        double scaleY = Height * Scale / _size.Y;

        foreach (Piece piece in _pieces)
        {
            // Both edges are rounded, not the size, so neighbors still meet at a fractional scale.
            int left = (int)Math.Round(piece.Target.Left * scaleX);
            int top = (int)Math.Round(piece.Target.Top * scaleY);
            int right = (int)Math.Round(piece.Target.Right * scaleX);
            int bottom = (int)Math.Round(piece.Target.Bottom * scaleY);
            Rectangle uv = gumpInfo.UV;

            batcher.Draw(
                gumpInfo.Texture,
                new Rectangle(x + left, y + top, right - left, bottom - top),
                new Rectangle(uv.X + piece.Source.X, uv.Y + piece.Source.Y, piece.Source.Width, piece.Source.Height),
                hueVector
            );
        }

        return base.Draw(batcher, x, y);
    }

    /// <summary>One rectangle of the graphic and where its top left corner goes.</summary>
    /// <param name="Source">The rectangle to cut, in the graphic's own pixels.</param>
    /// <param name="X">Left edge in the finished picture.</param>
    /// <param name="Y">Top edge in the finished picture.</param>
    public readonly record struct Piece(Rectangle Source, int X, int Y)
    {
        /// <summary>The space the piece fills in the finished picture.</summary>
        public Rectangle Target => new(X, Y, Source.Width, Source.Height);
    }
}
