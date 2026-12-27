#nullable enable

using ClassicUO.Assets;
using ClassicUO.Input;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Controls;

/// <summary>A paperdoll button drawn from the client's own images instead of the UO files' art.</summary>
public class PaperdollButton : Control
{
    /// <summary>Width of every button image, in unscaled pixels.</summary>
    public const int WIDTH = 64;

    /// <summary>Height of every button image, in unscaled pixels.</summary>
    public const int HEIGHT = 21;

    private readonly int _buttonId;
    private bool _isPressed;
    private Texture2D? _normal;
    private Texture2D? _over;
    private Texture2D? _pressed;

    /// <summary>Creates a button that reports its clicks to the gump's <c>OnButtonClick</c>.</summary>
    /// <param name="buttonId">The ID the gump receives when the button is clicked.</param>
    /// <param name="image">The word in the image's file name, such as <c>story</c>.</param>
    public PaperdollButton(int buttonId, string image)
    {
        _buttonId = buttonId;
        Width = WIDTH;
        Height = HEIGHT;
        AcceptMouseInput = true;
        CanMove = false;
        WantUpdateSize = false;
        SetImage(image);
    }

    /// <inheritdoc/>
    public override ClickPriority Priority => ClickPriority.High;

    /// <summary>Switches to another button's images, keeping the button's size and place.</summary>
    /// <param name="image">The word in the image's file name, such as <c>war</c>.</param>
    public void SetImage(string image)
    {
        _normal = Load(image, "normal");
        _over = Load(image, "over");
        _pressed = Load(image, "pressed");
    }

    /// <inheritdoc/>
    public override bool Draw(UltimaBatcher2D batcher, int x, int y)
    {
        Texture2D? texture = !MouseIsOver ? _normal : _isPressed ? _pressed : _over;

        if (IsDisposed || texture == null)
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

    private static Texture2D Load(string image, string state)
    {
        ExternalImageLoader.Instance.TryGetEmbeddedTexture($"paperdoll-{image}-{state}.png", out Texture2D texture);

        return texture;
    }
}
