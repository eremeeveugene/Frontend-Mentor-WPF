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
using FrontendMentor.AgeCalculatorApp.Factories.Age;
using FrontendMentor.AgeCalculatorApp.Models.DateForms;
using FrontendMentor.AgeCalculatorApp.Services.Ages;
using FrontendMentor.AgeCalculatorApp.Validators.DateForm;
using FrontendMentor.Core.Bindables;
using FrontendMentor.Core.Commands;
using FrontendMentor.Core.DataErrors;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace FrontendMentor.AgeCalculatorApp.ViewModels.AgeCalculatorApp;

/// <inheritdoc cref="IAgeCalculatorAppViewModel" />
internal sealed class AgeCalculatorAppViewModel : BindableBase, IAgeCalculatorAppViewModel
{
    private static readonly string[] FieldNames = [nameof(DateFormModel.Day), nameof(DateFormModel.Month), nameof(DateFormModel.Year)];

    private readonly IAgeBindableModelFactory _ageFactory;
    private readonly IAgesService _agesService;
    private readonly IDateFormValidator _dateFormValidator;
    private readonly DataErrorsContainer _errors;

    public AgeCalculatorAppViewModel(IAgeBindableModelFactory ageFactory, IAgesService agesService, IDateFormValidator dateFormValidator)
    {
        _ageFactory = ageFactory;
        _agesService = agesService;
        _dateFormValidator = dateFormValidator;
        _errors = new DataErrorsContainer(this);
    }

    /// <inheritdoc />
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged
    {
        add => _errors.ErrorsChanged += value;
        remove => _errors.ErrorsChanged -= value;
    }

    /// <inheritdoc />
    public bool HasErrors => _errors.HasErrors;

    /// <inheritdoc />
    public ICommand CalculateAgeCommand => field ??= new AsyncDelegateCommand(CalculateAgeAsync);

    /// <inheritdoc />
    public string Day
    {
        get;
        set => SetField(ref field, value);
    } = string.Empty;

    /// <inheritdoc />
    public string Month
    {
        get;
        set => SetField(ref field, value);
    } = string.Empty;

    /// <inheritdoc />
    public string Year
    {
        get;
        set => SetField(ref field, value);
    } = string.Empty;

    /// <inheritdoc />
    public IAgeBindableModel? Age
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <inheritdoc />
    public IEnumerable GetErrors(string? propertyName)
    {
        return _errors.GetErrors(propertyName);
    }

    private void SetField(ref string field, string value, [CallerMemberName] string propertyName = "")
    {
        if (!SetProperty(ref field, value, propertyName))
        {
            return;
        }

        // An error of the date as a whole belongs to all three fields, so editing any of them clears it from all.
        var isDateError = IsDateError();

        foreach (var fieldName in FieldNames)
        {
            if (isDateError || fieldName == propertyName)
            {
                _errors.ClearError(fieldName);
            }
        }
    }

    private bool IsDateError()
    {
        foreach (var error in _errors.GetErrors(nameof(Month)))
        {
            return (string)error == string.Empty;
        }

        return false;
    }

    private async Task CalculateAgeAsync()
    {
        var dateForm = new DateFormModel { Day = Day, Month = Month, Year = Year };
        var dateFormValidation = _dateFormValidator.Validate(dateForm);

        foreach (var fieldName in FieldNames)
        {
            _errors.SetError(fieldName, dateFormValidation.Errors.GetValueOrDefault(fieldName));
        }

        if (dateFormValidation.BirthDate is not { } birthDate)
        {
            Age = null;

            return;
        }

        var age = await _agesService.GetAgeAsync(birthDate);

        Age = _ageFactory.Create(age);
    }
}