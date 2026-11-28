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
using System.Windows.Media;

namespace FrontendMentor.BentoGrid.Controls.Cards;

/// <summary>
///     A card of the bento grid. Its content is clipped to the rounded corners, so illustrations that run past the
///     edges are cut off the way the design shows them.
/// </summary>
internal sealed class BentoCard : ContentControl
{
    /// <summary>
    ///     Identifies the <see cref="CornerRadius" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius), typeof(double), typeof(BentoCard),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnCornerRadiusChanged));

    static BentoCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(BentoCard), new FrameworkPropertyMetadata(typeof(BentoCard)));
    }

    /// <summary>
    ///     Gets or sets the radius of the corners.
    /// </summary>
    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        UpdateClip();
    }

    private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((BentoCard)d).UpdateClip();
    }

    private void UpdateClip()
    {
        var clip = new RectangleGeometry(new Rect(RenderSize), CornerRadius, CornerRadius);
        clip.Freeze();

        Clip = clip;
    }
}