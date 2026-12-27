#nullable enable

using System.ComponentModel;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace ClassicUO.Configuration;

/// <summary>The part of a <see cref="Profile" /> that every character on the account shares, kept in the account's folder.</summary>
internal sealed class AccountOptions : JsonSave<AccountOptions>, INotifyPropertyChanged
{
    /// <summary>The name of the file.</summary>
    public const string FILE_NAME = "options.json";

    /// <summary>The options by their names in the file. Null when nothing is saved yet.</summary>
    [JsonExtensionData]
    public JsonObject? Values { get; set; }

    protected override SettingsScope Scope => SettingsScope.Account;

    protected override string FileName => FILE_NAME;

    protected override JsonTypeInfo<AccountOptions> TypeInfo => AccountOptionsJsonContext.Default.AccountOptions;

    protected override bool PersistFreshDefaults => false;

    /// <summary>
    ///     Fills in every option the file didn't have, without counting any of them as a change. Otherwise the next
    ///     save would write defaults over what another client may have set since.
    /// </summary>
    /// <param name="values">Every option as it is right after loading.</param>
    public void Complete(JsonObject values)
    {
        Values = values;
        TakeAsSaved();
    }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(AccountOptions), GenerationMode = JsonSourceGenerationMode.Metadata)]
internal sealed partial class AccountOptionsJsonContext : JsonSerializerContext
{
}
