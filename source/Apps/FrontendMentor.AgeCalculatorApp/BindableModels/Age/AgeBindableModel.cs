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

using FrontendMentor.AgeCalculatorApp.Models.Ages;
using FrontendMentor.AgeCalculatorApp.Properties;
using FrontendMentor.Core.Bindables;

namespace FrontendMentor.AgeCalculatorApp.BindableModels.Age;

/// <inheritdoc cref="IAgeBindableModel" />
internal sealed class AgeBindableModel : BindableBase, IAgeBindableModel
{
    public AgeBindableModel(AgeModel age)
    {
        Years = age.Years;
        YearsUnit = age.Years == 1 ? Resources.AgeCalculatorAppView_YearUnitTextBlock_Text : Resources.AgeCalculatorAppView_YearsUnitTextBlock_Text;
        Months = age.Months;
        MonthsUnit = age.Months == 1 ? Resources.AgeCalculatorAppView_MonthUnitTextBlock_Text : Resources.AgeCalculatorAppView_MonthsUnitTextBlock_Text;
        Days = age.Days;
        DaysUnit = age.Days == 1 ? Resources.AgeCalculatorAppView_DayUnitTextBlock_Text : Resources.AgeCalculatorAppView_DaysUnitTextBlock_Text;
    }

    /// <inheritdoc />
    public int Years { get; }

    /// <inheritdoc />
    public string YearsUnit { get; }

    /// <inheritdoc />
    public int Months { get; }

    /// <inheritdoc />
    public string MonthsUnit { get; }

    /// <inheritdoc />
    public int Days { get; }

    /// <inheritdoc />
    public string DaysUnit { get; }
}