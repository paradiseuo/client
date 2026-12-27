#nullable enable

using ClassicUO.Game.Data;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Smooths moving diagonally with two keys. Fingers never land or lift at quite the same moment, so without this, the
/// first key down turns the player its own way before the second arrives, and the last key up does the same.
/// </summary>
internal sealed class MovementKeyFilter
{
    #region Private members

    /// <summary>How long, in milliseconds, a lone key waits for a second one.</summary>
    internal const uint GRACE_PERIOD = 50;

    private Direction _active = Direction.NONE;
    private bool _activeUsesOneKey;
    private Direction _waiting = Direction.NONE;
    private uint _waitingSince;

    #endregion

    #region Public methods

    /// <summary>Works out which way to move. Call it once per update, even when no key is down.</summary>
    /// <param name="held">The direction of the keys held now, or <see cref="Direction.NONE"/>.</param>
    /// <param name="usesOneKey">Whether a single key makes that direction.</param>
    /// <param name="now">The current time in milliseconds.</param>
    /// <returns>The direction to move, or <see cref="Direction.NONE"/> to stay put.</returns>
    public Direction Update(Direction held, bool usesOneKey, uint now)
    {
        if (held == Direction.NONE)
            return Release();

        bool changesKeyCount = _active == Direction.NONE || !_activeUsesOneKey;

        if (!usesOneKey || held == _active || !changesKeyCount)
            return Activate(held, usesOneKey);

        if (held != _waiting)
        {
            _waiting = held;
            _waitingSince = now;
        }

        return now - _waitingSince >= GRACE_PERIOD ? Activate(held, usesOneKey) : _active;
    }

    #endregion

    #region Private methods

    private Direction Activate(Direction direction, bool usesOneKey)
    {
        _active = direction;
        _activeUsesOneKey = usesOneKey;
        _waiting = Direction.NONE;

        return direction;
    }

    /// <summary>Stops, but first lets through a tap from standing still that ended before its wait did.</summary>
    private Direction Release()
    {
        Direction tapped = _active == Direction.NONE ? _waiting : Direction.NONE;
        _active = Direction.NONE;
        _waiting = Direction.NONE;

        return tapped;
    }

    #endregion
}
