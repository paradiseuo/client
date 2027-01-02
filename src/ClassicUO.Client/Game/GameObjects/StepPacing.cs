#nullable enable

using System;
using System.Collections.Generic;
using ClassicUO.Game.Data;

namespace ClassicUO.Game.GameObjects
{
    /// <summary>
    /// Works out how long the step of a creature or another player is drawn for, and remembers how fast each kind of
    /// creature runs, since the server never says.
    /// </summary>
    internal static class StepPacing
    {
        #region Public accessors

        /// <summary>
        /// Pace (ms per tile) of a running creature whose kind hasn't been seen running yet. Between the fastest, which
        /// match a running player, and the slowest.
        /// </summary>
        public const int UNKNOWN_RUN = 250;

        /// <summary>Strides to hear before a creature's pace is trusted enough to remember.</summary>
        public const int STRIDES_TO_REMEMBER = 3;

        /// <summary>
        /// How long the legs hold after a step when no other is due, in ms: enough for a packet that's a little late.
        /// </summary>
        public const int STAND_DELAY = 50;

        #endregion

        #region Private members

        // Moves waiting behind the one being drawn before catching up matters more than looking even.
        private const int LONG_QUEUE = 3;

        // Share of the newest pace in what's remembered, as one part in this many: one laggy chase barely moves it.
        private const int MEMORY_WEIGHT = 4;

        // Legs faster than this blur, and slower ones look stuck.
        private const int FASTEST_LEGS = 50;
        private const int SLOWEST_LEGS = 120;

        private static readonly Dictionary<ushort, int> _runPaces = new();

        #endregion

        #region Public methods

        /// <summary>
        /// How long a step is drawn for. One that started late is shortened to end when the next is due, but only a
        /// little at a time, so a creature that fell behind speeds up instead of darting.
        /// </summary>
        /// <param name="cadence">The creature's pace, in ms per tile.</param>
        /// <param name="late">How long after its packet arrived this step started, in ms.</param>
        /// <param name="movesBehind">Moves already waiting behind it.</param>
        /// <returns>The step's length in ms.</returns>
        public static int GetDuration(int cadence, int late, int movesBehind)
        {
            int deficit = late + (movesBehind > 0 ? cadence : 0);
            int shortest = movesBehind >= LONG_QUEUE ? cadence / 2 : cadence * 3 / 4;

            return Math.Max(Math.Max(cadence - deficit, shortest), MovementSpeed.STEP_DELAY_MIN);
        }

        /// <summary>Whether a gap between two steps is a pause in the creature's stride rather than its pace.</summary>
        /// <param name="elapsed">The gap in ms.</param>
        /// <param name="pace">The pace known or expected, or 0 when there's none.</param>
        /// <returns>True when the gap is too long to be one stride.</returns>
        public static bool IsPause(int elapsed, int pace)
        {
            return pace > 0 && elapsed >= Math.Max((int)(pace * 1.55f), pace + 100);
        }

        /// <summary>
        /// The time between frames of a creature's legs. At the client's usual speed, a walk covers a tile in the time
        /// a player walks one, and a run in the time a player runs one.
        /// </summary>
        /// <param name="pace">The pace its steps are drawn at, in ms per tile.</param>
        /// <param name="hasRunLegs">Whether it's playing a run, rather than a walk.</param>
        /// <returns>Milliseconds between frames.</returns>
        public static int GetLegDelay(int pace, bool hasRunLegs)
        {
            int delay = Constants.CHARACTER_ANIMATION_DELAY * pace / MovementSpeed.TimeToCompleteMovement(hasRunLegs, false);

            return Math.Clamp(delay, FASTEST_LEGS, SLOWEST_LEGS);
        }

        /// <summary>The pace a kind of creature was last seen running at.</summary>
        /// <param name="body">The creature's body.</param>
        /// <returns>Milliseconds per tile, or <see cref="UNKNOWN_RUN"/> for a kind not seen running yet.</returns>
        public static int GetRunPace(ushort body)
        {
            return _runPaces.TryGetValue(body, out int pace) ? pace : UNKNOWN_RUN;
        }

        /// <summary>Remembers the pace a kind of creature is running at.</summary>
        /// <param name="body">The creature's body.</param>
        /// <param name="pace">Milliseconds per tile.</param>
        public static void RememberRunPace(ushort body, int pace)
        {
            _runPaces[body] = _runPaces.TryGetValue(body, out int known)
                ? (known * (MEMORY_WEIGHT - 1) + pace) / MEMORY_WEIGHT
                : pace;
        }

        #endregion
    }
}
