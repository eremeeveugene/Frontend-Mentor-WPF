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

using FrontendMentor.Assets.MarkupExtensions;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FrontendMentor.Assets.Converters;

/// <summary>
///     Converts a number to <see cref="Visibility.Visible" /> when it is less than the converter parameter, and to
///     <see cref="Visibility.Collapsed" /> otherwise. Bound to a width, it shows a layout below a breakpoint.
/// </summary>
[ValueConversion(typeof(double), typeof(Visibility))]
public sealed class LessThanParameterToVisibilityConverter : ConverterMarkupExtension<LessThanParameterToVisibilityConverter>
{
    /// <inheritdoc />
    public override object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is double number && number < System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    /// <inheritdoc />
    public override object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}