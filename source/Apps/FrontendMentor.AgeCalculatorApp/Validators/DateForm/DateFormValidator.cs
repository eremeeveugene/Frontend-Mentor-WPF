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
using FrontendMentor.AgeCalculatorApp.Properties;
using System.Globalization;

namespace FrontendMentor.AgeCalculatorApp.Validators.DateForm;

/// <inheritdoc />
/// <remarks>
///     Every field is checked on its own first: it is required, the day runs from 1 to 31, the month from 1 to 12 and
///     the year cannot be in the future. Only when all three are valid is the date as a whole checked: it has to exist,
///     so 31 April fails, and it cannot be in the future. Such an error is shown under the day field and marks the other
///     fields as invalid too.
/// </remarks>
internal sealed class DateFormValidator : IDateFormValidator
{
    private const int MaxDay = 31;
    private const int MaxMonth = 12;

    private readonly TimeProvider _timeProvider;

    public DateFormValidator(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public DateFormValidationModel Validate(DateFormModel dateForm)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        var errors = new Dictionary<string, string>(StringComparer.Ordinal);

        var day = ReadNumber(errors, nameof(DateFormModel.Day), dateForm.Day, MaxDay,
            Resources.Validation_InvalidDay_Error, Resources.Validation_InvalidDay_Error);
        var month = ReadNumber(errors, nameof(DateFormModel.Month), dateForm.Month, MaxMonth,
            Resources.Validation_InvalidMonth_Error, Resources.Validation_InvalidMonth_Error);
        var year = ReadNumber(errors, nameof(DateFormModel.Year), dateForm.Year, today.Year,
            Resources.Validation_InvalidDate_Error, Resources.Validation_FutureYear_Error);

        DateOnly? birthDate = null;

        if (errors.Count == 0)
        {
            if (day > DateTime.DaysInMonth(year, month))
            {
                SetFormError(errors, Resources.Validation_InvalidDate_Error);
            }
            else if (new DateOnly(year, month, day) > today)
            {
                SetFormError(errors, Resources.Validation_FutureDate_Error);
            }
            else
            {
                birthDate = new DateOnly(year, month, day);
            }
        }

        var dateFormValidation = new DateFormValidationModel { Errors = errors, BirthDate = birthDate };

        return dateFormValidation;
    }

    private static int ReadNumber(Dictionary<string, string> errors, string fieldKey, string text, int max, string invalidError,
        string tooLargeError)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            errors[fieldKey] = Resources.Validation_RequiredField_Error;

            return 0;
        }

        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value < 1)
        {
            errors[fieldKey] = invalidError;

            return 0;
        }

        if (value > max)
        {
            errors[fieldKey] = tooLargeError;

            return 0;
        }

        return value;
    }

    private static void SetFormError(Dictionary<string, string> errors, string error)
    {
        errors[nameof(DateFormModel.Day)] = error;
        errors[nameof(DateFormModel.Month)] = string.Empty;
        errors[nameof(DateFormModel.Year)] = string.Empty;
    }
}