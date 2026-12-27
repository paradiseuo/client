// SPDX-License-Identifier: BSD-2-Clause

using System;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.GameObjects
{
    public sealed class IsometricLight
    {
        private const float FULL_BRIGHTNESS = 1f;
        /// <summary>How long the view takes to reach a new brightness, in milliseconds.</summary>
        private const uint FADE_DURATION = 1500;
        /// <summary>How long after login light changes still apply at once, in milliseconds. The server sends the place's
        /// light and the player's own light separately, so more than one change arrives.</summary>
        private const uint LOGIN_WINDOW = 3000;

        private readonly Func<uint> _clock;
        private float _fadeFrom = FULL_BRIGHTNESS, _fadeTo = FULL_BRIGHTNESS;
        private uint _fadeStart, _loginStart;
        private bool _loggingIn;

        private float _height = -0.75f;
        private int _overall = 9, _realOveall = 9;
        private int _personal = 9, _realPersonal = 9;
        // Overlapping flashes are counted so one ending doesn't cut another short.
        private int _flashes;

        public IsometricLight() : this(() => Time.Ticks)
        {
        }

        /// <param name="clock">Returns the current time in milliseconds.</param>
        internal IsometricLight(Func<uint> clock) => _clock = clock;

        public int Personal
        {
            get => _personal;
            set
            {
                _personal = value;
                Recalculate();
            }
        }

        public int Overall
        {
            get => _overall;
            set
            {
                _overall = value;
                Recalculate();
            }
        }

        public float Height
        {
            get => _height;
            set
            {
                _height = value;
                Recalculate();
            }
        }

        public int RealPersonal
        {
            get => _realPersonal;
            set
            {
                _realPersonal = value;
                Recalculate();
            }
        }

        public int RealOverall
        {
            get => _realOveall;
            set
            {
                _realOveall = value;
                Recalculate();
            }
        }

        /// <summary>The brightness to draw the world at right now, from 0 (black) to 1 (full), partway through a fade
        /// or a flash included.</summary>
        public float IsometricLevel => _flashes > 0 ? FULL_BRIGHTNESS : FadedLevel;

        /// <summary>Whether the view is still changing brightness. Lights have to be drawn until it's done, even when it
        /// ends in daylight.</summary>
        public bool IsFading => _fadeFrom != _fadeTo && _clock() - _fadeStart < FADE_DURATION;

        private float FadedLevel
        {
            get
            {
                if (!IsFading)
                    return _fadeTo;

                float progress = (float)(_clock() - _fadeStart) / FADE_DURATION;

                return MathHelper.SmoothStep(_fadeFrom, _fadeTo, progress);
            }
        }

        public Vector3 IsometricDirection { get; } = new Vector3(-1.0f, -1.0f, .5f);

        /// <summary>Applies the light changes that come with a login at once, so the world doesn't start out fading.</summary>
        public void BeginLogin()
        {
            _loggingIn = true;
            _loginStart = _clock();
            _fadeFrom = _fadeTo;
        }

        /// <summary>
        /// Starts a full-bright flash (e.g. lightning). Light levels are left untouched, so server updates and custom
        /// light settings still apply once every flash has ended. Each call must be paired with <see cref="EndFlash"/>.
        /// </summary>
        public void BeginFlash()
        {
            _flashes++;
        }

        /// <summary>Ends a flash started with <see cref="BeginFlash"/>.</summary>
        public void EndFlash()
        {
            if (_flashes > 0)
                _flashes--;
        }

        private void Recalculate()
        {
            float level = GetTargetLevel();

            // The server repeats the light it already sent, which must not restart a fade.
            if (level == _fadeTo)
                return;

            _loggingIn = _loggingIn && _clock() - _loginStart < LOGIN_WINDOW;
            _fadeFrom = _loggingIn ? level : FadedLevel;
            _fadeTo = level;
            _fadeStart = _clock();
        }

        private float GetTargetLevel()
        {
            // The world is drawn at full brightness, without lights, unless the place is darker than the player's own light.
            if (Personal >= Overall)
                return FULL_BRIGHTNESS;

            int reverted = 32 - Overall; //if overall is 0, we have MAXIMUM light, if 30, we have the MINIMUM light, so 30 is the max, but we must have some remainder for visibility

            return Math.Max(Personal, reverted) * 0.03125f;
        }
    }
}
