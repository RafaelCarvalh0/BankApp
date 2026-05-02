using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace BankApp.Core.Utils.Converters
{
    public class Crypto
    {
        //private const string SettingsFileName = "appsettings.json";
        //private const string TokenKey = "auth_token_secure"; // Nome no SecureStorage

        //// ✅ Salvar token com criptografia (AES + SecureStorage)
        //public async Task SaveTokenAsync(string token)
        //{
        //    var encrypted = Encrypt(token);
        //    await SecureStorage.Default.SetAsync(TokenKey, encrypted);
        //}

        //// ✅ Recuperar token
        //public async Task<string?> GetTokenAsync()
        //{
        //    var encrypted = await SecureStorage.Default.GetAsync(TokenKey);
        //    if (string.IsNullOrEmpty(encrypted)) return null;

        //    return Decrypt(encrypted);
        //}

        // AES Simples — para proteger ainda mais o que vai para SecureStorage
        //private static string Encrypt(string plainText)
        //{
        //    var key = Encoding.UTF8.GetBytes("secreta1234567890"); // 16 chars = 128-bit
        //    var iv = Encoding.UTF8.GetBytes("iv_exemplo_123456");

        //    using var aes = Aes.Create();
        //    aes.Key = key;
        //    aes.IV = iv;

        //    var encryptor = aes.CreateEncryptor();
        //    var plainBytes = Encoding.UTF8.GetBytes(plainText);
        //    var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        //    return Convert.ToBase64String(encryptedBytes);
        //}

        //private static string Decrypt(string encryptedBase64)
        //{
        //    var key = Encoding.UTF8.GetBytes("secreta1234567890");
        //    var iv = Encoding.UTF8.GetBytes("iv_exemplo_123456");

        //    using var aes = Aes.Create();
        //    aes.Key = key;
        //    aes.IV = iv;

        //    var decryptor = aes.CreateDecryptor();
        //    var encryptedBytes = Convert.FromBase64String(encryptedBase64);
        //    var decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

        //    return Encoding.UTF8.GetString(decryptedBytes);
        //}

        private static readonly byte[] Key = Encoding.UTF8.GetBytes("X9a!7zLp#qWc@8vKm4$Ne0Rt2^HsBgYu");

        public static string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.GenerateIV(); // Gera IV aleatório
            var iv = aes.IV;

            var encryptor = aes.CreateEncryptor();
            var plainBytes = Encoding.UTF8.GetBytes(plainText);
            var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // Combina IV + EncryptedData → ambos em base64
            var result = new byte[iv.Length + encryptedBytes.Length];
            Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
            Buffer.BlockCopy(encryptedBytes, 0, result, iv.Length, encryptedBytes.Length);

            return Convert.ToBase64String(result);
        }

        public static string Decrypt(string encryptedBase64)
        {
            if (string.IsNullOrWhiteSpace(encryptedBase64)) return null;

            // Remove aspas literais se vierem por erro de serialização
            encryptedBase64 = encryptedBase64.Trim('"');

            var fullCipher = Convert.FromBase64String(encryptedBase64);

            using var aes = Aes.Create();
            aes.Key = Key;

            // Extrai IV (primeiros 16 bytes)
            var iv = new byte[16];
            var cipher = new byte[fullCipher.Length - iv.Length];
            Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
            Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

            aes.IV = iv;
            var decryptor = aes.CreateDecryptor();
            var decryptedBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

            var result = Encoding.UTF8.GetString(decryptedBytes);

            // 🔑 Tenta desserializar (remove aspas extras automaticamente se for string serializada)
            try
            {
                return JsonConvert.DeserializeObject<string>(result);
            }
            catch
            {
                // Se não for JSON válido, retorna o resultado cru
                return result;
            }
        }
    }
}
