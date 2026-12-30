#nullable enable

using System;
using System.Collections.Generic;
using ClassicUO.Assets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Controls;

/// <summary>
/// The art for the paperdoll's buttons, from the player's own UO files. Words the files have a button for use it as it
/// is. The rest are lettered onto a blank one, made by taking the lettering off the files' blue buttons.
/// </summary>
public static class PaperdollButtonArt
{
    /// <summary>A button's three images. Each is null when the UO files lack the art.</summary>
    public sealed record Images(Texture2D? Normal, Texture2D? Over, Texture2D? Pressed);

    private sealed record Picture(uint[] Pixels, int Width, int Height);

    /// <summary>Normal gumps of Status, Options, Log Out, Journal, Skills, and Help, which share one blue gem.</summary>
    private static readonly uint[] _blueButtons = [2027, 2006, 2009, 2012, 2015, 0x07EF];

    /// <summary>Buttons the files already have, as their normal, over, and pressed gumps.</summary>
    private static readonly Dictionary<string, uint[]> _originals = new()
    {
        ["guild"] = [22450, 22451, 22452],
        ["peace"] = [0x07E5, 0x07E7, 0x07E6],
        ["war"] = [0x07E8, 0x07EA, 0x07E9]
    };

    /// <summary>The part of a button its word can cover: this far in from the sides, and between these rows.</summary>
    private const int WORD_INSET = 9;
    private const int WORD_TOP = 5;
    private const int WORD_BOTTOM = 16;

    /// <summary>The row the letters start on, as on the files' own buttons.</summary>
    private const int LETTER_ROW = 7;

    /// <summary>Most the frames of two buttons may differ, per color channel, for one to patch the other.</summary>
    private const int ALIKE_TOLERANCE = 12;

    private static readonly Color _letterColor = new(222, 222, 231);
    private static readonly Color _shadowColor = new(8, 12, 28);

    /// <summary>Letters matching the ones on the files' buttons, one string per row of pixels.</summary>
    private static readonly Dictionary<char, string[]> _letters = new()
    {
        ['A'] = ["..##..", "..##..", ".#.##.", ".#.##.", ".#####", "#...##", "##.###"],
        ['C'] = [".#####", "##...#", "##....", "##....", "##....", "##...#", ".####."],
        ['E'] = ["######", ".##..#", ".##...", ".####.", ".##...", ".##..#", "######"],
        ['F'] = ["######", ".##..#", ".##...", ".####.", ".##...", ".##...", "####.."],
        ['I'] = ["####", ".##.", ".##.", ".##.", ".##.", ".##.", "####"],
        ['K'] = ["###.##", ".##.#.", ".####.", ".###..", ".####.", ".##.##", "###.##"],
        ['L'] = ["####..", ".##...", ".##...", ".##...", ".##...", ".##..#", "######"],
        ['M'] = ["##...##", "###.###", "#######", "##.#.##", "##...##", "##...##", "##...##"],
        ['N'] = ["###.###", ".##..#.", ".###.#.", ".#.###.", ".#..##.", ".#...#.", "###..#."],
        ['O'] = [".####.", "##..##", "##..##", "##..##", "##..##", "##..##", ".####."],
        ['P'] = ["#####.", ".##.##", ".##.##", ".####.", ".##...", ".##...", "####.."],
        ['R'] = ["#####.", ".##.##", ".##.##", ".####.", ".##.#.", ".##.##", "###.##"],
        ['S'] = [".####.", "##..#.", "###...", ".###..", "..###.", "#..##.", "####.."],
        ['T'] = ["######", "#.##.#", "..##..", "..##..", "..##..", "..##..", ".####."],
        ['Y'] = ["##..##", "##..##", ".#..#.", ".####.", "..##..", "..##..", ".####."]
    };

    /// <summary>The size of the files' blue buttons, for a button to use when they can't be read.</summary>
    private static readonly Point _usualSize = new(65, 22);

    private static readonly Dictionary<string, Images> _cache = new();
    private static Point _cachedSize;
    private static Picture? _blank;

    /// <summary>
    /// The size of a button at the paperdoll's normal scale: the art's own, so that it's drawn pixel for pixel. Even one
    /// pixel less blurs every letter.
    /// </summary>
    public static Point ButtonSize => Load(_blueButtons[0]) is { } button ? new Point(button.Width, button.Height) : _usualSize;

    /// <summary>Gets a button's images at the paperdoll's scale, making them the first time.</summary>
    /// <param name="word">The word on the button, in lowercase.</param>
    /// <param name="width">The button's width on screen.</param>
    /// <param name="height">The button's height on screen.</param>
    public static Images Get(string word, int width, int height)
    {
        var size = new Point(width, height);

        // Every button is the same size, so a new one means the paperdoll's scale changed.
        if (size != _cachedSize)
        {
            foreach (Images old in _cache.Values)
            {
                old.Normal?.Dispose();
                old.Over?.Dispose();
                old.Pressed?.Dispose();
            }

            _cache.Clear();
            _cachedSize = size;
        }

        if (!_cache.TryGetValue(word, out Images? images))
            _cache[word] = images = Make(word);

        return images;
    }

    private static Images Make(string word)
    {
        if (_originals.TryGetValue(word, out uint[]? gumps))
            return new Images(ToTexture(Load(gumps[0])), ToTexture(Load(gumps[1])), ToTexture(Load(gumps[2])));

        _blank ??= MakeBlank();

        if (_blank == null)
            return new Images(null, null, null);

        return new Images
        (
            ToTexture(Letter(_blank, word, 0)),
            ToTexture(Letter(Blend(_blank, Color.White, 0.18f), word, 0)),
            ToTexture(Letter(Blend(_blank, Color.Black, 0.2f), word, 1))
        );
    }

    private static Picture? Load(uint gump)
    {
        GumpInfo info = Client.Game.UO.Gumps.GetGumpsLoader.GetGump(gump);

        return info.Pixels.IsEmpty ? null : new Picture(info.Pixels.ToArray(), info.Width, info.Height);
    }

    private static Texture2D? ToTexture(Picture? picture)
    {
        if (picture == null)
            return null;

        Point size = SizeOnScreen(new Point(picture.Width, picture.Height), ButtonSize, _cachedSize);
        var texture = new Texture2D(Client.Game.GraphicsDevice, size.X, size.Y);
        texture.SetData(Resize(picture.Pixels, picture.Width, picture.Height, size.X, size.Y));

        return texture;
    }

    /// <summary>
    /// How big to draw a picture. Only the paperdoll's scale changes its size, so a picture that isn't quite the size of
    /// the others isn't squeezed to fit.
    /// </summary>
    /// <param name="picture">The picture's own size.</param>
    /// <param name="button">A button's size at the paperdoll's normal scale.</param>
    /// <param name="shown">A button's size at the paperdoll's scale now.</param>
    /// <returns>The picture's size on screen.</returns>
    internal static Point SizeOnScreen(Point picture, Point button, Point shown) => new
    (
        Math.Max(1, (int)Math.Round(picture.X * shown.X / (double)button.X)),
        Math.Max(1, (int)Math.Round(picture.Y * shown.Y / (double)button.Y))
    );

    /// <summary>
    /// Stretches or shrinks a picture by blending the pixels that each new pixel covers, in proportion. The graphics
    /// card would only repeat or drop whole pixels, which leaves some strokes of a letter wider than others.
    /// </summary>
    /// <param name="pixels">The picture's pixels.</param>
    /// <param name="width">The picture's width.</param>
    /// <param name="height">The picture's height.</param>
    /// <param name="newWidth">The width to make it.</param>
    /// <param name="newHeight">The height to make it.</param>
    /// <returns>The new pixels, their colors multiplied by their alpha.</returns>
    internal static uint[] Resize(uint[] pixels, int width, int height, int newWidth, int newHeight)
    {
        if (newWidth == width && newHeight == height)
            return pixels;

        uint[] resized = new uint[newWidth * newHeight];

        for (int newY = 0; newY < newHeight; newY++)
        {
            float top = newY * height / (float)newHeight;
            float bottom = (newY + 1) * height / (float)newHeight;

            for (int newX = 0; newX < newWidth; newX++)
            {
                float left = newX * width / (float)newWidth;
                float right = (newX + 1) * width / (float)newWidth;
                Vector4 sum = Vector4.Zero;
                float covered = 0;

                for (int y = (int)top; y < height && y < bottom; y++)
                {
                    float rows = Math.Min(bottom, y + 1) - Math.Max(top, y);

                    for (int x = (int)left; x < width && x < right; x++)
                    {
                        float share = rows * (Math.Min(right, x + 1) - Math.Max(left, x));
                        Vector4 color = new Color { PackedValue = pixels[y * width + x] }.ToVector4();
                        sum += new Vector4(color.X * color.W, color.Y * color.W, color.Z * color.W, color.W) * share;
                        covered += share;
                    }
                }

                resized[newY * newWidth + newX] = new Color(sum / covered).PackedValue;
            }
        }

        return resized;
    }

    /// <summary>
    /// Takes the word off the first blue button. Where a letter covers it, the pixel comes from another button whose
    /// letters don't reach there, or, failing that, from the pixels around it.
    /// </summary>
    private static Picture? MakeBlank()
    {
        Picture? first = Load(_blueButtons[0]);

        if (first == null)
            return null;

        List<Picture> sources = [first];

        for (int i = 1; i < _blueButtons.Length; i++)
        {
            if (Load(_blueButtons[i]) is { } other && IsAlike(first, other))
                sources.Add(other);
        }

        uint[] pixels = (uint[])first.Pixels.Clone();
        List<int> missing = [];

        for (int y = 0; y < first.Height; y++)
        {
            for (int x = 0; x < first.Width; x++)
            {
                if (!IsUnderWord(first, x, y))
                    continue;

                Picture? source = sources.Find(s => !IsNearLetter(s, x, y)) ?? sources.Find(s => !IsLetter(s, x, y));
                int index = y * first.Width + x;

                if (source == null)
                    missing.Add(index);
                else
                    pixels[index] = source.Pixels[index];
            }
        }

        var blank = new Picture(pixels, first.Width, first.Height);
        FillFromAround(blank, missing);

        return blank;
    }

    private static bool IsUnderWord(Picture picture, int x, int y) =>
        x >= WORD_INSET && x < picture.Width - WORD_INSET && y >= WORD_TOP && y <= WORD_BOTTOM;

    /// <summary>Whether a pixel is lettering: near white, or its near-black shadow. The gem itself is neither.</summary>
    private static bool IsLetter(Picture picture, int x, int y)
    {
        if (!IsUnderWord(picture, x, y))
            return false;

        var color = new Color { PackedValue = picture.Pixels[y * picture.Width + x] };
        int brightest = Math.Max(color.R, Math.Max(color.G, color.B));
        int darkest = Math.Min(color.R, Math.Min(color.G, color.B));

        return brightest < 48 || darkest > 150 && brightest - darkest < 45;
    }

    private static bool IsNearLetter(Picture picture, int x, int y)
    {
        for (int nearY = y - 1; nearY <= y + 1; nearY++)
        {
            for (int nearX = x - 1; nearX <= x + 1; nearX++)
            {
                if (IsLetter(picture, nearX, nearY))
                    return true;
            }
        }

        return false;
    }

    /// <summary>Whether two buttons are the same size and match outside their words.</summary>
    private static bool IsAlike(Picture a, Picture b)
    {
        if (a.Width != b.Width || a.Height != b.Height)
            return false;

        long difference = 0;
        int channels = 0;

        for (int y = 0; y < a.Height; y++)
        {
            for (int x = 0; x < a.Width; x++)
            {
                if (IsUnderWord(a, x, y))
                    continue;

                var one = new Color { PackedValue = a.Pixels[y * a.Width + x] };
                var two = new Color { PackedValue = b.Pixels[y * a.Width + x] };
                difference += Math.Abs(one.R - two.R) + Math.Abs(one.G - two.G) + Math.Abs(one.B - two.B);
                channels += 3;
            }
        }

        return difference <= (long)channels * ALIKE_TOLERANCE;
    }

    /// <summary>Fills pixels with the average of their known neighbors, working inward from the edges.</summary>
    private static void FillFromAround(Picture picture, List<int> missing)
    {
        var unknown = new HashSet<int>(missing);

        while (unknown.Count > 0)
        {
            Dictionary<int, uint> found = new();

            foreach (int index in unknown)
            {
                int red = 0, green = 0, blue = 0, count = 0;

                // The word never reaches the picture's edge, so every neighbor exists.
                foreach (int near in (int[])[index - 1, index + 1, index - picture.Width, index + picture.Width])
                {
                    if (unknown.Contains(near))
                        continue;

                    var color = new Color { PackedValue = picture.Pixels[near] };
                    red += color.R;
                    green += color.G;
                    blue += color.B;
                    count++;
                }

                if (count > 0)
                    found[index] = new Color(red / count, green / count, blue / count).PackedValue;
            }

            if (found.Count == 0)
                return;

            foreach ((int index, uint color) in found)
            {
                picture.Pixels[index] = color;
                unknown.Remove(index);
            }
        }
    }

    /// <summary>Shifts every visible pixel toward a color, for the over and pressed images.</summary>
    private static Picture Blend(Picture picture, Color toward, float amount)
    {
        uint[] pixels = (uint[])picture.Pixels.Clone();

        for (int i = 0; i < pixels.Length; i++)
        {
            var color = new Color { PackedValue = pixels[i] };

            if (color.A != 0)
                pixels[i] = Color.Lerp(color, toward, amount).PackedValue;
        }

        return new Picture(pixels, picture.Width, picture.Height);
    }

    /// <summary>Writes a word in the middle of a button, with a shadow below and to the right.</summary>
    private static Picture Letter(Picture blank, string word, int drop)
    {
        uint[] pixels = (uint[])blank.Pixels.Clone();
        List<int> ink = [];
        string letters = word.ToUpperInvariant();
        int width = letters.Length - 1;

        foreach (char letter in letters)
            width += _letters[letter][0].Length;

        int left = (blank.Width - width) / 2;

        foreach (char letter in letters)
        {
            string[] rows = _letters[letter];

            for (int row = 0; row < rows.Length; row++)
            {
                for (int column = 0; column < rows[row].Length; column++)
                {
                    if (rows[row][column] == '#')
                        ink.Add((LETTER_ROW + drop + row) * blank.Width + left + column);
                }
            }

            left += rows[0].Length + 1;
        }

        foreach (int index in ink)
            pixels[index + 1] = pixels[index + blank.Width] = pixels[index + blank.Width + 1] = _shadowColor.PackedValue;

        foreach (int index in ink)
            pixels[index] = _letterColor.PackedValue;

        return new Picture(pixels, blank.Width, blank.Height);
    }
}
