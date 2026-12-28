#nullable enable

using System.Collections.Generic;
using ClassicUO.Assets;
using ClassicUO.Network;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ClassicUO.Game.UI.Gumps.CharCreation;

/// <summary>
/// Where each starting town's gem and name go on the shard's own map. They were placed by hand, to keep the names off
/// the coasts and each other, so they don't follow the coordinates the server sends.
/// </summary>
internal static class TownMapSpots
{
    /// <summary>The gem's key, which works like a town's.</summary>
    internal const string GEM_KEY = "town_gem";

    private static readonly Dictionary<string, TownMapSpot> _spots = new()
    {
        ["town_britain"] = new(new Point(176, 208), new Point(144, 172)),
        ["town_jhelom"] = new(new Point(167, 408), new Point(124, 372)),
        ["town_minoc"] = new(new Point(252, 96), new Point(181, 103)),
        ["town_moonglow"] = new(new Point(392, 155), new Point(322, 118)),
        ["town_skara_brae"] = new(new Point(107, 257), new Point(72, 218)),
        ["town_trinsic"] = new(new Point(211, 313), new Point(177, 278)),
        ["town_vesper"] = new(new Point(277, 135), new Point(237, 144)),
        ["town_yew"] = new(new Point(106, 146), new Point(89, 107)),
    };

    /// <summary>Finds a town's place on the map, with the pictures of its name.</summary>
    /// <param name="town">The town's name, as the server sends it.</param>
    /// <param name="spot">Where its gem and name go.</param>
    /// <param name="ink">Its name in ink.</param>
    /// <param name="lit">Its name in white, for when it's selected.</param>
    /// <returns>Whether the map has a place for it.</returns>
    public static bool TryGet(string town, out TownMapSpot spot, out Texture2D? ink, out Texture2D? lit)
    {
        string key = TownDescriptions.GetKey(town);
        ink = null;
        lit = null;

        return _spots.TryGetValue(key, out spot)
               && ExternalImageLoader.Instance.TryGetEmbeddedTexture(GetPicture(key, false), out ink)
               && ExternalImageLoader.Instance.TryGetEmbeddedTexture(GetPicture(key, true), out lit);
    }

    /// <summary>Finds the pictures of the gem that marks a town, since the UO files' own has stray pixels around it.</summary>
    /// <param name="plain">The gem at rest.</param>
    /// <param name="lit">The gem while its town is selected or under the mouse.</param>
    /// <returns>Whether both were found.</returns>
    public static bool TryGetGem(out Texture2D? plain, out Texture2D? lit)
    {
        lit = null;

        return ExternalImageLoader.Instance.TryGetEmbeddedTexture(GetPicture(GEM_KEY, false), out plain)
               && ExternalImageLoader.Instance.TryGetEmbeddedTexture(GetPicture(GEM_KEY, true), out lit);
    }

    /// <summary>The file that holds a town's name.</summary>
    /// <param name="key">The town's key, such as <c>town_skara_brae</c>.</param>
    /// <param name="isLit">Whether it's the white one.</param>
    /// <returns>The file's name, such as <c>town-skara-brae-lit.png</c>.</returns>
    internal static string GetPicture(string key, bool isLit) => key.Replace('_', '-') + (isLit ? "-lit.png" : ".png");
}

/// <summary>A starting town's place on the map, in the window's own pixels.</summary>
/// <param name="Gem">The middle of its gem.</param>
/// <param name="Name">The top left corner of its name.</param>
internal readonly record struct TownMapSpot(Point Gem, Point Name);
