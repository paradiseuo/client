#nullable enable

namespace ClassicUO.Game.Managers;

/// <summary>
/// Decides when to use a door the player is walking into, so each push uses it once. The server swaps a door between open
/// and closed on every request, and refuses steps that it blocks, so asking again before it answers undoes the first ask.
/// </summary>
internal sealed class DoorAttempts
{
    /// <summary>How long a door gets to change before it's used again, in milliseconds.</summary>
    internal const uint ANSWER_TIME_MS = 1000;

    // A door left alone this long is a new push, even if it looks as it did last time.
    private const uint FORGET_TIME_MS = 3000;

    private uint _serial;
    private ushort _graphic;
    private uint _askedAt;
    private int _tries;

    /// <summary>Whether a door was just used and hasn't had time to answer.</summary>
    /// <param name="now">The current tick.</param>
    /// <returns>False once the first try went unanswered, which means the door is locked or something is in its way.</returns>
    public bool IsWaiting(uint now) => _tries == 1 && now - _askedAt < ANSWER_TIME_MS;

    /// <summary>Forgets the last door, once nothing is in the way.</summary>
    public void Clear() => _tries = 0;

    /// <summary>Decides what to do about a door on the tile ahead.</summary>
    /// <param name="serial">The door.</param>
    /// <param name="graphic">Its art, which changes when it opens or closes.</param>
    /// <param name="isOpen">Whether it's open.</param>
    /// <param name="now">The current tick.</param>
    /// <returns>Whether to use the door, and whether to take the step now.</returns>
    public (bool Use, bool Step) Push(uint serial, ushort graphic, bool isOpen, uint now)
    {
        bool isSameDoor = _tries > 0 && serial == _serial && graphic == _graphic && now - _askedAt < FORGET_TIME_MS;

        if (isSameDoor && now - _askedAt < ANSWER_TIME_MS)
            return (false, false);

        _tries = isSameDoor ? _tries + 1 : 1;
        _serial = serial;
        _graphic = graphic;
        _askedAt = now;

        // The server opens a closed door before it reads the step sent after it, so the step can follow at once. An open
        // door may have somebody in its frame and stay where it is, so that step waits until the door has moved.
        return (true, !isOpen && !isSameDoor);
    }
}
