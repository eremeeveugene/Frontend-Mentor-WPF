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
using System.Windows.Media;

namespace FrontendMentor.Assets.Controls.Drawings;

/// <summary>
///     Draws a vector drawing in its own coordinates, without scaling it.
/// </summary>
/// <remarks>
///     Unlike an <see cref="System.Windows.Controls.Image" /> of a <see cref="DrawingImage" />, the drawing is not
///     snapped to whole pixels, so it lands at fractional positions the way design tools draw it. Parts of the
///     drawing outside the element, such as shadows, are drawn too: the element is not clipped to its layout slot
///     unless <see cref="UIElement.ClipToBounds" /> is set.
/// </remarks>
public sealed class DrawingPresenter : FrameworkElement
{
    /// <summary>
    ///     Identifies the <see cref="Drawing" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty DrawingProperty = DependencyProperty.Register(
        nameof(Drawing), typeof(Drawing), typeof(DrawingPresenter),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>
    ///     Gets or sets the drawing.
    /// </summary>
    public Drawing? Drawing
    {
        get => (Drawing?)GetValue(DrawingProperty);
        set => SetValue(DrawingProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Drawing is not { } drawing || drawing.Bounds.IsEmpty)
        {
            return default;
        }

        var bounds = drawing.Bounds;

        return new Size(Math.Max(bounds.Right, 0), Math.Max(bounds.Bottom, 0));
    }

    /// <inheritdoc />
    protected override Geometry? GetLayoutClip(Size layoutSlotSize)
    {
        return ClipToBounds ? base.GetLayoutClip(layoutSlotSize) : null;
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        if (Drawing is { } drawing)
        {
            drawingContext.DrawDrawing(drawing);
        }
    }
}