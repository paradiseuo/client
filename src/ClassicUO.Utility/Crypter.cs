// SPDX-License-Identifier: BSD-2-Clause

using System;
using System.Text;

namespace ClassicUO.Utility
{
    public static class Crypter
    {
        /// <summary>Encrypts a password with the key kept in the player's own user folder.</summary>
        /// <param name="source">The password, or null or empty for none.</param>
        /// <returns>The encrypted password, or an empty string when there is nothing to encrypt or no key.</returns>
        public static string Encrypt(string source) => PasswordVault.Encrypt(source);

        /// <summary>Tells whether a saved password is in the current format, rather than an older, weaker one.</summary>
        /// <param name="source">The saved password.</param>
        public static bool IsCurrent(string source) => PasswordVault.Owns(source);

        public static string Decrypt(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            if (PasswordVault.Owns(source))
            {
                return PasswordVault.Decrypt(source);
            }

            // Older formats, read so a password saved by an earlier version still works.
            byte[] buff = null;

            if (source.Length > 2 && source[0] == '1' && (source[1] == '-' || source[1] == '+'))
            {
                buff = new byte[(source.Length - 2) >> 1];
                string key = CalculateKey();

                if (key == string.Empty)
                {
                    return string.Empty;
                }

                int kidx = 0;

                for (int i = 2; i < source.Length; i += 2)
                {
                    byte c;

                    try
                    {
                        c = Convert.ToByte(source.Substring(i, 2), 16);
                    }
                    catch
                    {
                        continue;
                    }

                    buff[(i - 2) >> 1] = (byte) (c ^ (byte) key[kidx++]);

                    if (kidx >= key.Length)
                    {
                        kidx = 0;
                    }
                }
            }
            else
            {
                byte key = (byte) (source.Length >> 1);
                buff = new byte[key];

                for (int i = 0; i < source.Length; i += 2)
                {
                    byte c;

                    try
                    {
                        c = Convert.ToByte(source.Substring(i, 2), 16);
                    }
                    catch
                    {
                        continue;
                    }

                    buff[i >> 1] = (byte) (c ^ key++);
                }
            }

            return Encoding.ASCII.GetString(buff);
        }

        private static string CalculateKey() => Environment.MachineName;
    }
}