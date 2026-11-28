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
using System.Windows.Media.TextFormatting;

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     The text of a <see cref="SpacedTextBlock" /> as one string split into runs, as the text formatter reads it.
/// </summary>
internal sealed class SpacedTextSource : TextSource
{
    private readonly CultureInfo _culture;
    private readonly List<Segment> _segments = [];
    private string _text = string.Empty;

    private SpacedTextSource(CultureInfo culture)
    {
        _culture = culture;
    }

    /// <summary>
    ///     Gets the number of characters, line breaks included.
    /// </summary>
    public int Length => _text.Length;

    /// <summary>
    ///     Gets the text without its line breaks.
    /// </summary>
    public string PlainText { get; private set; } = string.Empty;

    /// <summary>
    ///     Builds the text source from the inlines of a <see cref="SpacedTextBlock" />, or from its text when it has no
    ///     inlines.
    /// </summary>
    /// <param name="owner">The text block.</param>
    /// <param name="inlines">The inlines of the text block.</param>
    /// <param name="text">The text of the text block.</param>
    /// <param name="culture">The culture of the text.</param>
    /// <param name="pixelsPerDip">The pixels per device-independent pixel of the display.</param>
    /// <returns>The text source.</returns>
    /// <exception cref="NotSupportedException">An inline is neither a run, a span nor a line break.</exception>
    public static SpacedTextSource Create(DependencyObject owner, IList<Inline> inlines, string text, CultureInfo culture,
        double pixelsPerDip)
    {
        var source = new SpacedTextSource(culture);
        var builder = new System.Text.StringBuilder();
        var plainText = new System.Text.StringBuilder();

        if (inlines.Count == 0)
        {
            source.AddText(builder, plainText, owner, text, pixelsPerDip);
        }
        else
        {
            foreach (var inline in inlines)
            {
                source.AddInline(builder, plainText, inline, pixelsPerDip);
            }
        }

        source._text = builder.ToString();
        source.PlainText = plainText.ToString();

        return source;
    }

    /// <summary>
    ///     Gets the element whose properties a character of the text has.
    /// </summary>
    /// <param name="characterIndex">The index of the character.</param>
    /// <returns>The run that holds the character, or the text block itself.</returns>
    public DependencyObject GetElement(int characterIndex)
    {
        return FindSegment(characterIndex).Element;
    }

    /// <summary>
    ///     Gets a value indicating whether a character is blank: a space, a line break or the end of the text.
    /// </summary>
    /// <param name="characterIndex">The index of the character.</param>
    /// <returns><c>true</c> when the character draws nothing.</returns>
    public bool IsBlank(int characterIndex)
    {
        return characterIndex >= _text.Length || char.IsWhiteSpace(_text[characterIndex]);
    }

    /// <inheritdoc />
    public override TextRun GetTextRun(int textSourceCharacterIndex)
    {
        if (textSourceCharacterIndex >= _text.Length)
        {
            return new TextEndOfParagraph(1);
        }

        var segment = FindSegment(textSourceCharacterIndex);

        if (segment.IsLineBreak)
        {
            return new TextEndOfLine(1);
        }

        var offset = textSourceCharacterIndex - segment.Start;

        return new TextCharacters(_text, textSourceCharacterIndex, segment.Length - offset, segment.Properties!);
    }

    /// <inheritdoc />
    public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
    {
        var length = Math.Min(textSourceCharacterIndexLimit, _text.Length);
        var range = new CharacterBufferRange(_text, 0, length);

        return new TextSpan<CultureSpecificCharacterBufferRange>(length, new CultureSpecificCharacterBufferRange(_culture, range));
    }

    /// <inheritdoc />
    public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
    {
        return textSourceCharacterIndex;
    }

    private void AddInline(System.Text.StringBuilder builder, System.Text.StringBuilder plainText, Inline inline,
        double pixelsPerDip)
    {
        switch (inline)
        {
            case Run run:
                AddText(builder, plainText, run, run.Text, pixelsPerDip);

                break;
            case Span span:
                foreach (var child in span.Inlines)
                {
                    AddInline(builder, plainText, child, pixelsPerDip);
                }

                break;
            case LineBreak:
                _segments.Add(new Segment(builder.Length, 1, inline, null));
                builder.Append('\n');
                plainText.Append('\n');

                break;
            default:
                throw new NotSupportedException($"A {nameof(SpacedTextBlock)} supports runs, spans and line breaks only, not {inline.GetType().Name}.");
        }
    }

    private void AddText(System.Text.StringBuilder builder, System.Text.StringBuilder plainText, DependencyObject element,
        string text, double pixelsPerDip)
    {
        if (text.Length == 0)
        {
            return;
        }

        _segments.Add(new Segment(builder.Length, text.Length, element, SpacedTextRunProperties.From(element, _culture, pixelsPerDip)));
        builder.Append(text);
        plainText.Append(text);
    }

    private Segment FindSegment(int characterIndex)
    {
        foreach (var segment in _segments)
        {
            if (characterIndex < segment.Start + segment.Length)
            {
                return segment;
            }
        }

        return _segments[^1];
    }

    /// <summary>
    ///     A part of the text that has one set of font properties, or a line break.
    /// </summary>
    /// <param name="Start">The index of the first character.</param>
    /// <param name="Length">The number of characters.</param>
    /// <param name="Element">The element whose properties the part has.</param>
    /// <param name="Properties">The font of the part, or <c>null</c> for a line break.</param>
    private sealed record Segment(int Start, int Length, DependencyObject Element, SpacedTextRunProperties? Properties)
    {
        public bool IsLineBreak => Properties is null;
    }
}