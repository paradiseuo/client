#nullable enable

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ClassicUO.Utility;

/// <summary>
///     Encrypts saved passwords with AES-GCM. The key is random and stays in the player's own user folder, apart from
///     the game's files, so a copied settings folder doesn't give the passwords away.
/// </summary>
/// <remarks>The launcher has its own copy of this class. The format and the key file must match in both.</remarks>
public static class PasswordVault
{
    private const string PREFIX = "2-";
    private const string KEY_FOLDER = "ParadiseUO";
    private const string KEY_FILE = "login.key";
    private const int KEY_SIZE = 32;
    private const int NONCE_SIZE = 12;
    private const int TAG_SIZE = 16;

    /// <summary>Overrides where the key is kept, for tests. Null uses the player's user folder.</summary>
    public static string? KeyFolderOverride { get; set; }

    private static string KeyPath => Path.Combine(
        KeyFolderOverride ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create),
            KEY_FOLDER
        ),
        KEY_FILE
    );

    /// <summary>Tells whether a saved password is in this class's format.</summary>
    /// <param name="saved">The saved password.</param>
    public static bool Owns(string? saved) => saved != null && saved.StartsWith(PREFIX, StringComparison.Ordinal);

    /// <summary>Encrypts a password, making the key first if there is none.</summary>
    /// <param name="plain">The password.</param>
    /// <returns>The text to save, or an empty string when there is no password or the key can't be stored.</returns>
    public static string Encrypt(string? plain)
    {
        if (string.IsNullOrEmpty(plain))
            return string.Empty;

        try
        {
            byte[] key = ReadKey() ?? CreateKey();
            byte[] text = Encoding.UTF8.GetBytes(plain);
            byte[] sealedText = new byte[NONCE_SIZE + TAG_SIZE + text.Length];
            Span<byte> nonce = sealedText.AsSpan(0, NONCE_SIZE);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(key, TAG_SIZE);
            aes.Encrypt(nonce, text, sealedText.AsSpan(NONCE_SIZE + TAG_SIZE), sealedText.AsSpan(NONCE_SIZE, TAG_SIZE));

            return PREFIX + Convert.ToBase64String(sealedText);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException)
        {
            return string.Empty;
        }
    }

    /// <summary>Decrypts a password saved by <see cref="Encrypt" />.</summary>
    /// <param name="saved">The saved password.</param>
    /// <returns>The password, or an empty string when it was damaged or saved with another key.</returns>
    public static string Decrypt(string? saved)
    {
        if (!Owns(saved))
            return string.Empty;

        try
        {
            byte[]? key = ReadKey();
            byte[] sealedText = Convert.FromBase64String(saved![PREFIX.Length..]);

            if (key == null || sealedText.Length < NONCE_SIZE + TAG_SIZE)
                return string.Empty;

            byte[] text = new byte[sealedText.Length - NONCE_SIZE - TAG_SIZE];

            using var aes = new AesGcm(key, TAG_SIZE);
            aes.Decrypt(
                sealedText.AsSpan(0, NONCE_SIZE),
                sealedText.AsSpan(NONCE_SIZE + TAG_SIZE),
                sealedText.AsSpan(NONCE_SIZE, TAG_SIZE),
                text
            );

            return Encoding.UTF8.GetString(text);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException or FormatException)
        {
            return string.Empty;
        }
    }

    private static byte[]? ReadKey()
    {
        if (!File.Exists(KeyPath))
            return null;

        byte[] key = File.ReadAllBytes(KeyPath);

        return key.Length == KEY_SIZE ? key : null;
    }

    /// <summary>
    ///     Writes a new key under a temporary name and moves it into place, so the launcher and a client starting at
    ///     the same moment can't leave half a key or use two different ones.
    /// </summary>
    private static byte[] CreateKey()
    {
        string path = KeyPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string staged = $"{path}.{Guid.NewGuid():N}";
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };

        if (!OperatingSystem.IsWindows())
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;

        using (var stream = new FileStream(staged, options))
            stream.Write(RandomNumberGenerator.GetBytes(KEY_SIZE));

        try
        {
            // A key file of the wrong size can't open anything, so it's replaced.
            File.Move(staged, path, File.Exists(path) && ReadKey() == null);
        }
        catch (IOException)
        {
            // Another program made the key first, so that one is used.
            File.Delete(staged);
        }

        return ReadKey() ?? throw new IOException("The login key could not be stored.");
    }
}
