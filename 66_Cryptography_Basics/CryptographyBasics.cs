using System;
using System.Security.Cryptography;
using System.Text;

class CryptographyBasics
{
    // SHA256 hash
    static string SHA256Hash(string input)
    {
        using SHA256 sha = SHA256.Create();
        byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLower();
    }

    // MD5 hash (not for security, just demo)
    static string MD5Hash(string input)
    {
        using MD5 md5 = MD5.Create();
        byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLower();
    }

    // AES encryption
    static (byte[] encrypted, byte[] key, byte[] iv) AESEncrypt(string plainText)
    {
        using Aes aes = Aes.Create();
        aes.GenerateKey();
        aes.GenerateIV();

        using ICryptoTransform encryptor = aes.CreateEncryptor();
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        return (encrypted, aes.Key, aes.IV);
    }

    static string AESDecrypt(byte[] encrypted, byte[] key, byte[] iv)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;

        using ICryptoTransform decryptor = aes.CreateDecryptor();
        byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
        return Encoding.UTF8.GetString(decrypted);
    }

    // Password hashing with salt
    static (string hash, string salt) HashPassword(string password)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
        string salt = Convert.ToBase64String(saltBytes);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256);
        string hash = Convert.ToBase64String(pbkdf2.GetBytes(32));
        return (hash, salt);
    }

    static bool VerifyPassword(string password, string hash, string salt)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256);
        string computedHash = Convert.ToBase64String(pbkdf2.GetBytes(32));
        return hash == computedHash;
    }

    static void Main()
    {
        // Hashing
        Console.WriteLine("=== Hashing ===");
        string message = "Hello, Cryptography!";
        Console.WriteLine($"Input: {message}");
        Console.WriteLine($"SHA256: {SHA256Hash(message)}");
        Console.WriteLine($"MD5:    {MD5Hash(message)}");

        // Verify hash consistency
        Console.WriteLine($"\nSame input, same hash: {SHA256Hash(message) == SHA256Hash(message)}");
        Console.WriteLine($"Different input, different hash: {SHA256Hash(message) != SHA256Hash("Different")}");

        // AES Encryption
        Console.WriteLine("\n=== AES Encryption ===");
        string plainText = "Secret message: Attack at dawn!";
        var (encrypted, key, iv) = AESEncrypt(plainText);
        Console.WriteLine($"Plain:     {plainText}");
        Console.WriteLine($"Encrypted: {Convert.ToBase64String(encrypted)}");
        string decrypted = AESDecrypt(encrypted, key, iv);
        Console.WriteLine($"Decrypted: {decrypted}");

        // Password hashing
        Console.WriteLine("\n=== Password Hashing (PBKDF2) ===");
        string password = "MySecureP@ssw0rd";
        var (hash, salt) = HashPassword(password);
        Console.WriteLine($"Password: {password}");
        Console.WriteLine($"Hash:     {hash[..20]}...");
        Console.WriteLine($"Salt:     {salt}");
        Console.WriteLine($"Verify correct password: {VerifyPassword(password, hash, salt)}");
        Console.WriteLine($"Verify wrong password:   {VerifyPassword("wrongpassword", hash, salt)}");
    }
}
