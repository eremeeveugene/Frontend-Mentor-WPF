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

using FrontendMentor.AgeCalculatorApp.BindableModels.Age;
using FrontendMentor.Core.ViewModels;
using System.ComponentModel;
using System.Windows.Input;

namespace FrontendMentor.AgeCalculatorApp.ViewModels.AgeCalculatorApp;

/// <summary>
///     The view model of the age calculator: the date of birth, its validation errors and the age.
/// </summary>
internal interface IAgeCalculatorAppViewModel : IViewModel, INotifyDataErrorInfo
{
    /// <summary>
    ///     Gets the command that validates the date of birth and calculates the age.
    /// </summary>
    ICommand CalculateAgeCommand { get; }

    /// <summary>
    ///     Gets or sets the text of the day field.
    /// </summary>
    string Day { get; set; }

    /// <summary>
    ///     Gets or sets the text of the month field.
    /// </summary>
    string Month { get; set; }

    /// <summary>
    ///     Gets or sets the text of the year field.
    /// </summary>
    string Year { get; set; }

    /// <summary>
    ///     Gets the age, or <c>null</c> until a valid date of birth is submitted.
    /// </summary>
    IAgeBindableModel? Age { get; }
}