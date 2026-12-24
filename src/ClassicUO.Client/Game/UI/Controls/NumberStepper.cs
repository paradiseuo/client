#nullable enable

using System;

namespace ClassicUO.Game.UI.Controls
{
    /// <summary>
    /// A number that can be typed, or changed with a minus and a plus button.
    /// </summary>
    internal sealed class NumberStepper : Control
    {
        public const int HEIGHT = 25;

        private const int BUTTON_WIDTH = 24;
        private const int BOX_WIDTH = 40;
        private const int GAP = 4;
        private const int MAX_DIGITS = 3;

        private readonly StbTextBox _textBox;
        private readonly int _min;
        private int _value;

        /// <summary>
        /// Raised when the player changes the number, not when <see cref="Value"/> is set.
        /// </summary>
        public event Action? ValueChanged;

        /// <param name="min">Lowest number allowed.</param>
        /// <param name="max">Highest number allowed.</param>
        /// <param name="step">How far one click of a button moves the number.</param>
        /// <param name="value">Number to start with.</param>
        public NumberStepper(int min, int max, int step, int value)
        {
            _min = min;
            Max = max;
            Width = BUTTON_WIDTH * 2 + BOX_WIDTH + GAP * 2;
            Height = HEIGHT;
            WantUpdateSize = false;
            CanMove = false;

            AddStepButton(0, "-", -step);
            AddStepButton(BUTTON_WIDTH + BOX_WIDTH + GAP * 2, "+", step);

            Add(new ResizePic(0x0BB8) { X = BUTTON_WIDTH + GAP, Width = BOX_WIDTH, Height = HEIGHT, AcceptMouseInput = false });

            _textBox = new StbTextBox(1, MAX_DIGITS, BOX_WIDTH - 12)
            {
                X = BUTTON_WIDTH + GAP + 6,
                Y = 3,
                Width = BOX_WIDTH - 12,
                Height = HEIGHT - 5,
                NumbersOnly = true
            };

            _textBox.FocusLost += (_, _) => Commit();
            Add(_textBox);

            Value = value;
        }

        /// <summary>
        /// Highest number allowed. Lowering it doesn't change a <see cref="Value"/> already above it.
        /// </summary>
        public int Max { get; set; }

        /// <summary>
        /// The number, always inside the limits. Text still being typed isn't counted until <see cref="Commit"/>.
        /// </summary>
        public int Value
        {
            get => _value;
            set
            {
                _value = Math.Clamp(value, _min, Math.Max(_min, Max));
                _textBox.SetText(_value.ToString());
            }
        }

        /// <summary>
        /// Applies text still being typed. Text that isn't a number puts the old number back.
        /// </summary>
        public void Commit()
        {
            if (!IsDisposed)
            {
                Change(int.TryParse(_textBox.Text, out int typed) ? typed : _value);
            }
        }

        /// <inheritdoc/>
        public override void OnKeyboardReturn(int textID, string text) => Commit();

        private void AddStepButton(int x, string caption, int amount)
        {
            var button = new ParchmentButton(BUTTON_WIDTH, HEIGHT, caption) { X = x };

            button.Clicked += () =>
            {
                Commit();
                Change(_value + amount);
            };

            Add(button);
        }

        private void Change(int value)
        {
            int old = _value;
            Value = value;

            if (_value != old)
            {
                ValueChanged?.Invoke();
            }
        }
    }
}
