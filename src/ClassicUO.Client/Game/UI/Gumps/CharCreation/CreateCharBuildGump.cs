#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.GameObjects;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;

namespace ClassicUO.Game.UI.Gumps.CharCreation
{
    /// <summary>
    /// The character creation screen that sets stats and starting skills, filled in from a starting point.
    /// </summary>
    internal sealed class CreateCharBuildGump : Gump
    {
        private const int STAT_X = 158;
        private const int SKILL_X = 344;
        private const int TOP = 172;
        private const int ROW_HEIGHT = 70;
        private const int FIELD_OFFSET = 30;
        private const int SKILL_WIDTH = 182;
        private const int STEP = 5;

        private readonly PlayerMobile _character;
        private readonly List<SkillEntry> _offeredSkills;
        private readonly Combobox[] _skillPickers = new Combobox[StartingPoint.SKILL_COUNT];
        private readonly NumberStepper[] _skillPoints = new NumberStepper[StartingPoint.SKILL_COUNT];
        private readonly NumberStepper[] _stats;
        private readonly Label _statPointsLeft;
        private readonly Label _skillPointsLeft;

        /// <param name="world">The world.</param>
        /// <param name="character">Character being created, which gets the stats and skills.</param>
        /// <param name="start">Starting point to fill the screen in from.</param>
        public CreateCharBuildGump(World world, PlayerMobile character, StartingPoint start) : base(world, 0, 0)
        {
            _character = character;
            _offeredSkills = Client.Game.UO.FileManager.Skills.SortedSkills.Where(s => StartingPoint.IsOffered(s.Index)).ToList();

            CharCreationPanel.AddTo(this, TazLang.Get(start.NameKey));

            _stats =
            [
                AddStat("charcreate_strength", 0, start.Strength),
                AddStat("charcreate_dexterity", 1, start.Dexterity),
                AddStat("charcreate_intelligence", 2, start.Intelligence)
            ];

            for (int i = 0; i < StartingPoint.SKILL_COUNT; i++)
            {
                AddSkill(i, start);
            }

            _statPointsLeft = AddPointsLeft(STAT_X);
            _skillPointsLeft = AddPointsLeft(SKILL_X);
            UpdatePointsLeft();

            CharCreationPanel.AddBackButton(this, (int)Buttons.Back);
            CharCreationPanel.AddNextButton(this, (int)Buttons.Next);
        }

        private int StatPointsLeft => StartingPoint.STAT_POINTS - _stats.Sum(s => s.Value);

        private int SkillPointsLeft => StartingPoint.SKILL_POINTS - _skillPoints.Sum(s => s.Value);

        /// <inheritdoc/>
        public override void OnButtonClick(int buttonID)
        {
            CharCreationGump? creation = UIManager.GetGump<CharCreationGump>();

            if (creation == null)
            {
                return;
            }

            if (buttonID == (int)Buttons.Back)
            {
                creation.StepBack();

                return;
            }

            CommitTypedNumbers();

            string? problem = FindProblem();

            if (problem != null)
            {
                creation.ShowMessage(problem);

                return;
            }

            ApplyToCharacter();
            creation.ChooseCity();
        }

        private void AddLabel(string key, int x, int y) => Add(new Label(TazLang.Get(key), false, 1, font: 1) { X = x, Y = y });

        private Label AddPointsLeft(int x) => Add(new Label(string.Empty, false, 1, font: 1) { X = x, Y = TOP + StartingPoint.SKILL_COUNT * ROW_HEIGHT });

        private NumberStepper AddStat(string key, int row, int value)
        {
            int y = TOP + row * ROW_HEIGHT;
            AddLabel(key, STAT_X, y);

            var stepper = new NumberStepper(StartingPoint.MIN_STAT, StartingPoint.MAX_STAT, STEP, value) { X = STAT_X, Y = y + FIELD_OFFSET };
            stepper.ValueChanged += UpdatePointsLeft;

            return Add(stepper);
        }

        private void AddSkill(int row, StartingPoint start)
        {
            int y = TOP + row * ROW_HEIGHT;
            int selected = -1;
            int points = 0;

            if (row < start.Skills.Count)
            {
                selected = _offeredSkills.FindIndex(s => s.Index == (int)start.Skills[row].Skill);
                points = start.Skills[row].Points;
            }

            _skillPickers[row] = new Combobox
            (
                SKILL_X, y, SKILL_WIDTH, _offeredSkills.Select(s => s.Name).ToArray(), selected, emptyString: TazLang.Get("charcreate_pickskill")
            );

            _skillPoints[row] = new NumberStepper(0, StartingPoint.MAX_SKILL, STEP, points) { X = SKILL_X, Y = y + FIELD_OFFSET };
            _skillPoints[row].ValueChanged += UpdatePointsLeft;

            Add(_skillPickers[row]);
            Add(_skillPoints[row]);
        }

        private void UpdatePointsLeft()
        {
            ShowPointsLeft(_statPointsLeft, "charcreate_statpointsleft", StatPointsLeft, _stats, StartingPoint.MAX_STAT);
            ShowPointsLeft(_skillPointsLeft, "charcreate_pointsleft", SkillPointsLeft, _skillPoints, StartingPoint.MAX_SKILL);
        }

        /// <summary>
        /// Shows a pool's unspent points, and keeps its numbers from going over what's left.
        /// </summary>
        private static void ShowPointsLeft(Label label, string key, int left, NumberStepper[] pool, int max)
        {
            label.Text = TazLang.Get(key, new[] { left.ToString() });

            foreach (NumberStepper stepper in pool)
            {
                stepper.Max = Math.Min(max, stepper.Value + left);
            }
        }

        private void CommitTypedNumbers()
        {
            foreach (NumberStepper stepper in _stats.Concat(_skillPoints))
            {
                stepper.Commit();
            }
        }

        private string? FindProblem()
        {
            int[] picked = _skillPickers.Select(p => p.SelectedIndex).ToArray();

            if (picked.Any(p => p < 0) || picked.Distinct().Count() < picked.Length)
            {
                return TazLang.Get("you_must_have_three_unique_skills_chosen");
            }

            if (StatPointsLeft > 0)
            {
                return TazLang.Get("charcreate_spendstatpoints");
            }

            return SkillPointsLeft > 0 ? TazLang.Get("charcreate_spendpoints") : null;
        }

        private void ApplyToCharacter()
        {
            _character.Strength = (ushort)_stats[0].Value;
            _character.Dexterity = (ushort)_stats[1].Value;
            _character.Intelligence = (ushort)_stats[2].Value;

            foreach (Skill skill in _character.Skills)
            {
                skill.ValueFixed = 0;
                skill.BaseFixed = 0;
                skill.CapFixed = 0;
                skill.Lock = Lock.Locked;
            }

            for (int i = 0; i < StartingPoint.SKILL_COUNT; i++)
            {
                // The packet sends ValueFixed as whole points, not tenths.
                _character.Skills[_offeredSkills[_skillPickers[i].SelectedIndex].Index].ValueFixed = (ushort)_skillPoints[i].Value;
            }
        }

        private enum Buttons
        {
            Back,
            Next
        }
    }
}
