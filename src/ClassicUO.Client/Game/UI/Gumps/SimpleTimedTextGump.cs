using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace ClassicUO.Game.UI.Gumps
{
    public class SimpleTimedTextGump : Gump
    {
        private const int STACK_GAP = 5;

        private readonly DateTime expireAt;

        public SimpleTimedTextGump(World world, string text, Color color, TimeSpan duration) : base(world, 0, 0)
        {
            expireAt = DateTime.Now.Add(duration);
            TextBox t;
            Add(t = TextBox.GetOne(text, ProfileManager.CurrentProfile.OverheadChatFont, ProfileManager.CurrentProfile.OverheadChatFontSize, color, TextBox.RTLOptions.DefaultCentered()));
            Height = t.MeasuredSize.Y;
            Width = t.MeasuredSize.X;
            WantUpdateSize = true;
        }

        public SimpleTimedTextGump(World world, string text, uint hue, TimeSpan duration, int width) : base(world, 0, 0)
        {
            expireAt = DateTime.Now.Add(duration);
            TextBox t;
            Add(t = TextBox.GetOne(text, ProfileManager.CurrentProfile.OverheadChatFont, ProfileManager.CurrentProfile.OverheadChatFontSize, (int)hue, TextBox.RTLOptions.DefaultCentered(width)));
            Height = t.MeasuredSize.Y;
            Width = t.MeasuredSize.X;
            WantUpdateSize = true;
        }

        /// <summary>
        /// Moves the texts already showing up out of this one's way, each by its own height, and adds this one to them.
        /// </summary>
        /// <param name="shown">The texts over the same item, oldest first.</param>
        public void StackBelow(List<SimpleTimedTextGump> shown)
        {
            shown.RemoveAll(text => text == null || text.IsDisposed);
            int top = Y;

            for (int i = shown.Count - 1; i >= 0; i--)
            {
                top -= shown[i].Height + STACK_GAP;
                shown[i].Y = top;
            }

            shown.Add(this);
        }

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            if (DateTime.Now >= expireAt)
                Dispose();

            return base.Draw(batcher, x, y);
        }
    }
}
