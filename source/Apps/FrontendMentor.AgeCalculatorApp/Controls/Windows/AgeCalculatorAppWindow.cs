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

using FrontendMentor.AgeCalculatorApp.Views.AgeCalculatorApp;
using FrontendMentor.Assets.Controls.Windows;
using FrontendMentor.Assets.Services.Themes;
using System.Windows;

namespace FrontendMentor.AgeCalculatorApp.Controls.Windows;

/// <inheritdoc cref="IAgeCalculatorAppWindow" />
internal sealed class AgeCalculatorAppWindow : FrontendMentorWindow, IAgeCalculatorAppWindow
{
    static AgeCalculatorAppWindow()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(AgeCalculatorAppWindow),
            new FrameworkPropertyMetadata(typeof(AgeCalculatorAppWindow)));
    }

    public AgeCalculatorAppWindow(
        IAgeCalculatorAppView view,
        INativeWindowThemeService nativeWindowThemeService)
        : base(view, nativeWindowThemeService)
    {
    }
}