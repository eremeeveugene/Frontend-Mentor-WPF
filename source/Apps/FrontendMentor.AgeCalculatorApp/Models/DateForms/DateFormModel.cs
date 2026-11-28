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

namespace FrontendMentor.AgeCalculatorApp.Models.DateForms;

/// <summary>
///     The date of birth as the user typed it into the form.
/// </summary>
internal sealed class DateFormModel
{
    /// <summary>
    ///     Gets or initializes the text of the day field.
    /// </summary>
    public required string Day { get; init; }

    /// <summary>
    ///     Gets or initializes the text of the month field.
    /// </summary>
    public required string Month { get; init; }

    /// <summary>
    ///     Gets or initializes the text of the year field.
    /// </summary>
    public required string Year { get; init; }
}