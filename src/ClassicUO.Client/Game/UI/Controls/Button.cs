// SPDX-License-Identifier: BSD-2-Clause

using System.Collections.Generic;
using ClassicUO.Game.Scenes;
using ClassicUO.Input;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Controls
{
    public enum ButtonAction
    {
        Default = 0,
        SwitchPage = 0,
        Activate = 1
    }

    public class Button : Control
    {
        private string _caption;
        private bool _entered;
        private bool _hasBeenClicked; //Use in python api
        private readonly RenderedText[] _fontTexture;
        private ushort _normal, _pressed, _over;
        private Vector3 hueVector;
        private int hue;

        public Button(
            int buttonID,
            ushort normal,
            ushort pressed,
            ushort over = 0,
            string caption = "",
            byte font = 0,
            bool isunicode = true,
            ushort normalHue = ushort.MaxValue,
            ushort hoverHue = ushort.MaxValue
        )
        {
            ButtonID = buttonID;
            _normal = normal;
            _pressed = pressed;
            _over = over;

            ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(normal);
            if (gumpInfo.Texture == null)
            {
                Dispose();

                return;
            }

            Width = gumpInfo.UV.Width;
            Height = gumpInfo.UV.Height;
            FontHue = normalHue == ushort.MaxValue ? (ushort)0 : normalHue;
            HueHover = hoverHue == ushort.MaxValue ? normalHue : hoverHue;

            if (!string.IsNullOrEmpty(caption) && normalHue != ushort.MaxValue)
            {
                _fontTexture = new RenderedText[2];

                _caption = caption;

                _fontTexture[0] = RenderedText.Create(caption, FontHue, font, isunicode);

                if (hoverHue != ushort.MaxValue)
                {
                    _fontTexture[1] = RenderedText.Create(caption, HueHover, font, isunicode);
                }
            }

            CanMove = false;
            AcceptMouseInput = true;
            CanCloseWithEsc = false;

            hueVector = ShaderHueTranslator.GetHueVector(Hue, false, Alpha, true);
        }

        public Button(List<string> parts)
            : this(
                parts.Count >= 8 ? int.Parse(parts[7]) : 0,
                UInt16Converter.Parse(parts[3]),
                UInt16Converter.Parse(parts[4])
            )
        {
            X = int.Parse(parts[1]);
            Y = int.Parse(parts[2]);

            if (parts.Count >= 6)
            {
                int action = int.Parse(parts[5]);

                ButtonAction = action == 0 ? ButtonAction.SwitchPage : ButtonAction.Activate;
            }

            ToPage = parts.Count >= 7 ? int.Parse(parts[6]) : 0;
            WantUpdateSize = false;
            ContainsByBounds = true;
            IsFromServer = true;
        }

        public bool IsClicked { get; set; }

        public int ButtonID { get; }

        public ButtonAction ButtonAction { get; set; }

        public int ToPage { get; set; }

        public override ClickPriority Priority => ClickPriority.High;

        public ushort ButtonGraphicNormal
        {
            get => _normal;
            set
            {
                _normal = value;

                ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(value);

                Width = gumpInfo.UV.Width;
                Height = gumpInfo.UV.Height;
            }
        }

        public ushort ButtonGraphicPressed
        {
            get => _pressed;
            set
            {
                _pressed = value;

                ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(value);

                Width = gumpInfo.UV.Width;
                Height = gumpInfo.UV.Height;
            }
        }

        public ushort ButtonGraphicOver
        {
            get => _over;
            set
            {
                _over = value;

                ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(value);

                Width = gumpInfo.UV.Width;
                Height = gumpInfo.UV.Height;
            }
        }

        public int Hue
        {
            get => hue; set
            {
                hue = value;
                hueVector = ShaderHueTranslator.GetHueVector(Hue, false, Alpha, true);

            }
        }
        public ushort FontHue { get; }

        public ushort HueHover { get; }

        public bool FontCenter { get; set; }

        /// <summary>
        /// The part of the caption's picture that a centered caption is placed by, or empty for all of it. The picture has
        /// uneven space around the letters, so centering all of it leaves them off center.
        /// </summary>
        public Rectangle CaptionInk { get; set; }

        public bool ContainsByBounds { get; set; }

        /// <summary>The button's label. A button made without one can't be given one later.</summary>
        public string Caption
        {
            get => _caption;
            set
            {
                if (_fontTexture == null || _caption == value)
                    return;

                _caption = value;

                foreach (RenderedText text in _fontTexture)
                {
                    if (text != null)
                        text.Text = value;
                }
            }
        }

        protected override void OnMouseEnter(int x, int y) => _entered = true;

        protected override void OnMouseExit(int x, int y) => _entered = false;

        public override void AlphaChanged(float oldValue, float newValue)
        {
            base.AlphaChanged(oldValue, newValue);
            hueVector = ShaderHueTranslator.GetHueVector(Hue, false, Alpha, true);
        }

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            Texture2D texture = null;
            Rectangle bounds = Rectangle.Empty;

            if (_entered || IsClicked)
            {
                if (IsClicked && _pressed > 0)
                {
                    ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(_pressed);
                    texture = gumpInfo.Texture;
                    bounds = gumpInfo.UV;
                }

                if (texture == null && _over > 0)
                {
                    ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(_over);
                    texture = gumpInfo.Texture;
                    bounds = gumpInfo.UV;
                }
            }

            if (texture == null)
            {
                ref readonly SpriteInfo gumpInfo = ref Client.Game.UO.Gumps.GetGump(_normal);
                texture = gumpInfo.Texture;
                bounds = gumpInfo.UV;
            }

            if (texture == null)
            {
                return false;
            }

            DrawArt(batcher, texture, bounds, x, y, hueVector);
            DrawBehindCaption(batcher, x, y);

            if (!string.IsNullOrEmpty(_caption))
            {
                RenderedText textTexture = _fontTexture[_entered ? 1 : 0];

                double scale = InternalScale;

                if (FontCenter)
                {
                    int yoffset = IsClicked ? 1 : 0;
                    Rectangle ink = CaptionInk.IsEmpty ? new Rectangle(0, 0, textTexture.Width, textTexture.Height) : CaptionInk;

                    textTexture.Draw(
                        batcher,
                        x + ((Width - (int)(ink.Width * scale)) >> 1) - (int)(ink.X * scale),
                        y + yoffset + ((Height - (int)(ink.Height * scale)) >> 1) - (int)(ink.Y * scale),
                        scale
                    );
                }
                else
                {
                    textTexture.Draw(batcher, x, y, scale);
                }
            }

            return base.Draw(batcher, x, y);
        }

        /// <summary>Draws the button's art, stretched to the button's size.</summary>
        /// <param name="batcher">What it's drawn with.</param>
        /// <param name="texture">The texture that holds the art.</param>
        /// <param name="source">The art's place in the texture.</param>
        /// <param name="x">Left edge on the screen.</param>
        /// <param name="y">Top edge on the screen.</param>
        /// <param name="hue">The art's hue and opacity.</param>
        protected virtual void DrawArt(UltimaBatcher2D batcher, Texture2D texture, Rectangle source, int x, int y, Vector3 hue) =>
            batcher.Draw(texture, new Rectangle(x, y, Width, Height), source, hue);

        /// <summary>Draws over the button's art and under its caption.</summary>
        protected virtual void DrawBehindCaption(UltimaBatcher2D batcher, int x, int y) { }

        /// <summary>
        /// Used in python api to determine if a button was clicked or not.
        /// </summary>
        /// <returns></returns>
        public bool HasBeenClicked()
        {
            bool status = _hasBeenClicked;
            _hasBeenClicked = false;
            return status;
        }

        public override void OnMouseDown(int x, int y, MouseButtonType button)
        {
            if (button == MouseButtonType.Left)
            {
                IsClicked = true;
            }
        }

        public override void OnMouseUp(int x, int y, MouseButtonType button)
        {
            if (button == MouseButtonType.Left)
            {
                _hasBeenClicked = true;

                IsClicked = false;

                if (!MouseIsOver)
                {
                    return;
                }

                if (_entered || Client.Game.Scene is GameScene)
                {
                    switch (ButtonAction)
                    {
                        case ButtonAction.SwitchPage:
                            ChangePage(ToPage);

                            break;

                        case ButtonAction.Activate:
                            OnButtonClick(ButtonID);

                            break;
                    }

                    Mouse.LastLeftButtonClickTime = 0;
                    Mouse.CancelDoubleClick = true;
                }
            }
        }

        public override bool Contains(int x, int y)
        {
            if (IsDisposed)
            {
                return false;
            }

            return ContainsByBounds
                ? base.Contains(x, y)
                : Client.Game.UO.Gumps.PixelCheck(_normal, x - Offset.X, y - Offset.Y, InternalScale);
        }

        public sealed override void Dispose()
        {
            if (_fontTexture != null)
            {
                foreach (RenderedText t in _fontTexture)
                {
                    t?.Destroy();
                }
            }

            base.Dispose();
        }
    }
}
