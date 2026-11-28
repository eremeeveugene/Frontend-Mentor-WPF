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

/// <summary>
///     Creates the presentation models of profile cards.
/// </summary>
internal interface IProfileBindableModelFactory
{
    /// <summary>
    ///     Creates the presentation model of a profile card.
    /// </summary>
    /// <param name="profile">The data of a profile card.</param>
    /// <returns>The presentation model.</returns>
    IProfileBindableModel Create(ProfileModel profile);
}