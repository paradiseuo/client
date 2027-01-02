#nullable enable

namespace ClassicUO.Game.GameObjects
{
    /// <summary>
    /// An animation from the server that came while its creature was still being drawn on the way to its tile, such as
    /// the swing of a monster that hits as soon as it arrives. Walking would cancel it, so it waits for the last step.
    /// </summary>
    internal struct HeldAnimation
    {
        #region Public accessors

        /// <summary>
        /// How long one waits, in ms: a little more than the slowest step. Past it the swing is over, and the creature
        /// is still walking, so it's dropped.
        /// </summary>
        public const uint LIFETIME = 700;

        /// <summary>The animation group to play.</summary>
        public byte Group { get; private set; }

        /// <summary>The pause between frames the server asked for.</summary>
        public byte Interval { get; private set; }

        /// <summary>The number of frames, or 0 for all of them.</summary>
        public byte FrameCount { get; private set; }

        /// <summary>How many times it plays.</summary>
        public ushort RepeatCount { get; private set; }

        /// <summary>Whether it starts over at the end.</summary>
        public bool Repeat { get; private set; }

        /// <summary>Whether it plays forward.</summary>
        public bool Forward { get; private set; }

        #endregion

        #region Private members

        private bool _isHeld;
        private uint _heldAt;

        #endregion

        #region Public methods

        /// <summary>Holds an animation, in place of any held before it.</summary>
        /// <param name="now">The current tick.</param>
        /// <param name="group">The animation group to play.</param>
        /// <param name="interval">The pause between frames.</param>
        /// <param name="frameCount">The number of frames, or 0 for all of them.</param>
        /// <param name="repeatCount">How many times it plays.</param>
        /// <param name="repeat">Whether it starts over at the end.</param>
        /// <param name="forward">Whether it plays forward.</param>
        public void Hold(
            uint now,
            byte group,
            byte interval,
            byte frameCount,
            ushort repeatCount,
            bool repeat,
            bool forward
        )
        {
            _isHeld = true;
            _heldAt = now;
            Group = group;
            Interval = interval;
            FrameCount = frameCount;
            RepeatCount = repeatCount;
            Repeat = repeat;
            Forward = forward;
        }

        /// <summary>Drops the held animation.</summary>
        public void Clear() => _isHeld = false;

        /// <summary>Lets go of the held animation, once the creature stands still.</summary>
        /// <param name="now">The current tick.</param>
        /// <returns>True when there was one and it's still worth playing.</returns>
        public bool TryRelease(uint now)
        {
            if (!_isHeld)
            {
                return false;
            }

            _isHeld = false;

            return now - _heldAt <= LIFETIME;
        }

        #endregion
    }
}
