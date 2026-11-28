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

using FrontendMentor.ProfileCardComponent.Models.Profiles;
using FrontendMentor.ProfileCardComponent.Properties;

namespace FrontendMentor.ProfileCardComponent.Services.Profiles;

/// <inheritdoc />
internal sealed class ProfilesService : IProfilesService
{
    /// <inheritdoc />
    public Task<ProfileModel> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var profile = new ProfileModel
        {
            Name = Resources.ProfileCardComponentView_NameTextBlock_Text,
            Age = Resources.ProfileCardComponentView_AgeTextBlock_Text,
            City = Resources.ProfileCardComponentView_CityTextBlock_Text,
            Followers = Resources.ProfileCardComponentView_FollowersTextBlock_Text,
            Likes = Resources.ProfileCardComponentView_LikesTextBlock_Text,
            Photos = Resources.ProfileCardComponentView_PhotosTextBlock_Text
        };

        return Task.FromResult(profile);
    }
}