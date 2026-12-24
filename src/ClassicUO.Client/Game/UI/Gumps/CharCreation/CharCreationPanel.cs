#nullable enable

using ClassicUO.Game.UI.Controls;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    /// <summary>
    /// The stone panel and arrow buttons the character creation screens share.
    /// </summary>
    internal static class CharCreationPanel
    {
        private const int X = 100;
        private const int WIDTH = 470;
        private const int ARROW_Y = 445;

        /// <summary>
        /// Adds the panel and its centered title.
        /// </summary>
        /// <param name="gump">Screen to add it to.</param>
        /// <param name="title">Title at the top of the panel.</param>
        public static void AddTo(Gump gump, string title)
        {
            gump.Add(new ResizePic(2600) { X = X, Y = 80, Width = WIDTH, Height = 372 });
            gump.Add(new GumpPic(291, 42, 0x0589, 0));
            gump.Add(new GumpPic(214, 58, 0x058B, 0));
            gump.Add(new GumpPic(300, 51, 0x15A9, 0));

            var label = new Label(title, false, 0x0386, font: 2) { Y = 132 };
            label.X = X + (WIDTH - label.Width) / 2;
            gump.Add(label);
        }

        /// <summary>
        /// Adds the arrow that leads to the previous screen.
        /// </summary>
        public static void AddBackButton(Gump gump, int buttonId) =>
            gump.Add(new Button(buttonId, 0x15A1, 0x15A3, 0x15A2) { X = 586, Y = ARROW_Y, ButtonAction = ButtonAction.Activate });

        /// <summary>
        /// Adds the arrow that leads to the next screen.
        /// </summary>
        public static void AddNextButton(Gump gump, int buttonId) =>
            gump.Add(new Button(buttonId, 0x15A4, 0x15A6, 0x15A5) { X = 610, Y = ARROW_Y, ButtonAction = ButtonAction.Activate });
    }
}
