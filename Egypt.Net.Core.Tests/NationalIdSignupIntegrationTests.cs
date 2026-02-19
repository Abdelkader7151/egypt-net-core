using System;

namespace Egypt.Net.Core.Tests;

public class NationalIdSignupIntegrationTests
{
    [Fact]
    public void MatchSignupForm_AllFieldsMatch_ReturnsAllTrue()
    {
        // 3 02 12 02 22 0123 4
        // century=3 (2000s), year=02, month=12, day=02, governorate=22 (BeniSuef), serial=0123
        var id = new EgyptianNationalId("30212022201234");

        var result = id.MatchSignupForm(
            birthDate: new DateOnly(2002, 12, 2),
            governorateCode: "22",
            gender: Gender.Male);

        Assert.True(result.BirthDateMatches);
        Assert.True(result.GovernorateMatches);
        Assert.True(result.GenderMatches);
    }

    [Fact]
    public void MatchSignupForm_WrongBirthDate_ReturnsFalseForBirthDateOnly()
    {
        var id = new EgyptianNationalId("30212022201234");

        var result = id.MatchSignupForm(
            birthDate: new DateOnly(2001, 12, 2),
            governorateCode: "22",
            gender: Gender.Male);

        Assert.False(result.BirthDateMatches);
        Assert.True(result.GovernorateMatches);
        Assert.True(result.GenderMatches);
    }

    [Fact]
    public void MatchSignupForm_WrongGovernorate_ReturnsFalseForGovernorateOnly()
    {
        var id = new EgyptianNationalId("30212022201234");

        var result = id.MatchSignupForm(
            birthDate: new DateOnly(2002, 12, 2),
            governorateCode: "21",
            gender: Gender.Male);

        Assert.True(result.BirthDateMatches);
        Assert.False(result.GovernorateMatches);
        Assert.True(result.GenderMatches);
    }

    [Fact]
    public void MatchSignupForm_WrongGender_ReturnsFalseForGenderOnly()
    {
        var id = new EgyptianNationalId("30212022201234");

        var result = id.MatchSignupForm(
            birthDate: new DateOnly(2002, 12, 2),
            governorateCode: "22",
            gender: Gender.Female);

        Assert.True(result.BirthDateMatches);
        Assert.True(result.GovernorateMatches);
        Assert.False(result.GenderMatches);
    }
}

