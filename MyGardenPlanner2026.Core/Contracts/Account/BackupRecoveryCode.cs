namespace MyGardenPlanner2026.Core.Contracts.Account;

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Gendannelseskode til en backup-fil (R10.9, D5-A2): 20 tilfældige Base32-tegn (100 bit) i fem
/// grupper á fire, fx K7QD-4M2X-WH3P-2RTA-5NBE. Koden vises for brugeren ved download og opbevares
/// adskilt fra filen. Filen indeholder kun <see cref="Hash"/> af koden.
/// </summary>
public static class BackupRecoveryCode
{
    public const int Length = 20;

    private const int GroupSize = 4;
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    /// <summary>Genererer en ny kode med bindestreger mellem grupperne.</summary>
    public static string Generate()
    {
        var raw = RandomNumberGenerator.GetString(Alphabet, Length);
        return string.Join('-', raw.Chunk(GroupSize).Select(group => new string(group)));
    }

    /// <summary>
    /// Normaliserer en indtastet kode: ignorerer bindestreger, mellemrum og forskel på store/små
    /// bogstaver. Returnerer false, hvis resultatet ikke er præcis 20 tegn i alfabetet A–Z og 2–7.
    /// </summary>
    public static bool TryNormalize(string? input, [NotNullWhen(true)] out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var builder = new StringBuilder(Length);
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
        if (candidate.Length != Length || candidate.Any(c => !Alphabet.Contains(c)))
        {
            return false;
        }

        normalized = candidate;
        return true;
    }

    /// <summary>SHA-256 (64 lowercase hex-tegn) af den normaliserede kode. Kaster ArgumentException ved ugyldigt format.</summary>
    public static string Hash(string code) => !TryNormalize(code, out var normalized)
            ? throw new ArgumentException("Gendannelseskoden har et ugyldigt format.", nameof(code))
            : Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
}