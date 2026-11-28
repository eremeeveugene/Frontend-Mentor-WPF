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

using FrontendMentor.AgeCalculatorApp.Models.Ages;

namespace FrontendMentor.AgeCalculatorApp.Services.Ages;

/// <inheritdoc />
internal sealed class AgesService : IAgesService
{
    private const int MonthsPerYear = 12;

    private readonly TimeProvider _timeProvider;

    public AgesService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public Task<AgeModel> GetAgeAsync(DateOnly birthDate, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        var months = (today.Year - birthDate.Year) * MonthsPerYear + today.Month - birthDate.Month;

        // A month after the 31st ends on the last day of a shorter month, which AddMonths takes care of.
        if (birthDate.AddMonths(months) > today)
        {
            months--;
        }

        var days = today.DayNumber - birthDate.AddMonths(months).DayNumber;
        var age = new AgeModel { Years = months / MonthsPerYear, Months = months % MonthsPerYear, Days = days };

        return Task.FromResult(age);
    }
}