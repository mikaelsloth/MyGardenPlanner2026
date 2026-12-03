namespace MyGardenPlanner2026.Core.Contracts.Account;

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Fælles generering og normalisering af Base32-koder (A–Z og 2–7) til BackupRecoveryCode (gendannelseskode)
/// og BackupEmailCode (engangskode i mail).
/// </summary>
internal static class Base32Code
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public static string Generate(int length, int groupSize)
    {
        var raw = RandomNumberGenerator.GetString(Alphabet, length);
        return string.Join('-', raw.Chunk(groupSize).Select(group => new string(group)));
    }

    public static bool TryNormalize(string? input, int length, [NotNullWhen(true)] out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var builder = new StringBuilder(length);
        foreach (var c in input)
        {
            if (c == '-' || char.IsWhiteSpace(c))
            {
                continue;
            }

            if (!char.IsAsciiLetterOrDigit(c))
            {
                return false;
            }

            builder.Append(char.ToUpperInvariant(c));
        }

        var candidate = builder.ToString();
        if (candidate.Length != length || candidate.Any(c => !Alphabet.Contains(c)))
        {
            return false;
        }

        normalized = candidate;
        return true;
    }
}