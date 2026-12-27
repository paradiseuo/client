#nullable enable

using ClassicUO.Assets;
using FontStashSharp;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Controls;

/// <summary>A small button in a classic gump that is a single symbol, brighter under the mouse.</summary>
public class GlyphButton : Control
{
    private const float RESTING_ALPHA = 0.75f;

    private readonly TextBox _glyph;

    /// <summary>Creates the button. Its corner is moved into place by whatever holds it.</summary>
    /// <param name="glyph">The symbol, from Noto Sans Symbols 2.</param>
    /// <param name="size">The button's width and height.</param>
    /// <param name="glyphSize">Point size the symbol is drawn at.</param>
    public GlyphButton(string glyph, int size, int glyphSize)
    {
        Width = size;
        Height = size;
        AcceptMouseInput = true;

        _glyph = TextBox.GetOne(glyph, EmbeddedFontNames.NOTO_SANS_2_SYMBOLS, glyphSize, Color.White, TextBox.RTLOptions.Default());
        _glyph.AcceptMouseInput = false;
        _glyph.Alpha = RESTING_ALPHA;

        // A symbol sits high and to one side of its line, so it's centered by where its ink lands.
        Bounds ink = TrueTypeLoader.Instance.GetFont(EmbeddedFontNames.NOTO_SANS_2_SYMBOLS, glyphSize).TextBounds(glyph, Vector2.Zero);
        _glyph.X = (int)((size - ink.X - ink.X2) / 2f);
        _glyph.Y = (int)((size - ink.Y - ink.Y2) / 2f);
        Add(_glyph);

        MouseEnter += (_, _) => _glyph.Alpha = 1f;
        MouseExit += (_, _) => _glyph.Alpha = RESTING_ALPHA;
    }
}
