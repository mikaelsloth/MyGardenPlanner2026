namespace MyGardenPlanner2026.Core.Contracts.Account;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Engangskode, der sendes i en mail ved import af en backup-fil (R10.9a): 8 tilfældige Base32-tegn (40 bit)
/// i to grupper, fx K7QD-4M2X. Gemmes aldrig i klartekst (se BackupEmailChallenge).
/// </summary>
public static class BackupEmailCode
{
    public const int Length = 8;

    private const int GroupSize = 4;

    public static string Generate() => Base32Code.Generate(Length, GroupSize);

    /// <summary>Ignorerer bindestreger, mellemrum og forskel på store/små bogstaver.</summary>
    public static bool TryNormalize(string? input, [NotNullWhen(true)] out string? normalized) =>
        Base32Code.TryNormalize(input, Length, out normalized);
}