#nullable enable

using System;

namespace ClassicUO.Game.Data;

/// <summary>
/// Whether a character has the stamina to run. Once it runs out, they walk until they've caught their breath, as the server
/// has it, instead of running a step for every point that comes back.
/// </summary>
internal sealed class RunningBreath
{
    /// <summary>
    /// The least stamina a character runs on. It's one more than the server's, which may turn down a step taken on the last.
    /// </summary>
    private const int SPENT = 1;

    /// <summary>The stamina that a winded character runs again at, the same as the server's.</summary>
    private const int RECOVERED = 10;

    /// <summary>Whether the character has to walk.</summary>
    public bool IsSpent { get; private set; }

    /// <summary>Takes note of the character's stamina.</summary>
    /// <param name="stamina">The stamina they have.</param>
    /// <param name="maximum">The most they can have, which may be less than it takes to recover, or 0 while unknown.</param>
    public void Update(int stamina, int maximum)
    {
        if (stamina >= Math.Min(RECOVERED, maximum))
            IsSpent = false;
        else if (stamina <= SPENT)
            IsSpent = true;
    }
}
