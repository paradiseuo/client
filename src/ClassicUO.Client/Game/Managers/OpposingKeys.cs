#nullable enable

namespace ClassicUO.Game.Managers;

/// <summary>
/// Settles two movement keys that pull opposite ways, such as A and D: while both are held, the one pressed last counts
/// alone. Letting go of it goes back to the other.
/// </summary>
internal sealed class OpposingKeys
{
    private bool _firstWasHeld;
    private bool _secondWasHeld;
    private bool _secondIsLast;

    /// <summary>Leaves at most one of the pair held. Call it once per update, even when neither is down.</summary>
    /// <param name="first">Whether the first key is held. Set to false if the second was pressed after it.</param>
    /// <param name="second">Whether the second key is held. Set to false if the first was pressed after it.</param>
    public void Resolve(ref bool first, ref bool second)
    {
        bool firstPressed = first && !_firstWasHeld;
        bool secondPressed = second && !_secondWasHeld;

        _firstWasHeld = first;
        _secondWasHeld = second;

        if (firstPressed != secondPressed)
            _secondIsLast = secondPressed;

        if (!first || !second)
            return;

        first = !_secondIsLast;
        second = _secondIsLast;
    }
}
