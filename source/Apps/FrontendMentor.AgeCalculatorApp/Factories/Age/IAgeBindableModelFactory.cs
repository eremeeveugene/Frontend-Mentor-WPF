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
using FrontendMentor.AgeCalculatorApp.Models.Ages;

namespace FrontendMentor.AgeCalculatorApp.Factories.Age;

/// <summary>
///     Creates the presentation models of ages.
/// </summary>
internal interface IAgeBindableModelFactory
{
    /// <summary>
    ///     Creates the presentation model of an age.
    /// </summary>
    /// <param name="age">The age.</param>
    /// <returns>The presentation model.</returns>
    IAgeBindableModel Create(AgeModel age);
}