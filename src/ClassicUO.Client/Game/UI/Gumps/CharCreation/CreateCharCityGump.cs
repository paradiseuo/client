// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using ClassicUO.Game.Managers;
using ClassicUO.Game.Scenes;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Assets;
using ClassicUO.Network;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using ClassicUO.Utility.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ClassicUO.Configuration;
using MathHelper = ClassicUO.Utility.MathHelper;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    public class CreateCharSelectionCityGump : Gump
    {
        private const uint FELUCCA_MAP = 0;
        private const string TOWN_MAP_PICTURE = "town-map.png";
        private const string DEFAULT_TOWN = "Britain";
        private const int MAP_X = 62;
        private const int MAP_Y = 54;
        private const int MAP_WIDTH = 383;

        private readonly List<CityControl> _cityControls = new List<CityControl>();
        private readonly HtmlControl _htmlControl;
        private readonly LoginScene _scene;
        private CityInfo _selectedCity;
        private readonly bool _usesOwnMap;

        private readonly Point[] _townButtonsText =
        {
            new Point(105, 130),
            new Point(245, 90),
            new Point(165, 200),
            new Point(395, 160),
            new Point(200, 305),
            new Point(335, 250),
            new Point(160, 395),
            new Point(100, 250),
            new Point(270, 130)
        };

        public CreateCharSelectionCityGump(World world, LoginScene scene) : base(world, 0, 0)
        {
            CanMove = false;
            CanCloseWithRightClick = false;
            CanCloseWithEsc = false;

            _scene = scene;

            CityInfo city;

            if (Client.Game.UO.Version >= ClientVersion.CV_70130)
            {
                city = scene.GetCity(0);
            }
            else
            {
                city = scene.GetCity(3);

                if (city == null)
                {
                    city = scene.GetCity(0);
                }
            }

            if (city == null)
            {
                Log.Error(TazLang.Get("no_city_found"));
                Dispose();

                return;
            }

            uint map = 0;

            if (city.IsNewCity)
            {
                map = city.Map;
            }

            if (Client.Game.UO.Version >= ClientVersion.CV_70130)
            {
                _usesOwnMap = AddMapPicture(map);
                Add(new GumpPic(57, 49, 0x15DF, 0));
            }
            else
            {
                Add(new GumpPic(57, 49, 0x1598, 0));
            }

            Add
            (
                new Button((int) Buttons.PreviousScreen, 0x15A1, 0x15A3, 0x15A2)
                {
                    X = 586,
                    Y = 445,
                    ButtonAction = ButtonAction.Activate
                }
            );

            Add
            (
                new Button((int) Buttons.Finish, 0x15A4, 0x15A6, 0x15A5)
                {
                    X = 610,
                    Y = 445,
                    ButtonAction = ButtonAction.Activate
                }
            );


            _htmlControl = new HtmlControl
            (
                452,
                60,
                175,
                367,
                hasbackground: true,
                hasscrollbar: false,
                ishtml: true,
                text: city.Description
            );

            Add(_htmlControl);

            for (int i = 0; i < scene.Cities.Length; i++)
            {
                CityInfo c = scene.GetCity(i);

                if (c == null)
                {
                    continue;
                }

                int x = 0;
                int y = 0;

                if (c.IsNewCity)
                {
                    uint cityFacet = c.Map;

                    if (cityFacet > 5)
                    {
                        cityFacet = 5;
                    }

                    x = 62 + MathHelper.PercentageOf(Client.Game.UO.FileManager.Maps.MapsDefaultSize[cityFacet, 0] - 2048, c.X, 383);
                    y = 54 + MathHelper.PercentageOf(Client.Game.UO.FileManager.Maps.MapsDefaultSize[cityFacet, 1], c.Y, 384);
                }
                else if (i < _townButtonsText.Length)
                {
                    x = _townButtonsText[i].X;

                    y = _townButtonsText[i].Y;
                }

                var control = new CityControl(c, x, y, i, _usesOwnMap);
                Add(control);
                _cityControls.Add(control);
            }

            SelectDefaultTown(city);
        }

        /// <summary>
        /// Draws the map under the frame. Britannia is the shard's own picture, since the UO files only have gray ones
        /// with the wrong land.
        /// </summary>
        /// <param name="map">The map the starting towns are on.</param>
        /// <returns>Whether it's the shard's own picture.</returns>
        private bool AddMapPicture(uint map)
        {
            if (map == FELUCCA_MAP && ExternalImageLoader.Instance.TryGetEmbeddedTexture(TOWN_MAP_PICTURE, out Texture2D picture))
            {
                Add(new EmbeddedGumpPic(MAP_X, MAP_Y, picture) { AcceptMouseInput = false, CanMove = false });

                return true;
            }

            Add(new GumpPic(MAP_X, MAP_Y, (ushort) (0x15D9 + map), 0));

            return false;
        }

        /// <summary>Selects Britain, or another town if the server doesn't offer it.</summary>
        /// <param name="fallback">The town to select without Britain.</param>
        private void SelectDefaultTown(CityInfo fallback)
        {
            CityControl control = _cityControls.Find(c => string.Equals(c.TownName, DEFAULT_TOWN, StringComparison.OrdinalIgnoreCase))
                                  ?? _cityControls.Find(c => c.City == fallback);

            SetCity(control?.City ?? fallback);

            if (control != null)
            {
                control.IsSelected = true;
            }
        }

        private void SetCity(int index) => SetCity(_scene.GetCity(index));

        private void SetCity(CityInfo city)
        {
            if (city == null)
            {
                return;
            }

            _selectedCity = city;
            _htmlControl.Text = city.Description;
        }

        public override void OnButtonClick(int buttonID)
        {
            CharCreationGump charCreationGump = UIManager.GetGump<CharCreationGump>();

            if (charCreationGump == null)
            {
                return;
            }

            switch ((Buttons) buttonID)
            {
                case Buttons.PreviousScreen:
                    charCreationGump.StepBack();

                    return;

                case Buttons.Finish:

                    if (_selectedCity != null)
                    {
                        charCreationGump.SetCity(_selectedCity.Index);
                    }

                    charCreationGump.CreateCharacter();
                    charCreationGump.IsVisible = false;

                    return;
            }

            if (buttonID >= 2)
            {
                buttonID -= 2;
                SetCity(buttonID);
                SetSelectedLabel(buttonID);
            }
        }

        private void SetSelectedLabel(int index)
        {
            for (int i = 0; i < _cityControls.Count; i++)
            {
                _cityControls[i].IsSelected = index == i;
            }
        }

        private enum Buttons
        {
            PreviousScreen,
            Finish
        }

        private class CityControl : Control
        {
            private const byte LABEL_FONT = 3;

            private readonly Control _gem;
            private bool _isSelected;
            private readonly Control _name;

            public CityControl(CityInfo c, int x, int y, int index, bool usesOwnMap)
            {
                CanMove = false;
                City = c;

                if (usesOwnMap
                    && TownMapSpots.TryGetGem(out Texture2D gem, out Texture2D litGem)
                    && TownMapSpots.TryGet(TownName, out TownMapSpot spot, out Texture2D ink, out Texture2D litName))
                {
                    _gem = new TownMapPicture(gem, litGem) { X = spot.Gem.X - gem.Width / 2, Y = spot.Gem.Y - gem.Height / 2 };
                    _name = new TownMapPicture(ink, litName) { X = spot.Name.X, Y = spot.Name.Y };
                    _gem.MouseUp += (sender, e) => OnButtonClick(index + 2);
                }
                else
                {
                    _gem = new Button(2 + index, 0x04B9, 0x04BA, 0x04BA) { ButtonAction = ButtonAction.Activate, X = x, Y = y };
                    _name = CreateLabel(x + _gem.Width / 2, y - 20);
                }

                _name.MouseUp += (sender, e) => OnButtonClick(index + 2);

                Add(_gem);
                Add(_name);
            }

            public CityInfo City { get; }

            /// <summary>The town's name, without the zeros that the packet pads it with.</summary>
            public string TownName => City.City.Trim('\0', ' ');

            /// <summary>Writes the name in UO's font, centered over the gem, for a town or map without a picture of it.</summary>
            /// <param name="center">The middle of the gem.</param>
            /// <param name="y">The label's Y.</param>
            /// <returns>The label.</returns>
            private HoveredLabel CreateLabel(int center, int y)
            {
                var label = new HoveredLabel(TownName, false, 0x0058, 0x0099, 0x0481, font: LABEL_FONT) { Y = y };

                // HoveredLabel starts its text with a space, which counts in its width.
                int space = Client.Game.UO.FileManager.Fonts.GetWidthASCII(LABEL_FONT, " ");
                int x = center - (label.Width + space) / 2;

                label.X = Math.Max(MAP_X - space, Math.Min(x, MAP_X + MAP_WIDTH - label.Width));

                return label;
            }

            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    _isSelected = value;
                    ShowLit(_gem, value);
                    ShowLit(_name, value);
                }
            }


            public override void Update()
            {
                base.Update();

                bool isLit = _isSelected || _gem.MouseIsOver || _name.MouseIsOver;

                ShowLit(_gem, isLit);
                ShowLit(_name, isLit);
            }

            private void ShowLit(Control part, bool isLit)
            {
                switch (part)
                {
                    case TownMapPicture picture:
                        picture.IsLit = isLit;

                        break;

                    case Button button:
                        button.IsClicked = isLit;

                        break;

                    case HoveredLabel label:
                        label.IsSelected = _isSelected;
                        label.ForceHover = isLit;

                        break;
                }
            }

            public override bool Contains(int x, int y)
            {
                IGui c = null;
                _name.HitTest(x, y, ref c);

                if (c != null)
                {
                    return true;
                }

                _gem.HitTest(x, y, ref c);

                return c != null;
            }
        }
    }
}
