#nullable enable

using System;
using System.Collections.Generic;

namespace ClassicUO.Game;

/// <summary>A tile a followed mobile has stood on.</summary>
internal readonly record struct FollowTile(int X, int Y, int Z)
{
    // Two floors at the same X and Y are always at least a character's height apart.
    private const int SAME_FLOOR_HEIGHT = 15;

    /// <summary>Whether both are the same spot on the same floor, allowing for small height differences.</summary>
    /// <param name="other">The tile to compare with.</param>
    /// <returns>True when a character on one is standing on the other.</returns>
    public bool IsSameSpot(FollowTile other) =>
        X == other.X && Y == other.Y && Math.Abs(Z - other.Z) <= SAME_FLOOR_HEIGHT;

    /// <summary>The number of steps between two tiles, with a diagonal counting as one.</summary>
    /// <param name="other">The tile to measure to.</param>
    /// <returns>The distance in tiles, ignoring height.</returns>
    public int DistanceTo(FollowTile other) => Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
}

/// <summary>
/// The tiles a followed mobile walked, oldest first, so that auto follow can fall in behind it. Distance alone
/// can't do that, because a tile beside the mobile is as close as the one behind it.
/// </summary>
internal sealed class FollowTrail
{
    // Longer than the largest follow distance, with room for tiles the follower hasn't reached yet.
    private const int MAX_TILES = 32;

    // A dropped step or two is only lag. A longer jump is a teleport, and what's before it leads nowhere.
    private const int MAX_GAP = 3;

    private readonly List<FollowTile> _tiles = new(MAX_TILES + 1);
    private uint _target;
    private bool _hasNewStep;

    /// <summary>Forgets the trail and who it belongs to.</summary>
    public void Clear()
    {
        _target = 0;
        _tiles.Clear();
        _hasNewStep = false;
    }

    /// <summary>Adds the mobile's position, if it moved. Call every frame while following.</summary>
    /// <param name="target">The followed mobile's serial. A different one starts a new trail.</param>
    /// <param name="tile">Where the mobile is, or where its last queued step ends.</param>
    /// <param name="walked">False if the mobile was moved without stepping, as on a boat, which starts over.</param>
    public void Record(uint target, FollowTile tile, bool walked)
    {
        if (target != _target)
        {
            Clear();
            _target = target;
        }

        if (_tiles.Count != 0)
        {
            FollowTile last = _tiles[^1];

            if (last.IsSameSpot(tile))
            {
                return;
            }

            if (!walked || last.DistanceTo(tile) > MAX_GAP)
            {
                _tiles.Clear();
            }
        }

        // Crossing its own trail makes everything after the crossing a detour the follower can skip.
        int crossing = IndexOf(tile);

        if (crossing >= 0)
        {
            _tiles.RemoveRange(crossing, _tiles.Count - crossing);
        }

        _tiles.Add(tile);

        if (_tiles.Count > MAX_TILES)
        {
            _tiles.RemoveAt(0);
        }

        _hasNewStep = true;
    }

    /// <summary>
    /// Gets the tile that is <paramref name="distance"/> steps behind the mobile, if the follower should go there.
    /// Each step of the mobile's gives one at most, so a tile that can't be reached isn't tried every frame.
    /// </summary>
    /// <param name="follower">Where the follower is.</param>
    /// <param name="distance">How many steps to stay behind.</param>
    /// <param name="next">The tile to walk to.</param>
    /// <returns>
    /// False when the mobile hasn't stepped since the last call, the trail is still too short, or the follower is
    /// already on that tile or on a later one, which would mean backing up.
    /// </returns>
    public bool TryGetNext(FollowTile follower, int distance, out FollowTile next)
    {
        next = default;

        if (!_hasNewStep)
        {
            return false;
        }

        _hasNewStep = false;
        int behind = _tiles.Count - 1 - distance;

        if (behind < 0 || IndexOf(follower) >= behind)
        {
            return false;
        }

        next = _tiles[behind];

        return true;
    }

    private int IndexOf(FollowTile tile)
    {
        for (int i = _tiles.Count - 1; i >= 0; i--)
        {
            if (_tiles[i].IsSameSpot(tile))
            {
                return i;
            }
        }

        return -1;
    }
}
