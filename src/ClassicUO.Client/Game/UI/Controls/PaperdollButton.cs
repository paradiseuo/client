#nullable enable

using ClassicUO.Input;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Controls;

/// <summary>A button on the player's own paperdoll. <see cref="PaperdollButtonArt"/> makes its images.</summary>
public class PaperdollButton : Control
{
    /// <summary>Width of every button image, in unscaled pixels.</summary>
    public const int WIDTH = 64;

    /// <summary>Height of every button image, in unscaled pixels.</summary>
    public const int HEIGHT = 21;

    private readonly int _buttonId;
    private bool _isPressed;
    private string _word;

    /// <summary>Creates a button that reports its clicks to the gump's <c>OnButtonClick</c>.</summary>
    /// <param name="buttonId">The ID the gump receives when the button is clicked.</param>
    /// <param name="word">The word on the button, such as <c>story</c>.</param>
    public PaperdollButton(int buttonId, string word)
    {
        _buttonId = buttonId;
        Width = WIDTH;
        Height = HEIGHT;
        AcceptMouseInput = true;
        CanMove = false;
        WantUpdateSize = false;
        _word = word;
    }

    /// <inheritdoc/>
    public override ClickPriority Priority => ClickPriority.High;

    /// <summary>Switches to another button's images, keeping the button's size and place.</summary>
    /// <param name="word">The word on the button, such as <c>war</c>.</param>
    public void SetImage(string word) => _word = word;

    /// <inheritdoc/>
    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        if (IsDisposed || Width <= 0 || Height <= 0)
            return false;

        PaperdollButtonArt.Images images = PaperdollButtonArt.Get(_word, Width, Height);
        Texture2D? texture = !MouseIsOver ? images.Normal : _isPressed ? images.Pressed : images.Over;

        if (texture == null)
            return false;

        Vector3 hue = ShaderHueTranslator.GetHueVector(0, false, Alpha, true);
        batcher.Draw(texture, new Rectangle(x, y, Width, Height), texture.Bounds, hue);

        return base.Draw(batcher, x, y);
    }

    /// <inheritdoc/>
    public override void OnMouseDown(int x, int y, MouseButtonType button)
    {
        if (button == MouseButtonType.Left)
            _isPressed = true;
    }

    /// <inheritdoc/>
    public override void OnMouseUp(int x, int y, MouseButtonType button)
    {
        if (button != MouseButtonType.Left)
            return;

        _isPressed = false;

        if (!MouseIsOver)
            return;

        OnButtonClick(_buttonId);

        // Without this, a second quick click would count as double-clicking the paperdoll.
        Mouse.LastLeftButtonClickTime = 0;
        Mouse.CancelDoubleClick = true;
    }
}
