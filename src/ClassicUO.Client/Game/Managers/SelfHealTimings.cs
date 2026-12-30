using System;

namespace ClassicUO.Game.Managers
{
    /// <summary>
    /// How long the self-heal loop waits between casts, from the shard's own casting times.
    /// </summary>
    public static class SelfHealTimings
    {
        private const int CURE_CAST_MS = 750;   // the longer of the two casts: Heal takes 500
        private const int GRACE_MARGIN_MS = 400; // latency and jitter on top of the cast

        /// <summary>The shard's wait after any spell before the next one can begin.</summary>
        public const int RECAST_DELAY_MS = 750;

        /// <summary>How long a cast may go without a target cursor before it's treated as failed.</summary>
        public const int CAST_START_GRACE_MS = CURE_CAST_MS + GRACE_MARGIN_MS;

        private const int PingPadMultiplier = 2;   // pad the verify window by ~one round-trip of slack
        private const int MaxPingMs = 1000;         // clamp absurd/garbage ping readings

        /// <summary>
        /// Cure-verify window: how long to wait for the poison-cleared status before recasting Cure.
        /// The clear arrives via a server health-bar packet ~one round-trip after we self-target, so a
        /// fixed window (e.g. 600ms) is too short on a 150-200ms connection — the guard times out and
        /// fires a redundant second cure. We pad the configured base by 2x the current ping so the
        /// window scales with latency. ping is clamped so a bad reading can't blow the window up.
        /// </summary>
        public static int CureVerifyWindow(int configuredMs, int pingMs)
        {
            int pad = Math.Clamp(pingMs, 0, MaxPingMs) * PingPadMultiplier;
            return Math.Max(0, configuredMs) + pad;
        }
    }
}
