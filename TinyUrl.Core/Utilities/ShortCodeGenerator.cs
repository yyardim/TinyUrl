using System.Security.Cryptography;

namespace TinyUrl.Core.Utilities;

public static class ShortCodeGenerator
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    public  const int    DefaultCodeLength = 8;

    public static string Generate(int length)
    {
        char[] chars = new char[length];
        for (int i = 0; i < length; i++)
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        
        return new string(chars);
    }

    public static bool IsValidCode(string code) =>
        !string.IsNullOrEmpty(code) &&
        code.Length is >= 1 and <= 15 &&
        code.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_');
}
