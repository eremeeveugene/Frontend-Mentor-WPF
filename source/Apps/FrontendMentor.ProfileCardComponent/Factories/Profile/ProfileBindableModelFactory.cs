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

using FrontendMentor.ProfileCardComponent.BindableModels.Profile;
using FrontendMentor.ProfileCardComponent.Models.Profiles;

namespace FrontendMentor.ProfileCardComponent.Factories.Profile;

/// <inheritdoc />
internal sealed class ProfileBindableModelFactory : IProfileBindableModelFactory
{
    /// <inheritdoc />
    public IProfileBindableModel Create(ProfileModel profile)
    {
        return new ProfileBindableModel(profile);
    }
}