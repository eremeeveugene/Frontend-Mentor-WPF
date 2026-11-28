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

namespace FrontendMentor.AgeCalculatorApp.Models.DateFormValidations;

/// <summary>
///     The result of validating the date form.
/// </summary>
internal sealed class DateFormValidationModel
{
    /// <summary>
    ///     Gets or initializes the errors by the name of the field they belong to. An empty error marks a field as
    ///     invalid without a message of its own, when the message is shown under another field.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Errors { get; init; }

    /// <summary>
    ///     Gets or initializes the date of birth, or <c>null</c> when the form has errors.
    /// </summary>
    public required DateOnly? BirthDate { get; init; }
}