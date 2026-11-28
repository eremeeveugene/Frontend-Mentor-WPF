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

using System.Windows;
using System.Windows.Controls;

namespace FrontendMentor.AgeCalculatorApp.Controls.DateFields;

/// <summary>
///     A text box for a part of a date, with a header above it, a placeholder while it is empty and its validation
///     error below it.
/// </summary>
internal sealed class DateField : TextBox
{
    /// <summary>
    ///     Identifies the <see cref="Header" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header), typeof(string), typeof(DateField), new PropertyMetadata(default(string)));

    /// <summary>
    ///     Identifies the <see cref="Placeholder" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(DateField), new PropertyMetadata(default(string)));

    static DateField()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DateField), new FrameworkPropertyMetadata(typeof(DateField)));
    }

    /// <summary>
    ///     Gets or sets the header above the field.
    /// </summary>
    public string? Header
    {
        get => (string?)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    ///     Gets or sets the text shown while the field is empty.
    /// </summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}