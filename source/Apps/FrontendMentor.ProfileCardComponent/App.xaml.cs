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

using FrontendMentor.Core.Windows;
using FrontendMentor.ProfileCardComponent.Controls.Windows;
using FrontendMentor.ProfileCardComponent.Factories.Profile;
using FrontendMentor.ProfileCardComponent.Services.Profiles;
using FrontendMentor.ProfileCardComponent.ViewModels.ProfileCardComponent;
using FrontendMentor.ProfileCardComponent.Views.ProfileCardComponent;
using Microsoft.Extensions.DependencyInjection;

namespace FrontendMentor.ProfileCardComponent;

/// <summary>
///     The application entry point.
/// </summary>
internal sealed partial class App
{
    /// <inheritdoc />
    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);

        services.AddTransient<IProfileCardComponentWindow, ProfileCardComponentWindow>()
            .AddTransient<IProfileCardComponentView, ProfileCardComponentView>()
            .AddTransient<IProfileCardComponentViewModel, ProfileCardComponentViewModel>()
            .AddSingleton<IProfilesService, ProfilesService>()
            .AddSingleton<IProfileBindableModelFactory, ProfileBindableModelFactory>();
    }

    /// <inheritdoc />
    protected override IWindow CreateMainWindow(IServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<IProfileCardComponentWindow>();
    }
}