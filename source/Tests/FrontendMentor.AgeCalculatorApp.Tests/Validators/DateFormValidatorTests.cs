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
using FrontendMentor.AgeCalculatorApp.Tests.Fakes;
using FrontendMentor.AgeCalculatorApp.Validators.DateForm;

namespace FrontendMentor.AgeCalculatorApp.Tests.Validators;

[TestClass]
public sealed class DateFormValidatorTests
{
    private readonly DateFormValidator _validator = new(new FixedTimeProvider(new DateOnly(2023, 1, 19)));

    [TestMethod]
    public void Validate_ValidForm_ReadsTheBirthDate()
    {
        var result = _validator.Validate(CreateForm("24", "09", "1984"));

        Assert.IsEmpty(result.Errors);
        Assert.AreEqual(new DateOnly(1984, 9, 24), result.BirthDate);
    }

    [TestMethod]
    public void Validate_EmptyForm_RequiresEveryField()
    {
        var result = _validator.Validate(CreateForm(string.Empty, " ", string.Empty));

        Assert.IsNull(result.BirthDate);
        Assert.AreEqual("This field is required", result.Errors[nameof(DateFormModel.Day)]);
        Assert.AreEqual("This field is required", result.Errors[nameof(DateFormModel.Month)]);
        Assert.AreEqual("This field is required", result.Errors[nameof(DateFormModel.Year)]);
    }

    [TestMethod]
    public void Validate_OutOfRangeFields_ReportsEachFieldOnItsOwn()
    {
        var result = _validator.Validate(CreateForm("98", "14", "2177"));

        Assert.IsNull(result.BirthDate);
        Assert.AreEqual("Must be a valid day", result.Errors[nameof(DateFormModel.Day)]);
        Assert.AreEqual("Must be a valid month", result.Errors[nameof(DateFormModel.Month)]);
        Assert.AreEqual("Must be in the past", result.Errors[nameof(DateFormModel.Year)]);
    }

    [TestMethod]
    [DataRow("0", "Must be a valid day", DisplayName = "Zero")]
    [DataRow("32", "Must be a valid day", DisplayName = "Past the longest month")]
    [DataRow("1.5", "Must be a valid day", DisplayName = "Not a whole number")]
    public void Validate_InvalidDay_ReportsTheDay(string day, string error)
    {
        var result = _validator.Validate(CreateForm(day, "09", "1984"));

        Assert.AreEqual(error, result.Errors[nameof(DateFormModel.Day)]);
        Assert.HasCount(1, result.Errors);
    }

    [TestMethod]
    public void Validate_YearZero_IsNotAValidDate()
    {
        var result = _validator.Validate(CreateForm("24", "09", "0000"));

        Assert.AreEqual("Must be a valid date", result.Errors[nameof(DateFormModel.Year)]);
    }

    [TestMethod]
    public void Validate_DayThatTheMonthDoesNotHave_MarksTheWholeFormWithTheMessageUnderTheDay()
    {
        var result = _validator.Validate(CreateForm("31", "04", "1991"));

        Assert.IsNull(result.BirthDate);
        Assert.AreEqual("Must be a valid date", result.Errors[nameof(DateFormModel.Day)]);
        Assert.AreEqual(string.Empty, result.Errors[nameof(DateFormModel.Month)]);
        Assert.AreEqual(string.Empty, result.Errors[nameof(DateFormModel.Year)]);
    }

    [TestMethod]
    public void Validate_LeapDayInALeapYear_IsValid()
    {
        var result = _validator.Validate(CreateForm("29", "02", "2000"));

        Assert.AreEqual(new DateOnly(2000, 2, 29), result.BirthDate);
    }

    [TestMethod]
    public void Validate_LaterThisYear_MarksTheWholeFormAsInTheFuture()
    {
        var result = _validator.Validate(CreateForm("20", "01", "2023"));

        Assert.IsNull(result.BirthDate);
        Assert.AreEqual("Must be in the past", result.Errors[nameof(DateFormModel.Day)]);
        Assert.AreEqual(string.Empty, result.Errors[nameof(DateFormModel.Month)]);
        Assert.AreEqual(string.Empty, result.Errors[nameof(DateFormModel.Year)]);
    }

    [TestMethod]
    public void Validate_Today_IsValid()
    {
        var result = _validator.Validate(CreateForm("19", "01", "2023"));

        Assert.AreEqual(new DateOnly(2023, 1, 19), result.BirthDate);
    }

    private static DateFormModel CreateForm(string day, string month, string year)
    {
        return new DateFormModel { Day = day, Month = month, Year = year };
    }
}