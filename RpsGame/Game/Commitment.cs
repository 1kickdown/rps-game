using System.Security.Cryptography;
using System.Text;

namespace RpsGame.Game;

public static class Commitment
{
    public const int KeyBytes = 32;

    public static string NewKey() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(KeyBytes));

    public static string Sign(string keyHex, string move)
    {
        byte[] key = Convert.FromHexString(keyHex);
        byte[] hash = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(move));
        return Convert.ToHexStringLower(hash);
    }
}