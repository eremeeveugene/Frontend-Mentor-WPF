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

/// <summary>
///     Calculates ages.
/// </summary>
internal interface IAgesService
{
    /// <summary>
    ///     Gets the age of a person born on a date, as of today.
    /// </summary>
    /// <param name="birthDate">The date of birth, today or earlier.</param>
    /// <param name="cancellationToken">The token that cancels the request.</param>
    /// <returns>A task that completes with the age.</returns>
    /// <remarks>
    ///     The method is asynchronous to simulate retrieving the age from a backend service.
    ///     The age is calculated locally, so the task completes immediately.
    /// </remarks>
    Task<AgeModel> GetAgeAsync(DateOnly birthDate, CancellationToken cancellationToken = default);
}