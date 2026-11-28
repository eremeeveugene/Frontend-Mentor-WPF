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

using FrontendMentor.Core.BindableModels;

namespace FrontendMentor.AgeCalculatorApp.BindableModels.Age;

/// <summary>
///     The presentation model of an age.
/// </summary>
internal interface IAgeBindableModel : IBindableModel
{
    /// <summary>
    ///     Gets the number of whole years.
    /// </summary>
    int Years { get; }

    /// <summary>
    ///     Gets the unit of the years: singular for one year, plural otherwise.
    /// </summary>
    string YearsUnit { get; }

    /// <summary>
    ///     Gets the number of whole months after the years.
    /// </summary>
    int Months { get; }

    /// <summary>
    ///     Gets the unit of the months: singular for one month, plural otherwise.
    /// </summary>
    string MonthsUnit { get; }

    /// <summary>
    ///     Gets the number of days after the months.
    /// </summary>
    int Days { get; }

    /// <summary>
    ///     Gets the unit of the days: singular for one day, plural otherwise.
    /// </summary>
    string DaysUnit { get; }
}