// --------------------------------------------------------------------------------
// Copyright (C) 2025 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

using FrontendMentor.Assets.Controls.Windows;
using FrontendMentor.Assets.Services.Themes;
using FrontendMentor.ProfileCardComponent.Views.ProfileCardComponent;
using System.Windows;

namespace FrontendMentor.ProfileCardComponent.Controls.Windows;

/// <inheritdoc cref="IProfileCardComponentWindow" />
internal sealed class ProfileCardComponentWindow : FrontendMentorWindow, IProfileCardComponentWindow
{
    static ProfileCardComponentWindow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ProfileCardComponentWindow),
            new FrameworkPropertyMetadata(typeof(ProfileCardComponentWindow)));
    }

    public ProfileCardComponentWindow(
        IProfileCardComponentView view,
        INativeWindowThemeService nativeWindowThemeService)
        : base(view, nativeWindowThemeService)
    {
    }
}