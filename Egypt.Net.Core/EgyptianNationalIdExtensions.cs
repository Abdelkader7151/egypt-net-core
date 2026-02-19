using System;

namespace Egypt.Net.Core;

/// <summary>
/// Helper types and extensions for integrating <see cref="EgyptianNationalId"/> with signup flows.
/// </summary>
public sealed record NationalIdMatchResult(
    bool BirthDateMatches,
    bool GovernorateMatches,
    bool GenderMatches);

/// <summary>
/// Extension methods for comparing signup data with an <see cref="EgyptianNationalId"/>.
/// </summary>
public static class EgyptianNationalIdExtensions
{
    /// <summary>
    /// Compares common signup fields with the data encoded in the national ID.
    /// </summary>
    /// <param name="id">The parsed Egyptian national ID.</param>
    /// <param name="birthDate">Birth date from the signup form.</param>
    /// <param name="governorateCode">Governorate code from the signup form (two digits as string).</param>
    /// <param name="gender">Gender from the signup form.</param>
    /// <returns>
    /// A <see cref="NationalIdMatchResult"/> indicating whether each field matches.
    /// </returns>
    public static NationalIdMatchResult MatchSignupForm(
        this EgyptianNationalId id,
        DateOnly? birthDate,
        string? governorateCode,
        Gender? gender)
    {
        var birthDateMatches =
            birthDate.HasValue &&
            new DateOnly(id.BirthDate.Year, id.BirthDate.Month, id.BirthDate.Day) == birthDate.Value;

        var governorateMatches =
            !string.IsNullOrWhiteSpace(governorateCode) &&
            int.TryParse(governorateCode, out var parsedCode) &&
            parsedCode == id.GovernorateCode;

        var genderMatches =
            gender.HasValue &&
            gender.Value == id.Gender;

        return new NationalIdMatchResult(
            BirthDateMatches: birthDateMatches,
            GovernorateMatches: governorateMatches,
            GenderMatches: genderMatches);
    }
}
