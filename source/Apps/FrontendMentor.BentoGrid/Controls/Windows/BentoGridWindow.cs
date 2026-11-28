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

using FrontendMentor.Assets.Controls.Windows;
using FrontendMentor.Assets.Services.Themes;
using FrontendMentor.BentoGrid.Views.BentoGrid;
using System.Windows;

namespace FrontendMentor.BentoGrid.Controls.Windows;

/// <inheritdoc cref="IBentoGridWindow" />
internal sealed class BentoGridWindow : FrontendMentorWindow, IBentoGridWindow
{
    static BentoGridWindow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BentoGridWindow), new FrameworkPropertyMetadata(typeof(BentoGridWindow)));
    }

    public BentoGridWindow(IBentoGridView view, INativeWindowThemeService nativeWindowThemeService) : base(view, nativeWindowThemeService)
    {
    }
}