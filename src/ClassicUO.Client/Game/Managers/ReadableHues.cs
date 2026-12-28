#nullable enable

using System;
using System.Collections.Generic;
using ClassicUO.Game.UI.Controls;
using Microsoft.Xna.Framework;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Swaps a hue that's too dark to read as speech for a lighter one of the same color. The server gives shopkeepers any
/// of the thousand dyes to speak in, and many of those are close to black.
/// </summary>
internal static class ReadableHues
{
    /// <summary>The darkest a speech color may be, from 0 to 255. Pure red is 76 and pure blue is 29.</summary>
    internal const float MIN_BRIGHTNESS = 110f;

    private const ushort FIRST_DYE = 2;
    private const ushort LAST_DYE = 1001;
    private const float MAX_CHANNEL = 255f;

    private static readonly Dictionary<ushort, ushort> _picked = new();

    /// <summary>Finds the hue to show a line of speech in. Call it from the main thread only.</summary>
    /// <param name="hue">The hue the server sent.</param>
    /// <returns>The same hue if it's easy to read, or the closest dye that is.</returns>
    public static ushort Get(ushort hue)
    {
        if (!_picked.TryGetValue(hue, out ushort readable))
        {
            readable = Pick(hue, static dye => TextBox.ConvertHueToColor(dye));
            _picked[hue] = readable;
        }

        return readable;
    }

    /// <summary>Works out a readable hue from the colors that hues are drawn in.</summary>
    /// <param name="hue">The hue to start from.</param>
    /// <param name="colorOf">Gives the color that text of a hue is drawn in.</param>
    /// <returns>The same hue if it's easy to read or nothing better exists, or the closest dye that is.</returns>
    internal static ushort Pick(ushort hue, Func<ushort, Color> colorOf)
    {
        Color color = colorOf(hue);

        if (GetBrightness(color) >= MIN_BRIGHTNESS)
        {
            return hue;
        }

        Vector3 wanted = Lighten(color);
        ushort closest = hue;
        float closestDistance = float.MaxValue;

        for (ushort dye = FIRST_DYE; dye <= LAST_DYE; dye++)
        {
            Color candidate = colorOf(dye);

            if (GetBrightness(candidate) < MIN_BRIGHTNESS)
            {
                continue;
            }

            float distance = Vector3.DistanceSquared(wanted, new Vector3(candidate.R, candidate.G, candidate.B));

            if (distance < closestDistance)
            {
                closest = dye;
                closestDistance = distance;
            }
        }

        return closest;
    }

    /// <summary>How bright a color looks, since the eye takes green as much lighter than blue.</summary>
    /// <param name="color">The color.</param>
    /// <returns>From 0, black, to 255, white.</returns>
    internal static float GetBrightness(Color color) => GetBrightness(new Vector3(color.R, color.G, color.B));

    private static float GetBrightness(Vector3 color) => color.X * 0.299f + color.Y * 0.587f + color.Z * 0.114f;

    /// <summary>
    /// Raises a color to the least readable brightness. It gets as vivid as it can first, and only then paler, so dark
    /// red turns red instead of pink.
    /// </summary>
    private static Vector3 Lighten(Color color)
    {
        var channels = new Vector3(color.R, color.G, color.B);
        float strongest = Math.Max(channels.X, Math.Max(channels.Y, channels.Z));

        if (strongest <= 0f)
        {
            return new Vector3(MIN_BRIGHTNESS);
        }

        channels *= Math.Min(MAX_CHANNEL / strongest, MIN_BRIGHTNESS / GetBrightness(channels));
        float brightness = GetBrightness(channels);

        if (brightness < MIN_BRIGHTNESS)
        {
            channels = Vector3.Lerp(channels, new Vector3(MAX_CHANNEL), (MIN_BRIGHTNESS - brightness) / (MAX_CHANNEL - brightness));
        }

        return channels;
    }
}
