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
        private const int LEFT = 120;
        private const int TOP = 162;
        private const int CARD_WIDTH = 210;
        private const int CARD_HEIGHT = 88;
        private const int CUSTOM_HEIGHT = 50;
        private const int GAP = 10;
        private const int ICON_AREA = 46;
        private const int ICON_SIZE = 38;
        private const int TEXT_MARGIN = 4;
        private const ushort NAME_HUE = 1;
        private const ushort LINE_HUE = 0x0386;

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

            card.Add
            (
                new FittedArt(start.Icon, ICON_SIZE, ICON_SIZE)
                {
                    X = (ICON_AREA - ICON_SIZE) / 2,
                    Y = (height - ICON_SIZE) / 2
                }
            );

            int textWidth = width - ICON_AREA - TEXT_MARGIN;
            var labels = new List<Label> { new(TazLang.Get(start.NameKey), false, NAME_HUE, textWidth, 1, FontStyle.Cropped) };
            labels.AddRange(lines.Select(line => new Label(line, false, LINE_HUE, textWidth, 1, FontStyle.Cropped)));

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
    }
}
