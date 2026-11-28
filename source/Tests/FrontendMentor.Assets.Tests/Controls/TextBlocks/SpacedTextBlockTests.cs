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

using FrontendMentor.Assets.Controls.TextBlocks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Documents;
using System.Windows.Media;

namespace FrontendMentor.Assets.Tests.Controls.TextBlocks;

[TestClass]
public sealed class SpacedTextBlockTests
{
    private const double Precision = 0.001;

    [STATestMethod]
    public void Measure_LetterSpacing_ChangesTheWidthByTheSpacingBetweenTheCharacters()
    {
        var natural = Measure(CreateTextBlock("Create and", 0), double.PositiveInfinity);
        var spaced = Measure(CreateTextBlock("Create and", -2), double.PositiveInfinity);

        Assert.AreEqual(natural.Width - 2 * ("Create and".Length - 1), spaced.Width, Precision);
        Assert.AreEqual(natural.Height, spaced.Height, Precision);
    }

    [STATestMethod]
    public void Measure_NegativeLetterSpacing_FitsWordsThatWouldWrapWithoutIt()
    {
        var naturalWidth = Measure(CreateTextBlock("Create and", 0), double.PositiveInfinity).Width;

        var withoutSpacing = CreateTextBlock("Create and", 0, TextWrapping.Wrap);
        var withSpacing = CreateTextBlock("Create and", -2, TextWrapping.Wrap);

        Measure(withoutSpacing, naturalWidth - 5);
        Measure(withSpacing, naturalWidth - 5);

        Assert.AreEqual(2, withoutSpacing.Lines.Count);
        Assert.AreEqual(1, withSpacing.Lines.Count);
    }

    [STATestMethod]
    public void Measure_RoundsWidthUp_RoundsTheWidthUpToAWholePixel()
    {
        var natural = Measure(CreateTextBlock("Create and", -2), double.PositiveInfinity);
        var textBlock = CreateTextBlock("Create and", -2);
        textBlock.RoundsWidthUp = true;

        var rounded = Measure(textBlock, double.PositiveInfinity);

        Assert.AreNotEqual(Math.Floor(natural.Width), natural.Width, "The test needs a fractional natural width.");
        Assert.AreEqual(Math.Ceiling(natural.Width), rounded.Width, Precision);
        Assert.AreEqual(natural.Height, rounded.Height, Precision);
    }

    [STATestMethod]
    public void Measure_PositiveLetterSpacing_WrapsWordsThatWouldFitWithoutIt()
    {
        var naturalWidth = Measure(CreateTextBlock("Create and", 0), double.PositiveInfinity).Width;
        var textBlock = CreateTextBlock("Create and", 2, TextWrapping.Wrap);

        Measure(textBlock, naturalWidth + 5);

        Assert.AreEqual(2, textBlock.Lines.Count);
    }

    [STATestMethod]
    public void Measure_Wrap_BreaksBetweenWordsAndKeepsEveryLineWithinTheWidth()
    {
        const string text = "Create and schedule content quicker.";
        const double width = 192;
        var textBlock = CreateTextBlock(text, -2, TextWrapping.Wrap);

        Measure(textBlock, width);

        Assert.IsGreaterThan(1, textBlock.Lines.Count);

        foreach (var line in textBlock.Lines)
        {
            Assert.IsLessThanOrEqualTo(width + Precision, line.Width);

            if (line.Start > 0)
            {
                Assert.AreEqual(' ', text[line.Start - 1]);
            }
        }
    }

    [STATestMethod]
    public void Measure_LineHeight_GivesEveryLineTheLineHeightAndCentresTheFontInIt()
    {
        var natural = CreateTextBlock("Schedule to social media.", -2, TextWrapping.Wrap);
        var fixedHeight = CreateTextBlock("Schedule to social media.", -2, TextWrapping.Wrap);
        fixedHeight.LineHeight = 28;

        Measure(natural, 192);
        var size = Measure(fixedHeight, 192);

        var naturalLine = natural.Lines[0];

        Assert.AreEqual(28 * fixedHeight.Lines.Count, size.Height, Precision);

        foreach (var line in fixedHeight.Lines)
        {
            Assert.AreEqual(28, line.Height, Precision);
            Assert.AreEqual((28 - naturalLine.Height) / 2 + naturalLine.Baseline, line.Baseline, Precision);
        }
    }

    [STATestMethod]
    [DataRow(TextAlignment.Left, 0.0)]
    [DataRow(TextAlignment.Center, 0.5)]
    [DataRow(TextAlignment.Right, 1.0)]
    public void GetLineOffset_TextAlignment_PlacesTheLineInTheBox(TextAlignment textAlignment, double share)
    {
        var textBlock = CreateTextBlock("Create and", -2);
        textBlock.TextAlignment = textAlignment;

        Measure(textBlock, double.PositiveInfinity);

        var line = textBlock.Lines[0];

        Assert.AreEqual((300 - (line.Width - 2)) * share, textBlock.GetLineOffset(line, 300), Precision);
    }

    [STATestMethod]
    public void Measure_Inlines_JoinsTheRunsAndExposesTheTextToAutomation()
    {
        var textBlock = CreateTextBlock(string.Empty, -2);
        textBlock.Inlines.Add(new Run("Create and schedule content "));
        textBlock.Inlines.Add(new Italic(new Run("quicker.")));

        Measure(textBlock, double.PositiveInfinity);

        var peer = UIElementAutomationPeer.CreatePeerForElement(textBlock);

        Assert.AreEqual("Create and schedule content quicker.", textBlock.PlainText);
        Assert.AreEqual("Create and schedule content quicker.", peer.GetName());
        Assert.AreEqual(AutomationControlType.Text, peer.GetAutomationControlType());
    }

    [STATestMethod]
    public void Measure_Inlines_RunsInheritTheFontOfTheTextBlockUnlessTheySetTheirOwn()
    {
        var textBlock = CreateTextBlock(string.Empty, -2);
        var inherited = new Run("Social Media ");
        var own = new Run("10x") { Foreground = Brushes.Orange, FontStyle = FontStyles.Italic };
        textBlock.Inlines.Add(inherited);
        textBlock.Inlines.Add(own);

        Measure(textBlock, double.PositiveInfinity);

        Assert.AreEqual(textBlock.FontFamily, inherited.FontFamily);
        Assert.AreEqual(textBlock.FontSize, inherited.FontSize, Precision);
        Assert.AreEqual(Brushes.Orange, own.Foreground);

        foreach (var glyphRun in textBlock.Lines[0].GlyphRuns)
        {
            Assert.AreEqual(textBlock.FontSize, glyphRun.GlyphRun.FontRenderingEmSize, Precision);
        }
    }

    [STATestMethod]
    public void Measure_LineBreak_StartsANewLine()
    {
        var textBlock = CreateTextBlock(string.Empty, -2);
        textBlock.Inlines.Add(new Run("Social Media 10x"));
        textBlock.Inlines.Add(new LineBreak());
        textBlock.Inlines.Add(new Run("Faster with AI"));

        Measure(textBlock, double.PositiveInfinity);

        Assert.AreEqual(2, textBlock.Lines.Count);
    }

    [STATestMethod]
    public void Measure_EmptyText_HasTheHeightOfOneLine()
    {
        var textBlock = CreateTextBlock(string.Empty, -2);
        textBlock.LineHeight = 28;

        var size = Measure(textBlock, double.PositiveInfinity);

        Assert.AreEqual(0, size.Width, Precision);
        Assert.AreEqual(28, size.Height, Precision);
    }

    [STATestMethod]
    public void Measure_LetterSpacing_MovesEveryGlyphByTheSpacingOfTheGlyphsBeforeIt()
    {
        var natural = CreateTextBlock("Create and", 0);
        var spaced = CreateTextBlock("Create and", -2);

        Measure(natural, double.PositiveInfinity);
        Measure(spaced, double.PositiveInfinity);

        var naturalRun = natural.Lines[0].GlyphRuns[0].GlyphRun;
        var spacedRun = spaced.Lines[0].GlyphRuns[0].GlyphRun;

        for (var i = 0; i < naturalRun.AdvanceWidths.Count; i++)
        {
            Assert.AreEqual(naturalRun.AdvanceWidths[i] - 2, spacedRun.AdvanceWidths[i], Precision);
        }
    }

    [STATestMethod]
    public void Render_FractionalPosition_SnapsTheBaselineToAWholePixel()
    {
        var textBlock = CreateTextBlock("Create and", -2);
        textBlock.LineHeight = 36;
        Measure(textBlock, double.PositiveInfinity);

        var baseline = textBlock.Lines[0].Baseline;
        var fraction = baseline - Math.Floor(baseline);
        var shift = fraction < 0.5 ? (0.5 - fraction) / 2 : -(fraction - 0.5) / 2;

        CollectionAssert.AreEqual(Render(textBlock, 0), Render(textBlock, shift),
            $"Moving the text by {shift:0.###} keeps its baseline on the same pixel, so nothing should change.");
    }

    private static byte[] Render(SpacedTextBlock textBlock, double top)
    {
        var canvas = new System.Windows.Controls.Canvas { Width = 300, Height = 60 };
        System.Windows.Controls.Canvas.SetTop(textBlock, top);
        canvas.Children.Clear();
        canvas.Children.Add(textBlock);
        canvas.Measure(new Size(300, 60));
        canvas.Arrange(new Rect(0, 0, 300, 60));

        var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(300, 60, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(canvas);

        var pixels = new byte[300 * 60 * 4];
        bitmap.CopyPixels(pixels, 300 * 4, 0);
        canvas.Children.Clear();

        return pixels;
    }

    private static SpacedTextBlock CreateTextBlock(string text, double letterSpacing, TextWrapping textWrapping = TextWrapping.NoWrap)
    {
        return new SpacedTextBlock
        {
            Text = text,
            FontFamily = new FontFamily("Segoe UI"),
            FontSize = 40,
            LetterSpacing = letterSpacing,
            TextWrapping = textWrapping
        };
    }

    private static Size Measure(SpacedTextBlock textBlock, double width)
    {
        textBlock.Measure(new Size(width, double.PositiveInfinity));

        return textBlock.DesiredSize;
    }
}