#nullable enable

using System.Collections.Generic;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Remembers which nearby corpses the Loot Helper has asked for, so one the server won't open isn't asked for forever.
/// </summary>
internal sealed class CorpseOpenAttempts
{
    /// <summary>The server ignores a request made too soon after another action, so each corpse gets a second one.</summary>
    internal const int MAX_ATTEMPTS = 2;

    /// <summary>How long the server gets to answer before the corpse is asked for again.</summary>
    internal const long ANSWER_TIME_MS = 3000;

    private readonly Dictionary<uint, (int Count, long NextAllowed)> _attempts = [];

    /// <summary>Whether a corpse may be asked for now.</summary>
    /// <param name="serial">The corpse.</param>
    /// <param name="now">The current time, in milliseconds.</param>
    public bool CanTry(uint serial, long now) =>
        !_attempts.TryGetValue(serial, out (int Count, long NextAllowed) attempt)
        || (attempt.Count < MAX_ATTEMPTS && now >= attempt.NextAllowed);

    /// <summary>Notes that a corpse was asked for.</summary>
    /// <param name="serial">The corpse.</param>
    /// <param name="now">The current time, in milliseconds.</param>
    public void Add(uint serial, long now)
    {
        _attempts.TryGetValue(serial, out (int Count, long NextAllowed) attempt);
        _attempts[serial] = (attempt.Count + 1, now + ANSWER_TIME_MS);
    }

    /// <summary>Forgets every corpse that isn't in reach anymore, so coming back to one starts over.</summary>
    /// <param name="inReach">The corpses in reach.</param>
    public void KeepOnly(HashSet<uint> inReach)
    {
        foreach (uint serial in _attempts.Keys)
        {
            // Removing the current key while enumerating is allowed.
            if (!inReach.Contains(serial))
                _attempts.Remove(serial);
        }
    }
}
