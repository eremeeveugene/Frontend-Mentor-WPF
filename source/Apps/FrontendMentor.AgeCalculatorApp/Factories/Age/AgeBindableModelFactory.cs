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

/// <inheritdoc />
internal sealed class AgeBindableModelFactory : IAgeBindableModelFactory
{
    /// <inheritdoc />
    public IAgeBindableModel Create(AgeModel age)
    {
        return new AgeBindableModel(age);
    }
}