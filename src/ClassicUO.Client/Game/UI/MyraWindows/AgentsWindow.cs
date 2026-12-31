using ClassicUO.Configuration;
using ClassicUO.Game.Managers;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Game.UI.MyraWindows.Widgets;
using ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Agents;

namespace ClassicUO.Game.UI.MyraWindows;

/// <summary>The agents that loot, buy, sell, dress, heal, and organize for the player.</summary>
public class AgentsWindow : MyraControl
{
    private readonly MyraTabControl _tabs = AgentTab.Build();

    public AgentsWindow() : base(TazLang.Get("agentswindow_title", "Agents - Passive tools to interact with the world"))
    {
        CanBeSaved = true;
        SetRootContent(_tabs);
        CenterInViewPort();
    }

    /// <summary>Opens the window, or brings it to the front if it's open.</summary>
    public static void Show()
    {
        if (UIManager.GetGump<AgentsWindow>() is not { } window)
        {
            UIManager.Add(new AgentsWindow());
            return;
        }

        window.SetInScreen();
        window.BringOnTop();
        // A page is kept once built, so it may predate a change made elsewhere, such as items shift-clicked
        // into the auto loot list. Rebuild the one that shows.
        window._tabs.RefreshSelectedContent();
    }
}
