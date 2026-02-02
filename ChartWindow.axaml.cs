using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Markup.Xaml;
using System;
using System.Linq;

namespace LR2_AvaloniaProject;

// The Window Definition
public partial class ChartWindow : Window
{
  public ChartWindow()
  {
    InitializeComponent();
    MinWidth = 400;
    MinHeight = 400;
    Width = MinWidth;
    Height = MinHeight;
    Background = Brushes.White;
    Foreground = Brushes.Black;
    Title = "Form 3 - Statistical Chart";
    // Add custom drawing control to the window content
    Content = new PieChartControl();
  }

  private void InitializeComponent()
  {
    AvaloniaXamlLoader.Load(this);
  }
}

// The Custom Control for Drawing (Replaces Paint Event)
public class PieChartControl : Control
{
  // Data from the original lab
  private readonly string[] _legend = ["Federal", "State", "Local"];
  private readonly float[] _quantity = [33, 206, 180];
  private readonly IBrush[] _brushes = [Brushes.Blue, Brushes.Red, Brushes.Tan];

  public override void Render(DrawingContext context)
  {
    base.Render(context);

    // Logic ported from Display() method
    float sumOfQuantities = _quantity.Sum();
    double startAngle = 0;

    // Coordinates
    double centerX = 150;
    double centerY = 150;
    double radius = 100;

    // Draw Legend and Pie
    for (int i = 0; i < _quantity.Length; i++)
    {
      // Calculate Sweep Angle
      double percent = _quantity[i] / sumOfQuantities;
      double sweepAngle = percent * 360;

      // Draw Pie Slice
      var geometry = new StreamGeometry();
      using (var ctx = geometry.Open())
      {
        ctx.BeginFigure(new Point(centerX, centerY), true);
        double startRad = startAngle * (Math.PI / 180);
        double sweepRad = sweepAngle * (Math.PI / 180);
        double endRad = startRad + sweepRad;

        Point endPoint = new(
            centerX + radius * Math.Cos(endRad),
            centerY + radius * Math.Sin(endRad)
        );

        Point startPointOnRim = new(
            centerX + radius * Math.Cos(startRad),
            centerY + radius * Math.Sin(startRad)
        );

        // Redraw to ensure correct fill shape (Center -> Rim -> Arc -> Center)
        ctx.BeginFigure(new Point(centerX, centerY), true);
        ctx.LineTo(startPointOnRim);
        ctx.ArcTo(endPoint, new Size(radius, radius), 0, false, SweepDirection.Clockwise);
        ctx.EndFigure(true);
      }

      context.DrawGeometry(_brushes[i % _brushes.Length], null, geometry);

      // Draw Legend (Rectangle + Text)
      double legendX = 280;
      double legendY = 20 + (30 * i);

      // Draw color box
      context.DrawRectangle(_brushes[i % _brushes.Length], null, new Rect(legendX, legendY, 20, 20));

      // Draw text
      var text = new FormattedText(
          _legend[i],
          System.Globalization.CultureInfo.CurrentCulture,
          FlowDirection.LeftToRight,
          Typeface.Default,
          14,
          Brushes.Black
      );
      context.DrawText(text, new Point(legendX + 25, legendY));

      startAngle += sweepAngle;
    }
  }
}