namespace Base.Text
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    public static partial class StringHelper
    {
        /// <summary>
        /// Length of the encryption key in bytes (AES-256).
        /// </summary>
        public const int EncryptionKeyLength = 32;

        // Aufbau der verschlüsselten Daten: Version (1) | Nonce (12) | Tag (16) | Geheimtext
        private const byte EncryptionVersion = 1;
        private const int EncryptionNonceLength = 12;
        private const int EncryptionTagLength = 16;
        private const int EncryptionHeaderLength = 1 + EncryptionNonceLength + EncryptionTagLength;

        /// <summary>
        /// Generates a random key for <see cref="EncryptString(string, byte[])"/>.
        /// </summary>
        /// <returns>A new key with <see cref="EncryptionKeyLength"/> bytes.</returns>
        /// <remarks>Keep the key secret and never store it in source code or next to the encrypted data.</remarks>
        public static byte[] GenerateEncryptionKey()
        {
            return RandomNumberGenerator.GetBytes(EncryptionKeyLength);
        }

        /// <summary>
        /// Encrypts a string with AES-256-GCM. Every call returns a different result, because a random nonce is used.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="key">The secret key with <see cref="EncryptionKeyLength"/> bytes.</param>
        /// <returns>The encrypted string as Base64, or the unchanged source if it is null or empty.</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="key"/> is null</exception>
        /// <exception cref="ArgumentException">thrown when <paramref name="key"/> has the wrong length</exception>
        public static string EncryptString(string source, byte[] key)
        {
            CheckEncryptionKey(key);
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }

            var plainText = Encoding.UTF8.GetBytes(source);
            var data = new byte[EncryptionHeaderLength + plainText.Length];
            data[0] = EncryptionVersion;
            var nonce = data.AsSpan(1, EncryptionNonceLength);
            var tag = data.AsSpan(1 + EncryptionNonceLength, EncryptionTagLength);
            RandomNumberGenerator.Fill(nonce);

            using (var aes = new AesGcm(key, EncryptionTagLength))
            {
                aes.Encrypt(nonce, plainText, data.AsSpan(EncryptionHeaderLength), tag, data.AsSpan(0, 1));
            }
            return Convert.ToBase64String(data);
        }

        /// <summary>
        /// Decrypts a string encrypted with <see cref="EncryptString(string, byte[])"/>.
        /// </summary>
        /// <param name="source">The encrypted string.</param>
        /// <param name="key">The secret key with <see cref="EncryptionKeyLength"/> bytes.</param>
        /// <returns>The decrypted string, or the unchanged source if it is null or empty.</returns>
        /// <exception cref="ArgumentNullException">thrown when <paramref name="key"/> is null</exception>
        /// <exception cref="ArgumentException">thrown when <paramref name="key"/> has the wrong length</exception>
        /// <exception cref="FormatException">thrown when <paramref name="source"/> is not valid Base64</exception>
        /// <exception cref="CryptographicException">thrown when the key is wrong, the data was modified or has an unknown format</exception>
        public static string DecryptString(string source, byte[] key)
        {
            CheckEncryptionKey(key);
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }

            var data = Convert.FromBase64String(source);
            if (data.Length < EncryptionHeaderLength || data[0] != EncryptionVersion)
            {
                throw new CryptographicException("The encrypted data has an unknown format.");
            }

            var nonce = data.AsSpan(1, EncryptionNonceLength);
            var tag = data.AsSpan(1 + EncryptionNonceLength, EncryptionTagLength);
            var plainText = new byte[data.Length - EncryptionHeaderLength];
            using (var aes = new AesGcm(key, EncryptionTagLength))
            {
                aes.Decrypt(nonce, data.AsSpan(EncryptionHeaderLength), tag, plainText, data.AsSpan(0, 1));
            }
            return Encoding.UTF8.GetString(plainText);
        }

        private static void CheckEncryptionKey(byte[] key)
        {
            // Bewusst ohne Argument.IsValid, damit der Schlüssel nicht protokolliert werden kann
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            if (key.Length != EncryptionKeyLength)
            {
                throw new ArgumentException($"The key must have {EncryptionKeyLength} bytes.", nameof(key));
            }
        }
    }
}
