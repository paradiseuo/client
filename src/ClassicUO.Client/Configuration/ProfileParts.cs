#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ClassicUO.Configuration;

/// <summary>
///     Splits a <see cref="Profile" /> into the options that follow the account and the state that belongs to one
///     character. An option not listed here follows the account.
/// </summary>
internal static class ProfileParts
{
    private static readonly HashSet<string> _characterNames = Names(
        nameof(Profile.LastLoaded),

        // The game window
        nameof(Profile.WindowClientBounds),
        nameof(Profile.WindowBorderless),
        nameof(Profile.BorderlessWindow),
        nameof(Profile.GameWindowPosition),
        nameof(Profile.GameWindowSize),
        nameof(Profile.GameWindowLock),
        nameof(Profile.GameWindowFullSize),
        nameof(Profile.PlayerOffset),

        // Where windows are, how big they are, and whether they're locked
        nameof(Profile.TopbarGumpPosition),
        nameof(Profile.TopbarGumpIsMinimized),
        nameof(Profile.TopbarGumpIsDisabled),
        nameof(Profile.ContainerDefaultPosition),
        nameof(Profile.OverrideContainerLocationPosition),
        nameof(Profile.CoprseContainerPosition),
        nameof(Profile.VendorGumpHeight),
        nameof(Profile.CoolDownX),
        nameof(Profile.CoolDownY),
        nameof(Profile.ModernPaperdollPosition),
        nameof(Profile.PaperdollPosition),
        nameof(Profile.PaperdollLocked),
        nameof(Profile.JournalPosition),
        nameof(Profile.JournalLocked),
        nameof(Profile.ResizeJournalSize),
        nameof(Profile.LastJournalTab),
        nameof(Profile.StatusGumpPosition),
        nameof(Profile.StatusGumpLocked),
        nameof(Profile.BackpackGridPosition),
        nameof(Profile.BackpackGridSize),
        nameof(Profile.BackPackLocked),
        nameof(Profile.CounterGumpLocked),
        nameof(Profile.InfoBarSize),
        nameof(Profile.InfoBarLocked),
        nameof(Profile.LastTargetHealthBarPos),
        nameof(Profile.AdvancedSkillsGumpHeight),
        nameof(Profile.SkillProgressBarPosition),
        nameof(Profile.NearbyLootGumpHeight),
        nameof(Profile.ScriptManagerWindowPosition),
        nameof(Profile.ScriptManagerWindowSize),
        nameof(Profile.OptionsWindowSize),
        nameof(Profile.WorldMapPosition),
        nameof(Profile.WorldMapWidth),
        nameof(Profile.WorldMapHeight),
        nameof(Profile.WorldMapZoomStep),
        nameof(Profile.WorldMapFreeView),
        nameof(Profile.AutoOpenXmlGumps),
        nameof(Profile.HideHudGumpFlags),
        nameof(Profile.NameOverheadToggled),
        nameof(Profile.LastActiveNameOverheadOption),

        // Things in the world, which only one character has
        nameof(Profile.GrabBagSerial),
        nameof(Profile.SetFavoriteMoveBagSerial),
        nameof(Profile.SavedMountSerial),
        nameof(Profile.SavedMainHandSerial),
        nameof(Profile.SavedOffHandSerial),
        nameof(Profile.FollowingMode),
        nameof(Profile.FollowingTarget),
        nameof(Profile.HiddenLayersEnabled),
        nameof(Profile.HiddenLayers),
        nameof(Profile.HideLayersForSelf),
        nameof(Profile.AutoStatLockState),

        // Looting and shopping
        nameof(Profile.EnableAutoLoot),
        nameof(Profile.AutoLootHumanCorpses),
        nameof(Profile.EnableAutoSkinning),
        nameof(Profile.AutoSkinningHumanCorpses),
        nameof(Profile.EnableScavenger),
        nameof(Profile.ScavengerSelectedListUid),
        nameof(Profile.BuyAgentEnabled),
        nameof(Profile.BuyAgentMaxItems),
        nameof(Profile.BuyAgentMaxUniques),
        nameof(Profile.BuyAgentSubContainers),
        nameof(Profile.SellAgentEnabled),
        nameof(Profile.SellAgentMaxItems),
        nameof(Profile.SellAgentMaxUniques),

        // Healing, which depends on the character's skills
        nameof(Profile.EnableBandageAgent),
        nameof(Profile.BandageAgentDelay),
        nameof(Profile.BandageAgentCheckForBuff),
        nameof(Profile.BandageAgentGraphic),
        nameof(Profile.BandageAgentUseNewPacket),
        nameof(Profile.BandageAgentCheckHidden),
        nameof(Profile.BandageAgentCheckPoisoned),
        nameof(Profile.BandageAgentHPPercentage),
        nameof(Profile.BandageAgentCheckInvul),
        nameof(Profile.BandageAgentBandageFriends),
        nameof(Profile.BandageAgentBandageAllies),
        nameof(Profile.BandageAgentBandagePets),
        nameof(Profile.BandageAgentUseDexFormula),
        nameof(Profile.BandageAgentDisableSelfHeal),
        nameof(Profile.BandageAgentTargetType),
        nameof(Profile.BandageAgentUseSelfCommand),
        nameof(Profile.BandageAgentSelfCommand),
        nameof(Profile.BandageAgentSelfCommandExpectTarget),
        nameof(Profile.BandageAgentJournalMessages),
        nameof(Profile.BandageAgentUseJournalTrigger),
        nameof(Profile.SelfHeal_Enabled)
    );

    /// <summary>Whether a setting in a saved profile belongs to one character.</summary>
    /// <param name="name">The setting's name in the file.</param>
    public static bool IsCharacters(string name) => _characterNames.Contains(name);

    /// <summary>Takes the character's part out of a whole profile.</summary>
    /// <param name="profile">The whole profile, which is left as it is.</param>
    public static JsonObject GetCharacterPart(JsonObject profile) => Pick(profile, true);

    /// <summary>Takes the account's part out of a whole profile.</summary>
    /// <param name="profile">The whole profile, which is left as it is.</param>
    public static JsonObject GetAccountPart(JsonObject profile) => Pick(profile, false);

    /// <summary>Puts a whole profile together. Each side only counts for the settings that belong to it.</summary>
    /// <param name="account">The account's options.</param>
    /// <param name="character">The character's settings.</param>
    public static JsonObject Join(JsonObject account, JsonObject character)
    {
        JsonObject whole = GetAccountPart(account);

        foreach ((string name, JsonNode? value) in GetCharacterPart(character))
            whole[name] = value?.DeepClone();

        return whole;
    }

    private static JsonObject Pick(JsonObject profile, bool characters)
    {
        var part = new JsonObject();

        foreach ((string name, JsonNode? value) in profile)
        {
            if (IsCharacters(name) == characters)
                part[name] = value?.DeepClone();
        }

        return part;
    }

    private static HashSet<string> Names(params string[] properties)
    {
        JsonNamingPolicy policy = ProfileJsonContext.DefaultToUse.Options.PropertyNamingPolicy!;

        return properties.Select(policy.ConvertName).ToHashSet();
    }
}
