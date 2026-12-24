#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    /// <summary>
    /// The character creation screen that offers the ready-made starting points.
    /// </summary>
    internal sealed class CreateCharStartGump : Gump
    {
        private const int LEFT = 122;
        private const int TOP = 162;
        private const int CARD_WIDTH = 208;
        private const int CARD_HEIGHT = 88;
        private const int CUSTOM_HEIGHT = 50;
        private const int GAP = 10;
        private const int ICON_AREA = 48;
        private const int MAX_ICON = 40;
        private const int TEXT_MARGIN = 6;

        private readonly Action<StartingPoint> _picked;

        /// <param name="world">The world.</param>
        /// <param name="picked">Called with the starting point the player clicks.</param>
        public CreateCharStartGump(World world, Action<StartingPoint> picked) : base(world, 0, 0)
        {
            _picked = picked;

            CharCreationPanel.AddTo(this, TazLang.Get("charcreate_start_title"));

            for (int i = 0; i < StartingPoint.ReadyMade.Count; i++)
            {
                StartingPoint start = StartingPoint.ReadyMade[i];

                AddCard
                (
                    start,
                    LEFT + i % 2 * (CARD_WIDTH + GAP),
                    TOP + i / 2 * (CARD_HEIGHT + GAP),
                    CARD_WIDTH,
                    CARD_HEIGHT,
                    start.Skills.Select(s => GetSkillName((int)s.Skill))
                );
            }

            AddCard
            (
                StartingPoint.Custom,
                LEFT,
                TOP + 2 * (CARD_HEIGHT + GAP),
                CARD_WIDTH * 2 + GAP,
                CUSTOM_HEIGHT,
                [TazLang.Get("charcreate_start_custom_desc")]
            );

            CharCreationPanel.AddBackButton(this, 0);
        }

        /// <inheritdoc/>
        public override void OnButtonClick(int buttonID) => UIManager.GetGump<CharCreationGump>()?.StepBack();

        private static string GetSkillName(int index)
        {
            List<SkillEntry> skills = Client.Game.UO.FileManager.Skills.Skills;

            return index < skills.Count ? skills[index].Name : string.Empty;
        }

        private void AddCard(StartingPoint start, int x, int y, int width, int height, IEnumerable<string> lines)
        {
            var card = new ParchmentButton(width, height) { X = x, Y = y };
            card.Clicked += () => _picked(start);

            AddIcon(card, start.Icon, height);

            int textWidth = width - ICON_AREA - TEXT_MARGIN;
            var labels = new List<Label> { new(TazLang.Get(start.NameKey), false, 1, textWidth, 1, FontStyle.Cropped) };
            labels.AddRange(lines.Select(line => new Label(line, true, 0, textWidth, 1, FontStyle.Cropped)));

            int textY = Math.Max(0, height - labels.Sum(l => l.Height)) / 2;

            foreach (Label label in labels)
            {
                label.X = ICON_AREA;
                label.Y = textY;
                textY += label.Height;
                card.Add(label);
            }

            Add(card);
        }

        private static void AddIcon(ParchmentButton card, ushort graphic, int cardHeight)
        {
            var icon = new StaticPic(graphic, 0) { AcceptMouseInput = false };

            if (icon.IsDisposed || icon.Width == 0 || icon.Height == 0)
            {
                return;
            }

            float scale = Math.Min(1f, MAX_ICON / (float)Math.Max(icon.Width, icon.Height));
            icon.Width = (int)(icon.Width * scale);
            icon.Height = (int)(icon.Height * scale);
            icon.X = (ICON_AREA - icon.Width) / 2;
            icon.Y = (cardHeight - icon.Height) / 2;
            card.Add(icon);
        }
    }
}
