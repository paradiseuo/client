#nullable enable

using System;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.UI;

/// <summary>
/// A line exactly one pixel wide that starts on a whole pixel and runs straight or at 45 degrees.
/// </summary>
/// <remarks>
/// A rotated or half-pixel line covers one pixel in some rows and two in others, and which rows changes whenever it
/// moves, so it shimmers. Stepping from whole pixel to whole pixel keeps its shape wherever it is.
/// </remarks>
internal readonly struct PixelLine
{
    #region Private members

    private const float DIAGONAL = 0.70710678f;

    private readonly Point _start;
    private readonly Point _step;

    #endregion

    #region Public accessors

    /// <summary>How many steps the line takes, one pixel each.</summary>
    public int Length { get; }

    /// <summary>Whether the line runs at 45 degrees.</summary>
    public bool IsDiagonal => _step.X != 0 && _step.Y != 0;

    #endregion

    /// <summary>Snaps a line to whole pixels.</summary>
    /// <param name="start">Where the line starts on screen.</param>
    /// <param name="direction">A unit vector, straight or at 45 degrees.</param>
    /// <param name="length">The length on screen.</param>
    public PixelLine(Vector2 start, Vector2 direction, float length)
    {
        _start = new Point((int)MathF.Floor(start.X), (int)MathF.Floor(start.Y));
        _step = new Point((int)MathF.Round(direction.X), (int)MathF.Round(direction.Y));
        Length = (int)MathF.Round(_step.X != 0 && _step.Y != 0 ? length * DIAGONAL : length);
    }

    #region Public methods

    /// <summary>The pixel a number of steps along the line.</summary>
    /// <param name="steps">Steps from the start.</param>
    public Point PixelAt(int steps) => new(_start.X + _step.X * steps, _start.Y + _step.Y * steps);

    /// <summary>The box that covers a stretch of a straight line, one pixel thick.</summary>
    /// <param name="from">The first step of the stretch.</param>
    /// <param name="to">The step after its last.</param>
    public Rectangle StretchOf(int from, int to)
    {
        Point first = PixelAt(from);
        Point last = PixelAt(to - 1);

        return new Rectangle(
            Math.Min(first.X, last.X),
            Math.Min(first.Y, last.Y),
            Math.Abs(last.X - first.X) + 1,
            Math.Abs(last.Y - first.Y) + 1
        );
    }

    /// <summary>Finds the steps of the line that are inside a rectangle.</summary>
    /// <param name="view">The rectangle.</param>
    /// <param name="from">The first step inside.</param>
    /// <param name="to">The step after the last one inside.</param>
    /// <returns>False when the line misses the rectangle.</returns>
    public bool TryFindVisiblePart(Rectangle view, out int from, out int to)
    {
        from = 0;
        to = Length;

        return Narrow(_start.X, _step.X, view.Left, view.Right, ref from, ref to)
            && Narrow(_start.Y, _step.Y, view.Top, view.Bottom, ref from, ref to);
    }

    #endregion

    #region Private methods

    /// <summary>Narrows a stretch to the steps whose position is at least <paramref name="low"/> and below <paramref name="high"/>.</summary>
    private static bool Narrow(int position, int step, int low, int high, ref int from, ref int to)
    {
        if (step == 0)
            return position >= low && position < high && from < to;

        from = Math.Max(from, step > 0 ? low - position : position - high + 1);
        to = Math.Min(to, step > 0 ? high - position : position - low + 1);

        return from < to;
    }

    #endregion
}
