#nullable enable

using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Gumps.CharCreation;

/// <summary>A starting town's name, drawn on the map in ink, or in white while it's lit.</summary>
internal sealed class TownNamePicture : Control
{
    private readonly Texture2D _ink;
    private readonly Texture2D _lit;

    /// <param name="ink">The name in ink. The loader owns it, so it isn't disposed here.</param>
    /// <param name="lit">The name in white, the same size.</param>
    public TownNamePicture(Texture2D ink, Texture2D lit)
    {
        _ink = ink;
        _lit = lit;
        Width = ink.Width;
        Height = ink.Height;
        CanMove = false;
        AcceptMouseInput = true;
    }

    /// <summary>Whether the town is selected or under the mouse.</summary>
    public bool IsLit { get; set; }

    /// <inheritdoc />
    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        Texture2D picture = IsLit ? _lit : _ink;

        if (IsDisposed || picture.IsDisposed)
        {
            return false;
        }

        batcher.Draw(picture, new Rectangle(x, y, Width, Height), picture.Bounds, ShaderHueTranslator.GetHueVector(0, false, Alpha, true));

        return base.Draw(batcher, x, y);
    }
}
