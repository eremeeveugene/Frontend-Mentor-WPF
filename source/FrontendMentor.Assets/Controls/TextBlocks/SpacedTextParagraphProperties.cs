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
using System.Windows.Media.TextFormatting;

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     The paragraph settings of a <see cref="SpacedTextBlock" />, as the text formatter reads them.
/// </summary>
/// <remarks>
///     The lines are always formatted left to right and left aligned with the natural line height: the
///     <see cref="SpacedTextBlock" /> applies the letter spacing, the alignment and the line height itself.
/// </remarks>
internal sealed class SpacedTextParagraphProperties : TextParagraphProperties
{
    public SpacedTextParagraphProperties(TextRunProperties defaultTextRunProperties, TextWrapping textWrapping)
    {
        DefaultTextRunProperties = defaultTextRunProperties;
        TextWrapping = textWrapping;
    }

    /// <inheritdoc />
    public override FlowDirection FlowDirection => FlowDirection.LeftToRight;

    /// <inheritdoc />
    public override TextAlignment TextAlignment => TextAlignment.Left;

    /// <inheritdoc />
    public override double LineHeight => 0;

    /// <inheritdoc />
    public override bool FirstLineInParagraph => false;

    /// <inheritdoc />
    public override TextRunProperties DefaultTextRunProperties { get; }

    /// <inheritdoc />
    public override TextWrapping TextWrapping { get; }

    /// <inheritdoc />
    public override TextMarkerProperties? TextMarkerProperties => null;

    /// <inheritdoc />
    public override double Indent => 0;
}