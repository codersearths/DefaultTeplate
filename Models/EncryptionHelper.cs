
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Configuration;

public class EncryptionHelper
{
    private static readonly string key ="";
    private static readonly string IV="";

    static EncryptionHelper()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        key = configuration["EncryptionSettings:Key"]?? throw new InvalidOperationException("Encryption settings missing");
        IV = configuration["EncryptionSettings:IV"]?? throw new InvalidOperationException("Encryption settings missing");
    }
    // Encrypt password
    public static string Encrypt(string password)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
            byte[] fullIV = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(IV));
            byte[] iv16 = new byte[16];
            Array.Copy(fullIV, iv16, 16);
            aesAlg.IV = iv16;
            using (var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
            {
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(password);
                        }
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray()).Replace("+", "-").Replace("/", "_").Replace("=", "");
                }
            }
        }
    }

    // Decrypt password
    public static string Decrypt(string encryptedPassword)
    {
        encryptedPassword = encryptedPassword.Replace("-", "+").Replace("_", "/");
        switch (encryptedPassword.Length % 4)
        {
            case 2: encryptedPassword += "=="; break;
            case 3: encryptedPassword += "="; break;
            case 0: break;
            default: throw new FormatException("Invalid Base64 string");
        }
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
            byte[] fullIV = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(IV));
            byte[] iv16 = new byte[16];
            Array.Copy(fullIV, iv16, 16);
            aesAlg.IV = iv16; 
            using (var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
            {
                using (var msDecrypt = new MemoryStream(Convert.FromBase64String(encryptedPassword)))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }
    }

    // Generate Random password 8 length
    public static string GeneratePassword(int length)
    {
        if (length != 8)
        {
            throw new ArgumentException("Password length must be 8 characters.");
        }
        Random rand = new Random();
        string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string lowerChars = "abcdefghijklmnopqrstuvwxyz";
        string specialChars = "!@#$%^&*?/";
        string digits = "0123456789";
        char[] password = new char[length];
        password[0] = upperChars[rand.Next(upperChars.Length)];
        for (int i = 1; i < 4; i++)
        {
            password[i] = lowerChars[rand.Next(lowerChars.Length)];
        }
        for (int i = 4; i < 6; i++)
        {
            password[i] = specialChars[rand.Next(specialChars.Length)];
        }
        for (int i = 6; i < 8; i++)
        {
            password[i] = digits[rand.Next(digits.Length)];
        }
        password = password.OrderBy(x => rand.Next()).ToArray();

        return new string(password);
    }
    public static string GeneratekeyIv()
    {
        using (Aes aes = Aes.Create())
        {
            aes.KeySize = 256;
            aes.GenerateKey();
            aes.GenerateIV();

            string key = Convert.ToBase64String(aes.Key);
            string iv = Convert.ToBase64String(aes.IV);

            Console.WriteLine($"Key (Base64): {key}");
            Console.WriteLine($"IV  (Base64): {iv}");
            return key + " " + iv;
        }
    }
      
}
