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

using FrontendMentor.Assets.Converters;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace FrontendMentor.Assets.Tests.Converters;

[TestClass]
public sealed class BreakpointVisibilityConverterTests
{
    private readonly GreaterThanOrEqualParameterToVisibilityConverter _greaterThanOrEqual = new();
    private readonly LessThanParameterToVisibilityConverter _lessThan = new();

    [TestMethod]
    [DataRow(1119.0, Visibility.Collapsed, Visibility.Visible)]
    [DataRow(1120.0, Visibility.Visible, Visibility.Collapsed)]
    [DataRow(1440.0, Visibility.Visible, Visibility.Collapsed)]
    public void Convert_WidthAroundTheBreakpoint_ShowsExactlyOneLayout(double width, Visibility atLeast, Visibility below)
    {
        Assert.AreEqual(atLeast, _greaterThanOrEqual.Convert(width, typeof(Visibility), "1120", CultureInfo.InvariantCulture));
        Assert.AreEqual(below, _lessThan.Convert(width, typeof(Visibility), "1120", CultureInfo.InvariantCulture));
    }

    [TestMethod]
    public void Convert_NumericParameter_IsAccepted()
    {
        Assert.AreEqual(Visibility.Visible, _greaterThanOrEqual.Convert(1120.0, typeof(Visibility), 1120.0, CultureInfo.InvariantCulture));
        Assert.AreEqual(Visibility.Visible, _lessThan.Convert(768.0, typeof(Visibility), 1120.0, CultureInfo.InvariantCulture));
    }

    [TestMethod]
    public void Convert_NotANumber_IsCollapsed()
    {
        Assert.AreEqual(Visibility.Collapsed, _greaterThanOrEqual.Convert(null, typeof(Visibility), "1120", CultureInfo.InvariantCulture));
        Assert.AreEqual(Visibility.Collapsed, _lessThan.Convert("wide", typeof(Visibility), "1120", CultureInfo.InvariantCulture));
    }

    [TestMethod]
    public void ConvertBack_AnyValue_DoesNothing()
    {
        Assert.AreSame(Binding.DoNothing, _greaterThanOrEqual.ConvertBack(Visibility.Visible, typeof(double), "1120", CultureInfo.InvariantCulture));
        Assert.AreSame(Binding.DoNothing, _lessThan.ConvertBack(Visibility.Visible, typeof(double), "1120", CultureInfo.InvariantCulture));
    }
}