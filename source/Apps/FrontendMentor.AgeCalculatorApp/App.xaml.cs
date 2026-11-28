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

using FrontendMentor.AgeCalculatorApp.Controls.Windows;
using FrontendMentor.AgeCalculatorApp.Factories.Age;
using FrontendMentor.AgeCalculatorApp.Services.Ages;
using FrontendMentor.AgeCalculatorApp.Validators.DateForm;
using FrontendMentor.AgeCalculatorApp.ViewModels.AgeCalculatorApp;
using FrontendMentor.AgeCalculatorApp.Views.AgeCalculatorApp;
using FrontendMentor.Core.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace FrontendMentor.AgeCalculatorApp;

/// <summary>
///     The application entry point.
/// </summary>
internal sealed partial class App
{
    /// <inheritdoc />
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);

        services.AddTransient<IAgeCalculatorAppWindow, AgeCalculatorAppWindow>()
            .AddTransient<IAgeCalculatorAppView, AgeCalculatorAppView>()
            .AddTransient<IAgeCalculatorAppViewModel, AgeCalculatorAppViewModel>()
            .AddSingleton<IAgesService, AgesService>()
            .AddSingleton<IAgeBindableModelFactory, AgeBindableModelFactory>()
            .AddSingleton<IDateFormValidator, DateFormValidator>()
            .AddSingleton(TimeProvider.System);
    }

    /// <inheritdoc />
    protected override IWindow CreateMainWindow(IServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<IAgeCalculatorAppWindow>();
    }
}