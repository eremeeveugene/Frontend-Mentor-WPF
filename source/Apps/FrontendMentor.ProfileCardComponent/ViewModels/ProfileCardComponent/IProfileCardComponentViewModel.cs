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

using FrontendMentor.Core.ViewModels;
using FrontendMentor.ProfileCardComponent.BindableModels.Profile;

namespace FrontendMentor.ProfileCardComponent.ViewModels.ProfileCardComponent;

/// <summary>
///     The view model of the profile card component.
/// </summary>
internal interface IProfileCardComponentViewModel : ILoadableViewModel
{
    /// <summary>
    ///     Gets the profile that the card shows, or <c>null</c> until it is loaded.
    /// </summary>
    IProfileBindableModel? Profile { get; }
}