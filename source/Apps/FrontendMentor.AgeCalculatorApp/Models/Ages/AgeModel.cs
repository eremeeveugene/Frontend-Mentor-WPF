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

namespace FrontendMentor.AgeCalculatorApp.Models.Ages;

/// <summary>
///     An age as whole years, the months after them and the days after those.
/// </summary>
internal sealed class AgeModel
{
    /// <summary>
    ///     Gets or initializes the number of whole years.
    /// </summary>
    public required int Years { get; init; }

    /// <summary>
    ///     Gets or initializes the number of whole months after the years.
    /// </summary>
    public required int Months { get; init; }

    /// <summary>
    ///     Gets or initializes the number of days after the months.
    /// </summary>
    public required int Days { get; init; }
}