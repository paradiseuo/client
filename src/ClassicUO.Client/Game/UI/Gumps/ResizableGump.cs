// SPDX-License-Identifier: BSD-2-Clause

using ClassicUO.Game.Managers;
using ClassicUO.Game.Managers.Hotkeys;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using System.Xml;

namespace ClassicUO.Game.UI.Gumps
{
    /// <summary>The corner of a window that holds its resize handle. The numbers are saved in the profile.</summary>
    public enum ResizeCorner
    {
        BottomRight = 0,
        BottomLeft = 1,
        TopLeft = 2,
        TopRight = 3
    }

    public abstract class ResizableGump : AnchorableGump
    {
        /// <summary>The larger blue gem, which is easier to grab than the usual resize handle.</summary>
        protected const ushort GEM_HANDLE = 0x845;
        protected const ushort GEM_HANDLE_PRESSED = 0x846;

        /// <summary>How far the resize handle sticks out past the window's edges.</summary>
        protected const int HANDLE_OVERHANG = 2;

        private readonly BorderControl _borderControl;
        private readonly Button _button;
        private bool _clicked;
        private Point _lastSize, _savedSize;
        protected bool _isLocked = false;
        protected bool? _prevCanMove = null, _prevCloseWithRightClick = null, _prevBorder = null;

        public BorderControl BorderControl => _borderControl;

        /// <summary>The drag handle used to resize the gump, in its <see cref="HandleCorner"/>.</summary>
        protected Button ResizeButton => _button;

        /// <summary>The smallest the gump can be made.</summary>
        protected Point MinSize { get; set; }

        /// <summary>Whether the player is dragging the handle.</summary>
        protected bool IsResizing => _clicked;

        /// <summary>The corner the drag handle sits in. The opposite corner stays put while it's dragged.</summary>
        protected ResizeCorner HandleCorner { get; private set; } = ResizeCorner.BottomRight;

        protected bool HandleOnLeft => HandleCorner is ResizeCorner.BottomLeft or ResizeCorner.TopLeft;
        protected bool HandleOnTop => HandleCorner is ResizeCorner.TopLeft or ResizeCorner.TopRight;

        protected void SetHandleCorner(ResizeCorner corner)
        {
            HandleCorner = corner;
            OnResize();
        }

        protected ResizableGump
        (
            World world,int width,
            int height,
            int minW,
            int minH,
            uint local,
            uint server,
            ushort borderHue = 0,
            ushort handle = 0x837,
            ushort handlePressed = 0x838
        ) : base(world, local, server)
        {
            _borderControl = new BorderControl
            (
                0,
                0,
                Width,
                Height,
                4
            )
            {
                Hue = borderHue
            };

            Add(_borderControl);
            _button = new Button(0, handle, handlePressed, handlePressed);
            Add(_button);

            _button.MouseDown += (sender, e) => { _clicked = true; };

            _button.MouseUp += (sender, e) =>
            {
                ResizeWindow(_lastSize);
                _clicked = false;
            };

            WantUpdateSize = false;

            Width = _lastSize.X = width;
            Height = _lastSize.Y = height;
            GroupMatrixHeight = Height;
            GroupMatrixWidth = Width;
            _savedSize = _lastSize;

            MinSize = new Point(minW, minH);

            OnResize();
        }

        public bool ShowBorder
        {
            get => _borderControl.IsVisible;
            set => _borderControl.IsVisible = _button.IsVisible = value;
        }


        public Point ResizeWindow(Point newSize)
        {
            if (newSize.X < MinSize.X)
            {
                newSize.X = MinSize.X;
            }

            if (newSize.Y < MinSize.Y)
            {
                newSize.Y = MinSize.Y;
            }

            //Resize();
            _savedSize = newSize;

            return newSize;
        }


        /// <summary>Adjusts the size the gump is being dragged to, such as to keep its shape.</summary>
        /// <param name="size">The size the mouse asks for, never below the gump's minimum.</param>
        /// <returns>The size to use.</returns>
        protected virtual Point ConstrainSize(Point size) => size;

        public override void Update()
        {
            if (IsDisposed)
            {
                return;
            }

            Point offset = Mouse.LDragOffset;

            _lastSize = _savedSize;

            if (_clicked && offset != Point.Zero)
            {
                int w = _lastSize.X + (HandleOnLeft ? -offset.X : offset.X);
                int h = _lastSize.Y + (HandleOnTop ? -offset.Y : offset.Y);

                if (w < MinSize.X)
                {
                    w = MinSize.X;
                }

                if (h < MinSize.Y)
                {
                    h = MinSize.Y;
                }

                _lastSize = ConstrainSize(new Point(w, h));
                GroupMatrixHeight = Height;
                GroupMatrixWidth = Width;
            }

            if (Width != _lastSize.X || Height != _lastSize.Y)
            {
                if (_clicked)
                {
                    // The handle moves, and the corner across from it doesn't.
                    if (HandleOnLeft)
                        X += Width - _lastSize.X;

                    if (HandleOnTop)
                        Y += Height - _lastSize.Y;
                }

                Width = _lastSize.X;
                Height = _lastSize.Y;
                OnResize();
            }

            base.Update();
        }


        public virtual void OnResize()
        {
            _borderControl.Width = Width;
            _borderControl.Height = Height;
            PlaceHandle();
            GroupMatrixHeight = Height;
            GroupMatrixWidth = Width;
        }

        /// <summary>Puts the drag handle in its corner.</summary>
        protected void PlaceHandle()
        {
            _button.X = HandleOnLeft ? -HANDLE_OVERHANG : Width - _button.Width + HANDLE_OVERHANG;
            _button.Y = HandleOnTop ? -HANDLE_OVERHANG : Height - _button.Height + HANDLE_OVERHANG;
        }

        public override void Restore(XmlElement xml)
        {
            base.Restore(xml);

            SetLockStatus(IsLocked);
        }

        protected virtual void SetLockStatus(bool locked)
        {
            _prevCanMove ??= CanMove;
            _prevCloseWithRightClick ??= CanCloseWithRightClick;
            _prevBorder ??= ShowBorder;

            _isLocked = locked;
            IsLocked = locked;
            if (_isLocked)
            {
                CanMove = false;
                CanCloseWithRightClick = false;
                ShowBorder = false;
            }
            else
            {
                CanMove = _prevCanMove ?? true;
                CanCloseWithRightClick = _prevCloseWithRightClick ?? true;
                ShowBorder = _prevBorder ?? true;
            }
        }

        public override void OnMouseUp(int x, int y, MouseButtonType button)
        {
            base.OnMouseUp(x, y, button);

            if (button == MouseButtonType.Left && HotKeys.IsPressed(HotKeyRegistrar.GumpModifierId) && UIManager.MouseOverControl != null && (UIManager.MouseOverControl == this || UIManager.MouseOverControl.RootParent == this))
            {
                ref readonly SpriteInfo texture = ref Client.Game.UO.Gumps.GetGump(0x82C);
                if (texture.Texture != null)
                {
                    if (x >= 0 && x <= texture.UV.Width && y >= 0 && y <= texture.UV.Height)
                    {
                        SetLockStatus(!_isLocked);
                    }
                }
            }
        }

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            base.Draw(batcher, x, y);

            if (HotKeys.IsPressed(HotKeyRegistrar.GumpModifierId) && UIManager.MouseOverControl != null && (UIManager.MouseOverControl == this || UIManager.MouseOverControl.RootParent == this))
            {
                Vector3 hueVector = ShaderHueTranslator.GetHueVector(0);

                ref readonly SpriteInfo texture = ref Client.Game.UO.Gumps.GetGump(0x82C);

                if (texture.Texture != null)
                {
                    if (_isLocked)
                    {
                        hueVector.X = 34;
                        hueVector.Y = 1;
                    }
                    batcher.Draw
                    (
                        texture.Texture,
                        new Vector2(x, y),
                        texture.UV,
                        hueVector
                    );
                }
            }

            return true;
        }
    }
}
