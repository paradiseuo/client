using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.Data;
using ClassicUO.Game.UI.Controls;
using ClassicUO.Renderer;
using FontStashSharp;
using FontStashSharp.RichText;
using Microsoft.Xna.Framework;
using System;

namespace ClassicUO.Game.UI.Gumps
{
    public class CoolDownBar : Gump
    {
        public const int COOL_DOWN_WIDTH = 180, COOL_DOWN_HEIGHT = 30;
        // Space between a buff's text and the ends of its bar, and between its name and its number.
        private const int TEXT_PADDING = 6;
        // Capitals and digits, whose height the text is centered by. The font's own line has empty space below them.
        private const string CENTERING_SAMPLE = "H0";
        public static int DEFAULT_X => ProfileManager.CurrentProfile.CoolDownX;
        public static int DEFAULT_Y => ProfileManager.CurrentProfile.CoolDownY;

        private AlphaBlendControl background, foreground;
        private readonly Control nameText, timerText;
        private DateTime expire;
        private TimeSpan duration;
        private int startX, startY;
        public string Name { get; }
        private readonly bool isBuffBar;
        private int shownSeconds = -1, shownDigits = -1;
        private string laidOutFont;
        private float laidOutSize;

        private GumpPic gumpPic;

        public BuffIconType buffIconType;

        public CoolDownBar(World world, TimeSpan _duration, string _name, ushort _hue, int x, int y, ushort graphic = ushort.MaxValue, BuffIconType type = BuffIconType.Unknown2, bool isBuffBar = false) : base(world, 0, 0)
        {
            #region VARS
            Width = COOL_DOWN_WIDTH;
            Height = COOL_DOWN_HEIGHT;
            X = x;
            startX = x;
            Y = y;
            startY = y;
            expire = DateTime.Now + _duration;
            duration = _duration;
            CanCloseWithRightClick = true;
            CanMove = true;
            AcceptMouseInput = true;
            buffIconType = type;
            this.isBuffBar = isBuffBar;
            #endregion

            #region BACK/FORE GROUND
            background = new AlphaBlendControl(0.3f);
            background.Width = COOL_DOWN_WIDTH;
            background.Height = COOL_DOWN_HEIGHT;
            background.Hue = _hue;

            foreground = new AlphaBlendControl(0.8f);
            foreground.Width = COOL_DOWN_WIDTH;
            foreground.Height = COOL_DOWN_HEIGHT;
            foreground.Hue = _hue;
            #endregion

            if (graphic != ushort.MaxValue)
            {
                gumpPic = new GumpPic(0, 2, graphic, 0);
                background.X = gumpPic.Width;
                background.Width = COOL_DOWN_WIDTH - gumpPic.Width;

                foreground.X = gumpPic.Width;
                foreground.Width = COOL_DOWN_WIDTH - gumpPic.Width;
            }

            #region LABELS
            Name = _name;
            if (!isBuffBar && _name.Length > 17)
            {
                _name = _name.Substring(0, 16) + "..";
            }

            if (isBuffBar)
            {
                // The name starts at the left end of the bar, and the number ends at the right.
                nameText = CreateText(_name, null, _hue, TextHorizontalAlignment.Left);
                timerText = CreateText(string.Empty, background.Width - TEXT_PADDING * 2, _hue, TextHorizontalAlignment.Right);
            }
            else
            {
                nameText = new Label(_name, true, _hue, background.Width, style: FontStyle.BlackBorder, align: Assets.TEXT_ALIGN_TYPE.TS_CENTER);
                timerText = new Label("------", true, _hue, background.Width, style: FontStyle.BlackBorder, align: Assets.TEXT_ALIGN_TYPE.TS_CENTER);
            }

            if (isBuffBar)
            {
                nameText.X = background.X + TEXT_PADDING;
                timerText.X = background.X + TEXT_PADDING;
                UpdateTimerText();
                LayOutBuffText();
            }
            else
            {
                nameText.X = background.X;
                timerText.X = background.X;
                timerText.Y = COOL_DOWN_HEIGHT - timerText.Height - 2;
                SetText(timerText, string.Empty);
            }
            #endregion

            #region ADD CONTROLS
            if (graphic != ushort.MaxValue)
                Add(gumpPic);
            Add(background);
            Add(foreground);
            Add(nameText);
            Add(timerText);
            #endregion
        }

        private static TextBox CreateText(string text, int? width, ushort hue, TextHorizontalAlignment align) =>
            TextBox.GetOne(text, GetBuffBarFont(), GetBuffBarFontSize(), hue, TextBox.RTLOptions.DefaultCenterStroked(width).Alignment(align));

        private static string GetBuffBarFont()
        {
            GlobalSettingsSave settings = ProfileManager.GlobalSettings;
            return string.IsNullOrWhiteSpace(settings?.BuffBarFont) ? EmbeddedFontNames.AVADONIAN : settings.BuffBarFont;
        }

        private static float GetBuffBarFontSize()
        {
            GlobalSettingsSave settings = ProfileManager.GlobalSettings;
            return settings == null || settings.BuffBarFontSize <= 0 ? 14 : settings.BuffBarFontSize;
        }

        private static void SetText(Control control, string text)
        {
            switch (control)
            {
                case Label label:
                    label.Text = text;
                    break;
                case TextBox textBox:
                    textBox.Text = text;
                    break;
            }
        }

        /// <summary>
        /// Applies the machine-wide buff bar font to live bars, so option changes take effect without re-adding buffs,
        /// and fits the name again when the font or the length of the number changes.
        /// </summary>
        private void LayOutBuffText()
        {
            if (nameText is not TextBox nameBox || timerText is not TextBox timerBox)
                return;

            string fontName = GetBuffBarFont();
            float size = GetBuffBarFontSize();
            int digits = shownSeconds < 0 ? 0 : shownSeconds.ToString().Length;

            if (laidOutFont == fontName && laidOutSize == size && shownDigits == digits)
                return;

            laidOutFont = fontName;
            laidOutSize = size;
            shownDigits = digits;

            nameBox.Font = timerBox.Font = fontName;
            nameBox.FontSize = timerBox.FontSize = size;

            SpriteFontBase font = TrueTypeLoader.Instance.GetFont(fontName, size);
            Bounds ink = font.TextBounds(CENTERING_SAMPLE, Vector2.Zero);
            nameText.Y = timerText.Y = (int)Math.Round((COOL_DOWN_HEIGHT - (ink.Y + ink.Y2)) / 2f);

            float room = background.Width - TEXT_PADDING * 2;

            if (digits > 0)
                room -= font.MeasureString(new string('0', digits)).X + TEXT_PADDING;

            nameBox.Text = FitName(font, Name, room);
        }

        /// <summary>Shortens a name until it fits, ending it with two dots.</summary>
        /// <param name="font">The font the name is drawn in.</param>
        /// <param name="name">The full name.</param>
        /// <param name="room">Pixels it may take.</param>
        private static string FitName(SpriteFontBase font, string name, float room)
        {
            if (font.MeasureString(name).X <= room)
                return name;

            for (int length = name.Length - 1; length > 0; length--)
            {
                string shortened = name.Substring(0, length).TrimEnd() + "..";

                if (font.MeasureString(shortened).X <= room)
                    return shortened;
            }

            return string.Empty;
        }

        /// <summary>
        /// Shows the seconds left, or nothing for an hour or more. A text box only gets its stroke in its own update,
        /// so this has to run before that and never while drawing.
        /// </summary>
        private void UpdateTimerText()
        {
            TimeSpan remaining = Remaining;
            int seconds = remaining < TimeSpan.FromMinutes(60) ? Math.Max(0, (int)remaining.TotalSeconds) : -1;

            if (seconds == shownSeconds)
                return;

            shownSeconds = seconds;
            SetText(timerText, seconds < 0 ? string.Empty : seconds.ToString());
        }

        public TimeSpan Remaining => expire - DateTime.Now;

        public void Update(TimeSpan? maxValue = null, TimeSpan? currentValue = null)
        {
            if (maxValue.HasValue)
                duration = maxValue.Value;

            if (currentValue.HasValue)
                expire = DateTime.Now + currentValue.Value;
        }

        public void Restart()
        {
            expire = DateTime.Now + duration;
        }

        public override void Update()
        {
            if (isBuffBar)
            {
                UpdateTimerText();
                LayOutBuffText();
            }

            base.Update();

            if (
                !isBuffBar &&
                (ProfileManager.CurrentProfile?.UseLastMovedCooldownPosition ?? false) &&
                (X != startX || Y != startY)
                )
            {
                ProfileManager.CurrentProfile.CoolDownX = X;
                ProfileManager.CurrentProfile.CoolDownY = Y;
                startX = X;
                startY = Y;
            }
        }

        public override bool Draw(UltimaBatcher2D batcher, int x, int y)
        {
            if (IsDisposed)
                return false;

            if (DateTime.Now >= expire)
            {
                Dispose();
                return false;
            }

            TimeSpan remaing = expire - DateTime.Now;

            if (remaing < TimeSpan.FromMinutes(60))
            {
                int offset = 0;
                if (gumpPic != null)
                    offset = gumpPic.Width;
                foreground.Width = Math.Max(0, Math.Min(COOL_DOWN_WIDTH - offset, (int)((remaing.TotalSeconds / duration.TotalSeconds) * (COOL_DOWN_WIDTH - offset))));

                if (!isBuffBar)
                    SetText(timerText, ((int)remaing.TotalSeconds).ToString());
            }

            base.Draw(batcher, x, y);

            batcher.DrawRectangle(
                    SolidColorTextureCache.GetTexture(Color.Black),
                    x, y,
                    COOL_DOWN_WIDTH,
                    COOL_DOWN_HEIGHT,
                    ShaderHueTranslator.GetHueVector(background.Hue, false, 1f)
                );
            batcher.DrawRectangle(
                SolidColorTextureCache.GetTexture(Color.Black),
                x + 1, y + 1,
                COOL_DOWN_WIDTH - 2,
                COOL_DOWN_HEIGHT - 2,
                ShaderHueTranslator.GetHueVector(background.Hue, false, 1f)
            );

            return true;
        }
    }
}
