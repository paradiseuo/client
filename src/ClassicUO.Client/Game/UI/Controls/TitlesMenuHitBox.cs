#nullable enable

using ClassicUO.Input;

namespace ClassicUO.Game.UI.Controls
{
    /// <summary>
    /// An invisible area over a paperdoll's title that opens the server's titles menu when double-clicked.
    /// The paperdoll can still be dragged by it.
    /// </summary>
    public class TitlesMenuHitBox : HitBox
    {
        /// <summary>
        /// The server command that opens the titles menu.
        /// </summary>
        private const string TITLES_COMMAND = "[Titles";

        /// <summary>
        /// Creates the area at a position within the paperdoll.
        /// </summary>
        /// <param name="x">Left edge.</param>
        /// <param name="y">Top edge.</param>
        /// <param name="width">Width of the title area.</param>
        /// <param name="height">Height of the title area.</param>
        public TitlesMenuHitBox(int x, int y, int width, int height) : base(x, y, width, height, alpha: 0f)
        {
            // A control that can't move swallows the drag instead of passing it to its gump.
            CanMove = true;
        }

        /// <inheritdoc/>
        public override bool OnMouseDoubleClick(int x, int y, MouseButtonType button)
        {
            if (button != MouseButtonType.Left)
                return false;

            GameActions.Say(TITLES_COMMAND);

            return true;
        }
    }
}
