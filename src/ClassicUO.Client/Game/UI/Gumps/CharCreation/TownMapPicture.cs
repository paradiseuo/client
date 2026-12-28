#nullable enable

using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Gumps.CharCreation;

/// <summary>A starting town's gem or name on the map, which lights up while the town is selected or under the mouse.</summary>
internal sealed class TownMapPicture : Control
{
    private readonly Texture2D _plain;
    private readonly Texture2D _lit;

    /// <param name="plain">How it looks at rest. The loader owns it, so it isn't disposed here.</param>
    /// <param name="lit">How it looks lit, at the same size.</param>
    public TownMapPicture(Texture2D plain, Texture2D lit)
    {
        _plain = plain;
        _lit = lit;
        Width = plain.Width;
        Height = plain.Height;
        CanMove = false;
        AcceptMouseInput = true;
    }

    /// <summary>Whether the town is selected or under the mouse.</summary>
    public bool IsLit { get; set; }

    /// <inheritdoc />
    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        Texture2D picture = IsLit ? _lit : _plain;

        if (IsDisposed || picture.IsDisposed)
        {
            return false;
        }

        batcher.Draw(picture, new Rectangle(x, y, Width, Height), picture.Bounds, ShaderHueTranslator.GetHueVector(0, false, Alpha, true));

        return base.Draw(batcher, x, y);
    }
}
