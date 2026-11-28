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

using FrontendMentor.Core.BindableModels;

namespace FrontendMentor.ProfileCardComponent.BindableModels.Profile;

/// <summary>
///     The presentation model of a profile card.
/// </summary>
internal interface IProfileBindableModel : IBindableModel
{
    /// <summary>
    ///     Gets the name of the person.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Gets the age of the person.
    /// </summary>
    string Age { get; }

    /// <summary>
    ///     Gets the city where the person lives.
    /// </summary>
    string City { get; }

    /// <summary>
    ///     Gets the number of followers, formatted for display.
    /// </summary>
    string Followers { get; }

    /// <summary>
    ///     Gets the number of likes, formatted for display.
    /// </summary>
    string Likes { get; }

    /// <summary>
    ///     Gets the number of photos, formatted for display.
    /// </summary>
    string Photos { get; }
}