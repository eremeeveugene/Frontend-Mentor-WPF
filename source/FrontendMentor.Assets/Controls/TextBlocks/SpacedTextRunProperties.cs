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

using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     The font of one run of a <see cref="SpacedTextBlock" />, as the text formatter reads it.
/// </summary>
internal sealed class SpacedTextRunProperties : TextRunProperties
{
    public SpacedTextRunProperties(Typeface typeface, double fontSize, Brush foreground, CultureInfo culture, double pixelsPerDip)
    {
        Typeface = typeface;
        FontRenderingEmSize = fontSize;
        ForegroundBrush = foreground;
        CultureInfo = culture;
        PixelsPerDip = pixelsPerDip;
    }

    /// <inheritdoc />
    public override Typeface Typeface { get; }

    /// <inheritdoc />
    public override double FontRenderingEmSize { get; }

    /// <inheritdoc />
    public override double FontHintingEmSize => FontRenderingEmSize;

    /// <inheritdoc />
    public override TextDecorationCollection? TextDecorations => null;

    /// <inheritdoc />
    public override Brush ForegroundBrush { get; }

    /// <inheritdoc />
    public override Brush? BackgroundBrush => null;

    /// <inheritdoc />
    public override CultureInfo CultureInfo { get; }

    /// <inheritdoc />
    public override TextEffectCollection? TextEffects => null;

    /// <summary>
    ///     Creates the properties of a run from the font properties of the element that holds its text.
    /// </summary>
    /// <param name="element">The <see cref="SpacedTextBlock" /> or one of its inlines.</param>
    /// <param name="culture">The culture of the text.</param>
    /// <param name="pixelsPerDip">The pixels per device-independent pixel of the display.</param>
    /// <returns>The properties of the run.</returns>
    public static SpacedTextRunProperties From(DependencyObject element, CultureInfo culture, double pixelsPerDip)
    {
        var typeface = new Typeface(
            (FontFamily)element.GetValue(TextElement.FontFamilyProperty),
            (FontStyle)element.GetValue(TextElement.FontStyleProperty),
            (FontWeight)element.GetValue(TextElement.FontWeightProperty),
            (FontStretch)element.GetValue(TextElement.FontStretchProperty));

        return new SpacedTextRunProperties(
            typeface,
            (double)element.GetValue(TextElement.FontSizeProperty),
            (Brush)element.GetValue(TextElement.ForegroundProperty),
            culture,
            pixelsPerDip);
    }
}