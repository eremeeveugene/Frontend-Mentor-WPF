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

using FrontendMentor.AgeCalculatorApp.Models.DateForms;
using FrontendMentor.AgeCalculatorApp.Models.DateFormValidations;

namespace FrontendMentor.AgeCalculatorApp.Validators.DateForm;

/// <summary>
///     Validates the date form.
/// </summary>
internal interface IDateFormValidator
{
    /// <summary>
    ///     Validates the fields of the form and, when they are valid, reads the date of birth from them.
    /// </summary>
    /// <param name="dateForm">The form as the user typed it.</param>
    /// <returns>The errors by field and the date of birth when there are none.</returns>
    DateFormValidationModel Validate(DateFormModel dateForm);
}