#nullable enable

using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI.Gumps;

/// <summary>
/// The background of the player's own health bar. The UO files' art has the letters H, M, and S drawn on it, so this trades
/// the last two, to list hit points, stamina, and mana in the same order as the status window.
/// </summary>
internal sealed class PlayerBarBackground : GumpPic
{
    // The part of the art around each letter. Both sit the same way beside their bars.
    private static readonly Rectangle _middleLetter = new(14, 25, 20, 11);
    private static readonly Rectangle _bottomLetter = new(14, 38, 20, 11);

    public PlayerBarBackground(ushort graphic) : base(0, 0, graphic, 0)
    {
    }

    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        if (!base.Draw(batcher, x, y))
            return false;

        DrawPart(batcher, x, y, _bottomLetter, _middleLetter);
        DrawPart(batcher, x, y, _middleLetter, _bottomLetter);

        return true;
    }

    private void DrawPart(UltimaBatcher2D batcher, int x, int y, Rectangle from, Rectangle to)
    {
        ref readonly SpriteInfo art = ref Client.Game.UO.Gumps.GetGump(Graphic);

        if (art.Texture == null)
            return;

        batcher.Draw
        (
            art.Texture,
            new Rectangle(x + to.X, y + to.Y, to.Width, to.Height),
            new Rectangle(art.UV.X + from.X, art.UV.Y + from.Y, from.Width, from.Height),
            ShaderHueTranslator.GetHueVector(Hue, IsPartialHue, Alpha, true)
        );
    }
}
