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

using FrontendMentor.Assets.Controls.Drawings;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FrontendMentor.Assets.Tests.Controls.Drawings;

[TestClass]
public sealed class DrawingPresenterTests
{
    private const double Precision = 0.001;

    [STATestMethod]
    public void Measure_Drawing_IsTheSizeFromTheOriginToTheEndOfTheDrawing()
    {
        var presenter = new DrawingPresenter { Drawing = CreateSquare(10.5, 20.25, 30, 40) };

        presenter.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        Assert.AreEqual(40.5, presenter.DesiredSize.Width, Precision);
        Assert.AreEqual(60.25, presenter.DesiredSize.Height, Precision);
    }

    [STATestMethod]
    public void Measure_NoDrawing_IsEmpty()
    {
        var presenter = new DrawingPresenter();

        presenter.Measure(new Size(100, 100));

        Assert.AreEqual(default, presenter.DesiredSize);
    }

    [STATestMethod]
    public void Arrange_SmallerSlot_DoesNotClipTheDrawing()
    {
        var presenter = new DrawingPresenter { Drawing = CreateSquare(0, 0, 100, 100) };

        presenter.Measure(new Size(10, 10));
        presenter.Arrange(new Rect(0, 0, 10, 10));

        Assert.IsNull(LayoutInformation.GetLayoutClip(presenter));
    }

    [STATestMethod]
    public void Render_FractionalPosition_IsNotSnappedToWholePixels()
    {
        var presenter = new DrawingPresenter { Drawing = CreateSquare(0.5, 0, 10, 10) };

        var pixels = Render(presenter, 12, 10);

        Assert.IsTrue(pixels[0] is > 0 and < 255, $"The left edge should be partly covered, but its alpha is {pixels[0]}.");
    }

    private static Drawing CreateSquare(double x, double y, double width, double height)
    {
        var drawing = new GeometryDrawing(Brushes.Black, null, new RectangleGeometry(new Rect(x, y, width, height)));
        drawing.Freeze();

        return drawing;
    }

    private static byte[] Render(FrameworkElement element, int width, int height)
    {
        element.Measure(new Size(width, height));
        element.Arrange(new Rect(0, 0, width, height));

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(element);

        var pixels = new byte[width * height * 4];
        bitmap.CopyPixels(pixels, width * 4, 0);

        var alpha = new byte[width];
        for (var x = 0; x < width; x++)
        {
            alpha[x] = pixels[(height / 2 * width + x) * 4 + 3];
        }

        return alpha;
    }
}