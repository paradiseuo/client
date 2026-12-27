#nullable enable

using System.Linq;
using System.Text.Json.Nodes;

namespace ClassicUO.Configuration;

/// <summary>Combines the changes two open clients made to one settings file.</summary>
internal static class JsonMerge
{
    /// <summary>
    ///     Puts every setting that changed between <paramref name="before" /> and <paramref name="after" />
    ///     over <paramref name="target" />, and leaves the rest of it alone. Each setting counts as a whole,
    ///     so a list changed on both sides takes the one from <paramref name="after" />.
    /// </summary>
    /// <param name="target">The other client's copy, which is changed.</param>
    /// <param name="before">This client's settings when it last read or wrote the file.</param>
    /// <param name="after">This client's settings now.</param>
    public static void Apply(JsonObject target, JsonObject before, JsonObject after)
    {
        foreach ((string name, JsonNode? value) in after)
        {
            if (!before.TryGetPropertyValue(name, out JsonNode? old) || !JsonNode.DeepEquals(old, value))
                target[name] = value?.DeepClone();
        }

        // Settings at their defaults may be left out of the text, so one that's gone was put back to its default.
        foreach (string name in before.Select(setting => setting.Key).Where(name => !after.ContainsKey(name)))
            target.Remove(name);
    }
}
