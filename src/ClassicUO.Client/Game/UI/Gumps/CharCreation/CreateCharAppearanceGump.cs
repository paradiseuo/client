// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Input;
using ClassicUO.Assets;
using ClassicUO.Renderer;
using ClassicUO.Utility;
using ClassicUO.Renderer.Gumps;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    public class CreateCharAppearanceGump : Gump
    {
        private PlayerMobile _character;
        private bool _isFemale;
        private Combobox _hairCombobox;
        private readonly Combobox _facialCombobox;
        private readonly StbTextBox _nameTextBox;
        private PaperDollInteractable _paperDoll;
        private readonly Dictionary<Layer, Tuple<int, ushort>> CurrentColorOption = new Dictionary<Layer, Tuple<int, ushort>>();
        private readonly Dictionary<Layer, int> CurrentOption = new Dictionary<Layer, int>
        {
            {
                Layer.Hair, 1
            },
            {
                Layer.Beard, 0
            }
        };

        /// <summary>
        /// The choices in the gender list. The game only has a male and a female body, and stores no more than that.
        /// </summary>
        private static readonly (string NameKey, bool IsFemale)[] _genders =
        [
            ("charcreate_gender_male", false),
            ("charcreate_gender_female", true),
            ("charcreate_gender_nonbinary1", false),
            ("charcreate_gender_nonbinary2", true)
        ];

        public CreateCharAppearanceGump(World world) : base(world, 0, 0)
        {
            Add
            (
                new ResizePic(0x0E10)
                {
                    X = 82, Y = 125, Width = 151, Height = 310
                },
                1
            );

            Add(new GumpPic(280, 53, 0x0709, 0), 1);
            Add(new GumpPic(240, 73, 0x070A, 0), 1);

            Add
            (
                new GumpPicTiled
                (
                    248,
                    73,
                    215,
                    16,
                    0x070B
                ),
                1
            );

            Add(new GumpPic(463, 73, 0x070C, 0), 1);
            Add(new GumpPic(238, 98, 0x0708, 0), 1);

            Add
            (
                new ResizePic(0x0E10)
                {
                    X = 475, Y = 125, Width = 151, Height = 310
                },
                1
            );

            Add
            (
                _nameTextBox = new StbTextBox
                (
                    5,
                    16,
                    200,
                    false,
                    hue: 1,
                    style: FontStyle.Fixed
                )
                {
                    X = 257, Y = 65, Width = 200, Height = 20
                    //ValidationRules = (uint) (TEXT_ENTRY_RULES.LETTER | TEXT_ENTRY_RULES.SPACE)
                },
                1
            );

            // Prev/Next
            Add
            (
                new Button((int) Buttons.Prev, 0x15A1, 0x15A3, 0x15A2)
                {
                    X = 586, Y = 445, ButtonAction = ButtonAction.Activate
                },
                1
            );

            Add
            (
                new Button((int) Buttons.Next, 0x15A4, 0x15A6, 0x15A5)
                {
                    X = 610, Y = 445, ButtonAction = ButtonAction.Activate
                },
                1
            );

            // Randomize
            Add
            (
                new NiceButton(510, 5, 120, 20, ButtonAction.Activate, "Randomize")
                {
                    ButtonParameter = (int) Buttons.Randomize, IsSelectable = false, DisplayBorder = true
                },
                1
            );

            Combobox genders = AddCombobox
            (
                TazLang.Get("charcreate_gender"),
                140,
                _genders.Select(g => TazLang.Get(g.NameKey)).ToArray(),
                0
            );

            genders.OnOptionSelected += (_, index) => ChangeBody(_genders[index].IsFemale);

            _facialCombobox = AddCombobox
            (
                Client.Game.UO.FileManager.Clilocs.GetString(3000122),
                228,
                CharacterCreationValues.GetFacialHairComboContent(RaceType.HUMAN).Labels,
                CurrentOption[Layer.Beard]
            );

            _facialCombobox.OnOptionSelected += Facial_OnOptionSelected;

            AddColorPickers();
            ShowBody();
        }

        private void CreateCharacter(bool isFemale)
        {
            if (_character == null)
            {
                _character = new PlayerMobile(World, 1);
                World.Mobiles.Add(_character);
            }

            LinkedObject first = _character.Items;

            while (first != null)
            {
                LinkedObject next = first.Next;

                World.RemoveItem((Item) first, true);

                first = next;
            }

            _character.Clear();
            _character.Race = RaceType.HUMAN;
            _character.IsFemale = isFemale;

            if (isFemale)
            {
                _character.Flags |= Flags.Female;
            }
            else
            {
                _character.Flags &= ~Flags.Female;
            }

            _character.Graphic = isFemale ? (ushort) 0x0191 : (ushort) 0x0190;
            _character.PushToBack(CreateItem(0x1710, 0x0384, Layer.Shoes));
            _character.PushToBack(CreateItem(isFemale ? 0x1531 : 0x152F, CurrentColorOption[Layer.Pants].Item2, Layer.Pants));
            _character.PushToBack(CreateItem(0x1518, CurrentColorOption[Layer.Shirt].Item2, Layer.Shirt));
        }

        private void UpdateEquipments()
        {
            Layer layer;
            CharacterCreationValues.ComboContent content;

            _character.Hue = CurrentColorOption[Layer.Invalid].Item2;

            layer = Layer.Beard;
            content = CharacterCreationValues.GetFacialHairComboContent(RaceType.HUMAN);

            Item iti = CreateItem(content.GetGraphic(CurrentOption[layer]), CurrentColorOption[layer].Item2, layer);

            _character.PushToBack(iti);

            layer = Layer.Hair;
            content = CharacterCreationValues.GetHairComboContent(_isFemale, RaceType.HUMAN);

            Item it = CreateItem(content.GetGraphic(CurrentOption[layer]), CurrentColorOption[layer].Item2, layer);

            _character.PushToBack(it);
        }

        private Combobox AddCombobox(string text, int y, string[] items, int selected)
        {
            Label label = AddLabel(text, y);

            return Add(new Combobox(label.X - 1, y + 15, 120, items, selected), 1);
        }

        private Label AddLabel(string text, int y)
        {
            bool isAsianLang = string.Compare(Settings.GlobalSettings.Language, "CHT", StringComparison.InvariantCultureIgnoreCase) == 0 ||
                string.Compare(Settings.GlobalSettings.Language, "KOR", StringComparison.InvariantCultureIgnoreCase) == 0 ||
                string.Compare(Settings.GlobalSettings.Language, "JPN", StringComparison.InvariantCultureIgnoreCase) == 0;

            byte font = (byte)(isAsianLang ? 3 : 9);
            ushort hue = (ushort)(isAsianLang ? 0xFFFF : 0);

            return Add(new Label(text, isAsianLang, hue, font: font) { X = 98, Y = y }, 1);
        }

        private void ChangeBody(bool isFemale)
        {
            if (_isFemale == isFemale)
            {
                return;
            }

            _isFemale = isFemale;
            ShowBody();
        }

        /// <summary>
        /// Dresses the character for the current body. The hairstyle starts over, since each body has its own list.
        /// </summary>
        private void ShowBody()
        {
            CurrentOption[Layer.Hair] = 1;

            string[] hairstyles = CharacterCreationValues.GetHairComboContent(_isFemale, RaceType.HUMAN).Labels;

            if (_hairCombobox == null)
            {
                _hairCombobox = AddCombobox(Client.Game.UO.FileManager.Clilocs.GetString(3000121), 184, hairstyles, CurrentOption[Layer.Hair]);
            }
            else
            {
                Combobox old = _hairCombobox;
                _hairCombobox = Add(new Combobox(old.X, old.Y, old.Width, hairstyles, CurrentOption[Layer.Hair]), 1);
                Remove(old);
            }

            _hairCombobox.OnOptionSelected += Hair_OnOptionSelected;

            if (_paperDoll != null)
            {
                Remove(_paperDoll);
            }

            CreateCharacter(_isFemale);

            UpdateEquipments();

            Add
            (
                _paperDoll = new PaperDollInteractable(262, 135, _character, new PaperDollGump(World))
                {
                    AcceptMouseInput = false
                },
                1
            );

            _paperDoll.RequestUpdate();
        }

        private void AddColorPickers()
        {
            // Skin
            ushort[] pallet = CharacterCreationValues.GetSkinPallet(RaceType.HUMAN);

            AddCustomColorPicker
            (
                489,
                141,
                pallet,
                Layer.Invalid,
                3000183,
                8,
                pallet.Length >> 3
            );

            // Shirt Color
            AddCustomColorPicker
            (
                489,
                183,
                null,
                Layer.Shirt,
                3000440,
                10,
                20
            );

            // Pants Color
            AddCustomColorPicker
            (
                489,
                225,
                null,
                Layer.Pants,
                3000441,
                10,
                20
            );

            // Hair
            pallet = CharacterCreationValues.GetHairPallet(RaceType.HUMAN);

            AddCustomColorPicker
            (
                489,
                267,
                pallet,
                Layer.Hair,
                3000184,
                8,
                pallet.Length >> 3
            );

            // Facial Hair
            AddCustomColorPicker
            (
                489,
                309,
                pallet,
                Layer.Beard,
                3000446,
                8,
                pallet.Length >> 3
            );
        }

        private void RandomizeAppearance()
        {
            Random random = new Random();

            // Random hair style (keeps the current body)
            if (_hairCombobox != null)
            {
                int count = CharacterCreationValues.GetHairComboContent(_isFemale, RaceType.HUMAN).Labels.Length;

                if (count > 0)
                {
                    _hairCombobox.SelectedIndex = random.Next(count);
                }
            }

            // Random facial hair style. The female body only gets one when the player picks it
            if (!_isFemale)
            {
                int count = CharacterCreationValues.GetFacialHairComboContent(RaceType.HUMAN).Labels.Length;

                if (count > 0)
                {
                    _facialCombobox.SelectedIndex = random.Next(count);
                }
            }

            // Random colors for every color picker (skin, shirt, pants, hair, beard)
            foreach (CustomColorPicker picker in Children.OfType<CustomColorPicker>().ToList())
            {
                picker.RandomizeColor(random);
            }

            _paperDoll.RequestUpdate();
        }

        private void AddCustomColorPicker
        (
            int x,
            int y,
            ushort[] pallet,
            Layer layer,
            int clilocLabel,
            int rows,
            int columns
        )
        {
            CustomColorPicker colorPicker;

            Add
            (
                colorPicker = new CustomColorPicker
                (
                    this,
                    layer,
                    clilocLabel,
                    pallet,
                    rows,
                    columns
                )
                {
                    X = x, Y = y
                },
                1
            );

            if (!CurrentColorOption.ContainsKey(layer))
            {
                CurrentColorOption[layer] = new Tuple<int, ushort>(0, colorPicker.HueSelected);
            }
            else
            {
                colorPicker.SetSelectedIndex(CurrentColorOption[layer].Item1);
            }

            colorPicker.ColorSelected += ColorPicker_ColorSelected;
        }

        private void ColorPicker_ColorSelected(object sender, ColorSelectedEventArgs e)
        {
            if (e.SelectedIndex == 0xFFFF)
            {
                return;
            }

            CurrentColorOption[e.Layer] = new Tuple<int, ushort>(e.SelectedIndex, e.SelectedHue);

            if (e.Layer != Layer.Invalid)
            {
                Item item = _character.FindItemByLayer(e.Layer);

                if (item != null)
                {
                    item.Hue = e.SelectedHue;
                }
            }
            else
            {
                _character.Hue = e.SelectedHue;
            }

            _paperDoll.RequestUpdate();
        }

        private void Facial_OnOptionSelected(object sender, int e)
        {
            CurrentOption[Layer.Beard] = e;
            UpdateEquipments();
            _paperDoll.RequestUpdate();
        }

        private void Hair_OnOptionSelected(object sender, int e)
        {
            CurrentOption[Layer.Hair] = e;
            UpdateEquipments();
            _paperDoll.RequestUpdate();
        }

        public override void OnButtonClick(int buttonID)
        {
            CharCreationGump charCreationGump = UIManager.GetGump<CharCreationGump>();

            switch ((Buttons) buttonID)
            {
                case Buttons.Next:
                    _character.Name = _nameTextBox.Text;

                    if (ValidateCharacter(_character))
                    {
                        charCreationGump.SetCharacter(_character);
                    }

                    break;

                case Buttons.Prev:
                    charCreationGump.StepBack();

                    break;

                case Buttons.Randomize:
                    RandomizeAppearance();

                    break;
            }

            base.OnButtonClick(buttonID);
        }

        private bool ValidateCharacter(PlayerMobile character)
        {
            int invalid = Validate(character.Name);
            if (invalid > 0)
            {
                UIManager.GetGump<CharCreationGump>()?.ShowMessage(Client.Game.UO.FileManager.Clilocs.GetString(invalid));

                return false;
            }
            
            Log.Trace($"Creating character '{character.Name}'");

            return true;
        }

        public static int Validate(string name) => Validate(name, 2, 16, true, false, true, 1, _SpaceDashPeriodQuote, Client.Game.UO.Version >= ClientVersion.CV_5020 ? _Disallowed : new string[] { }, _StartDisallowed);

        public static int Validate(string name, int minLength, int maxLength, bool allowLetters, bool allowDigits, bool noExceptionsAtStart, int maxExceptions, char[] exceptions, string[] disallowed, string[] startDisallowed)
        {
            if (string.IsNullOrEmpty(name) || name.Length < minLength)
                return 3000612;
            else if (name.Length > maxLength)
                return 3000611;
            else if (name.Trim() != name)
                return 3000611;

            int exceptCount = 0;

            name = name.ToLowerInvariant();

            if (!allowLetters || !allowDigits || (exceptions.Length > 0 && (noExceptionsAtStart || maxExceptions < int.MaxValue)))
            {
                for (int i = 0; i < name.Length; ++i)
                {
                    char c = name[i];

                    if (c >= 'a' && c <= 'z')
                    {
                        exceptCount = 0;
                    }
                    else if (c >= '0' && c <= '9')
                    {
                        if (!allowDigits)
                            return 3000611;

                        exceptCount = 0;
                    }
                    else
                    {
                        bool except = false;

                        for (int j = 0; !except && j < exceptions.Length; ++j)
                            if (c == exceptions[j])
                                except = true;

                        if (!except || (i == 0 && noExceptionsAtStart))
                            return 3000611;

                        if (exceptCount++ == maxExceptions)
                            return 3000611;
                    }
                }
            }

            for (int i = 0; i < disallowed.Length; ++i)
            {
                int indexOf = name.IndexOf(disallowed[i]);

                if (indexOf == -1)
                    continue;

                bool badPrefix = (indexOf == 0);

                for (int j = 0; !badPrefix && j < exceptions.Length; ++j)
                    badPrefix = (name[indexOf - 1] == exceptions[j]);

                if (!badPrefix)
                    continue;

                bool badSuffix = ((indexOf + disallowed[i].Length) >= name.Length);

                for (int j = 0; !badSuffix && j < exceptions.Length; ++j)
                    badSuffix = (name[indexOf + disallowed[i].Length] == exceptions[j]);

                if (badSuffix)
                    return 3000611;
            }

            for (int i = 0; i < startDisallowed.Length; ++i)
            {
                if (name.StartsWith(startDisallowed[i]))
                    return 3000611;
            }

            return 0;
        }

        private static readonly char[] _SpaceDashPeriodQuote = new char[]
        {
            ' ', '-', '.', '\''
        };

        private static string[] _StartDisallowed = new string[]
        {
            "seer",
            "counselor",
            "gm",
            "admin",
            "lady",
            "lord"
        };

        private static readonly string[] _Disallowed = new string[]
        {
            "jigaboo",
            "chigaboo",
            "wop",
            "kyke",
            "kike",
            "tit",
            "spic",
            "prick",
            "piss",
            "lezbo",
            "lesbo",
            "felatio",
            "dyke",
            "dildo",
            "chinc",
            "chink",
            "cunnilingus",
            "cum",
            "cocksucker",
            "cock",
            "clitoris",
            "clit",
            "ass",
            "hitler",
            "penis",
            "nigga",
            "nigger",
            "klit",
            "kunt",
            "jiz",
            "jism",
            "jerkoff",
            "jackoff",
            "goddamn",
            "fag",
            "blowjob",
            "bitch",
            "asshole",
            "dick",
            "pussy",
            "snatch",
            "cunt",
            "twat",
            "shit",
            "fuck",
            "tailor",
            "smith",
            "scholar",
            "rogue",
            "novice",
            "neophyte",
            "merchant",
            "medium",
            "master",
            "mage",
            "lb",
            "journeyman",
            "grandmaster",
            "fisherman",
            "expert",
            "chef",
            "carpenter",
            "british",
            "blackthorne",
            "blackthorn",
            "beggar",
            "archer",
            "apprentice",
            "adept",
            "gamemaster",
            "frozen",
            "squelched",
            "invulnerable",
            "osi",
            "origin"
        };

        private Item CreateItem(int id, ushort hue, Layer layer)
        {
            Item existsItem = _character.FindItemByLayer(layer);

            if (existsItem != null)
            {
                World.RemoveItem(existsItem, true);
                _character.Remove(existsItem);
            }

            if (id == 0)
            {
                return null;
            }

            // This is a workaround to avoid to see naked guy
            // We are simulating server objects into World.Items map.
            Item item = World.GetOrCreateItem(0x4000_0000 + (uint) layer); // use layer as unique Serial
            _character.Remove(item);
            item.Graphic = (ushort) id;
            item.Hue = hue;
            item.Layer = layer;
            item.Container = _character;
            //

            return item;
        }

        private enum Buttons
        {
            Prev,
            Next,
            Randomize
        }

        private class ColorSelectedEventArgs : EventArgs
        {
            public ColorSelectedEventArgs(Layer layer, ushort[] pallet, int selectedIndex)
            {
                Layer = layer;
                Pallet = pallet;
                SelectedIndex = selectedIndex;
            }

            public Layer Layer { get; }

            private ushort[] Pallet { get; }

            public int SelectedIndex { get; }

            public ushort SelectedHue => Pallet != null && SelectedIndex >= 0 && SelectedIndex < Pallet.Length ? Pallet[SelectedIndex] : (ushort) 0xFFFF;
        }

        private class CustomColorPicker : Control
        {
            //private readonly ColorBox _box;
            private readonly int _cellH;
            private readonly int _cellW;
            private readonly ColorBox _colorPicker;
            private ColorPickerBox _colorPickerBox;
            private readonly int _columns, _rows;
            private int _lastSelectedIndex;
            private readonly Layer _layer;
            private readonly ushort[] _pallet;
            private readonly Gump _gump;

            public CustomColorPicker(Gump gump, Layer layer, int label, ushort[] pallet, int rows, int columns)
            {
                _gump = gump;
                Width = 121;
                Height = 25;
                _cellW = 125 / columns;
                _cellH = 280 / rows;
                _columns = columns;
                _rows = rows;
                _layer = layer;
                _pallet = pallet;

                bool isAsianLang = string.Compare(Settings.GlobalSettings.Language, "CHT", StringComparison.InvariantCultureIgnoreCase) == 0 ||
                    string.Compare(Settings.GlobalSettings.Language, "KOR", StringComparison.InvariantCultureIgnoreCase) == 0 ||
                    string.Compare(Settings.GlobalSettings.Language, "JPN", StringComparison.InvariantCultureIgnoreCase) == 0;

                bool unicode = isAsianLang;
                byte font = (byte)(isAsianLang ? 3 : 9);
                ushort hue = (ushort)(isAsianLang ? 0xFFFF : 0);

                Add
                (
                    new Label(Client.Game.UO.FileManager.Clilocs.GetString(label), unicode, hue, font: font)
                    {
                        X = 0,
                        Y = 0
                    }
                );

                Add
                (
                    _colorPicker = new ColorBox(121, 23, (ushort) ((pallet?[0] ?? 1) + 1))
                    {
                        X = 1,
                        Y = 15
                    }
                );

                _colorPicker.MouseUp += ColorPicker_MouseClick;
            }

            public ushort HueSelected => _colorPicker.Hue;

            public event EventHandler<ColorSelectedEventArgs> ColorSelected;

            public void RandomizeColor(Random random)
            {
                // Build a throwaway picker box to resolve the available hues for this palette
                ColorPickerBox box = new ColorPickerBox(_gump.World, 0, 0, _rows, _columns, _cellW, _cellH, _pallet);
                ushort[] hues = box.Hues;

                if (hues.Length > 0)
                {
                    int index = random.Next(hues.Length);
                    _colorPicker.Hue = hues[index];
                    _lastSelectedIndex = index;
                    ColorSelected?.Invoke(this, new ColorSelectedEventArgs(_layer, hues, index));
                }

                box.Dispose();
            }

            public void SetSelectedIndex(int index)
            {
                if (_colorPickerBox != null)
                {
                    _colorPickerBox.SelectedIndex = index;

                    SetCurrentHue();
                }
            }

            private void SetCurrentHue()
            {
                _colorPicker.Hue = _colorPickerBox.SelectedHue;
                _lastSelectedIndex = _colorPickerBox.SelectedIndex;

                _colorPickerBox.Dispose();
            }

            private void ColorPickerBoxOnMouseUp(object sender, MouseEventArgs e)
            {
                int column = e.X / _cellW;
                int row = e.Y / _cellH;
                int selectedIndex = row * _columns + column;

                if (selectedIndex >= 0 && selectedIndex < _colorPickerBox.Hues.Length)
                {
                    ColorSelected?.Invoke(this, new ColorSelectedEventArgs(_layer, _colorPickerBox.Hues, selectedIndex));
                    SetCurrentHue();
                }
            }

            private void ColorPicker_MouseClick(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtonType.Left)
                {
                    _colorPickerBox?.Dispose();
                    _colorPickerBox = null;

                    if (_colorPickerBox == null)
                    {
                        _colorPickerBox = new ColorPickerBox
                        (
                            _gump.World,
                            489,
                            141,
                            _rows,
                            _columns,
                            _cellW,
                            _cellH,
                            _pallet
                        )
                        {
                            IsModal = true,
                            LayerOrder = UILayer.Over,
                            ModalClickOutsideAreaClosesThisControl = true,
                            ShowLivePreview = false,
                            SelectedIndex = _lastSelectedIndex
                        };

                        UIManager.Add(_colorPickerBox);

                        _colorPickerBox.ColorSelectedIndex += ColorPickerBoxOnColorSelectedIndex;
                        _colorPickerBox.MouseUp += ColorPickerBoxOnMouseUp;
                    }
                }
            }

            private void ColorPickerBoxOnColorSelectedIndex(object sender, EventArgs e) => ColorSelected?.Invoke(this, new ColorSelectedEventArgs(_layer, _colorPickerBox.Hues, _colorPickerBox.SelectedIndex));
        }
    }
}
