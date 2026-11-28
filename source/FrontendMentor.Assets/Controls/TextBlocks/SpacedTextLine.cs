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

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     A formatted line of a <see cref="SpacedTextBlock" />, with the letter spacing applied to its glyphs.
/// </summary>
/// <param name="Start">The index of the first character of the line.</param>
/// <param name="Length">The number of characters of the line, its trailing spaces and line break included.</param>
/// <param name="Width">
///     The width of the line without its trailing spaces, with the letter spacing between its glyphs included.
/// </param>
/// <param name="Height">The height of the line box.</param>
/// <param name="Baseline">The distance from the top of the line box to the baseline.</param>
/// <param name="GlyphRuns">The glyphs of the line, positioned from its start on the baseline.</param>
internal sealed record SpacedTextLine(int Start, int Length, double Width, double Height, double Baseline,
    IReadOnlyList<SpacedTextLine.SpacedGlyphRun> GlyphRuns)
{
    /// <summary>
    ///     Glyphs of one run of a line, with the element whose foreground they are drawn with.
    /// </summary>
    /// <param name="GlyphRun">The glyphs.</param>
    /// <param name="Element">The run, or the text block itself, whose foreground the glyphs have.</param>
    internal sealed record SpacedGlyphRun(GlyphRun GlyphRun, DependencyObject Element);
}