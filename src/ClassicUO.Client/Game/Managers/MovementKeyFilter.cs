#nullable enable

using ClassicUO.Game.Data;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Smooths moving diagonally with two keys. Fingers never land or lift at quite the same moment, so a lone key turns the
/// player at once but holds back the first step, and the last key up doesn't count until it has been held a little.
/// </summary>
internal sealed class MovementKeyFilter
{
    #region Public accessors

    /// <summary>Whether the direction last returned may be stepped in, or only faced.</summary>
    public bool CanStep { get; private set; }

    #endregion

    #region Private members

    /// <summary>How long, in milliseconds, one of two keys counts as still being let go of.</summary>
    internal const uint RELEASE_PERIOD = 50;

    /// <summary>How long a lone key waits for a second one before the first step, when the player already faces its way.</summary>
    internal const uint STEP_WAIT = 50;

    /// <summary>The same, when the key turned the player. It's longer, so that a tap can turn without stepping.</summary>
    internal const uint STEP_WAIT_AFTER_TURN = 100;

    private Direction _active = Direction.NONE;
    private bool _activeUsesOneKey;
    private bool _turned;
    private uint _stepAt;
    private Direction _waiting = Direction.NONE;
    private uint _waitingSince;

    #endregion

    #region Public methods

    /// <summary>
    /// Works out which way to face, and sets <see cref="CanStep"/>. Call it once per update, even when no key is down.
    /// </summary>
    /// <param name="held">The direction of the keys held now, or <see cref="Direction.NONE"/>.</param>
    /// <param name="usesOneKey">Whether a single key makes that direction.</param>
    /// <param name="facing">The way the player faces now.</param>
    /// <param name="now">The current time in milliseconds.</param>
    /// <returns>The direction to face, or <see cref="Direction.NONE"/> to stay put.</returns>
    public Direction Update(Direction held, bool usesOneKey, Direction facing, uint now)
    {
        if (held == Direction.NONE)
            return Release();

        if (_active == Direction.NONE && usesOneKey)
        {
            _turned = held != facing;
            _stepAt = now + (_turned ? STEP_WAIT_AFTER_TURN : STEP_WAIT);

            return Activate(held, usesOneKey, false);
        }

        // Still the lone key that started it.
        if (held == _active)
            return Activate(held, usesOneKey, CanStep || now >= _stepAt);

        // A second key, or a switch from one key to another
        if (!usesOneKey || _activeUsesOneKey)
            return Activate(held, usesOneKey, true);

        if (held != _waiting)
        {
            _waiting = held;
            _waitingSince = now;
        }

        return now - _waitingSince >= RELEASE_PERIOD ? Activate(held, usesOneKey, true) : _active;
    }

    #endregion

    #region Private methods

    private Direction Activate(Direction direction, bool usesOneKey, bool canStep)
    {
        _active = direction;
        _activeUsesOneKey = usesOneKey;
        _waiting = Direction.NONE;
        CanStep = canStep;

        return direction;
    }

    /// <summary>Stops, but first takes the one step of a tap that ended before its wait did, unless the tap turned.</summary>
    private Direction Release()
    {
        Direction tapped = _active != Direction.NONE && !CanStep && !_turned ? _active : Direction.NONE;

        _active = Direction.NONE;
        _waiting = Direction.NONE;
        CanStep = tapped != Direction.NONE;

        return tapped;
    }

    #endregion
}
