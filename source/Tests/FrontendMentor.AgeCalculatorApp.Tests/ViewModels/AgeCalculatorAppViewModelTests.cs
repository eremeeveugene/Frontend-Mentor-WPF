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

using FrontendMentor.AgeCalculatorApp.Factories.Age;
using FrontendMentor.AgeCalculatorApp.Services.Ages;
using FrontendMentor.AgeCalculatorApp.Tests.Fakes;
using FrontendMentor.AgeCalculatorApp.Validators.DateForm;
using FrontendMentor.AgeCalculatorApp.ViewModels.AgeCalculatorApp;

namespace FrontendMentor.AgeCalculatorApp.Tests.ViewModels;

[TestClass]
public sealed class AgeCalculatorAppViewModelTests
{
    private List<string?> _changedErrors = null!;
    private AgeCalculatorAppViewModel _viewModel = null!;

    [TestInitialize]
    public void Initialize()
    {
        var timeProvider = new FixedTimeProvider(new DateOnly(2023, 1, 19));
        _viewModel = new AgeCalculatorAppViewModel(new AgeBindableModelFactory(), new AgesService(timeProvider),
            new DateFormValidator(timeProvider));
        _changedErrors = [];
        _viewModel.ErrorsChanged += (_, e) => _changedErrors.Add(e.PropertyName);
    }

    [TestMethod]
    public async Task CalculateAgeCommand_ValidForm_ShowsTheAge()
    {
        FillForm("24", "09", "1984");

        await CalculateAsync();

        Assert.IsFalse(_viewModel.HasErrors);
        Assert.IsNotNull(_viewModel.Age);
        Assert.AreEqual(38, _viewModel.Age.Years);
        Assert.AreEqual("years", _viewModel.Age.YearsUnit);
        Assert.AreEqual(3, _viewModel.Age.Months);
        Assert.AreEqual("months", _viewModel.Age.MonthsUnit);
        Assert.AreEqual(26, _viewModel.Age.Days);
        Assert.AreEqual("days", _viewModel.Age.DaysUnit);
    }

    [TestMethod]
    public async Task CalculateAgeCommand_OneOfEach_UsesTheSingularUnits()
    {
        FillForm("18", "12", "2021");

        await CalculateAsync();

        Assert.IsNotNull(_viewModel.Age);
        Assert.AreEqual("year", _viewModel.Age.YearsUnit);
        Assert.AreEqual("month", _viewModel.Age.MonthsUnit);
        Assert.AreEqual("day", _viewModel.Age.DaysUnit);
    }

    [TestMethod]
    public async Task CalculateAgeCommand_EmptyForm_ReportsAnErrorForEveryField()
    {
        await CalculateAsync();

        Assert.IsTrue(_viewModel.HasErrors);
        Assert.AreEqual("This field is required", GetError(nameof(_viewModel.Day)));
        CollectionAssert.AreEquivalent(new[] { nameof(_viewModel.Day), nameof(_viewModel.Month), nameof(_viewModel.Year) }, _changedErrors);
        Assert.IsNull(_viewModel.Age);
    }

    [TestMethod]
    public async Task EditingAField_ClearsOnlyItsError()
    {
        await CalculateAsync();

        _viewModel.Day = "24";

        Assert.IsNull(GetError(nameof(_viewModel.Day)));
        Assert.IsNotNull(GetError(nameof(_viewModel.Month)));
        Assert.IsNotNull(GetError(nameof(_viewModel.Year)));
    }

    [TestMethod]
    public async Task EditingAField_AfterAnErrorOfTheWholeDate_ClearsTheErrorOfEveryField()
    {
        FillForm("31", "04", "1991");
        await CalculateAsync();

        _viewModel.Month = "05";

        Assert.IsFalse(_viewModel.HasErrors);
    }

    [TestMethod]
    public async Task CalculateAgeCommand_InvalidFormAfterAnAge_ClearsTheAge()
    {
        FillForm("24", "09", "1984");
        await CalculateAsync();

        _viewModel.Year = "2177";
        await CalculateAsync();

        Assert.IsNull(_viewModel.Age);
        Assert.AreEqual("Must be in the past", GetError(nameof(_viewModel.Year)));
    }

    private string? GetError(string propertyName)
    {
        foreach (var error in _viewModel.GetErrors(propertyName))
        {
            return (string)error;
        }

        return null;
    }

    private void FillForm(string day, string month, string year)
    {
        _viewModel.Day = day;
        _viewModel.Month = month;
        _viewModel.Year = year;
    }

    private async Task CalculateAsync()
    {
        _viewModel.CalculateAgeCommand.Execute(null);

        for (var i = 0; i < 100 && !_viewModel.CalculateAgeCommand.CanExecute(null); i++)
        {
            await Task.Delay(10);
        }
    }
}