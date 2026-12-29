using ClassicUO.Configuration;

namespace ClassicUO.Game.UI.MyraWindows.Widgets.Assistant.Agents;

public static class AgentTab
{
    /// <summary>Builds a tab for each agent.</summary>
    public static MyraTabControl Build()
    {
        var tabs = new MyraTabControl();
        tabs.AddTab(TazLang.Get("assistant_agent_tab_autoloot", "Auto Loot"), AutoLootAgentTabContent.Build, rebuildOnSelect: true);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_scavenger", "Scavenger"), ScavengerAgentTabContent.Build, rebuildOnSelect: true);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_dress", "Dress Agent"), DressAgentTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_autobuy", "Auto Buy"), AutoBuyAgentTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_autosell", "Auto Sell"), AutoSellAgentTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_bandage", "Bandage"), BandageAgentTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_selfheal", "Self Heal"), SelfHealTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_organizer", "Organizer"), OrganizerAgentTabContent.Build);
        tabs.AddTab(TazLang.Get("assistant_agent_tab_statlock", "Stat Lock"), AutoStatLockAgentTabContent.Build);
        tabs.SelectFirst();
        return tabs;
    }
}
