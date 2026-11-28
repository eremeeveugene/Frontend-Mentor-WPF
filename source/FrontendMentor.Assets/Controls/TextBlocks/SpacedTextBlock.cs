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

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace FrontendMentor.Assets.Controls.TextBlocks;

/// <summary>
///     A text block that supports letter spacing and places its lines the way design tools do.
/// </summary>
/// <remarks>
///     <para>
///         The text is shaped and broken into lines by the WPF text formatter, so kerning and the Unicode line-breaking
///         rules apply. The <see cref="LetterSpacing" /> is added between the glyphs and counts when the lines are
///         broken: a line holds as many words as fit with the spacing applied. Words are only broken when one does not
///         fit on a line by itself.
///     </para>
///     <para>
///         Every line takes exactly <see cref="LineHeight" />, and the font's ascent and descent are centred in it, as
///         in Figma and CSS. A line height smaller than the font lets the glyphs overflow the line box; they are not
///         clipped. Each baseline is snapped to a whole device pixel, the way Figma draws text.
///     </para>
///     <para>
///         The text comes from <see cref="Inlines" /> (runs, spans and line breaks) or, when there are none, from
///         <see cref="Text" />. Changes made to an inline after it is added are not tracked.
///     </para>
/// </remarks>
[ContentProperty(nameof(Inlines))]
public sealed class SpacedTextBlock : FrameworkElement
{
    /// <summary>
    ///     Identifies the <see cref="Text" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>
    ///     Identifies the <see cref="LetterSpacing" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty LetterSpacingProperty = DependencyProperty.Register(
        nameof(LetterSpacing), typeof(double), typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        IsFinite);

    /// <summary>
    ///     Identifies the <see cref="LineHeight" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty LineHeightProperty = DependencyProperty.Register(
        nameof(LineHeight), typeof(double), typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        IsLineHeight);

    /// <summary>
    ///     Identifies the <see cref="TextWrapping" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextWrappingProperty = DependencyProperty.Register(
        nameof(TextWrapping), typeof(TextWrapping), typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(TextWrapping.NoWrap, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>
    ///     Identifies the <see cref="RoundsWidthUp" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty RoundsWidthUpProperty = DependencyProperty.Register(
        nameof(RoundsWidthUp), typeof(bool), typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>
    ///     Identifies the <see cref="TextAlignment" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextAlignmentProperty = Block.TextAlignmentProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(TextAlignment.Left, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

    /// <summary>
    ///     Identifies the <see cref="FontFamily" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily, AffectsText));

    /// <summary>
    ///     Identifies the <see cref="FontSize" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty FontSizeProperty = TextElement.FontSizeProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(SystemFonts.MessageFontSize, AffectsText));

    /// <summary>
    ///     Identifies the <see cref="FontStyle" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty FontStyleProperty = TextElement.FontStyleProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(FontStyles.Normal, AffectsText));

    /// <summary>
    ///     Identifies the <see cref="FontWeight" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty FontWeightProperty = TextElement.FontWeightProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(FontWeights.Normal, AffectsText));

    /// <summary>
    ///     Identifies the <see cref="FontStretch" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty FontStretchProperty = TextElement.FontStretchProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(FontStretches.Normal, AffectsText));

    /// <summary>
    ///     Identifies the <see cref="Foreground" /> dependency property.
    /// </summary>
    public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(typeof(SpacedTextBlock),
        new FrameworkPropertyMetadata(SystemColors.ControlTextBrush,
            FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender |
            FrameworkPropertyMetadataOptions.Inherits));

    private const FrameworkPropertyMetadataOptions AffectsText = FrameworkPropertyMetadataOptions.AffectsMeasure |
                                                                 FrameworkPropertyMetadataOptions.AffectsRender |
                                                                 FrameworkPropertyMetadataOptions.Inherits;

    private const double MaxParagraphWidth = 1_000_000;
    private const double SearchPrecision = 0.25;
    private const double WidthTolerance = 0.01;

    private double _formatWidth = double.NaN;
    private IReadOnlyList<SpacedTextLine> _lines = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="SpacedTextBlock" /> class.
    /// </summary>
    public SpacedTextBlock()
    {
        Inlines.CollectionChanged += OnInlinesChanged;
    }

    /// <summary>
    ///     Gets the runs, spans and line breaks that make up the text.
    /// </summary>
    public ObservableCollection<Inline> Inlines { get; } = [];

    /// <summary>
    ///     Gets or sets the text, used when there are no <see cref="Inlines" />.
    /// </summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    ///     Gets or sets the space added after every glyph, in device-independent pixels. A negative value tightens the
    ///     text.
    /// </summary>
    public double LetterSpacing
    {
        get => (double)GetValue(LetterSpacingProperty);
        set => SetValue(LetterSpacingProperty, value);
    }

    /// <summary>
    ///     Gets or sets the height of every line, or <see cref="double.NaN" /> for the natural line height of the font.
    /// </summary>
    public double LineHeight
    {
        get => (double)GetValue(LineHeightProperty);
        set => SetValue(LineHeightProperty, value);
    }

    /// <summary>
    ///     Gets or sets how the text wraps when a line does not fit.
    /// </summary>
    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the measured width is rounded up to a whole device-independent pixel,
    ///     the way design tools size a text frame that hugs its text. Whatever is laid out after the text then starts
    ///     where it starts in the design.
    /// </summary>
    public bool RoundsWidthUp
    {
        get => (bool)GetValue(RoundsWidthUpProperty);
        set => SetValue(RoundsWidthUpProperty, value);
    }

    /// <summary>
    ///     Gets or sets the horizontal alignment of the lines.
    /// </summary>
    public TextAlignment TextAlignment
    {
        get => (TextAlignment)GetValue(TextAlignmentProperty);
        set => SetValue(TextAlignmentProperty, value);
    }

    /// <summary>
    ///     Gets or sets the font family.
    /// </summary>
    public FontFamily FontFamily
    {
        get => (FontFamily)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    ///     Gets or sets the font size.
    /// </summary>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    ///     Gets or sets the font style.
    /// </summary>
    public FontStyle FontStyle
    {
        get => (FontStyle)GetValue(FontStyleProperty);
        set => SetValue(FontStyleProperty, value);
    }

    /// <summary>
    ///     Gets or sets the font weight.
    /// </summary>
    public FontWeight FontWeight
    {
        get => (FontWeight)GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    /// <summary>
    ///     Gets or sets the font stretch.
    /// </summary>
    public FontStretch FontStretch
    {
        get => (FontStretch)GetValue(FontStretchProperty);
        set => SetValue(FontStretchProperty, value);
    }

    /// <summary>
    ///     Gets or sets the brush of the text.
    /// </summary>
    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    /// <summary>
    ///     Gets the text without formatting, as UI Automation reads it.
    /// </summary>
    internal string PlainText { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the lines of the last layout.
    /// </summary>
    internal IReadOnlyList<SpacedTextLine> Lines => _lines;

    /// <inheritdoc />
    protected override IEnumerator LogicalChildren => Inlines.GetEnumerator();

    /// <summary>
    ///     Gets the horizontal position of a line in a box of a width, according to <see cref="TextAlignment" />.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="width">The width of the box.</param>
    /// <returns>The distance from the left of the box to the start of the line.</returns>
    /// <remarks>
    ///     A line is aligned by its advance, which also has the spacing after its last glyph, the way design tools align
    ///     it; it is broken by its width, which does not.
    /// </remarks>
    internal double GetLineOffset(SpacedTextLine line, double width)
    {
        var advance = line.Width > 0 ? line.Width + LetterSpacing : 0;

        return TextAlignment switch
        {
            TextAlignment.Right => width - advance,
            TextAlignment.Center => (width - advance) / 2,
            _ => 0
        };
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = TextWrapping == TextWrapping.NoWrap ? double.PositiveInfinity : availableSize.Width;

        Format(width);

        return GetSize();
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TextWrapping != TextWrapping.NoWrap && !finalSize.Width.Equals(_formatWidth))
        {
            Format(finalSize.Width);
        }

        return finalSize;
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        var size = RenderSize;

        drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(size));

        double top = 0;

        foreach (var line in _lines)
        {
            // The baseline is snapped to a whole device pixel, as design tools do, so the glyphs do not blur across rows.
            drawingContext.PushGuidelineSet(new GuidelineSet(null, [top + line.Baseline]));
            drawingContext.PushTransform(new TranslateTransform(GetLineOffset(line, size.Width), top + line.Baseline));

            foreach (var glyphRun in line.GlyphRuns)
            {
                drawingContext.DrawGlyphRun((Brush)glyphRun.Element.GetValue(TextElement.ForegroundProperty), glyphRun.GlyphRun);
            }

            drawingContext.Pop();
            drawingContext.Pop();

            top += line.Height;
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SpacedTextBlockAutomationPeer(this);
    }

    private static bool IsFinite(object value)
    {
        return double.IsFinite((double)value);
    }

    private static bool IsLineHeight(object value)
    {
        var lineHeight = (double)value;

        return double.IsNaN(lineHeight) || (double.IsFinite(lineHeight) && lineHeight > 0);
    }

    private Size GetSize()
    {
        double width = 0;
        double height = 0;

        foreach (var line in _lines)
        {
            width = Math.Max(width, line.Width);
            height += line.Height;
        }

        if (RoundsWidthUp)
        {
            // The tolerance keeps a width that is whole up to rounding errors from growing by a pixel.
            width = Math.Ceiling(width - WidthTolerance);
        }

        return new Size(width, height);
    }

    private void Format(double width)
    {
        var culture = Language.GetEquivalentCulture();
        var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var source = SpacedTextSource.Create(this, Inlines, Text, culture, pixelsPerDip);
        var wraps = TextWrapping != TextWrapping.NoWrap && double.IsFinite(width);
        var paragraph = new SpacedTextParagraphProperties(SpacedTextRunProperties.From(this, culture, pixelsPerDip),
            wraps ? TextWrapping : TextWrapping.NoWrap);
        var formatter = TextFormatter.Create(TextOptions.GetTextFormattingMode(this));
        var lines = new List<SpacedTextLine>();
        var start = 0;
        TextLineBreak? lineBreak = null;

        do
        {
            using var textLine = wraps
                ? FormatFittingLine(formatter, source, start, width, paragraph, lineBreak)
                : formatter.FormatLine(source, start, MaxParagraphWidth, paragraph, lineBreak);

            lines.Add(CreateLine(textLine, source, start));

            start += textLine.Length;

            var nextLineBreak = textLine.GetTextLineBreak();

            lineBreak?.Dispose();
            lineBreak = nextLineBreak;
        } while (start < source.Length);

        lineBreak?.Dispose();

        _lines = lines;
        _formatWidth = width;
        PlainText = source.PlainText;
    }

    /// <summary>
    ///     Formats the longest line that fits the width once the letter spacing is applied.
    /// </summary>
    /// <remarks>
    ///     The text formatter does not know about letter spacing, so the line is formatted for a range of widths around
    ///     the real one and the widest line that still fits is kept. The formatter breaks at the same places as for any
    ///     width, so words are never split to make a line fit.
    /// </remarks>
    private TextLine FormatFittingLine(TextFormatter formatter, SpacedTextSource source, int start, double width,
        TextParagraphProperties paragraph, TextLineBreak? lineBreak)
    {
        var spacing = LetterSpacing;
        var line = formatter.FormatLine(source, start, width, paragraph, lineBreak);

        if (spacing == 0)
        {
            return line;
        }

        var spread = spacing * (source.Length - start);
        var low = Math.Max(Math.Min(width, width - spread), 1);
        var high = Math.Min(Math.Max(width, width - spread), MaxParagraphWidth);

        line.Dispose();

        var widest = formatter.FormatLine(source, start, high, paragraph, lineBreak);

        if (Fits(widest, source, start, width))
        {
            return widest;
        }

        widest.Dispose();

        var best = formatter.FormatLine(source, start, low, paragraph, lineBreak);

        if (!Fits(best, source, start, width))
        {
            return best;
        }

        while (high - low > SearchPrecision)
        {
            var middle = (low + high) / 2;
            var candidate = formatter.FormatLine(source, start, middle, paragraph, lineBreak);

            if (Fits(candidate, source, start, width))
            {
                best.Dispose();
                best = candidate;
                low = middle;
            }
            else
            {
                candidate.Dispose();
                high = middle;
            }
        }

        return best;
    }

    private bool Fits(TextLine line, SpacedTextSource source, int start, double width)
    {
        return GetSpacedWidth(line, source, start) <= width + WidthTolerance;
    }

    private double GetSpacedWidth(TextLine line, SpacedTextSource source, int start)
    {
        var end = start + line.Length;

        while (end > start && source.IsBlank(end - 1))
        {
            end--;
        }

        // The spacing sits between the glyphs: the one after the last glyph does not make the line wider.
        return line.Width + LetterSpacing * Math.Max(end - start - 1, 0);
    }

    private SpacedTextLine CreateLine(TextLine textLine, SpacedTextSource source, int start)
    {
        var spacing = LetterSpacing;
        var glyphRuns = new List<SpacedTextLine.SpacedGlyphRun>();
        double x = 0;

        // The runs come in reading order, each positioned from its own start, so they are laid end to end here.
        foreach (var indexedGlyphRun in textLine.GetIndexedGlyphRuns())
        {
            var glyphRun = indexedGlyphRun.GlyphRun;
            var glyphCount = glyphRun.GlyphIndices.Count;
            var advanceWidths = new double[glyphCount];
            var runStart = x;

            for (var i = 0; i < glyphCount; i++)
            {
                advanceWidths[i] = glyphRun.AdvanceWidths[i] + spacing;
                x += advanceWidths[i];
            }

            var spacedGlyphRun = new GlyphRun(glyphRun.GlyphTypeface, glyphRun.BidiLevel, glyphRun.IsSideways, glyphRun.FontRenderingEmSize,
                glyphRun.PixelsPerDip, glyphRun.GlyphIndices, new Point(runStart, 0), advanceWidths, glyphRun.GlyphOffsets, glyphRun.Characters,
                glyphRun.DeviceFontName, glyphRun.ClusterMap, glyphRun.CaretStops, glyphRun.Language);

            glyphRuns.Add(new SpacedTextLine.SpacedGlyphRun(spacedGlyphRun, source.GetElement(indexedGlyphRun.TextSourceCharacterIndex)));
        }

        var lineHeight = LineHeight;
        var height = double.IsNaN(lineHeight) ? textLine.Height : lineHeight;
        var baseline = double.IsNaN(lineHeight) ? textLine.Baseline : (lineHeight - textLine.Height) / 2 + textLine.Baseline;

        return new SpacedTextLine(start, textLine.Length, GetSpacedWidth(textLine, source, start), height, baseline, glyphRuns);
    }

    private void OnInlinesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (var inline in e.OldItems)
            {
                RemoveLogicalChild(inline);
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var inline in e.NewItems)
            {
                AddLogicalChild(inline);
            }
        }

        InvalidateMeasure();
        InvalidateVisual();
    }
}