using System;
using System.Security.Cryptography;
using System.Text;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        if (password == null) throw new ArgumentNullException("password");
        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] salt = new byte[16];
            rng.GetBytes(salt);

            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000);
            byte[] hash = pbkdf2.GetBytes(20);

            byte[] result = new byte[36];
            Buffer.BlockCopy(salt, 0, result, 0, 16);
            Buffer.BlockCopy(hash, 0, result, 16, 20);
            return Convert.ToBase64String(result);
        }
    }

    public static bool Verify(string password, string stored)
    {
        if (password == null || stored == null) return false;
        byte[] bytes;
        try { bytes = Convert.FromBase64String(stored); }
        catch { return false; }
        byte[] salt = new byte[16];
        Buffer.BlockCopy(bytes, 0, salt, 0, 16);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000);
        byte[] hash = pbkdf2.GetBytes(20);
        for (int i = 0; i < 20; i++)
            if (bytes[16 + i] != hash[i]) return false;
        return true;
    }
}
