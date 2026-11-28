// --------------------------------------------------------------------------------
// Copyright (C) 2026 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

using FrontendMentor.AgeCalculatorApp.Services.Ages;
using FrontendMentor.AgeCalculatorApp.Tests.Fakes;

namespace FrontendMentor.AgeCalculatorApp.Tests.Services;

[TestClass]
public sealed class AgesServiceTests
{
    [TestMethod]
    [DataRow("1984-09-24", "2023-01-19", 38, 3, 26, DisplayName = "The date of the design")]
    [DataRow("2000-05-10", "2000-05-10", 0, 0, 0, DisplayName = "Born today")]
    [DataRow("2000-05-10", "2026-05-10", 26, 0, 0, DisplayName = "Birthday today")]
    [DataRow("2000-05-10", "2026-05-09", 25, 11, 29, DisplayName = "The day before a birthday")]
    [DataRow("2000-01-31", "2000-03-01", 0, 1, 1, DisplayName = "A month after the 31st ends in February")]
    [DataRow("2000-02-29", "2001-02-28", 1, 0, 0, DisplayName = "A leap day birthday in a common year")]
    [DataRow("1999-12-31", "2000-01-01", 0, 0, 1, DisplayName = "Across the new year")]
    public async Task GetAgeAsync_BirthDate_CountsWholeYearsThenMonthsThenDays(string birthDate, string today, int years, int months,
        int days)
    {
        var service = new AgesService(new FixedTimeProvider(DateOnly.Parse(today, System.Globalization.CultureInfo.InvariantCulture)));

        var age = await service.GetAgeAsync(DateOnly.Parse(birthDate, System.Globalization.CultureInfo.InvariantCulture));

        Assert.AreEqual(years, age.Years);
        Assert.AreEqual(months, age.Months);
        Assert.AreEqual(days, age.Days);
    }

    [TestMethod]
    public async Task GetAgeAsync_CanceledToken_Throws()
    {
        var service = new AgesService(new FixedTimeProvider(new DateOnly(2023, 1, 19)));

        await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => service.GetAgeAsync(new DateOnly(1984, 9, 24), new CancellationToken(true)));
    }
}