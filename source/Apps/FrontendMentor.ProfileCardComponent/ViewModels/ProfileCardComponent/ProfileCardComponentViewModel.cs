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

using FrontendMentor.Core.Bindables;
using FrontendMentor.ProfileCardComponent.BindableModels.Profile;
using FrontendMentor.ProfileCardComponent.Factories.Profile;
using FrontendMentor.ProfileCardComponent.Services.Profiles;

namespace FrontendMentor.ProfileCardComponent.ViewModels.ProfileCardComponent;

/// <inheritdoc cref="IProfileCardComponentViewModel" />
internal sealed class ProfileCardComponentViewModel : BindableBase, IProfileCardComponentViewModel
{
    private readonly IProfileBindableModelFactory _profileFactory;
    private readonly IProfilesService _profilesService;

    public ProfileCardComponentViewModel(IProfileBindableModelFactory profileFactory, IProfilesService profilesService)
    {
        _profileFactory = profileFactory;
        _profilesService = profilesService;
    }

    /// <inheritdoc />
    public IProfileBindableModel? Profile
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <inheritdoc />
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var profile = await _profilesService.GetProfileAsync(cancellationToken);

        Profile = _profileFactory.Create(profile);
    }
}