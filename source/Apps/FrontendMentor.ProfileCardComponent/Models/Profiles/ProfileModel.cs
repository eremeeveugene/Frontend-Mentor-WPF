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

namespace FrontendMentor.ProfileCardComponent.Models.Profiles;

/// <summary>
///     The data of a profile card.
/// </summary>
internal sealed class ProfileModel
{
    /// <summary>
    ///     Gets or initializes the name of the person.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the age of the person.
    /// </summary>
    public required string Age { get; init; }

    /// <summary>
    ///     Gets or initializes the city where the person lives.
    /// </summary>
    public required string City { get; init; }

    /// <summary>
    ///     Gets or initializes the number of followers, formatted for display.
    /// </summary>
    public required string Followers { get; init; }

    /// <summary>
    ///     Gets or initializes the number of likes, formatted for display.
    /// </summary>
    public required string Likes { get; init; }

    /// <summary>
    ///     Gets or initializes the number of photos, formatted for display.
    /// </summary>
    public required string Photos { get; init; }
}