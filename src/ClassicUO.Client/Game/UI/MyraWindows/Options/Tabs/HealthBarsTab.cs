using ClassicUO.Common;
using ClassicUO.Common.Enums;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using Myra.Graphics2D;
using Myra.Graphics2D.UI;

namespace ClassicUO.Game.UI.MyraWindows.Options.Tabs;

/// <summary>Options tab source for health-bar display and drag-to-lock settings</summary>
public static class HealthBarsTab
{

    /// <summary>
    /// Builds the mutually-exclusive "one bar" and "stack bars" toggles, with the anchor toggle
    /// nested under stacking. The two toggles intercept their own clicks so only one can be on.
    /// </summary>
    internal static Widget BuildLastAttackToggles(Profile profile, string updateOneLabel, string stackLabel, string anchorLabel)
    {
        GatedCheckBox updateOne = null!;
        GatedCheckBox stack = null!;

        updateOne = new GatedCheckBox(updateOneLabel, profile.UseOneHPBarForLastAttack, (newValue, commit) =>
        {
            profile.UseOneHPBarForLastAttack = newValue;

            if (newValue)
            {
                profile.StackHealthBarsForLastAttack = false;
                stack.IsChecked = false;
            }

            commit(newValue);
        });

        stack = new GatedCheckBox(stackLabel, profile.StackHealthBarsForLastAttack, (newValue, commit) =>
        {
            profile.StackHealthBarsForLastAttack = newValue;

            if (newValue)
            {
                profile.UseOneHPBarForLastAttack = false;
                updateOne.IsChecked = false;
            }

            commit(newValue);
        });

        var anchor = MyraCheckButton.CreatePropBoundCheckButton(new Accessor<bool>(() => profile.AnchorHealthBarsForLastAttack), anchorLabel);
        anchor.Margin = new Thickness(20, 0, 0, 0);
        anchor.Enabled = profile.StackHealthBarsForLastAttack;

        stack.IsCheckedChanged += (_, _) =>
        {
            anchor.Enabled = stack.IsChecked;

            if (!stack.IsChecked)
            {
                profile.AnchorHealthBarsForLastAttack = false;
                anchor.IsChecked = false;
            }
        };

        var panel = new VerticalStackPanel { Spacing = MyraStyle.STANDARD_SPACING };
        panel.Widgets.Add(updateOne);
        panel.Widgets.Add(stack);
        panel.Widgets.Add(anchor);
        return panel;
    }
}
