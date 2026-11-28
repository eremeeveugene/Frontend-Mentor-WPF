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
using FrontendMentor.ProfileCardComponent.Models.Profiles;

namespace FrontendMentor.ProfileCardComponent.BindableModels.Profile;

/// <inheritdoc cref="IProfileBindableModel" />
internal sealed class ProfileBindableModel : BindableBase, IProfileBindableModel
{
    public ProfileBindableModel(ProfileModel profile)
    {
        Name = profile.Name;
        Age = profile.Age;
        City = profile.City;
        Followers = profile.Followers;
        Likes = profile.Likes;
        Photos = profile.Photos;
    }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public string Age { get; }

    /// <inheritdoc />
    public string City { get; }

    /// <inheritdoc />
    public string Followers { get; }

    /// <inheritdoc />
    public string Likes { get; }

    /// <inheritdoc />
    public string Photos { get; }
}